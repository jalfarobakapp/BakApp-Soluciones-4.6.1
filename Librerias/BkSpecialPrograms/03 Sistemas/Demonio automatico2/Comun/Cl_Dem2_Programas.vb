Imports System.Threading

''' <summary>
''' Programas del Demonio 2 abiertos en esta sesión de Windows, y la forma de pedirles que se cierren en orden.
''' La usan el panel, al cerrarse, y BakApp, al salir o actualizarse, para no cortar un documento a medias.
''' </summary>
Public Class Cl_Dem2_Programas

    Public Const Panel As String = "BakApp_Diablito2"
    Public Const Impresion As String = "BakApp_Diablito2_Impresion"

    ' Aviso compartido entre los programas de una misma sesión de Windows
    Private Const NombreAviso As String = "Local\BakApp_Diablito2_Cerrar"

    Private Shared _Aviso As EventWaitHandle
    Private Shared _Espera As RegisteredWaitHandle

    ''' <summary>Programas abiertos. En un servidor de escritorio remoto no considera los de otros usuarios.</summary>
    Public Shared Function Fx_Abiertos(ParamArray _Nombres As String()) As List(Of Process)

        If _Nombres.Length = 0 Then _Nombres = {Panel, Impresion}

        Dim _Sesion As Integer = Process.GetCurrentProcess().SessionId

        Return _Nombres.SelectMany(Function(n) Process.GetProcessesByName(n)).Where(Function(p) p.SessionId = _Sesion).ToList()

    End Function

    ''' <summary>Cada programa la llama al abrirse: ejecuta la acción, en el hilo de la ventana, cuando el panel o BakApp piden cerrar.</summary>
    Public Shared Sub Sb_Escuchar_Cierre(_Ventana As Form, _Accion As Action)

        _Aviso = New EventWaitHandle(False, EventResetMode.ManualReset, NombreAviso)

        _Espera = ThreadPool.RegisterWaitForSingleObject(_Aviso,
            Sub(_Estado As Object, _Vencio As Boolean)
                Try
                    If _Ventana.IsHandleCreated Then _Ventana.BeginInvoke(_Accion)
                Catch ex As InvalidOperationException
                    ' La ventana ya se estaba cerrando
                End Try
            End Sub, Nothing, Timeout.Infinite, True)

    End Sub

    ''' <summary>
    ''' Pide a todos, menos al programa que llama, que terminen lo que están haciendo y se cierren. Las tareas siguen activas para la próxima vez.
    ''' Al que no alcance a responder se le cierra igual; su documento en curso quedará retenido para revisión.
    ''' </summary>
    Public Shared Sub Sb_Cerrar_Todos(Optional _SegundosEspera As Integer = 40)

        Dim _Propio As Integer = Process.GetCurrentProcess().Id
        Dim _Abiertos As List(Of Process) = Fx_Abiertos().Where(Function(p) p.Id <> _Propio).ToList()
        If _Abiertos.Count = 0 Then Return

        Dim _Limite As DateTime = Now.AddSeconds(_SegundosEspera)

        Using _Pedido As New EventWaitHandle(False, EventResetMode.ManualReset, NombreAviso)

            _Pedido.Set()

            For Each _Programa As Process In _Abiertos
                Try
                    If Not _Programa.WaitForExit(Math.Max(0, CInt((_Limite - Now).TotalMilliseconds))) Then
                        _Programa.Kill()
                        _Programa.WaitForExit(5000)
                    End If
                Catch ex As Exception
                    ' Se cerró justo en este momento, o Windows no permite cerrarlo
                End Try
            Next

            _Pedido.Reset()

        End Using

    End Sub

End Class
