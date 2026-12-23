Imports System.IO
Imports System.Text
Public Class Cl_LogMultiNVV

    Private Shared ReadOnly _Candado As New Object

    ''' <summary>
    ''' Carpeta donde se guardan los logs: ...\Logs\MultiNVV\MultiNVV_yyyy-MM.txt
    ''' </summary>
    Public Shared ReadOnly Property RutaArchivo As String
        Get
            Dim _Dir As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "MultiNVV")
            Return Path.Combine(_Dir, "MultiNVV_" & DateTime.Now.ToString("yyyy-MM") & ".txt")
        End Get
    End Property

    Public Shared Sub Registrar(_Nivel As String,
                                    _Evento As String,
                                    Optional _Detalle As String = "")

        Try

            SyncLock _Candado

                Dim _Ruta As String = RutaArchivo
                Directory.CreateDirectory(Path.GetDirectoryName(_Ruta))

                Dim _Sb As New StringBuilder
                _Sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                _Sb.Append(" | ").Append(_Nivel.PadRight(8))
                _Sb.Append(" | ").Append(Environment.MachineName)
                _Sb.Append(" | ").Append(_Evento)

                If Not String.IsNullOrWhiteSpace(_Detalle) Then
                    _Sb.AppendLine()
                    _Sb.Append("      ").Append(_Detalle.Replace(vbCrLf, vbCrLf & "      "))
                End If

                _Sb.AppendLine()

                File.AppendAllText(_Ruta, _Sb.ToString(), Encoding.UTF8)

            End SyncLock

        Catch
            ' El log nunca debe interrumpir el proceso principal
        End Try

    End Sub

    Public Shared Sub Info(_Evento As String, Optional _Detalle As String = "")
        Registrar("INFO", _Evento, _Detalle)
    End Sub

    Public Shared Sub Advertencia(_Evento As String, Optional _Detalle As String = "")
        Registrar("ADVERT", _Evento, _Detalle)
    End Sub

    Public Shared Sub [Error](_Evento As String, Optional _Detalle As String = "")
        Registrar("ERROR", _Evento, _Detalle)
    End Sub

End Class
