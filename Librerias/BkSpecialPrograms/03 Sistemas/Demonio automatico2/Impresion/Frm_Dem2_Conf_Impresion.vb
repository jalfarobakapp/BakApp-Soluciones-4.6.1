Imports DevComponents.DotNetBar

''' <summary>
''' Configuración de la impresión automática. Los documentos y funcionarios se configuran en las mismas ventanas de BakApp_Demonio;
''' la programación y las reglas son propias del Demonio 2.
''' </summary>
Public Class Frm_Dem2_Conf_Impresion
    Implements I_Dem2_Tema

    Private ReadOnly _Funcionario_Autorizado As String
    Private ReadOnly _Tarea As Cl_Dem2_Tarea
    Private _Programacion As Cl_NewProgramacion

    Public Sub New(_Funcionario_Autorizado As String)

        InitializeComponent()

        Me._Funcionario_Autorizado = _Funcionario_Autorizado
        _Tarea = Cl_Dem2_Tarea.Fx_Leer(Cl_Dem2_Arranque.NombreEquipo, Cl_Dem2_Impresion_Datos.Tarea)
        _Programacion = Cl_Dem2_Programacion.Fx_Leer(_Tarea.Id_Programacion)

        Sb_Aplicar_Tema()

    End Sub

    Public Sub Sb_Aplicar_Tema() Implements I_Dem2_Tema.Sb_Aplicar_Tema
        Sb_Color_Botones_Barra(Bar1)
    End Sub

    Private Sub Frm_Dem2_Conf_Impresion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Chk_ImprimirSiempre.Checked = _Tarea.ImprimirSiempre
        Input_MaxSinRetener.Value = _Tarea.MaxSinRetener
        Input_MinutosRecordatorio.Value = _Tarea.MinutosRecordatorio
        Input_MaxReintentos.Value = _Tarea.MaxReintentos
        Input_MinutosReintento.Value = _Tarea.MinutosReintento
        Chk_FirmarDTE.Checked = _Tarea.FirmarDTE

        Sb_Mostrar_Programacion()
        Sb_Habilitar()

    End Sub

    Private Sub Sb_Habilitar()
        Input_MaxSinRetener.Enabled = Not Chk_ImprimirSiempre.Checked
    End Sub

    Private Sub Chk_ImprimirSiempre_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_ImprimirSiempre.CheckedChanged
        Sb_Habilitar()
    End Sub

    Private Sub Sb_Mostrar_Programacion()

        Dim _Texto As String = _Programacion.Resumen.Trim()

        If _Programacion.SucedeCada Then
            _Texto &= ", desde las " & _Programacion.ApartirDeCada.ToString("HH:mm") & " hasta las " & _Programacion.FinalizaCada.ToString("HH:mm")
        End If

        Lbl_Programacion.Text = _Texto

    End Sub

    Private Sub Btn_Documentos_Click(sender As Object, e As EventArgs) Handles Btn_Documentos.Click

        Using Fm As New Frm_Demonio_02_Conf_X_Estacion(Frm_Demonio_04_Conf_Impr_X_Funcionarios.Tipo_Configuracion.Impresion)

            Fm.Pro_NombreEquipo = _Tarea.NombreEquipo
            Fm.ShowDialog(Me)

            If Fm.Pro_Grabar Then
                Cl_Dem2_Registro.Sb_Info(_Tarea.Tarea, "Documentos a imprimir modificados por " & _Funcionario_Autorizado)
                MessageBoxEx.Show(Me, "Datos actualizados correctamente", "Grabar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        End Using

    End Sub

    Private Sub Btn_Usuarios_Click(sender As Object, e As EventArgs) Handles Btn_Usuarios.Click

        If Not Fx_Tiene_Permiso("Doc00057", _Funcionario_Autorizado) Then
            MessageBoxEx.Show(Me, "El usuario " & _Funcionario_Autorizado & " no tiene el permiso Doc00057", "Configuración por usuario",
                              MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Using Fm As New Frm_Demonio_05_FunConecExt(_Tarea.NombreEquipo, False)
            Fm.Funcionario_Autorizado = _Funcionario_Autorizado
            Fm.ShowDialog(Me)
        End Using

    End Sub

    Private Sub Btn_Programacion_Click(sender As Object, e As EventArgs) Handles Btn_Programacion.Click

        Using Fm As New Frm_Demonio_ConfProgramacion(True, False, False, "SS")

            Fm.Text = "Programación de la impresión automática"
            Fm.Programacion = _Programacion
            Fm.Rdb_SucedeUnaVez.Enabled = False
            Fm.Input_IntervaloCada.MinValue = 3
            Fm.Input_IntervaloCada.MaxValue = 60
            Fm.Txt_Nombre.Enabled = False

            ' La ventana trae el horario desde/hasta, pero oculto y sin grabar el término
            Fm.LabelX1.Visible = True
            Fm.LabelX2.Visible = True
            Fm.Dtp_ApartirDeCada.Visible = True
            Fm.Dtp_FinalizaCada.Visible = True
            Fm.Dtp_FinalizaCada.Value = _Programacion.FinalizaCada

            Fm.ShowDialog(Me)

            If Not Fm.Grabar Then Return

            _Programacion = Fm.Programacion
            _Programacion.Id = _Tarea.Id_Programacion
            _Programacion.FinalizaCada = Fm.Dtp_FinalizaCada.Value

        End Using

        Sb_Mostrar_Programacion()

    End Sub

    Private Sub Btn_Grabar_Click(sender As Object, e As EventArgs) Handles Btn_Grabar.Click

        If Chk_FirmarDTE.Checked AndAlso Not _Tarea.FirmarDTE AndAlso
           MessageBoxEx.Show(Me, "Los documentos marcados para firma se firmarán electrónicamente antes de imprimirse." & vbCrLf &
                             "Pruébelo primero en ambiente de certificación. ¿Desea activarlo?", "Firma electrónica",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        Try

            _Tarea.ImprimirSiempre = Chk_ImprimirSiempre.Checked
            _Tarea.MaxSinRetener = Input_MaxSinRetener.Value
            _Tarea.MinutosRecordatorio = Input_MinutosRecordatorio.Value
            _Tarea.MaxReintentos = Input_MaxReintentos.Value
            _Tarea.MinutosReintento = Input_MinutosReintento.Value
            _Tarea.FirmarDTE = Chk_FirmarDTE.Checked

            Cl_Dem2_Programacion.Sb_Grabar(_Programacion)
            _Tarea.Sb_Grabar_Configuracion()

            Cl_Dem2_Registro.Sb_Info(_Tarea.Tarea, "Configuración modificada por " & _Funcionario_Autorizado)
            Me.Close()

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

    End Sub

End Class
