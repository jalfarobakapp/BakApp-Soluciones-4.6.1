Imports System.Data.SqlClient

''' <summary>
''' Acceso a datos del Demonio 2.
''' A diferencia de Class_SQL: siempre tiene un tiempo máximo de espera, usa parámetros
''' y avisa los errores con una excepción (nunca con mensajes en pantalla ni devolviendo Nothing).
''' En las consultas, {BK} se reemplaza por la base de datos de BakApp.
''' </summary>
Public Class Cl_Dem2_Sql

    Public Const EsperaNormal As Integer = 60

    ''' <summary>Cadena de conexión con un máximo de 10 segundos para conectar.</summary>
    Public Shared Function Fx_Cadena(Optional _Pooling As Boolean = True) As String

        Dim _Cs As New SqlConnectionStringBuilder(Cadena_ConexionSQL_Server)
        _Cs.ConnectTimeout = 10
        _Cs.Pooling = _Pooling
        _Cs.ApplicationName = "BakApp Demonio2"

        Return _Cs.ConnectionString

    End Function

    Private Shared Function Fx_Comando(_Cn As SqlConnection, _Consulta As String, _Espera As Integer, _Parametros As Object()) As SqlCommand

        Dim _Cmd As New SqlCommand(_Consulta.Replace("{BK}", _Global_BaseBk), _Cn)
        _Cmd.CommandTimeout = _Espera

        ' Los parámetros vienen de a pares: "@Nombre", valor
        For i As Integer = 0 To _Parametros.Length - 2 Step 2

            Dim _Valor As Object = _Parametros(i + 1)

            If _Valor Is Nothing Then
                _Cmd.Parameters.AddWithValue(_Parametros(i).ToString(), DBNull.Value)
            ElseIf TypeOf _Valor Is String Then
                ' VarChar, como las columnas de las tablas, para que se usen los índices
                _Cmd.Parameters.Add(_Parametros(i).ToString(), SqlDbType.VarChar, Math.Max(1, CStr(_Valor).Length)).Value = _Valor
            Else
                _Cmd.Parameters.AddWithValue(_Parametros(i).ToString(), _Valor)
            End If

        Next

        Return _Cmd

    End Function

    Public Shared Function Fx_Tabla(_Consulta As String, ParamArray _Parametros As Object()) As DataTable
        Return Fx_Tabla_Espera(EsperaNormal, _Consulta, _Parametros)
    End Function

    Public Shared Function Fx_Tabla_Espera(_Espera As Integer, _Consulta As String, ParamArray _Parametros As Object()) As DataTable

        Dim _Tbl As New DataTable

        Using _Cn As New SqlConnection(Fx_Cadena())
            _Cn.Open()
            Using _Cmd As SqlCommand = Fx_Comando(_Cn, _Consulta, _Espera, _Parametros)
                Using _Da As New SqlDataAdapter(_Cmd)
                    _Da.Fill(_Tbl)
                End Using
            End Using
        End Using

        Return _Tbl

    End Function

    ''' <summary>Devuelve la primera fila, o Nothing si no hay datos.</summary>
    Public Shared Function Fx_Fila(_Consulta As String, ParamArray _Parametros As Object()) As DataRow

        Dim _Tbl As DataTable = Fx_Tabla_Espera(EsperaNormal, _Consulta, _Parametros)

        If _Tbl.Rows.Count = 0 Then Return Nothing
        Return _Tbl.Rows(0)

    End Function

    ''' <summary>Ejecuta un Insert, Update o Delete. Devuelve la cantidad de filas afectadas.</summary>
    Public Shared Function Fx_Ejecutar(_Consulta As String, ParamArray _Parametros As Object()) As Integer
        Return Fx_Ejecutar_Espera(EsperaNormal, _Consulta, _Parametros)
    End Function

    Public Shared Function Fx_Ejecutar_Espera(_Espera As Integer, _Consulta As String, ParamArray _Parametros As Object()) As Integer

        Using _Cn As New SqlConnection(Fx_Cadena())
            _Cn.Open()
            Using _Cmd As SqlCommand = Fx_Comando(_Cn, _Consulta, _Espera, _Parametros)
                Return _Cmd.ExecuteNonQuery()
            End Using
        End Using

    End Function

    ''' <summary>
    ''' Ejecuta varias instrucciones como una sola: se graban todas o ninguna.
    ''' </summary>
    Public Shared Sub Sb_Ejecutar_Transaccion(_Consulta As String, ParamArray _Parametros As Object())
        Fx_Ejecutar("SET XACT_ABORT ON;" & vbCrLf & "BEGIN TRAN;" & vbCrLf & _Consulta & vbCrLf & "COMMIT TRAN;", _Parametros)
    End Sub

    ''' <summary>Lee un campo de una fila; si la columna no existe o es nula devuelve el valor por defecto.</summary>
    Public Shared Function Fx_Campo(Of T)(_Fila As DataRow, _Campo As String, _Defecto As T) As T

        If _Fila Is Nothing OrElse Not _Fila.Table.Columns.Contains(_Campo) OrElse IsDBNull(_Fila.Item(_Campo)) Then
            Return _Defecto
        End If

        Return CType(Convert.ChangeType(_Fila.Item(_Campo), GetType(T)), T)

    End Function

    ''' <summary>Texto recortado al largo de la columna, para que un mensaje largo no haga fallar el registro.</summary>
    Public Shared Function Fx_Recortar(_Texto As String, _Largo As Integer) As String

        If _Texto Is Nothing Then Return String.Empty
        If _Texto.Length > _Largo Then Return _Texto.Substring(0, _Largo)
        Return _Texto

    End Function

End Class
