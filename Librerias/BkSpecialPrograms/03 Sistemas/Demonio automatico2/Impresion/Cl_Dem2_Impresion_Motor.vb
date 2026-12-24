Imports System.Threading

''' <summary>
''' Motor de la impresión automática. Trabaja en un hilo propio, separado de la ventana:
''' si la impresora o SQL Server se demoran, la ventana sigue respondiendo y el monitor se entera.
''' </summary>
Public Class Cl_Dem2_Impresion_Motor
    Implements IDisposable

    Private Const Tarea As String = Cl_Dem2_Impresion_Datos.Tarea

    Private _Hilo As Thread
    Private _Pulso As System.Threading.Timer
    Private ReadOnly _Detener As New ManualResetEvent(False)
    Private _PulsoOcupado As Integer = 0

    Private _Datos As Cl_Dem2_Impresion_Datos
    Private _Bloqueo As Cl_Dem2_Bloqueo
    Private _Conf As Cl_Dem2_Tarea

    Private _Avance As Long = DateTime.UtcNow.Ticks
    Private _UltimaVuelta As DateTime = DateTime.MinValue
    Private _DiaLimpieza As DateTime = DateTime.MinValue
    Private _Iniciado As Boolean = False
    Private _TieneBloqueo As Boolean = False
    Private _SinConexion As Boolean = False

    Private _Estado As String = "INICIANDO"
    Private _Detalle As String = "Conectando..."
    Private _Retenidos As Integer = 0
    Private _MinutosRecordatorio As Integer = 10
    Private _CerrarSolicitado As Boolean = False

#Region "LO QUE CONSULTA LA VENTANA"

    Public ReadOnly Property Estado As String
        Get
            Return _Estado
        End Get
    End Property

    Public ReadOnly Property Detalle As String
        Get
            Return _Detalle
        End Get
    End Property

    ''' <summary>Documentos que esperan la decisión de una persona.</summary>
    Public ReadOnly Property Retenidos As Integer
        Get
            Return _Retenidos
        End Get
    End Property

    Public ReadOnly Property MinutosRecordatorio As Integer
        Get
            Return _MinutosRecordatorio
        End Get
    End Property

    ''' <summary>El panel pidió cerrar el programa.</summary>
    Public ReadOnly Property CerrarSolicitado As Boolean
        Get
            Return _CerrarSolicitado
        End Get
    End Property

    Public ReadOnly Property Iniciado As Boolean
        Get
            Return _Iniciado
        End Get
    End Property

    ''' <summary>Segundos desde la última señal de avance del motor.</summary>
    Public ReadOnly Property SegundosSinAvance As Integer
        Get
            Return CInt((DateTime.UtcNow - New DateTime(Interlocked.Read(_Avance))).TotalSeconds)
        End Get
    End Property

#End Region

    Public Sub Sb_Iniciar()

        _Hilo = New Thread(AddressOf Sb_Ciclo)
        _Hilo.IsBackground = True
        _Hilo.Name = "Demonio2 Impresion"
        ' Los componentes de impresión y sus mensajes necesitan un hilo STA
        _Hilo.SetApartmentState(ApartmentState.STA)
        _Hilo.Start()

        _Pulso = New System.Threading.Timer(AddressOf Sb_Pulso, Nothing, 5000, 10000)

    End Sub

    ''' <summary>
    ''' Pide al motor que termine el documento en curso y se detenga. Devuelve False si no alcanzó a detenerse.
    ''' </summary>
    Public Function Fx_Detener(_SegundosEspera As Integer) As Boolean

        _Detener.Set()

        Dim _Termino As Boolean = _Hilo Is Nothing OrElse _Hilo.Join(_SegundosEspera * 1000)

        If _Pulso IsNot Nothing Then _Pulso.Dispose()

        If _TieneBloqueo Then
            _Estado = "CERRADO"
            _Detalle = If(_Termino, "Programa cerrado", "Programa cerrado mientras imprimía")
            Try
                Sb_Escribir_Pulso()
            Catch ex As Exception
                Cl_Dem2_Registro.Sb_Archivo(Tarea, "AVISO", "No se pudo informar el cierre: " & ex.Message)
            End Try
        End If

        Return _Termino

    End Function

    Private Sub Sb_Avance()
        Interlocked.Exchange(_Avance, DateTime.UtcNow.Ticks)
    End Sub

    Private Sub Sb_Estado(_NuevoEstado As String, _NuevoDetalle As String)
        _Detalle = _NuevoDetalle
        _Estado = _NuevoEstado
    End Sub

#Region "CICLO"

    Private Sub Sb_Ciclo()

        Dim _Espera As Integer = 2

        Do

            Sb_Avance()

            Try

                Sb_Vuelta()

                If _SinConexion Then
                    _SinConexion = False
                    Cl_Dem2_Registro.Sb_Info(Tarea, "Se recuperó el funcionamiento")
                End If

                _Espera = 2

            Catch ex As Exception

                ' El problema no detiene el programa: espera cada vez un poco más (hasta un minuto) y vuelve a intentar
                Sb_Estado("AVISO", ex.Message)
                Cl_Dem2_Registro.Sb_Error(Tarea, If(_Iniciado, "Problema en la impresión, se volverá a intentar", "No se pudo iniciar, se volverá a intentar"), ex)
                _SinConexion = True
                _Espera = Math.Min(60, _Espera * 2)

            End Try

        Loop Until _Detener.WaitOne(_Espera * 1000)

        If _Bloqueo IsNot Nothing Then _Bloqueo.Dispose()

    End Sub

    Private Sub Sb_Vuelta()

        If Not _Iniciado Then Sb_Preparar()

        _Conf = Cl_Dem2_Tarea.Fx_Leer(Cl_Dem2_Arranque.NombreEquipo, Tarea)

        If _Conf Is Nothing Then Throw New Exception("No existe el registro de la tarea en Zw_Demonio2_Tareas.")

        _MinutosRecordatorio = Math.Max(1, _Conf.MinutosRecordatorio)

        If _Conf.Orden = "CERRAR" OrElse Not _Conf.Activa Then
            _CerrarSolicitado = True
            Sb_Estado("DETENIDA", "La tarea está desactivada desde el panel")
            Return
        End If

        _CerrarSolicitado = False

        _TieneBloqueo = _Bloqueo.Fx_Tomar()

        If Not _TieneBloqueo Then
            Sb_Estado("AVISO", "Otro programa ya está haciendo la impresión de este equipo")
            Return
        End If

        ' Teniendo el bloqueo, un documento "imprimiendo" solo puede venir de un corte anterior
        If _Datos.Fx_Retener_Interrumpidos() > 0 Then
            Cl_Dem2_Registro.Sb_Aviso(Tarea, "Hay documentos cuya impresión se interrumpió. Quedaron retenidos para revisión")
        End If

        _Retenidos = _Datos.Fx_Cantidad_Retenidos()

        If Cl_Dem2_Tarea.Fx_Marcado_En_Demonio_Actual(_Conf.NombreEquipo, Cl_Dem2_Impresion_Datos.DemonioActual_Activo) Then
            Sb_Estado("AVISO", "La impresión automática sigue activa en BakApp_Demonio. Desmárquela allí para no imprimir dos veces")
            Return
        End If

        If _Conf.Pausada Then
            Sb_Estado("PAUSADA", "En pausa" & Fx_Texto_Retenidos())
            Return
        End If

        Dim _Prg As Cl_NewProgramacion = Cl_Dem2_Programacion.Fx_Leer(_Conf.Id_Programacion)

        If Not Cl_Dem2_Programacion.Fx_Corresponde(_Prg, Now, _UltimaVuelta) Then

            If Not _Prg.SucedeUnaVez AndAlso
               Not (Cl_Dem2_Programacion.Fx_Dia_Valido(_Prg, Now.DayOfWeek) AndAlso Cl_Dem2_Programacion.Fx_En_Horario(_Prg, Now)) Then
                Sb_Estado(If(_Retenidos > 0, "AVISO", "OPERATIVO"), "Fuera del horario programado" & Fx_Texto_Retenidos())
            End If

            ' Lo que una persona autorizó no espera al horario
            Sb_Imprimir_Lista(_Datos.Fx_Autorizados())
            Return

        End If

        Sb_Limpieza_Diaria()
        Sb_Avance()

        _Datos.Fx_Agregar_Documentos_De_Hoy()
        Sb_Avance()

        Sb_Imprimir_Lista(_Datos.Fx_Autorizados())
        Sb_Imprimir_Lista(_Datos.Fx_Para_Reintentar())
        Sb_Imprimir_Nuevos()

        _UltimaVuelta = Now
        _Retenidos = _Datos.Fx_Cantidad_Retenidos()

        Sb_Estado(If(_Retenidos > 0, "AVISO", "OPERATIVO"), "Última revisión " & Now.ToString("HH:mm:ss") & Fx_Texto_Retenidos())

    End Sub

    Private Function Fx_Texto_Retenidos() As String
        If _Retenidos = 0 Then Return String.Empty
        Return ". " & _Retenidos & If(_Retenidos = 1, " documento retenido", " documentos retenidos")
    End Function

    Private Sub Sb_Preparar()

        If String.IsNullOrEmpty(Cadena_ConexionSQL_Server) AndAlso Not Cl_Dem2_Arranque.Fx_Buscar_Conexion() Then
            Throw New Exception("No hay conexión guardada. Abra el Demonio 2 desde BakApp.")
        End If

        Cl_Dem2_Arranque.Sb_Cargar()

        Cl_Dem2_Tarea.Sb_Crear(Cl_Dem2_Arranque.NombreEquipo, Tarea,
                               Cl_Dem2_Impresion_Datos.DemonioActual_Programacion, Cl_Dem2_Impresion_Datos.DemonioActual_ImprimirTodo)

        _Datos = New Cl_Dem2_Impresion_Datos(Cl_Dem2_Arranque.NombreEquipo)
        _Bloqueo = New Cl_Dem2_Bloqueo(Tarea, Cl_Dem2_Arranque.NombreEquipo)

        Cl_Dem2_Sql.Fx_Ejecutar("Update {BK}Zw_Demonio2_Tareas Set FechaInicio = GETDATE() Where NombreEquipo = @Equipo And Tarea = @Tarea",
                                "@Equipo", Cl_Dem2_Arranque.NombreEquipo, "@Tarea", Tarea)

        _Iniciado = True
        Cl_Dem2_Registro.Sb_Info(Tarea, "Programa iniciado, versión " & Application.ProductVersion)

    End Sub

    Private Sub Sb_Limpieza_Diaria()

        If _DiaLimpieza = Today Then Return

        _Datos.Sb_Limpiar_Impresos()
        _Datos.Sb_Limpiar_Historial()
        Cl_Dem2_Registro.Sb_Limpiar(Tarea)

        _DiaLimpieza = Today

    End Sub

#End Region

#Region "IMPRESION"

    Private Sub Sb_Imprimir_Nuevos()

        Dim _Tbl As DataTable = _Datos.Fx_Nuevos()

        If Not _Conf.ImprimirSiempre AndAlso _Tbl.Rows.Count > _Conf.MaxSinRetener Then

            ' Solo se retiene este grupo: los documentos que lleguen después se imprimen normalmente
            _Datos.Sb_Retener_Cola(_Tbl, "Había " & _Tbl.Rows.Count & " documentos en espera al mismo tiempo")
            Cl_Dem2_Registro.Sb_Aviso(Tarea, "Se retuvieron " & _Tbl.Rows.Count & " documentos en espera. Decida si se imprimen")
            Return

        End If

        Sb_Imprimir_Lista(_Tbl)

    End Sub

    Private Sub Sb_Imprimir_Lista(_Tbl As DataTable)

        For Each _Fila As DataRow In _Tbl.Rows

            ' Entre un documento y otro se puede detener o pausar
            If _Detener.WaitOne(0) Then Return

            _Conf = Cl_Dem2_Tarea.Fx_Leer(Cl_Dem2_Arranque.NombreEquipo, Tarea)
            If _Conf Is Nothing OrElse Not _Conf.Activa OrElse _Conf.Pausada Then Return

            Dim _Doc As New Cl_Dem2_Documento(_Fila)

            Sb_Estado("OPERATIVO", "Imprimiendo " & _Doc.ToString())
            Sb_Imprimir(_Doc)
            Sb_Avance()

        Next

    End Sub

    Private Sub Sb_Imprimir(_Doc As Cl_Dem2_Documento)

        If _Doc.Idmaeedo = 0 Then
            Sb_Retener(_Doc, "ERROR", "El documento no tiene IDMAEEDO en la cola de impresión")
            Return
        End If

        If _Doc.FirmarDTE AndAlso "|BLV|FCV|GTI|GDV|".Contains("|" & _Doc.Tido & "|") Then

            If Not _Conf.FirmarDTE Then

                ' Se quita la marca: si una persona lo autoriza igual, se imprime sin firmar desde aquí
                _Datos.Sb_Firma_Iniciar(_Doc.Id)
                _Datos.Sb_Firma_Terminar(_Doc.Id, 0, "No se firmó: la firma está desactivada en el Demonio 2")
                Sb_Retener(_Doc, "ERROR", "El documento pide firma electrónica y la firma está desactivada en la configuración")
                Return

            End If

            Sb_Firmar(_Doc)

        End If

        _Datos.Sb_Completar(_Doc)

        ' Hasta aquí nada ha salido por la impresora, por lo que se puede reintentar sin riesgo de duplicar
        If Not Fx_Impresora_Disponible(_Doc.Impresora) Then

            _Datos.Sb_Marcar_Imprimiendo(_Doc.Id)

            Dim _Motivo As String = If(_Doc.Impresora = "",
                "No hay impresora configurada para el funcionario " & _Doc.Funcionario & " y documento " & _Doc.Tido,
                "La impresora " & _Doc.Impresora & " no está instalada en este equipo")

            If _Datos.Fx_Intentos(_Doc.Id) <= _Conf.MaxReintentos Then
                _Datos.Sb_Programar_Reintento(_Doc.Id, _Conf.MinutosReintento, _Motivo)
                Cl_Dem2_Registro.Sb_Aviso(Tarea, _Doc.ToString() & ": " & _Motivo & ". Se volverá a intentar")
            Else
                Sb_Retener(_Doc, "ERROR", _Motivo)
            End If

            Return

        End If

        _Datos.Sb_Marcar_Imprimiendo(_Doc.Id)

        Dim _Error As String = Fx_Imprimir(_Doc)

        If _Error <> "" Then
            ' No se reintenta solo: una de las copias pudo haber salido
            Sb_Retener(_Doc, "ERROR", _Error)
            Return
        End If

        Dim _Observacion As String = String.Empty

        If _Doc.Voucher OrElse _Doc.VoucherOriginal Then
            _Observacion = Fx_Imprimir_Voucher(_Doc)
        End If

        Sb_Confirmar(_Doc, _Observacion)

        If _Observacion <> "" Then
            Cl_Dem2_Registro.Sb_Aviso(Tarea, _Doc.ToString() & " se imprimió, pero no su voucher: " & _Observacion)
        Else
            Cl_Dem2_Registro.Sb_Info(Tarea, _Doc.ToString() & " enviado a la impresora " & _Doc.Impresora)
        End If

    End Sub

    ''' <summary>
    ''' El documento ya salió: vale la pena insistir en dejarlo grabado. Si no se logra, quedará como dudoso y no se repetirá solo.
    ''' </summary>
    Private Sub Sb_Confirmar(_Doc As Cl_Dem2_Documento, _Observacion As String)

        For _Intento As Integer = 1 To 3
            Try
                _Datos.Sb_Marcar_Impreso(_Doc.Id, _Observacion)
                Return
            Catch ex As SqlClient.SqlException When _Intento < 3
                Thread.Sleep(2000)
            End Try
        Next

    End Sub

    Private Sub Sb_Retener(_Doc As Cl_Dem2_Documento, _Tipo As String, _Motivo As String)
        _Datos.Sb_Retener(_Doc.Id, _Tipo, _Motivo)
        Cl_Dem2_Registro.Sb_Aviso(Tarea, _Doc.ToString() & " quedó retenido: " & _Motivo)
    End Sub

    Private Sub Sb_Firmar(_Doc As Cl_Dem2_Documento)

        _Datos.Sb_Firma_Iniciar(_Doc.Id)

        Dim _Id_Dte As Integer = Fx_Firmar(_Doc)

        If _Id_Dte <> 0 Then
            _Datos.Sb_Firma_Terminar(_Doc.Id, _Id_Dte, "Firmado OK.")
            Cl_Dem2_Registro.Sb_Info(Tarea, _Doc.ToString() & " enviado a firmar")
        Else
            _Datos.Sb_Firma_Terminar(_Doc.Id, 0, "El documento no fue firmado, quedó a la espera del DTEMonitor")
            Cl_Dem2_Registro.Sb_Aviso(Tarea, _Doc.ToString() & " no fue firmado. Revise que el DTEMonitor esté corriendo en algún equipo")
        End If

    End Sub

    ' Las funciones que siguen son las que tocan la impresora y el SII. Son Overridable para poder probar el motor sin ellas.

    Protected Overridable Function Fx_Impresora_Disponible(_Impresora As String) As Boolean
        Return _Impresora <> "" AndAlso Fx_Validar_Impresora(_Impresora)
    End Function

    ''' <summary>Imprime con la misma función de BakApp. Devuelve el error, o vacío si salió bien.</summary>
    Protected Overridable Function Fx_Imprimir(_Doc As Cl_Dem2_Documento) As String

        Try

            Dim _Mensaje As LsValiciones.Mensajes = Fx_Enviar_A_Imprimir_Documento(
                Nothing, _Doc.NombreFormato, _Doc.Idmaeedo, False, False, _Doc.Impresora, False, _Doc.Copias, False, "")

            If _Mensaje.EsCorrecto Then Return String.Empty
            Return If(String.IsNullOrWhiteSpace(_Mensaje.Mensaje), "Error desconocido al imprimir", _Mensaje.Mensaje)

        Catch ex As Exception
            Cl_Dem2_Registro.Sb_Archivo(Tarea, "DETALLE", ex.ToString())
            Return ex.Message
        End Try

    End Function

    Protected Overridable Function Fx_Imprimir_Voucher(_Doc As Cl_Dem2_Documento) As String

        Dim _Error As String = String.Empty

        Try
            Dim _Imprimir As New Cl_Imprimir_Documentos
            _Imprimir.Sb_Imprimir_Voucher_Tarjeta(_Doc.Idmaeedo, _Error, _Doc.Impresora, _Doc.VoucherOriginal)
        Catch ex As Exception
            _Error = ex.Message
        End Try

        Return If(_Error, String.Empty)

    End Function

    Protected Overridable Function Fx_Firmar(_Doc As Cl_Dem2_Documento) As Integer

        Try
            Dim _Class_DTE As New Class_Genera_DTE_RdBk(_Doc.Idmaeedo, Mod_Empresa, Mod_Modalidad)
            _Class_DTE.AmbienteCertificacion = _Doc.AmbienteCertificacion
            Return _Class_DTE.Fx_FirmarXHefesto()
        Catch ex As Exception
            Cl_Dem2_Registro.Sb_Error(Tarea, "Error al firmar " & _Doc.ToString(), ex)
            Return 0
        End Try

    End Function

#End Region

#Region "PULSO"

    ' Corre aparte del motor: si el motor se queda pegado, el pulso sigue saliendo e informa cuánto lleva sin avanzar
    Private Sub Sb_Pulso(_Obj As Object)

        ' Solo informa el programa que tiene la tarea: un segundo programa abierto por error no debe pisar su estado
        If Not _TieneBloqueo OrElse _Detener.WaitOne(0) Then Return
        If Interlocked.Exchange(_PulsoOcupado, 1) = 1 Then Return

        Try

            Sb_Escribir_Pulso()

            ' Con el motor pegado nadie lee las órdenes del panel, por eso también se leen aquí
            If SegundosSinAvance > Cl_Dem2_Tarea.SegundosPegado Then
                Dim _T As Cl_Dem2_Tarea = Cl_Dem2_Tarea.Fx_Leer(Cl_Dem2_Arranque.NombreEquipo, Tarea)
                If _T IsNot Nothing AndAlso _T.Orden = "CERRAR" Then _CerrarSolicitado = True
            End If

        Catch ex As Exception
            Cl_Dem2_Registro.Sb_Archivo(Tarea, "AVISO", "No se pudo escribir el pulso: " & ex.Message)
        Finally
            Interlocked.Exchange(_PulsoOcupado, 0)
        End Try

    End Sub

    Private Sub Sb_Escribir_Pulso()

        Cl_Dem2_Sql.Fx_Ejecutar_Espera(10,
            "Update {BK}Zw_Demonio2_Tareas Set PulsoPrograma = GETDATE(),PulsoMotor = DATEADD(SECOND,-@Seg,GETDATE())," &
            "UltimaVuelta = ISNULL(DATEADD(SECOND,-CAST(@SegVuelta As int),GETDATE()),UltimaVuelta)," &
            "Estado = @Estado,Detalle = @Detalle,Pid = @Pid,Version = @Version Where NombreEquipo = @Equipo And Tarea = @Tarea",
            "@Seg", SegundosSinAvance,
            "@SegVuelta", If(_UltimaVuelta = DateTime.MinValue, Nothing, CObj(CInt((Now - _UltimaVuelta).TotalSeconds))),
            "@Estado", _Estado,
            "@Detalle", Cl_Dem2_Sql.Fx_Recortar(_Detalle, 500),
            "@Pid", Process.GetCurrentProcess().Id,
            "@Version", Application.ProductVersion,
            "@Equipo", Cl_Dem2_Arranque.NombreEquipo, "@Tarea", Tarea)

    End Sub

#End Region

    Public Sub Dispose() Implements IDisposable.Dispose
        If _Pulso IsNot Nothing Then _Pulso.Dispose()
        If _Bloqueo IsNot Nothing Then _Bloqueo.Dispose()
    End Sub

End Class
