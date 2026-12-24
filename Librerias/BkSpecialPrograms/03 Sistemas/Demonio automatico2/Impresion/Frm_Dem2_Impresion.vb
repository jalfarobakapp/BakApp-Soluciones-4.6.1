Imports DevComponents.DotNetBar

''' <summary>
''' Ventana de BakApp_Diablito2_Impresion. Solo muestra lo que informa el motor, que trabaja en otro hilo.
''' Trabaja sin verse: su ventana se abre desde el panel y la X solo la oculta. El programa se cierra con "Cerrar programa" o desde el panel.
''' </summary>
Public Class Frm_Dem2_Impresion
    Implements I_Dem2_Tema

    Private ReadOnly _Motor As Cl_Dem2_Impresion_Motor
    Private _Retenidos As Frm_Dem2_Retenidos
    Private _UltimoAviso As DateTime = DateTime.MinValue
    Private _UltimosRetenidos As Integer = 0
    Private _UltimoSuceso As DateTime = DateTime.MinValue
    Private _Cerrando As Boolean = False
    Private _Iniciar_Oculto As Boolean = False

    ''' <summary>Parte sin mostrar la ventana ni aparecer en la barra de tareas.</summary>
    Public Property Iniciar_Oculto As Boolean
        Get
            Return _Iniciar_Oculto
        End Get
        Set(value As Boolean)
            _Iniciar_Oculto = value
            ' Windows igual la muestra un instante al partir: así no se alcanza a ver
            Me.Opacity = If(value, 0, 1)
            Me.ShowInTaskbar = Not value
        End Set
    End Property

    Public Sub New()
        Me.New(New Cl_Dem2_Impresion_Motor)
    End Sub

    Public Sub New(_Motor As Cl_Dem2_Impresion_Motor)

        InitializeComponent()

        Me._Motor = _Motor
        Sb_Dem2_Preparar_Sucesos(Grilla_Sucesos)
        Sb_Color_Botones_Barra(Bar1)

    End Sub

    Private Sub Frm_Dem2_Impresion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Nadie está obligado a responder mensajes en este programa: las librerías de BakApp no deben mostrarlos
        _Global_EsDiablito = True

        Cl_Dem2_Programas.Sb_Escuchar_Cierre(Me, AddressOf Sb_Cerrar_Junto_Al_Panel)
        Me.Text = "Impresión automática - versión " & Application.ProductVersion & " (librería " & _Version_BkSpecialPrograms & ")"

        _Motor.Sb_Iniciar()
        Sb_Mostrar_Estado()
        Tiempo.Start()

    End Sub

    Private Sub Frm_Dem2_Impresion_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Iniciar_Oculto Then Me.Hide()
    End Sub

    ''' <summary>El tema se elige en BakApp y puede cambiar mientras el programa está abierto.</summary>
    Public Sub Sb_Aplicar_Tema() Implements I_Dem2_Tema.Sb_Aplicar_Tema

        Sb_Color_Botones_Barra(Bar1)
        Sb_Dem2_Formato_Sucesos(Grilla_Sucesos)
        Pic_Estado.Image = Nothing

    End Sub

    Private Sub Tiempo_Tick(sender As Object, e As EventArgs) Handles Tiempo.Tick

        If _Cerrando Then Return

        If _Motor.CerrarSolicitado Then
            Cl_Dem2_Registro.Sb_Info(Cl_Dem2_Impresion_Datos.Tarea, "Programa cerrado: la tarea está desactivada en el panel")
            Sb_Cerrar()
            Return
        End If

        If _Motor.Iniciado Then Cl_Dem2_Tema.Sb_Revisar(Me)
        Sb_Mostrar_Estado()
        Sb_Avisar_Retenidos()

    End Sub

    Private Sub Sb_Mostrar_Estado()

        Dim _Situacion As Cl_Dem2_Tarea.Enum_Situacion
        Dim _Texto As String

        If _Motor.SegundosSinAvance > Cl_Dem2_Tarea.SegundosPegado Then
            _Situacion = Cl_Dem2_Tarea.Enum_Situacion.Pegada
            _Texto = "Sin avance hace " & _Motor.SegundosSinAvance \ 60 & " minutos"
        ElseIf _Motor.Estado = "OPERATIVO" Then
            _Situacion = Cl_Dem2_Tarea.Enum_Situacion.Operativa
            _Texto = "Operativo"
        ElseIf _Motor.Estado = "PAUSADA" Then
            _Situacion = Cl_Dem2_Tarea.Enum_Situacion.Pausada
            _Texto = "En pausa"
        ElseIf _Motor.Estado = "INICIANDO" Then
            _Situacion = Cl_Dem2_Tarea.Enum_Situacion.Pausada
            _Texto = "Iniciando"
        Else
            _Situacion = Cl_Dem2_Tarea.Enum_Situacion.ConAviso
            _Texto = "Requiere atención"
        End If

        If Lbl_Estado.Text <> _Texto OrElse Pic_Estado.Image Is Nothing Then
            Lbl_Estado.Text = _Texto
            Pic_Estado.Image = Cl_Dem2_Iconos.Fx_Situacion(_Situacion, 32)
        End If

        Lbl_Detalle.Text = _Motor.Detalle
        Btn_Pausar.Text = If(_Motor.Estado = "PAUSADA", "Reanudar", "Pausar")
        Btn_Pausar.Enabled = _Motor.Iniciado
        Btn_Retenidos.Enabled = _Motor.Iniciado
        Btn_Retenidos.Text = "Retenidos (" & _Motor.Retenidos & ")"
        Bar1.RecalcLayout()

        Dim _Sucesos As List(Of Cl_Dem2_Registro.Suceso) = Cl_Dem2_Registro.Fx_Ultimos()

        If _Sucesos.Count > 0 AndAlso _Sucesos(0).Fecha <> _UltimoSuceso Then
            _UltimoSuceso = _Sucesos(0).Fecha
            Grilla_Sucesos.DataSource = _Sucesos
        End If

    End Sub

    ''' <summary>El aviso no detiene la impresión: se puede cerrar y vuelve a aparecer mientras nadie decida.</summary>
    Private Sub Sb_Avisar_Retenidos()

        Dim _Cantidad As Integer = _Motor.Retenidos

        If _Cantidad = 0 Then
            _UltimosRetenidos = 0
            Return
        End If

        If _Retenidos IsNot Nothing AndAlso _Retenidos.Visible Then
            If _Cantidad <> _UltimosRetenidos Then _Retenidos.Sb_Actualizar()
            _UltimosRetenidos = _Cantidad
            _UltimoAviso = Now
            Return
        End If

        If _Cantidad > _UltimosRetenidos OrElse (Now - _UltimoAviso).TotalMinutes >= _Motor.MinutosRecordatorio Then
            Sb_Abrir_Retenidos()
        End If

        _UltimosRetenidos = _Cantidad

    End Sub

    Private Sub Sb_Abrir_Retenidos()

        _UltimoAviso = Now

        If _Retenidos Is Nothing OrElse _Retenidos.IsDisposed Then
            _Retenidos = New Frm_Dem2_Retenidos(New Cl_Dem2_Impresion_Datos(Cl_Dem2_Arranque.NombreEquipo))
            _Retenidos.TopMost = True
            _Retenidos.Show()
        Else
            _Retenidos.Sb_Actualizar()
            _Retenidos.Activate()
        End If

    End Sub

    Private Sub Btn_Retenidos_Click(sender As Object, e As EventArgs) Handles Btn_Retenidos.Click
        Sb_Abrir_Retenidos()
    End Sub

    Private Sub Btn_Pausar_Click(sender As Object, e As EventArgs) Handles Btn_Pausar.Click

        Try

            Dim _Pausar As Boolean = _Motor.Estado <> "PAUSADA"

            Cl_Dem2_Tarea.Sb_Pausar(Cl_Dem2_Arranque.NombreEquipo, Cl_Dem2_Impresion_Datos.Tarea, _Pausar)
            Cl_Dem2_Registro.Sb_Info(Cl_Dem2_Impresion_Datos.Tarea, If(_Pausar, "Impresión en pausa", "Impresión reanudada") & " por " & Cl_Dem2_Arranque.Usuario)

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

    End Sub

    Private Sub Btn_Salir_Click(sender As Object, e As EventArgs) Handles Btn_Salir.Click

        If Not _Motor.Iniciado Then
            ' Sin conexión no hay cómo validar un permiso, y tampoco se está imprimiendo nada
            Sb_Cerrar()
            Return
        End If

        Try

            Dim _Autoriza As String = Fx_Dem2_Pedir_Permiso(Me)
            If _Autoriza = "" Then Return

            Cl_Dem2_Tarea.Sb_Desactivar(Cl_Dem2_Arranque.NombreEquipo, Cl_Dem2_Impresion_Datos.Tarea)
            Cl_Dem2_Registro.Sb_Info(Cl_Dem2_Impresion_Datos.Tarea, "Tarea detenida por " & _Autoriza)

        Catch ex As Exception

            If MessageBoxEx.Show(Me, ex.Message & vbCrLf & vbCrLf & "¿Desea cerrar el programa de todas formas?", "Cerrar programa",
                                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        End Try

        Sb_Cerrar()

    End Sub

    ''' <summary>El panel o BakApp se están cerrando. La tarea queda activa: el panel la vuelve a abrir la próxima vez.</summary>
    Private Sub Sb_Cerrar_Junto_Al_Panel()
        If _Cerrando Then Return
        Cl_Dem2_Registro.Sb_Info(Cl_Dem2_Impresion_Datos.Tarea, "Programa cerrado junto con el panel o BakApp")
        Sb_Cerrar()
    End Sub

    Private Sub Sb_Cerrar()

        If _Cerrando Then Return
        _Cerrando = True
        Tiempo.Stop()

        Lbl_Estado.Text = "Cerrando"
        Lbl_Detalle.Text = "Terminando el documento en curso..."
        Me.Refresh()

        If Not _Motor.Fx_Detener(30) Then
            Cl_Dem2_Registro.Sb_Aviso(Cl_Dem2_Impresion_Datos.Tarea, "El programa se cerró mientras imprimía. El documento en curso quedará retenido para revisión")
        End If

        Me.Close()

    End Sub

    Private Sub Frm_Dem2_Impresion_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        If _Cerrando Then Return

        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            Me.Hide()
            Return
        End If

        ' Windows se está cerrando: no hay que estorbar
        _Cerrando = True
        _Motor.Fx_Detener(4)

    End Sub

    Private Sub Frm_Dem2_Impresion_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _Motor.Dispose()
    End Sub

    Public Sub Sb_Mostrar_Ventana()

        If Not Me.ShowInTaskbar Then Me.ShowInTaskbar = True
        Me.Opacity = 1

        Me.Show()
        If Me.WindowState = FormWindowState.Minimized Then Me.WindowState = FormWindowState.Normal
        Me.Activate()

    End Sub

End Class
