''' <summary>
''' Programación horaria de las tareas del Demonio 2.
''' Usa la misma tabla que el Demonio actual (Zw_Demonio_ConfProgramacion), pero con registros propios
''' (Tbl_Padre = 'Demonio2'), así un cambio aquí no altera al Demonio actual ni al revés.
''' </summary>
Public Class Cl_Dem2_Programacion

    Public Const TablaPadre As String = "Demonio2"

    ''' <summary>
    ''' Crea la programación propia la primera vez, copiando la del Demonio actual si existe.
    ''' </summary>
    Public Shared Function Fx_Crear(_NombreEquipo As String, _Tarea As String, _NombreEnDemonioActual As String) As Integer

        Dim _Row As DataRow = Cl_Dem2_Sql.Fx_Fila(
            "Select Id From {BK}Zw_Demonio_ConfProgramacion Where NombreEquipo = @Equipo And Tbl_Padre = @Padre And Nombre = @Nombre",
            "@Equipo", _NombreEquipo, "@Padre", TablaPadre, "@Nombre", _Tarea)

        If _Row IsNot Nothing Then Return CInt(_Row.Item("Id"))

        ' La hora de término no se copia: el Demonio actual no la muestra ni la usa, podría traer cualquier valor
        Dim _Campos As String = "FrecuDiaria,FrecuSemanal,Lunes,Martes,Miercoles,Jueves,Viernes,Sabado,Domingo," &
                                "SucedeUnaVez,HoraUnaVez,SucedeCada,IntervaloCada,TipoIntervaloCada,ApartirDeCada,Resumen"

        _Row = Cl_Dem2_Sql.Fx_Fila(
            "Insert Into {BK}Zw_Demonio_ConfProgramacion (NombreEquipo,Tbl_Padre,Id_Padre,Nombre,FinalizaCada," & _Campos & ")" & vbCrLf &
            "Select Top 1 NombreEquipo,@Padre,0,@Nombre,'19000101 23:59'," & _Campos & " From {BK}Zw_Demonio_ConfProgramacion" & vbCrLf &
            "Where NombreEquipo = @Equipo And Tbl_Padre = 'Diablito' And Nombre = @Actual And SucedeCada = 1 And IntervaloCada > 0;" & vbCrLf &
            "If @@ROWCOUNT = 0" & vbCrLf &
            "Insert Into {BK}Zw_Demonio_ConfProgramacion (NombreEquipo,Tbl_Padre,Id_Padre,Nombre,FrecuDiaria,SucedeCada,IntervaloCada,TipoIntervaloCada,ApartirDeCada,FinalizaCada,Resumen)" & vbCrLf &
            "Values (@Equipo,@Padre,0,@Nombre,1,1,3,'SS','19000101 00:00','19000101 23:59','Sucede cada día cada 3 segundos');" & vbCrLf &
            "Select CAST(SCOPE_IDENTITY() As int) As Id",
            "@Equipo", _NombreEquipo, "@Padre", TablaPadre, "@Nombre", _Tarea, "@Actual", _NombreEnDemonioActual)

        Return CInt(_Row.Item("Id"))

    End Function

    Public Shared Function Fx_Leer(_Id As Integer) As Cl_NewProgramacion

        Dim _Row As DataRow = Cl_Dem2_Sql.Fx_Fila("Select * From {BK}Zw_Demonio_ConfProgramacion Where Id = @Id", "@Id", _Id)

        If _Row Is Nothing Then Throw New Exception("No existe la programación de la tarea. Revísela en la configuración.")

        Dim _Inicio As New DateTime(1900, 1, 1, 0, 0, 0)
        Dim _Fin As New DateTime(1900, 1, 1, 23, 59, 0)

        Return New Cl_NewProgramacion With {
            .Id = _Id,
            .NombreEquipo = _Row.Item("NombreEquipo").ToString(),
            .Tbl_Padre = _Row.Item("Tbl_Padre").ToString(),
            .Nombre = _Row.Item("Nombre").ToString(),
            .FrecuDiaria = CBool(_Row.Item("FrecuDiaria")),
            .FrecuSemanal = CBool(_Row.Item("FrecuSemanal")),
            .Lunes = CBool(_Row.Item("Lunes")),
            .Martes = CBool(_Row.Item("Martes")),
            .Miercoles = CBool(_Row.Item("Miercoles")),
            .Jueves = CBool(_Row.Item("Jueves")),
            .Viernes = CBool(_Row.Item("Viernes")),
            .Sabado = CBool(_Row.Item("Sabado")),
            .Domingo = CBool(_Row.Item("Domingo")),
            .SucedeUnaVez = CBool(_Row.Item("SucedeUnaVez")),
            .HoraUnaVez = Cl_Dem2_Sql.Fx_Campo(_Row, "HoraUnaVez", _Inicio),
            .SucedeCada = CBool(_Row.Item("SucedeCada")),
            .IntervaloCada = CInt(_Row.Item("IntervaloCada")),
            .TipoIntervaloCada = _Row.Item("TipoIntervaloCada").ToString().Trim(),
            .ApartirDeCada = Cl_Dem2_Sql.Fx_Campo(_Row, "ApartirDeCada", _Inicio),
            .FinalizaCada = Cl_Dem2_Sql.Fx_Campo(_Row, "FinalizaCada", _Fin),
            .Resumen = _Row.Item("Resumen").ToString(),
            .Validada = True
        }

    End Function

    Public Shared Sub Sb_Grabar(_Prg As Cl_NewProgramacion)

        Cl_Dem2_Sql.Fx_Ejecutar(
            "Update {BK}Zw_Demonio_ConfProgramacion Set FrecuDiaria = @Diaria,FrecuSemanal = @Semanal," &
            "Lunes = @Lu,Martes = @Ma,Miercoles = @Mi,Jueves = @Ju,Viernes = @Vi,Sabado = @Sa,Domingo = @Do," &
            "SucedeUnaVez = @UnaVez,HoraUnaVez = @HoraUnaVez,SucedeCada = @Cada,IntervaloCada = @Intervalo,TipoIntervaloCada = @Tipo," &
            "ApartirDeCada = @Desde,FinalizaCada = @Hasta,Resumen = @Resumen Where Id = @Id And Tbl_Padre = @Padre",
            "@Diaria", _Prg.FrecuDiaria, "@Semanal", _Prg.FrecuSemanal,
            "@Lu", _Prg.Lunes, "@Ma", _Prg.Martes, "@Mi", _Prg.Miercoles, "@Ju", _Prg.Jueves,
            "@Vi", _Prg.Viernes, "@Sa", _Prg.Sabado, "@Do", _Prg.Domingo,
            "@UnaVez", _Prg.SucedeUnaVez, "@HoraUnaVez", Fx_Hora(_Prg.HoraUnaVez),
            "@Cada", _Prg.SucedeCada, "@Intervalo", _Prg.IntervaloCada, "@Tipo", If(_Prg.TipoIntervaloCada, ""),
            "@Desde", Fx_Hora(_Prg.ApartirDeCada), "@Hasta", Fx_Hora(_Prg.FinalizaCada),
            "@Resumen", Cl_Dem2_Sql.Fx_Recortar(_Prg.Resumen, 500), "@Id", _Prg.Id, "@Padre", TablaPadre)

    End Sub

    ' Solo importa la hora. SQL Server no acepta fechas anteriores a 1753 en un datetime
    Private Shared Function Fx_Hora(_Fecha As DateTime) As DateTime
        Return New DateTime(1900, 1, 1).Add(_Fecha.TimeOfDay)
    End Function

    ''' <summary>Indica si a esta hora corresponde ejecutar, según la última vez que se ejecutó.</summary>
    Public Shared Function Fx_Corresponde(_Prg As Cl_NewProgramacion, _Ahora As DateTime, _Ultima As DateTime) As Boolean

        If Not Fx_Dia_Valido(_Prg, _Ahora.DayOfWeek) Then Return False

        If _Prg.SucedeUnaVez Then
            Return _Ahora.TimeOfDay >= _Prg.HoraUnaVez.TimeOfDay AndAlso _Ultima.Date <> _Ahora.Date
        End If

        If Not Fx_En_Horario(_Prg, _Ahora) Then Return False

        Return (_Ahora - _Ultima) >= Fx_Intervalo(_Prg) OrElse _Ultima > _Ahora

    End Function

    Public Shared Function Fx_Dia_Valido(_Prg As Cl_NewProgramacion, _Dia As DayOfWeek) As Boolean

        If _Prg.FrecuDiaria Then Return True
        If Not _Prg.FrecuSemanal Then Return False

        Select Case _Dia
            Case DayOfWeek.Monday : Return _Prg.Lunes
            Case DayOfWeek.Tuesday : Return _Prg.Martes
            Case DayOfWeek.Wednesday : Return _Prg.Miercoles
            Case DayOfWeek.Thursday : Return _Prg.Jueves
            Case DayOfWeek.Friday : Return _Prg.Viernes
            Case DayOfWeek.Saturday : Return _Prg.Sabado
            Case Else : Return _Prg.Domingo
        End Select

    End Function

    Public Shared Function Fx_En_Horario(_Prg As Cl_NewProgramacion, _Ahora As DateTime) As Boolean

        Dim _Hora As New TimeSpan(_Ahora.Hour, _Ahora.Minute, 0)
        Dim _Desde As New TimeSpan(_Prg.ApartirDeCada.Hour, _Prg.ApartirDeCada.Minute, 0)
        Dim _Hasta As New TimeSpan(_Prg.FinalizaCada.Hour, _Prg.FinalizaCada.Minute, 0)

        ' Mismo inicio y término: sin límite de horario
        If _Desde = _Hasta Then Return True

        If _Desde < _Hasta Then Return _Hora >= _Desde AndAlso _Hora <= _Hasta

        ' El horario cruza la medianoche, por ejemplo de 20:00 a 06:00
        Return _Hora >= _Desde OrElse _Hora <= _Hasta

    End Function

    Private Shared Function Fx_Intervalo(_Prg As Cl_NewProgramacion) As TimeSpan

        Dim _Cada As Integer = Math.Max(1, _Prg.IntervaloCada)

        Select Case _Prg.TipoIntervaloCada
            Case "HH" : Return TimeSpan.FromHours(_Cada)
            Case "MM" : Return TimeSpan.FromMinutes(_Cada)
            Case Else : Return TimeSpan.FromSeconds(Math.Max(3, _Cada))
        End Select

    End Function

End Class
