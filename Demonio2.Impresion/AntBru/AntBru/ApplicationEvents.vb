Imports BkSpecialPrograms
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    ' Programa de la impresión automática. La lógica y las ventanas están en
    ' BkSpecialPrograms\03 Sistemas\Demonio automatico2
    Partial Friend Class MyApplication

        Private Const Tarea As String = Cl_Dem2_Impresion_Datos.Tarea

        Protected Overrides Sub OnCreateMainForm()

            Cl_Dem2_Arranque.Sb_Vigilar_Errores(Tarea)

            Dim _Version As String = FileVersionInfo.GetVersionInfo(IO.Path.Combine(Windows.Forms.Application.StartupPath, "BkSpecialPrograms.dll")).FileVersion
            _Version_BkSpecialPrograms = _Version
            _Global_Version_BakApp = _Version
            _Configuracion_Regional_()

            Me.MainForm = New Frm_Dem2_Impresion With {.Iniciar_Oculto = Me.CommandLineArgs.Contains("/oculto")}

        End Sub

        ' Se intentó abrir por segunda vez: se muestra la ventana que ya está abierta
        Private Sub MyApplication_StartupNextInstance(sender As Object, e As StartupNextInstanceEventArgs) Handles Me.StartupNextInstance

            If e.CommandLine.Contains("/oculto") Then
                e.BringToForeground = False
                Return
            End If

            Dim _Ventana As Frm_Dem2_Impresion = TryCast(Me.MainForm, Frm_Dem2_Impresion)
            If _Ventana IsNot Nothing Then _Ventana.Sb_Mostrar_Ventana()

        End Sub

        ' Un error de la ventana se registra, pero no detiene la impresión
        Private Sub MyApplication_UnhandledException(sender As Object, e As Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs) Handles Me.UnhandledException
            Cl_Dem2_Registro.Sb_Error(Tarea, "Error inesperado en la ventana", e.Exception)
            e.ExitApplication = False
        End Sub

    End Class

End Namespace