Imports System.Data.SqlClient

''' <summary>
''' Bloqueo en SQL Server que impide que dos programas hagan la misma tarea del mismo equipo.
''' El bloqueo vive mientras la conexión esté abierta: si el programa se cae, SQL Server lo libera solo.
''' </summary>
Public Class Cl_Dem2_Bloqueo
    Implements IDisposable

    Private ReadOnly _Recurso As String
    Private _Cn As SqlConnection

    Public Sub New(_Tarea As String, _NombreEquipo As String)
        _Recurso = "Demonio2|" & _Tarea & "|" & _NombreEquipo
    End Sub

    ''' <summary>Toma el bloqueo o confirma que se mantiene. Devuelve False si lo tiene otro programa.</summary>
    Public Function Fx_Tomar() As Boolean

        If _Cn IsNot Nothing Then

            Try
                If Fx_Escalar("Select APPLOCK_MODE('public',@Recurso,'Session')").ToString() = "Exclusive" Then Return True
            Catch ex As SqlException
                ' Se perdió la conexión: el bloqueo ya no es nuestro, hay que pedirlo de nuevo
            Catch ex As InvalidOperationException
            End Try

            Dispose()

        End If

        ' Sin pooling: al cerrar la conexión el bloqueo se libera de inmediato
        _Cn = New SqlConnection(Cl_Dem2_Sql.Fx_Cadena(False))

        Try

            _Cn.Open()

            Dim _Resultado As Integer = CInt(Fx_Escalar(
                "Declare @R int; Exec @R = sp_getapplock @Resource = @Recurso, @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 0; Select @R"))

            If _Resultado >= 0 Then Return True

        Catch
            Dispose()
            Throw
        End Try

        Dispose()
        Return False

    End Function

    Private Function Fx_Escalar(_Consulta As String) As Object

        Using _Cmd As New SqlCommand(_Consulta, _Cn)
            _Cmd.CommandTimeout = 15
            _Cmd.Parameters.Add("@Recurso", SqlDbType.NVarChar, 255).Value = _Recurso
            Return _Cmd.ExecuteScalar()
        End Using

    End Function

    Public Sub Dispose() Implements IDisposable.Dispose

        If _Cn IsNot Nothing Then
            _Cn.Dispose()
            _Cn = Nothing
        End If

    End Sub

End Class
