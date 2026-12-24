Imports System.IO
Imports System.Threading.Tasks
Imports DevComponents.DotNetBar

''' <summary>
''' Panel del Demonio 2: activa, pausa, detiene y configura cada tarea, y muestra si realmente está funcionando.
''' Cada tarea es un programa aparte, pero el panel manda: al cerrarlo, con clave, se cierran todos.
''' Su ícono en la barra de tareas muestra cuántos programas están activos.
''' </summary>
Public Class Frm_Dem2_Panel
    Implements I_Dem2_Tema

    ''' <summary>Tareas que maneja el panel. Para sumar una nueva se agrega aquí y se le da su programa.</summary>
    Private Class Programa
        Public Property Tarea As String
        Public Property Nombre As String
        Public Property Exe As String
    End Class

    Private ReadOnly _Programas As New List(Of Programa) From {
        New Programa With {.Tarea = Cl_Dem2_Impresion_Datos.Tarea, .Nombre = "Impresión automática", .Exe = Cl_Dem2_Programas.Impresion & ".exe"}
    }

    Private ReadOnly _Estados As New Dictionary(Of String, Cl_Dem2_Tarea)
    Private _Actualizando As Boolean = False
    Private _UltimoId As Integer = -1
    Private _Cerrando As Boolean = False
    Private _CerrandoProgramas As Boolean = False
    Private _SinConexion As Boolean = False
    Private _Activos As Integer = 0
    Private _EstadoVentana As FormWindowState = FormWindowState.Normal

    Public Sub New()

        InitializeComponent()

        Sb_Color_Botones_Barra(Bar1)
        Sb_Dem2_Preparar_Sucesos(Grilla_Sucesos)
        Sb_Dem2_Formato_Grilla(Grilla_Tareas, 28, 9.0!, ScrollBars.Vertical)

        Dim _Icono As New DataGridViewImageColumn With {.Name = "Icono", .HeaderText = "", .Width = 34}
        _Icono.DefaultCellStyle.NullValue = Nothing

        Grilla_Tareas.Columns.Add(_Icono)
        Grilla_Tareas.Columns.Add(Fx_Dem2_Columna("Nombre", "Tarea", 160))
        Grilla_Tareas.Columns.Add(Fx_Dem2_Columna("Situacion", "Estado", 130))
        Grilla_Tareas.Columns.Add(Fx_Dem2_Columna("Ultima", "Última revisión", 130))
        Grilla_Tareas.Columns.Add(Fx_Dem2_Columna("Detalle", "Detalle", 300, True))

    End Sub

    Private Sub Frm_Dem2_Panel_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Icon = Cl_Dem2_Iconos.Fx_Carita(0)
        Cl_Dem2_Programas.Sb_Escuchar_Cierre(Me, AddressOf Sb_Cierre_Pedido)

    End Sub

    ''' <summary>El tema se elige en BakApp y puede cambiar mientras el panel está abierto.</summary>
    Public Sub Sb_Aplicar_Tema() Implements I_Dem2_Tema.Sb_Aplicar_Tema

        Sb_Color_Botones_Barra(Bar1)
        Sb_Dem2_Formato_Sucesos(Grilla_Sucesos)
        Sb_Dem2_Formato_Grilla(Grilla_Tareas, 28, 9.0!, ScrollBars.Vertical)

    End Sub

    Private Sub Frm_Dem2_Panel_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown

        If Not Fx_Conectar() Then
            Sb_Salir()
            Return
        End If

        Me.Text = "BakApp Demonio 2 - " & Cl_Dem2_Arranque.NombreEquipo & " - " & RazonEmpresa & " - versión " & Application.ProductVersion & " (librería " & _Version_BkSpecialPrograms & ")"

        For Each _Prg As Programa In _Programas
            Dim _Fila As Integer = Grilla_Tareas.Rows.Add(Nothing, _Prg.Nombre, "Consultando...", "", "")
            Grilla_Tareas.Rows(_Fila).Tag = _Prg
        Next

        Sb_Abrir_Tareas_Activas()
        Sb_Actualizar()
        Tiempo.Start()

    End Sub

#Region "CONEXION"

    Private Function Fx_Conectar() As Boolean

        Dim _Hay_Conexion As Boolean = Cl_Dem2_Arranque.Fx_Buscar_Conexion()

        Do

            If Not _Hay_Conexion Then
                If Not Fx_Elegir_Conexion() Then Return False
                _Hay_Conexion = True
            End If

            Try

                Me.UseWaitCursor = True
                Cl_Dem2_Arranque.Sb_Cargar()
                Cl_Dem2_Tema.Sb_Revisar(Me)

                Cl_Dem2_Tarea.Sb_Crear(Cl_Dem2_Arranque.NombreEquipo, Cl_Dem2_Impresion_Datos.Tarea,
                                       Cl_Dem2_Impresion_Datos.DemonioActual_Programacion, Cl_Dem2_Impresion_Datos.DemonioActual_ImprimirTodo)

                Cl_Dem2_Arranque.Sb_Guardar_Conexion()
                Return True

            Catch ex As Exception

                Me.UseWaitCursor = False
                Cl_Dem2_Registro.Sb_Archivo("Panel", "ERROR", ex.ToString())

                Select Case MessageBoxEx.Show(Me, ex.Message & vbCrLf & vbCrLf &
                                              "Sí: elegir otra conexión" & vbCrLf & "No: volver a intentar" & vbCrLf & "Cancelar: salir",
                                              "No se pudo iniciar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Stop)
                    Case DialogResult.Yes : _Hay_Conexion = False
                    Case DialogResult.No
                    Case Else : Return False
                End Select

            Finally
                Me.UseWaitCursor = False
            End Try

        Loop

    End Function

    Private Function Fx_Elegir_Conexion() As Boolean

        Using Fm As New Frm_ConexionBD()

            Fm.BtnAgregar.Visible = False
            Fm.ShowDialog(Me)

            If Fm.Pro_RowConexion Is Nothing Then Return False

            Cadena_ConexionSQL_Server = Cl_Dem2_Arranque.Fx_Cadena_Desde_Fila(Fm.Pro_RowConexion)
            Return True

        End Using

    End Function

#End Region

#Region "ESTADO Y SUCESOS"

    Private Sub Tiempo_Tick(sender As Object, e As EventArgs) Handles Tiempo.Tick
        Cl_Dem2_Tema.Sb_Revisar(Me)
        Sb_Actualizar()
    End Sub

    ''' <summary>Consulta en segundo plano: si SQL Server no responde, el panel no se congela.</summary>
    Private Async Sub Sb_Actualizar()

        If _Actualizando Then Return
        _Actualizando = True

        Try

            Dim _Equipo As String = Cl_Dem2_Arranque.NombreEquipo
            Dim _SoloProblemas As Boolean = Chk_SoloProblemas.Checked

            Dim _Leidos As List(Of Cl_Dem2_Tarea) = Await Task.Run(
                Function() _Programas.Select(Function(p) Cl_Dem2_Tarea.Fx_Leer(_Equipo, p.Tarea)).ToList())

            Dim _Sucesos As DataTable = Await Task.Run(
                Function() Cl_Dem2_Sql.Fx_Tabla(
                    "Select Top 300 Id,Fecha,Nivel,Suceso As Texto From {BK}Zw_Demonio2_Sucesos With (Nolock)" & vbCrLf &
                    "Where NombreEquipo = @Equipo" & If(_SoloProblemas, " And Nivel <> 'INFO'", "") & " Order By Id Desc", "@Equipo", _Equipo))

            If Me.IsDisposed Then Return
            _SinConexion = False

            For i As Integer = 0 To _Programas.Count - 1
                Sb_Mostrar_Tarea(Grilla_Tareas.Rows(i), _Leidos(i))
            Next

            Dim _Id As Integer = If(_Sucesos.Rows.Count = 0, 0, CInt(_Sucesos.Rows(0).Item("Id")))

            ' Solo se redibuja si hay algo nuevo, para no perder la posición de lo que se está leyendo
            If _Id <> _UltimoId Then
                _UltimoId = _Id
                Grilla_Sucesos.DataSource = _Sucesos
            End If

            Grupo_Sucesos.Text = "Monitor de sucesos"

            Sb_Mostrar_Activos(_Leidos.Where(Function(t) t IsNot Nothing AndAlso Fx_Programa_Abierto(t)).Count())
        Catch ex As Exception

            _SinConexion = True

            If Not Me.IsDisposed Then
                Grupo_Sucesos.Text = "Monitor de sucesos - sin conexión con la base de datos"
                For Each _Fila As DataGridViewRow In Grilla_Tareas.Rows
                    _Fila.Cells("Icono").Value = Cl_Dem2_Iconos.Fx_Situacion(Cl_Dem2_Tarea.Enum_Situacion.ConAviso, 16)
                    _Fila.Cells("Situacion").Value = "Sin información"
                    _Fila.Cells("Detalle").Value = ex.Message
                Next
            End If

        Finally
            _Actualizando = False
        End Try

    End Sub

    Private Sub Sb_Mostrar_Tarea(_Fila As DataGridViewRow, _Tarea As Cl_Dem2_Tarea)

        If _Tarea Is Nothing Then Return

        _Estados(_Tarea.Tarea) = _Tarea

        Dim _Situacion As Cl_Dem2_Tarea.Enum_Situacion = _Tarea.Fx_Situacion()
        Dim _Texto As String = String.Empty
        Dim _Detalle As String = _Tarea.Detalle

        Select Case _Situacion
            Case Cl_Dem2_Tarea.Enum_Situacion.Operativa : _Texto = "Operativa"
            Case Cl_Dem2_Tarea.Enum_Situacion.ConAviso : _Texto = "Requiere atención"
            Case Cl_Dem2_Tarea.Enum_Situacion.Pausada : _Texto = "En pausa"
            Case Cl_Dem2_Tarea.Enum_Situacion.Desactivada
                _Texto = "Desactivada"
                _Detalle = String.Empty
            Case Cl_Dem2_Tarea.Enum_Situacion.Pegada
                _Texto = "Sin avance"
                _Detalle = "El programa está abierto, pero no avanza hace " & _Tarea.SegundosMotor \ 60 & " minutos. " & _Tarea.Detalle
            Case Cl_Dem2_Tarea.Enum_Situacion.Detenida
                _Texto = "NO está corriendo"
                _Detalle = "La tarea está activa, pero su programa no responde. Presione Activar"
        End Select

        _Fila.Cells("Icono").Value = Cl_Dem2_Iconos.Fx_Situacion(_Situacion, 16)
        _Fila.Cells("Situacion").Value = _Texto
        _Fila.Cells("Ultima").Value = If(_Tarea.UltimaVuelta.HasValue, _Tarea.UltimaVuelta.Value.ToString("dd-MM-yyyy HH:mm:ss"), "")
        _Fila.Cells("Detalle").Value = _Detalle

        Sb_Botones()

    End Sub

    Private Sub Sb_Botones()

        Dim _Prg As Programa = Fx_Seleccionado()
        If _Prg Is Nothing OrElse Not _Estados.ContainsKey(_Prg.Tarea) Then Return

        Dim _Tarea As Cl_Dem2_Tarea = _Estados(_Prg.Tarea)
        Dim _Situacion As Cl_Dem2_Tarea.Enum_Situacion = _Tarea.Fx_Situacion()

        Btn_Activar.Enabled = _Situacion = Cl_Dem2_Tarea.Enum_Situacion.Desactivada OrElse _Situacion = Cl_Dem2_Tarea.Enum_Situacion.Detenida
        Btn_Detener.Enabled = _Tarea.Activa
        Btn_Pausar.Enabled = _Tarea.Activa
        Btn_Pausar.Text = If(_Tarea.Pausada, "Reanudar", "Pausar")
        Btn_Ver.Enabled = Fx_Programa_Abierto(_Tarea)
        Bar1.RecalcLayout()

    End Sub

    ''' <summary>Su programa está abierto, aunque esté en pausa o requiera atención.</summary>
    Private Shared Function Fx_Programa_Abierto(_Tarea As Cl_Dem2_Tarea) As Boolean
        Dim _Situacion As Cl_Dem2_Tarea.Enum_Situacion = _Tarea.Fx_Situacion()
        Return _Situacion <> Cl_Dem2_Tarea.Enum_Situacion.Desactivada AndAlso _Situacion <> Cl_Dem2_Tarea.Enum_Situacion.Detenida
    End Function

    Private Sub Sb_Mostrar_Activos(_Cantidad As Integer)
        If _Cantidad = _Activos Then Return
        _Activos = _Cantidad
        Me.Icon = Cl_Dem2_Iconos.Fx_Carita(_Activos)
    End Sub

    Private Sub Chk_SoloProblemas_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_SoloProblemas.CheckedChanged
        _UltimoId = -1
        Sb_Actualizar()
    End Sub

#End Region

#Region "ACCIONES"

    Private Function Fx_Seleccionado() As Programa
        If Grilla_Tareas.CurrentRow Is Nothing Then Return Nothing
        Return TryCast(Grilla_Tareas.CurrentRow.Tag, Programa)
    End Function

    ''' <summary>Al abrir el panel, vuelve a abrir las tareas activas cuyo programa no está corriendo.</summary>
    Private Sub Sb_Abrir_Tareas_Activas()

        For Each _Prg As Programa In _Programas

            Try

                Dim _Tarea As Cl_Dem2_Tarea = Cl_Dem2_Tarea.Fx_Leer(Cl_Dem2_Arranque.NombreEquipo, _Prg.Tarea)

                If _Tarea IsNot Nothing AndAlso _Tarea.Fx_Situacion() = Cl_Dem2_Tarea.Enum_Situacion.Detenida Then
                    Sb_Abrir_Programa(_Prg)
                    Cl_Dem2_Registro.Sb_Aviso(_Prg.Tarea, "El programa no estaba corriendo, el panel lo volvió a abrir")
                End If

            Catch ex As Exception
                Sb_Dem2_Mostrar_Error(Me, ex)
            End Try

        Next

    End Sub

    ''' <param name="_Mostrar">Muestra la ventana del programa. Si ya está abierto, solo la trae al frente.</param>
    Private Sub Sb_Abrir_Programa(_Prg As Programa, Optional _Mostrar As Boolean = False)

        Dim _Ruta As String = Path.Combine(Application.StartupPath, _Prg.Exe)

        If Not File.Exists(_Ruta) Then Throw New Exception("No se encontró el programa " & _Ruta)

        ' Lee la conexión del archivo cifrado: no se le pasa la clave por la línea de comandos
        Process.Start(New ProcessStartInfo(_Ruta, If(_Mostrar, "", "/oculto")) With {.WorkingDirectory = Application.StartupPath, .UseShellExecute = False})

    End Sub

    Private Sub Btn_Activar_Click(sender As Object, e As EventArgs) Handles Btn_Activar.Click

        Dim _Prg As Programa = Fx_Seleccionado()
        If _Prg Is Nothing Then Return

        Try

            If Cl_Dem2_Tarea.Fx_Marcado_En_Demonio_Actual(Cl_Dem2_Arranque.NombreEquipo, Cl_Dem2_Impresion_Datos.DemonioActual_Activo) Then
                MessageBoxEx.Show(Me, "La impresión automática está activa en BakApp_Demonio para este equipo." & vbCrLf &
                                  "Desmárquela allí primero, para que los documentos no se impriman dos veces.", "Activar",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Cl_Dem2_Tarea.Sb_Activar(Cl_Dem2_Arranque.NombreEquipo, _Prg.Tarea)
            Sb_Abrir_Programa(_Prg)
            Cl_Dem2_Registro.Sb_Info(_Prg.Tarea, "Tarea activada por " & Cl_Dem2_Arranque.Usuario)

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

        Sb_Actualizar()

    End Sub

    Private Sub Btn_Pausar_Click(sender As Object, e As EventArgs) Handles Btn_Pausar.Click

        Dim _Prg As Programa = Fx_Seleccionado()
        If _Prg Is Nothing OrElse Not _Estados.ContainsKey(_Prg.Tarea) Then Return

        Try
            Dim _Pausar As Boolean = Not _Estados(_Prg.Tarea).Pausada
            Cl_Dem2_Tarea.Sb_Pausar(Cl_Dem2_Arranque.NombreEquipo, _Prg.Tarea, _Pausar)
            Cl_Dem2_Registro.Sb_Info(_Prg.Tarea, If(_Pausar, "Tarea en pausa", "Tarea reanudada") & " por " & Cl_Dem2_Arranque.Usuario)
        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

        Sb_Actualizar()

    End Sub

    Private Sub Btn_Detener_Click(sender As Object, e As EventArgs) Handles Btn_Detener.Click

        Dim _Prg As Programa = Fx_Seleccionado()
        If _Prg Is Nothing Then Return

        Try

            Dim _Autoriza As String = Fx_Dem2_Pedir_Permiso(Me)
            If _Autoriza = "" Then Return

            Cl_Dem2_Tarea.Sb_Desactivar(Cl_Dem2_Arranque.NombreEquipo, _Prg.Tarea)
            Cl_Dem2_Registro.Sb_Info(_Prg.Tarea, "Tarea detenida por " & _Autoriza)

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

        Sb_Actualizar()

    End Sub

    Private Sub Btn_Configurar_Click(sender As Object, e As EventArgs) Handles Btn_Configurar.Click

        Try

            Dim _Autoriza As String = Fx_Dem2_Pedir_Permiso(Me)
            If _Autoriza = "" Then Return

            Using Fm As New Frm_Dem2_Conf_Impresion(_Autoriza)
                Fm.ShowDialog(Me)
            End Using

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

        Sb_Actualizar()

    End Sub

    Private Sub Btn_Retenidos_Click(sender As Object, e As EventArgs) Handles Btn_Retenidos.Click

        Using Fm As New Frm_Dem2_Retenidos(New Cl_Dem2_Impresion_Datos(Cl_Dem2_Arranque.NombreEquipo))
            Fm.ShowDialog(Me)
        End Using

    End Sub

    Private Sub Btn_Registro_Click(sender As Object, e As EventArgs) Handles Btn_Registro.Click

        Dim _Carpeta As String = Path.Combine(Cl_Dem2_Registro.Carpeta, "Log")

        Directory.CreateDirectory(_Carpeta)
        Process.Start(_Carpeta)

    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles Btn_Ver.Click

        Dim _Prg As Programa = Fx_Seleccionado()

        If _Prg Is Nothing OrElse Not _Estados.ContainsKey(_Prg.Tarea) OrElse Not Fx_Programa_Abierto(_Estados(_Prg.Tarea)) Then Return

        Try
            Sb_Abrir_Programa(_Prg, True)
        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

    End Sub

    Private Sub Grilla_Tareas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grilla_Tareas.CellDoubleClick
        If e.RowIndex >= 0 Then Btn_Ver_Click(sender, e)
    End Sub

    Private Sub Btn_Salir_Click(sender As Object, e As EventArgs) Handles Btn_Salir.Click
        Me.Close()
    End Sub

#End Region

#Region "VENTANA"

    ''' <summary>Cierra el panel sin preguntar, aunque haya una ventana de configuración abierta.</summary>
    Private Sub Sb_Salir()
        If _Cerrando Then Return
        _Cerrando = True
        Application.Exit()
    End Sub

    ''' <summary>BakApp pidió cerrar. Si es el propio panel el que está cerrando los programas, sale cuando terminen.</summary>
    Private Sub Sb_Cierre_Pedido()
        If Not _CerrandoProgramas Then Sb_Salir()
    End Sub

    ''' <summary>Las tareas quedan activas: al abrir el panel de nuevo, sus programas vuelven a abrirse.</summary>
    Private Async Sub Sb_Cerrar_Todo(_Autoriza As String)

        _CerrandoProgramas = True
        Tiempo.Stop()
        Me.Text = "BakApp Demonio 2 - cerrando los programas, espere un momento..."
        Me.UseWaitCursor = True
        Me.Enabled = False

        Await Task.Run(
            Sub()
                Cl_Dem2_Registro.Sb_Info("Panel", "Panel cerrado con todos sus programas por " & _Autoriza)
                Cl_Dem2_Programas.Sb_Cerrar_Todos()
            End Sub)

        Sb_Salir()

    End Sub

    ''' <summary>Pide la clave. Devuelve quién autorizó, o vacío si no se puede cerrar.</summary>
    Private Function Fx_Autorizar_Cierre() As String

        Dim _Motivo As String = "No hay conexión con la base de datos y no se puede validar la clave."

        If Not _SinConexion Then
            Try
                Return Fx_Dem2_Pedir_Permiso(Me)
            Catch ex As Exception
                _Motivo = ex.Message
            End Try
        End If

        ' Sin base de datos tampoco se imprime nada: que no quede imposible de cerrar
        If MessageBoxEx.Show(Me, _Motivo & vbCrLf & vbCrLf & "¿Desea cerrar el panel y todos sus programas de todas formas?", "Cerrar Demonio 2",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return String.Empty

        Return Cl_Dem2_Arranque.Usuario & " (sin clave)"

    End Function

    Public Sub Sb_Mostrar_Ventana()
        If Me.WindowState = FormWindowState.Minimized Then Me.WindowState = _EstadoVentana
        Me.Activate()
    End Sub

    Private Sub Frm_Dem2_Panel_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If Me.WindowState <> FormWindowState.Minimized Then _EstadoVentana = Me.WindowState
    End Sub

    Private Sub Frm_Dem2_Panel_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        If _Cerrando OrElse e.CloseReason <> CloseReason.UserClosing Then Return

        ' Primero la clave y los programas; el panel sale al final, en Sb_Cerrar_Todo
        e.Cancel = True
        If _CerrandoProgramas Then Return

        Dim _Autoriza As String = Fx_Autorizar_Cierre()

        ' BakApp pudo cerrar el panel mientras se pedía la clave
        If _Autoriza <> "" AndAlso Not _Cerrando Then Sb_Cerrar_Todo(_Autoriza)

    End Sub

    Private Sub Frm_Dem2_Panel_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Tiempo.Stop()
    End Sub

#End Region
End Class
