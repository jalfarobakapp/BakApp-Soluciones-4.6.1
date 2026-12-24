Imports System.Data.SqlClient
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Arranque común de los programas del Demonio 2: conexión, empresa, equipo y modalidad.
''' No muestra ventanas: si algo falta, lanza un error con el motivo y cada programa decide qué hacer.
''' </summary>
Public Class Cl_Dem2_Arranque

    Private Shared ReadOnly Property ArchivoConexion As String
        Get
            Return Path.Combine(Cl_Dem2_Registro.Carpeta, "Conexion.dat")
        End Get
    End Property

    Public Shared ReadOnly Property NombreEquipo As String
        Get
            If _Global_Row_EstacionBk Is Nothing Then Return String.Empty
            Return _Global_Row_EstacionBk.Item("NombreEquipo").ToString().Trim()
        End Get
    End Property

    ''' <summary>Usuario por defecto del equipo en BakApp y usuario de Windows.</summary>
    Public Shared ReadOnly Property Usuario As String
        Get
            Return Cl_Dem2_Sql.Fx_Recortar((If(FUNCIONARIO, "").Trim() & " / " & Environment.UserName).Trim(), 60)
        End Get
    End Property

#Region "CONEXION"

    ''' <summary>
    ''' Busca la conexión: primero en la línea de comandos (igual que BakApp_Demonio) y luego en el archivo cifrado.
    ''' </summary>
    Public Shared Function Fx_Buscar_Conexion() As Boolean

        Dim _Args As String() = Environment.GetCommandLineArgs()

        If _Args.Length > 1 AndAlso _Args(1).Contains("=") Then
            Cadena_ConexionSQL_Server = _Args(1).Replace("@@", " ")
            Return True
        End If

        If Not File.Exists(ArchivoConexion) Then Return False

        Try
            Dim _Bytes As Byte() = ProtectedData.Unprotect(File.ReadAllBytes(ArchivoConexion), Nothing, DataProtectionScope.CurrentUser)
            Cadena_ConexionSQL_Server = Encoding.UTF8.GetString(_Bytes)
            Return True
        Catch ex As CryptographicException
            ' El archivo es de otro usuario de Windows o de otro equipo
            Return False
        End Try

    End Function

    ''' <summary>
    ''' Guarda la conexión cifrada: solo la puede leer este usuario de Windows en este equipo.
    ''' Así los programas de cada tarea no reciben la clave por la línea de comandos.
    ''' </summary>
    Public Shared Sub Sb_Guardar_Conexion()

        Directory.CreateDirectory(Cl_Dem2_Registro.Carpeta)

        Dim _Bytes As Byte() = ProtectedData.Protect(Encoding.UTF8.GetBytes(Cadena_ConexionSQL_Server), Nothing, DataProtectionScope.CurrentUser)
        File.WriteAllBytes(ArchivoConexion, _Bytes)

    End Sub

    Public Shared Sub Sb_Olvidar_Conexion()
        If File.Exists(ArchivoConexion) Then File.Delete(ArchivoConexion)
    End Sub

    ''' <summary>Arma la cadena a partir de la fila que devuelve Frm_ConexionBD.</summary>
    Public Shared Function Fx_Cadena_Desde_Fila(_Fila As DataRow) As String

        Dim _Servidor As String = _Fila.Item("Servidor").ToString().Trim()
        Dim _Puerto As String = _Fila.Item("Puerto").ToString().Trim()

        If _Puerto <> "" Then _Servidor &= "," & _Puerto

        Return "data source = " & _Servidor &
               "; initial catalog = " & _Fila.Item("BaseDeDatos").ToString().Trim() &
               "; user id = " & _Fila.Item("Usuario").ToString().Trim() &
               "; password = " & _Fila.Item("Clave").ToString().Trim()

    End Function

#End Region

    ''' <summary>
    ''' Carga las variables globales que usan las librerías de BakApp.
    ''' Se puede llamar varias veces hasta que resulte.
    ''' </summary>
    Public Shared Sub Sb_Cargar()

        ' 1. Conexión. Si falla, el error de SQL Server llega tal cual a quien llama
        Using _Cn As New SqlConnection(Cl_Dem2_Sql.Fx_Cadena())
            _Cn.Open()
        End Using

        ' 2. Base de datos de BakApp
        Dim _Row As DataRow = Cl_Dem2_Sql.Fx_Fila("Select Top 1 NOKOCARAC From TABCARAC Where KOTABLA = 'BAKAPP' And KOCARAC = 'BASE'")

        If _Row Is Nothing Then Throw New Exception("La empresa no tiene configurada la base de datos de BakApp (TABCARAC).")

        _Global_BaseBk = _Row.Item("NOKOCARAC").ToString().Trim() & ".dbo."

        If Not Fx_Existen_Tablas() Then
            Throw New Exception("Faltan las tablas del Demonio 2 en la base de BakApp. Ejecute el script Crear_Tablas_Demonio2.sql.")
        End If

        ' 3. Empresa principal: su RUT indica la carpeta de datos del equipo
        _Global_Row_Empresa = Cl_Dem2_Sql.Fx_Fila("Select * From {BK}Zw_Empresas Where Empresa = '01'")

        If _Global_Row_Empresa Is Nothing Then Throw New Exception("No existe la empresa 01 en BakApp. Abra BakApp una vez para que se registre.")

        RutEmpresa = _Global_Row_Empresa.Item("Rut").ToString().Trim()
        RutEmpresaActiva = RutEmpresa

        ' 4. Nombre del equipo registrado en BakApp
        Dim _Archivo As String = Path.Combine(Application.StartupPath, "Data", RutEmpresa, "Configuracion_Local", "Nombre_Equipo.xml")

        If Not File.Exists(_Archivo) Then
            Throw New Exception("Este equipo no está registrado en BakApp. Abra BakApp una vez y regístrelo (" & _Archivo & ").")
        End If

        Dim _Ds As New DatosBakApp
        _Ds.Clear()
        _Ds.ReadXml(_Archivo)

        Dim _Equipo As String = _Ds.Tables("Tbl_Nombre_Equipo").Rows(0).Item("Nombre_Equipo").ToString().Trim()
        Dim _Estacion As DataRow = Cl_Dem2_Sql.Fx_Fila("Select * From {BK}Zw_EstacionesBkp Where NombreEquipo = @Equipo", "@Equipo", _Equipo)

        If _Estacion Is Nothing Then Throw New Exception("La estación " & _Equipo & " no existe en BakApp.")

        ' 5. Usuario, empresa y modalidad por defecto de la estación
        FUNCIONARIO = _Estacion.Item("Usuario_X_Defecto").ToString()
        Mod_Modalidad = _Estacion.Item("Modalidad_X_Defecto").ToString()
        Mod_Empresa = _Estacion.Item("Empresa_X_Defecto").ToString().Trim()
        If Mod_Empresa = "" Then Mod_Empresa = "01"

        If String.IsNullOrWhiteSpace(FUNCIONARIO) OrElse String.IsNullOrWhiteSpace(Mod_Modalidad) Then
            Throw New Exception("La estación " & _Equipo & " no tiene usuario y modalidad por defecto. Configúrelos en BakApp.")
        End If

        _Global_Row_EstacionBk = _Estacion

        _Row = Cl_Dem2_Sql.Fx_Fila("Select * From {BK}Zw_Empresas Where Empresa = @Empresa", "@Empresa", Mod_Empresa)

        If _Row Is Nothing Then Throw New Exception("No existe la empresa " & Mod_Empresa & " en BakApp.")

        _Global_Row_Empresa = _Row
        RazonEmpresa = _Row.Item("Razon").ToString().Trim()
        DireccionEmpresa = _Row.Item("Direccion").ToString().Trim()
        RutEmpresa = _Row.Item("Rut").ToString().Trim()
        RutEmpresaActiva = RutEmpresa

        Dim _Mod As New Clas_Modalidades
        _Mod.Sb_Actualizar_Variables_Modalidad(Mod_Modalidad, False)

        If _Global_Row_Modalidad Is Nothing OrElse _Global_Row_Configuracion_Estacion Is Nothing OrElse _Global_Row_Configuracion_General Is Nothing Then
            Throw New Exception("No se pudo cargar la modalidad " & Mod_Modalidad & " de la empresa " & Mod_Empresa & ".")
        End If

    End Sub

    Private Shared Function Fx_Existen_Tablas() As Boolean

        Dim _Row As DataRow = Cl_Dem2_Sql.Fx_Fila(
            "Select Case When OBJECT_ID('{BK}Zw_Demonio2_Tareas') Is Null Or OBJECT_ID('{BK}Zw_Demonio2_Sucesos') Is Null " &
            "Or OBJECT_ID('{BK}Zw_Demonio2_Impresion') Is Null Or OBJECT_ID('{BK}Zw_Demonio2_Retenidos') Is Null Then 0 Else 1 End As Existen")

        Return CInt(_Row.Item("Existen")) = 1

    End Function

    ''' <summary>
    ''' Un error que nadie capturó queda registrado antes de que el programa se cierre.
    ''' </summary>
    Public Shared Sub Sb_Vigilar_Errores(_Tarea As String)

        AddHandler AppDomain.CurrentDomain.UnhandledException,
            Sub(sender As Object, e As UnhandledExceptionEventArgs)
                Cl_Dem2_Registro.Sb_Error(_Tarea, "El programa se cerró por un error inesperado", TryCast(e.ExceptionObject, Exception))
            End Sub

    End Sub

End Class
