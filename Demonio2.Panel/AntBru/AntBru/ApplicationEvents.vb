Imports BkSpecialPrograms
Imports DevComponents.DotNetBar
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    ' Panel del Demonio 2. La lógica y las ventanas están en
    ' BkSpecialPrograms\03 Sistemas\Demonio automatico2
    Partial Friend Class MyApplication

        Protected Overrides Sub OnCreateMainForm()

            Cl_Dem2_Arranque.Sb_Vigilar_Errores("Panel")

            Dim _Version As String = FileVersionInfo.GetVersionInfo(IO.Path.Combine(Windows.Forms.Application.StartupPath, "BkSpecialPrograms.dll")).FileVersion
            _Version_BkSpecialPrograms = _Version
            _Global_Version_BakApp = _Version
            _Configuracion_Regional_()

            Me.MainForm = New Frm_Dem2_Panel

        End Sub

        ' Se intentó abrir por segunda vez: se muestra la ventana que ya está abierta
        Private Sub MyApplication_StartupNextInstance(sender As Object, e As StartupNextInstanceEventArgs) Handles Me.StartupNextInstance
            Dim _Ventana As Frm_Dem2_Panel = TryCast(Me.MainForm, Frm_Dem2_Panel)
            If _Ventana IsNot Nothing Then _Ventana.Sb_Mostrar_Ventana()
        End Sub

        Private Sub MyApplication_UnhandledException(sender As Object, e As Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs) Handles Me.UnhandledException
            Cl_Dem2_Registro.Sb_Error("Panel", "Error inesperado en el panel", e.Exception)
            MessageBoxEx.Show(e.Exception.Message, "BakApp Demonio 2", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            e.ExitApplication = False
        End Sub

    End Class

End Namespace