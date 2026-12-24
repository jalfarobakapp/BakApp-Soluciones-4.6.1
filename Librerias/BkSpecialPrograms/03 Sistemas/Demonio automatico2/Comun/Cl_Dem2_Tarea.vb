''' <summary>
''' Una tarea del Demonio 2 en un equipo: su configuración, las órdenes que da el panel y sus pulsos.
''' </summary>
Public Class Cl_Dem2_Tarea

    ' Segundos sin noticias para considerar que hay un problema
    Public Const SegundosDetenido As Integer = 60
    Public Const SegundosPegado As Integer = 180

    Public Property NombreEquipo As String
    Public Property Tarea As String
    Public Property Activa As Boolean
    Public Property Pausada As Boolean
    Public Property Orden As String
    Public Property Id_Programacion As Integer
    Public Property ImprimirSiempre As Boolean
    Public Property MaxSinRetener As Integer
    Public Property MaxReintentos As Integer
    Public Property MinutosReintento As Integer
    Public Property MinutosRecordatorio As Integer
    Public Property FirmarDTE As Boolean
    Public Property Estado As String
    Public Property Detalle As String
    Public Property SegundosPrograma As Integer
    Public Property SegundosMotor As Integer
    Public Property UltimaVuelta As DateTime?
    Public Property Pid As Integer

    ''' <summary>Crea el registro de la tarea la primera vez, tomando lo que ya está configurado en el Demonio actual.</summary>
    Public Shared Sub Sb_Crear(_NombreEquipo As String, _Tarea As String, _NombreEnDemonioActual As String, _CampoImprimirSiempre As String)

        If Fx_Leer(_NombreEquipo, _Tarea) IsNot Nothing Then Return

        Dim _Id As Integer = Cl_Dem2_Programacion.Fx_Crear(_NombreEquipo, _Tarea, _NombreEnDemonioActual)

        Cl_Dem2_Sql.Fx_Ejecutar(
            "If Not Exists (Select 1 From {BK}Zw_Demonio2_Tareas Where NombreEquipo = @Equipo And Tarea = @Tarea)" & vbCrLf &
            "Insert Into {BK}Zw_Demonio2_Tareas (NombreEquipo,Tarea,Id_Programacion,ImprimirSiempre) Values (@Equipo,@Tarea,@Id,@Siempre)",
            "@Equipo", _NombreEquipo, "@Tarea", _Tarea, "@Id", _Id,
            "@Siempre", Fx_Marcado_En_Demonio_Actual(_NombreEquipo, _CampoImprimirSiempre))

    End Sub

    ''' <summary>Indica si una opción está marcada en la configuración de BakApp_Demonio.</summary>
    Public Shared Function Fx_Marcado_En_Demonio_Actual(_NombreEquipo As String, _Campo As String) As Boolean

        Return Cl_Dem2_Sql.Fx_Fila(
            "Select Top 1 Valor From {BK}Zw_Tmp_Prm_Informes Where Informe = 'Demonio' And Campo = @Campo And NombreEquipo = @Equipo And Valor = 'True'",
            "@Campo", _Campo, "@Equipo", _NombreEquipo) IsNot Nothing

    End Function

    Public Shared Function Fx_Leer(_NombreEquipo As String, _Tarea As String) As Cl_Dem2_Tarea

        Dim _Row As DataRow = Cl_Dem2_Sql.Fx_Fila(
            "Select *,ISNULL(DATEDIFF(SECOND,PulsoPrograma,GETDATE()),999999) As SegPrograma,ISNULL(DATEDIFF(SECOND,PulsoMotor,GETDATE()),999999) As SegMotor" & vbCrLf &
            "From {BK}Zw_Demonio2_Tareas Where NombreEquipo = @Equipo And Tarea = @Tarea",
            "@Equipo", _NombreEquipo, "@Tarea", _Tarea)

        If _Row Is Nothing Then Return Nothing

        Dim _T As New Cl_Dem2_Tarea With {
            .NombreEquipo = _NombreEquipo,
            .Tarea = _Tarea,
            .Activa = CBool(_Row.Item("Activa")),
            .Pausada = CBool(_Row.Item("Pausada")),
            .Orden = _Row.Item("Orden").ToString().Trim(),
            .Id_Programacion = CInt(_Row.Item("Id_Programacion")),
            .ImprimirSiempre = CBool(_Row.Item("ImprimirSiempre")),
            .MaxSinRetener = CInt(_Row.Item("MaxSinRetener")),
            .MaxReintentos = CInt(_Row.Item("MaxReintentos")),
            .MinutosReintento = CInt(_Row.Item("MinutosReintento")),
            .MinutosRecordatorio = CInt(_Row.Item("MinutosRecordatorio")),
            .FirmarDTE = CBool(_Row.Item("FirmarDTE")),
            .Estado = _Row.Item("Estado").ToString().Trim(),
            .Detalle = _Row.Item("Detalle").ToString(),
            .SegundosPrograma = CInt(_Row.Item("SegPrograma")),
            .SegundosMotor = CInt(_Row.Item("SegMotor")),
            .Pid = CInt(_Row.Item("Pid"))
        }

        If Not IsDBNull(_Row.Item("UltimaVuelta")) Then _T.UltimaVuelta = CDate(_Row.Item("UltimaVuelta"))

        Return _T

    End Function

    Public Sub Sb_Grabar_Configuracion()

        Cl_Dem2_Sql.Fx_Ejecutar(
            "Update {BK}Zw_Demonio2_Tareas Set ImprimirSiempre = @Siempre,MaxSinRetener = @Max,MaxReintentos = @Reintentos," &
            "MinutosReintento = @MinReintento,MinutosRecordatorio = @MinRecordatorio,FirmarDTE = @Firmar Where NombreEquipo = @Equipo And Tarea = @Tarea",
            "@Siempre", ImprimirSiempre, "@Max", MaxSinRetener, "@Reintentos", MaxReintentos,
            "@MinReintento", MinutosReintento, "@MinRecordatorio", MinutosRecordatorio, "@Firmar", FirmarDTE,
            "@Equipo", NombreEquipo, "@Tarea", Tarea)

    End Sub

    Public Shared Sub Sb_Activar(_NombreEquipo As String, _Tarea As String)

        Cl_Dem2_Sql.Fx_Ejecutar("Update {BK}Zw_Demonio2_Tareas Set Activa = 1,Pausada = 0,Orden = '' Where NombreEquipo = @Equipo And Tarea = @Tarea",
                                "@Equipo", _NombreEquipo, "@Tarea", _Tarea)

    End Sub

    ''' <summary>Pide a la tarea que termine lo que está haciendo y se cierre.</summary>
    Public Shared Sub Sb_Desactivar(_NombreEquipo As String, _Tarea As String)

        Cl_Dem2_Sql.Fx_Ejecutar("Update {BK}Zw_Demonio2_Tareas Set Activa = 0,Pausada = 0,Orden = 'CERRAR' Where NombreEquipo = @Equipo And Tarea = @Tarea",
                                "@Equipo", _NombreEquipo, "@Tarea", _Tarea)

    End Sub

    Public Shared Sub Sb_Pausar(_NombreEquipo As String, _Tarea As String, _Pausar As Boolean)

        Cl_Dem2_Sql.Fx_Ejecutar("Update {BK}Zw_Demonio2_Tareas Set Pausada = @Pausada Where NombreEquipo = @Equipo And Tarea = @Tarea",
                                "@Pausada", _Pausar, "@Equipo", _NombreEquipo, "@Tarea", _Tarea)

    End Sub

#Region "ESTADO QUE MUESTRA EL MONITOR"

    Public Enum Enum_Situacion
        Desactivada
        Operativa
        Pausada
        ConAviso
        Pegada
        Detenida
    End Enum

    ''' <summary>
    ''' Situación real de la tarea. No basta con que el programa esté abierto: también tiene que estar avanzando.
    ''' </summary>
    Public Function Fx_Situacion() As Enum_Situacion

        Dim _Viva As Boolean = SegundosPrograma <= SegundosDetenido AndAlso Estado <> "CERRADO"

        If Not _Viva Then Return If(Activa, Enum_Situacion.Detenida, Enum_Situacion.Desactivada)
        If SegundosMotor > SegundosPegado Then Return Enum_Situacion.Pegada
        If Not Activa Then Return Enum_Situacion.Desactivada
        If Estado = "AVISO" Then Return Enum_Situacion.ConAviso
        If Pausada Then Return Enum_Situacion.Pausada

        Return Enum_Situacion.Operativa

    End Function

#End Region

End Class
