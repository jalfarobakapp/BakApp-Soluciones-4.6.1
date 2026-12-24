Imports BkSpecialPrograms.LsValiciones

Public Class Cl_MultiNVV

    Dim Sql As New Class_SQL(Cadena_ConexionSQL_Server)

    Private Mod_Modalidad_Ori As String
    Private Mod_Empresa_Ori As String

    ''' <summary>
    ''' True si, tras el último proceso, la NVV madre quedó con clasificaciones sin generar (no debe cerrarse ni ir a picking).
    ''' </summary>
    Public Property QuedoPendiente As Boolean
    Private _NoAplica As Boolean

    'Dim Cl_LogMultiNVV As New Cl_LogMultiNVV

    Private Function Fx_Tiene_Hijas(Idmaeedo As Integer) As Boolean

        Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)

        Dim Consulta_sql As String = $"Select Count(*) As Cuenta
                                       From MAEDDO H WITH (NOLOCK)
                                       Inner Join MAEDDO P WITH (NOLOCK) On H.IDRST = P.IDMAEDDO
                                       Where P.IDMAEEDO = {Idmaeedo}
                                       And H.IDMAEEDO <> P.IDMAEEDO
                                       And H.TIDO = 'NVV'"

        Dim _Row As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql, False)

        If IsNothing(_Row) Then
            Return False
        End If

        Return CInt(_Row.Item("Cuenta")) > 0

    End Function

    Public Function Proceso_MultiNvv(Id_Documento_Ori As Integer,
                                     Nudo_NVV As String,
                                     Optional progreso As Action(Of Integer, Integer, String) = Nothing) As LsValiciones.Mensajes
        Dim msgFinal As New LsValiciones.Mensajes With {
            .EsCorrecto = False,
            .Mensaje = "Iniciando proceso...",
            .Detalle = ""
        }

        Try

            QuedoPendiente = False
            _NoAplica = False

            ' 1. Generar los documentos NVV a partir del documento origen
            Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
            Mod_Empresa_Ori = Mod_Empresa
            Mod_Modalidad_Ori = Mod_Modalidad

            Dim Consulta_sql = $"Select top 1 Empresa,Modalidad  from {_Global_BaseBk}Zw_Docu_Ent where Idmaeedo = {Id_Documento_Ori}"
            Dim _Row_OCC As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql, False)

            If IsNothing(_Row_OCC) Then
                Dim msgError As New LsValiciones.Mensajes
                msgError.EsCorrecto = False
                msgError.Detalle = "No se encontro coincidencia del documento de origen"
                Return msgError
            End If
            Dim CodEmpresa As String = _Row_OCC.Item("Empresa")
            Dim Modalidad As String = _Row_OCC.Item("Modalidad")
            CambioMod(CodEmpresa, Modalidad)


            Dim listaResultados As List(Of LsValiciones.Mensajes) = GeneraNVV(Id_Documento_Ori, Nudo_NVV, progreso)

            ' 2. Analizar los resultados de la generación
            Dim documentosGenerados As Integer = 0
            Dim detalleErrores As String = ""

            For Each resultado In listaResultados
                If resultado.EsCorrecto Then
                    documentosGenerados += 1
                Else
                    detalleErrores &= resultado.Detalle & vbCrLf
                End If
            Next

            msgFinal.Tag = listaResultados
            QuedoPendiente = (Not _NoAplica) AndAlso Not String.IsNullOrEmpty(detalleErrores)

            If documentosGenerados = 0 Then

                ' Madre con hijas y nada pendiente: reintenta la asociación y luego la cierra
                If listaResultados.Count = 0 AndAlso Fx_Tiene_Hijas(Id_Documento_Ori) Then

                    Dim _Asoc As LsValiciones.Mensajes = Asociar_despachos(Nudo_NVV, CInt(Id_Documento_Ori))

                    If Not _Asoc.EsCorrecto Then
                        Cl_LogMultiNVV.[Error]($"FALLÓ ASOCIAR DESPACHOS (madre sin pendientes) | {Nudo_NVV} (Id {Id_Documento_Ori})",
                                               _Asoc.Mensaje & vbCrLf & _Asoc.Detalle)
                        QuedoPendiente = True
                        msgFinal.EsCorrecto = False
                        msgFinal.Mensaje = "Falló la asociación de despachos. La NVV madre sigue abierta."
                        msgFinal.Detalle = _Asoc.Mensaje & vbCrLf & _Asoc.Detalle
                        Return msgFinal
                    End If

                    sincronizar_permisos(Id_Documento_Ori)
                    Fx_Cerrar_Madre(Id_Documento_Ori)
                    msgFinal.EsCorrecto = True
                    msgFinal.Mensaje = "No quedaban documentos pendientes. NVV madre cerrada."
                    Return msgFinal

                End If

                msgFinal.EsCorrecto = False
                msgFinal.Mensaje = "No se logró generar ningún documento NVV."
                msgFinal.Detalle = detalleErrores
                Return msgFinal

            End If

            ' Asocia solo las hijas que aún no tienen despachos (es idempotente)
            Dim resultadoAsociacion As LsValiciones.Mensajes = Asociar_despachos(Nudo_NVV, CInt(Id_Documento_Ori))

            If Not resultadoAsociacion.EsCorrecto Then
                ' La madre sigue abierta y con sus despachos activos; el próximo proceso reintenta la asociación
                Cl_LogMultiNVV.[Error]($"FALLÓ ASOCIAR DESPACHOS | {Nudo_NVV} (Id {Id_Documento_Ori})",
                                       resultadoAsociacion.Mensaje & vbCrLf & resultadoAsociacion.Detalle)
                QuedoPendiente = True
                detalleErrores &= "Asociación de despachos: " & resultadoAsociacion.Mensaje & vbCrLf & resultadoAsociacion.Detalle & vbCrLf
            Else
                sincronizar_permisos(Id_Documento_Ori)
            End If

            msgFinal.EsCorrecto = True

            If QuedoPendiente Then
                msgFinal.Mensaje = $"Se generaron {documentosGenerados} documento(s) NVV. Quedan pendientes; la NVV madre sigue abierta y activa."
            Else
                msgFinal.Mensaje = $"Proceso completado. Se generaron {documentosGenerados} documento(s) NVV."
                Fx_Cerrar_Madre(Id_Documento_Ori)
            End If

            msgFinal.Detalle = detalleErrores

            If QuedoPendiente Then
                Cl_LogMultiNVV.Advertencia($"MADRE PENDIENTE | {Nudo_NVV} (Id {Id_Documento_Ori}) | Generadas: {documentosGenerados} de {listaResultados.Count}",
                                           detalleErrores)
            ElseIf Not _NoAplica Then
                Cl_LogMultiNVV.Info($"Proceso OK | {Nudo_NVV} (Id {Id_Documento_Ori}) | Generadas: {documentosGenerados}")
            End If

        Catch ex As Exception
            QuedoPendiente = True
            msgFinal.EsCorrecto = False
            msgFinal.Mensaje = "Error general al procesar múltiples NVV."
            msgFinal.Detalle = ex.Message
            Cl_LogMultiNVV.[Error]($"EXCEPCIÓN GENERAL | {Nudo_NVV} (Id {Id_Documento_Ori})",
                                        ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            VolverA_Mod_Original()
        End Try
        Return msgFinal
    End Function

    Private Sub Fx_Cerrar_Madre(Id_Documento_Ori As Integer)

        Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
        Dim Cerrar_Doc As New Clas_Cerrar_Documento

        Dim Consulta_sql As String = "Select * From MAEDDO WITH (NOLOCK) Where IDMAEEDO = " & Id_Documento_Ori
        Dim _Tbl_Origen As DataTable = _Sql.Fx_Get_DataTable(Consulta_sql)

        Cerrar_Doc.Fx_Cerrar_Documento(Id_Documento_Ori, _Tbl_Origen)

        Fx_Desactivar_Despachos_Madre(Id_Documento_Ori)

    End Sub

    Function sincronizar_permisos(Idmaeedo As Integer) As LsValiciones.Mensajes
        Dim msg As New LsValiciones.Mensajes
        msg.EsCorrecto = False
        msg.Detalle = "Error al sincronizar los permisos y remotas."
        msg.Mensaje = "Error al sincronizar los permisos y remotas."

        Dim consultaCompleta As String = $"
-- 1. Variables base
DECLARE @Idmaeedo_Padre INT = {Idmaeedo};
DECLARE @MaxRemota INT;

SELECT @MaxRemota = ISNULL(MAX(CAST(SUBSTRING(NroRemota, 2, 10) AS INT)), 0) 
FROM {_Global_BaseBk}Zw_Remotas 
WHERE NroRemota LIKE 'R%';

-- 2. Crear tabla temporal mapeando [Hijo] x [Cada Remota del Padre]
CREATE TABLE #TempRemotas (
    Idmaeedo_Hijo INT,
    NroRemota_Padre VARCHAR(20),
    NroRemota_Nuevo VARCHAR(20)
);

INSERT INTO #TempRemotas (Idmaeedo_Hijo, NroRemota_Padre, NroRemota_Nuevo)
SELECT 
    H.IDMAEEDO_Hijo,
    P.NroRemota,
    'R' + RIGHT('000000000' + CAST(@MaxRemota + ROW_NUMBER() OVER(ORDER BY H.IDMAEEDO_Hijo, P.NroRemota) AS VARCHAR(10)), 9)
FROM 
    (SELECT DISTINCT MAE2.IDMAEEDO AS IDMAEEDO_Hijo 
     FROM MAEDDO MAE 
     INNER JOIN MAEDDO MAE2 ON MAE2.IDRST = MAE.IDMAEDDO 
     WHERE MAE.IDMAEEDO = @Idmaeedo_Padre
       AND NOT EXISTS (SELECT 1 FROM {_Global_BaseBk}Zw_Remotas R WHERE R.Idmaeedo = MAE2.IDMAEEDO)) H
CROSS JOIN 
    (SELECT NroRemota 
     FROM {_Global_BaseBk}Zw_Remotas 
     WHERE Idmaeedo = @Idmaeedo_Padre) P;

-- 3. INSERT Zw_Remotas
INSERT INTO {_Global_BaseBk}Zw_Remotas (
    Empresa, NroRemota, CodFuncionario_Solicita, CodFuncionario_Autoriza, CodPermiso, 
    Descripcion_Adicional, Permiso_Otorgado, Otorga, Id_Casi_DocEnc, Fecha_Solicita, 
    Fecha_Otorga, CodEntidad, CodSucEntidad, NomEntidad, TotalBruto, Espera_En_Linea, 
    Eliminada, Observaciones, Id_Notificacion, Rev_Usuario_Solicita, Idmaeedo, RCadena, 
    RCadena_Id_Enc, Padre_NroRemota, Crear_Doc_Def_Al_Grabar, Nro_RCadena, Permiso_Presencial, 
    Monto_Aprobacion, NombreEquipo_Auto, Heredado, Id_Rem_Heredado
)
SELECT DISTINCT
    Padre.Empresa, TMP.NroRemota_Nuevo, Padre.CodFuncionario_Solicita, Padre.CodFuncionario_Autoriza, 
    Padre.CodPermiso, Padre.Descripcion_Adicional, Padre.Permiso_Otorgado, Padre.Otorga, 
    Padre.Id_Casi_DocEnc, Padre.Fecha_Solicita, Padre.Fecha_Otorga, Padre.CodEntidad, 
    Padre.CodSucEntidad, Padre.NomEntidad, Padre.TotalBruto, Padre.Espera_En_Linea, 
    Padre.Eliminada, Padre.Observaciones, Padre.Id_Notificacion, Padre.Rev_Usuario_Solicita, 
    TMP.Idmaeedo_Hijo, 
    Padre.RCadena, Padre.RCadena_Id_Enc, Padre.Padre_NroRemota, Padre.Crear_Doc_Def_Al_Grabar, 
    Padre.Nro_RCadena, Padre.Permiso_Presencial, Padre.Monto_Aprobacion, Padre.NombreEquipo_Auto, 
    Padre.Heredado, Padre.Id_Rem_Heredado
FROM #TempRemotas TMP
INNER JOIN {_Global_BaseBk}Zw_Remotas Padre ON Padre.NroRemota = TMP.NroRemota_Padre;

DROP TABLE #TempRemotas;
"

        Dim result As Boolean = Sql.Fx_Eje_Condulta_Insert_Update_Delte_TRANSACCION(consultaCompleta)

        If Not result Then
            msg.Mensaje = "Error en la transaccion de sincronización de permisos"
            Return msg
        End If

        msg.Mensaje = "Sincronización de permisos completada exitosamente."
        msg.EsCorrecto = True
        Return msg
    End Function
    Public Sub CambioMod(CodEmpresa As String, Modalidad As String)
        Dim _Mod As New Clas_Modalidades
        Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)

        Try

            Mod_Empresa = CodEmpresa
            Mod_Modalidad = Modalidad

            Dim Consulta_sql = $"Select top 1 Cest.*,Cfgp.RAZON From CONFIEST Cest WITH (NOLOCK) Inner Join CONFIGP Cfgp On Cest.EMPRESA = Cfgp.EMPRESA Where MODALIDAD = '{Mod_Modalidad}' And Cest.EMPRESA = '{Mod_Empresa}'"
            _Global_Row_Modalidad = _Sql.Fx_Get_DataRow(Consulta_sql, False)

            Mod_Empresa = _Global_Row_Modalidad.Item("EMPRESA")
            Mod_Sucursal = _Global_Row_Modalidad.Item("ESUCURSAL")
            Mod_Bodega = _Global_Row_Modalidad.Item("EBODEGA")
            Mod_Caja = _Global_Row_Modalidad.Item("ECAJA")
            Mod_ListaPrecioVenta = Mid(_Global_Row_Modalidad.Item("ELISTAVEN"), 6, 3)
            Mod_ListaPrecioCosto = Mid(_Global_Row_Modalidad.Item("ELISTACOM"), 6, 3)

            _Mod.Sb_Actualiza_Formatos_X_Modalidad()
            _Mod.Sb_Actualizar_Variables_Modalidad(Mod_Modalidad)

            _Global_Row_Configuracion_General = _Mod.Fx_Sql_Trae_Modalidad(Clas_Modalidades.Enum_Modalidad.General, "")
            _Global_Row_Configuracion_Estacion = _Mod.Fx_Sql_Trae_Modalidad(Clas_Modalidades.Enum_Modalidad.Estacion, Mod_Modalidad)

        Catch ex As Exception
            Throw New Exception("Error durante el proceso de CambioEmpresa: " & ex.Message)
        Finally
            ' Si fuese necesario cerrar SQL, se haría aquí.
        End Try

    End Sub
    Public Sub VolverA_Mod_Original()
        CambioMod(Mod_Empresa_Ori, Mod_Modalidad_Ori)
    End Sub

    Public Function GeneraNVV(Id_Documento_Ori As String,
                              Nudo_NVV As String,
                              Optional progreso As Action(Of Integer, Integer, String) = Nothing) As List(Of Mensajes)
        ' Cambiamos el retorno a List(Of Mensajes) porque se pueden generar múltiples documentos
        Dim listaMensajes As New List(Of Mensajes)()

        Dim _Tido = "NVV"
        Dim _CampoPrecio As String
        Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
        Dim Consulta_sql As String

        Dim _Fecha_Emision As DateTime? = DateTime.Now

        If True Then
            _CampoPrecio = "PPPRNE" ' Neto
        Else
            _CampoPrecio = "PPPRBR" ' Bruto
        End If

        ' Validamos si existe el documento de origen
        Consulta_sql = $"Select * From MAEEDO Where IDMAEEDO = {Id_Documento_Ori}"
        Dim _Row_OCC As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql, False)

        If IsNothing(_Row_OCC) Then
            Dim msgError As New Mensajes With {
            .EsCorrecto = False,
            .Detalle = "No se encontro coincidencia del documento de origen"
        }
            listaMensajes.Add(msgError)
            Return listaMensajes
        End If

        Try
            Dim tieneHijas As Boolean = Fx_Tiene_Hijas(Id_Documento_Ori)

            ' 1. TIPOS ÚNICOS DE CLALIBPR PENDIENTES EN LA NVV ORIGEN
            Consulta_sql = $"
            SELECT DISTINCT Mp.CLALIBPR 
            FROM MAEDDO Ddo WITH (NOLOCK)
            INNER JOIN MAEPR Mp On Mp.KOPR = Ddo.KOPRCT
            Where Ddo.IDMAEEDO = {Id_Documento_Ori}
            AND (Ddo.ESLIDO<>'C' OR Ddo.ESFALI='I') 
            AND Ddo.TICT = ''"

            Dim dtClasificaciones As DataTable = _Sql.Fx_Get_DataTable(Consulta_sql, False)

            If dtClasificaciones Is Nothing OrElse dtClasificaciones.Rows.Count = 0 Then
                ' Madre que ya tiene hijas y nada pendiente: no es error, solo no hay nada que generar
                If Not tieneHijas Then
                    _NoAplica = True
                    listaMensajes.Add(New Mensajes With {.EsCorrecto = False, .Detalle = "No hay detalles válidos para procesar."})
                End If
                Return listaMensajes
            End If

            If dtClasificaciones.Rows.Count = 1 AndAlso Not tieneHijas Then
                _NoAplica = True
                listaMensajes.Add(New Mensajes With {.EsCorrecto = False, .Detalle = "No hay detalles válidos para procesar."})
                Return listaMensajes
            End If

            Dim listaClasif As New List(Of String)()
            Dim tieneVacios As Boolean = False
            Dim tieneDespachos As Boolean = False
            Dim despachos = ""

            For Each rowClasif As DataRow In dtClasificaciones.Rows
                Dim clasif As String = rowClasif("CLALIBPR").ToString().Trim()
                If clasif = "DESPACHOS" Then
                    despachos = clasif
                    tieneDespachos = True
                ElseIf String.IsNullOrEmpty(clasif) Then
                    tieneVacios = True
                Else
                    listaClasif.Add(clasif)
                End If
            Next

            ' Sin clasificaciones reales pendientes (solo despachos/vacíos): nada que generar
            If listaClasif.Count = 0 Then
                _NoAplica = True
                Return listaMensajes
            End If

            ' Solo se rechaza el caso de una única clasificación si la madre aún no se ha dividido
            If listaClasif.Count = 1 AndAlso (tieneVacios Or tieneDespachos) AndAlso Not tieneHijas Then
                _NoAplica = True
                listaMensajes.Add(New Mensajes With {.EsCorrecto = False, .Detalle = "No hay detalles válidos para procesar."})
                Return listaMensajes
            End If

            Dim totalDocumentos As Integer = listaClasif.Count

            If progreso IsNot Nothing Then
                progreso(0, totalDocumentos, "Preparando documentos...")
            End If

            ' 2. ITERAR POR CADA CLASIFICACIÓN DISTINTA Y CREAR UN DOCUMENTO
            For i As Integer = 0 To listaClasif.Count - 1
                Dim _Clasificacion As String

                If i = 0 AndAlso tieneVacios Then
                    _Clasificacion = $"('{listaClasif(i)}' , '{despachos}', '          ')"

                Else
                    _Clasificacion = $"('{listaClasif(i)}' , '{despachos}')"
                End If
                Dim _Mensaje As New Mensajes

                If progreso IsNot Nothing Then
                    progreso(i, totalDocumentos,
             $"Creando documento {i + 1} de {totalDocumentos}...")
                End If

                For intento As Integer = 1 To MaxIntentosNVV

                    _Mensaje = Fx_Crear_NVV_Por_Clasificacion(Id_Documento_Ori, _Clasificacion, _Tido, _Fecha_Emision, intento > 1)

                    If _Mensaje.EsCorrecto Then

                        If intento > 1 Then
                            Cl_LogMultiNVV.Advertencia($"RECUPERADO en el intento {intento}/{MaxIntentosNVV} | Origen: {Nudo_NVV} (Id {Id_Documento_Ori}) | Clasificación: {_Clasificacion}",
                                                       "Posible micro corte de red: el reintento funcionó.")
                        End If

                        Exit For

                    End If

                    Dim _Causa As String = If(String.IsNullOrWhiteSpace(_Mensaje.Mensaje), _Mensaje.Detalle, _Mensaje.Mensaje)

                    Cl_LogMultiNVV.[Error]($"FALLO intento {intento}/{MaxIntentosNVV} | Origen: {Nudo_NVV} (Id {Id_Documento_Ori}) | Clasificación: {_Causa}",
                                           "Causa: " & _Causa)

                    If intento < MaxIntentosNVV Then

                        If progreso IsNot Nothing Then
                            progreso(i, totalDocumentos,
                                     $"Error al crear documento {i + 1} de {totalDocumentos}. Reintentando ({intento + 1}/{MaxIntentosNVV})...")
                        End If

                        System.Threading.Thread.Sleep(EsperaBaseMs * intento)

                    Else

                        _Mensaje.Detalle = $"Falló tras {MaxIntentosNVV} intentos ({_Clasificacion}): {_Causa}"

                        Cl_LogMultiNVV.[Error]($"NVV HIJA NO CREADA tras {MaxIntentosNVV} intentos | Origen: {Nudo_NVV} (Id {Id_Documento_Ori}) | Clasificación: {_Clasificacion}",
                                               "La madre queda PENDIENTE para reintentar.")

                    End If

                Next

                ' Agregamos el resultado de esta clasificación a la lista maestra
                listaMensajes.Add(_Mensaje)

                If progreso IsNot Nothing Then
                    progreso(i + 1, totalDocumentos,
                             $"Procesados {i + 1} de {totalDocumentos} documentos.")
                End If

            Next

        Catch ex As Exception
            Dim msgError As New Mensajes With {.EsCorrecto = False, .Detalle = ex.Message}
            listaMensajes.Add(msgError)
            Cl_LogMultiNVV.[Error]($"EXCEPCIÓN en GeneraNVV | Origen: {Nudo_NVV} (Id {Id_Documento_Ori})",
                                   ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        End Try

        Return listaMensajes
    End Function


    Private Const MaxIntentosNVV As Integer = 3
    Private Const EsperaBaseMs As Integer = 3000

    Private Function Fx_Crear_NVV_Por_Clasificacion(Id_Documento_Ori As String,
                                                    _Clasificacion As String,
                                                    _Tido As String,
                                                    _Fecha_Emision As DateTime?,
                                                    _EsReintento As Boolean) As Mensajes

        Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
        Dim _Mensaje As New Mensajes

        Try

            Dim condicionClasificacion As String = $"Mp.CLALIBPR IN {_Clasificacion}"

            Dim Consulta_sql As String = $"Declare @Idmaeedo Int = {Id_Documento_Ori}

                SELECT * FROM MAEEDO Where IDMAEEDO = @Idmaeedo

                SELECT *, CASE WHEN UDTRPR = 1 THEN CAPRCO1-CAPREX1 ELSE CAPRCO2-CAPREX2 END AS 'Cantidad',
                CAPRCO1-CAPREX1 AS 'CantUd1_Dori', CAPRCO2-CAPREX2 AS 'CantUd2_Dori',
                PPPRNE AS 'Precio',
                0 As Id_Oferta, '' As Oferta, 0 As Es_Padre_Oferta, 0 As Padre_Oferta, 0 As Hijo_Oferta,
                0 As Cantidad_Oferta, 0 As Porcdesc_Oferta
                FROM MAEDDO WITH (NOLOCK) 
                Inner Join MAEPR Mp On Mp.KOPR = KOPRCT
                Where IDMAEEDO = @Idmaeedo AND (ESLIDO<>'C' OR ESFALI='I') AND TICT = ''
                And {condicionClasificacion}
                ORDER BY IDMAEEDO, IDMAEDDO 

                SELECT * FROM MAEIMLI Where IDMAEEDO = @Idmaeedo 
                SELECT * FROM MAEDTLI Where IDMAEEDO = @Idmaeedo 
                SELECT TOP 1 * FROM MAEEDOOB Where IDMAEEDO = @Idmaeedo"

            Dim _Ds_Maeedo_Origen As DataSet = _Sql.Fx_Get_DataSet(Consulta_sql, False)

            If _Ds_Maeedo_Origen Is Nothing OrElse _Ds_Maeedo_Origen.Tables.Count < 2 Then
                Throw New Exception("No se pudo leer el documento de origen. " & _Sql.Pro_Error)
            End If

            Dim _Dt_SegundaTabla As DataTable = _Ds_Maeedo_Origen.Tables(1)

            ' En un reintento, si ya no quedan líneas pendientes, el intento anterior sí alcanzó a grabar
            If _EsReintento AndAlso _Dt_SegundaTabla.Rows.Count = 0 Then
                _Mensaje.EsCorrecto = True
                _Mensaje.Mensaje = "El documento ya había sido generado en un intento anterior."
                Return _Mensaje
            End If

            Dim kilos_total As Double = 0
            Dim index_despacho As Integer = -1

            If _Dt_SegundaTabla.Rows.Count > 0 Then

                For Co As Integer = 0 To _Dt_SegundaTabla.Rows.Count - 1
                    Dim row As DataRow = _Dt_SegundaTabla.Rows(Co)

                    If row("CLALIBPR").ToString().Trim() = "DESPACHOS" Then
                        index_despacho = Co
                        Continue For
                    End If

                    Dim kilos As Double = 0
                    Dim cantidad As Double = 0

                    If Not IsDBNull(row("PESOUBIC")) AndAlso IsNumeric(row("PESOUBIC")) Then
                        kilos = Convert.ToDouble(row("PESOUBIC"))
                    End If

                    If Not IsDBNull(row("Cantidad")) AndAlso IsNumeric(row("Cantidad")) Then
                        cantidad = Convert.ToDouble(row("Cantidad"))
                    End If

                    kilos_total += (kilos * cantidad)
                Next

                If index_despacho <> -1 Then
                    With _Dt_SegundaTabla.Rows(index_despacho)
                        .Item("Cantidad") = kilos_total
                        .Item("CantUd1_Dori") = kilos_total
                        .Item("IDMAEEDO") = 0
                        .Item("IDMAEDDO") = 0
                        .Item("CantUd2_Dori") = kilos_total
                        .Item("CAPRCO1") = kilos_total
                        .Item("CAPRCO2") = kilos_total
                    End With
                End If

            End If

            Dim Fm_Post As New Frm_Formulario_Documento(_Tido, csGlobales.Enum_Tipo_Documento.Venta, False, _RevisarListaSuperior:=False)

            Try
                Fm_Post.Sb_Limpiar(Mod_Modalidad)
                Fm_Post.Sb_Crear_Documento_Desde_Otros_Documentos(Nothing, _Ds_Maeedo_Origen, False, False, _Fecha_Emision, False, True, _ConservaTrazabilidad:=True)
                _Mensaje = Fm_Post.Fx_Grabar_Documento(False, csGlobales.Mod_Enum_Listados_Globales.Enum_Tipo_de_Grabacion.Nuevo_documento, False,
                                                       _Mostrar_Mensaje:=False, _ConservaTrazabilidad:=True)
            Finally
                If Not _Mensaje.EsCorrecto AndAlso String.IsNullOrWhiteSpace(_Mensaje.Mensaje) AndAlso String.IsNullOrWhiteSpace(_Mensaje.Detalle) Then
                    _Mensaje.Mensaje = "No se pudo grabar el documento (sin detalle del sistema). " & _Sql.Pro_Error
                End If
                Fm_Post.Dispose()
            End Try

            If _Mensaje.EsCorrecto Then
                Consulta_sql = $"SELECT * FROM MAEEDO WHERE IDMAEEDO = {_Mensaje.Id}"
                _Mensaje.Tag = _Sql.Fx_Get_DataRow(Consulta_sql, False)
            End If

        Catch ex As Exception
            _Mensaje.EsCorrecto = False
            _Mensaje.Mensaje = ex.Message
            _Mensaje.Detalle = ex.Message

            Cl_LogMultiNVV.[Error]($"EXCEPCIÓN al crear NVV | Origen Id {Id_Documento_Ori} | Clasificación: {_Clasificacion}",
                                   ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        End Try

        Return _Mensaje

    End Function


    Function Asociar_despachos(Nudo As String, Idmaeedo As Integer) As LsValiciones.Mensajes
        Dim msg As New LsValiciones.Mensajes
        msg.EsCorrecto = False
        msg.Detalle = "Error al asociar despachos y actualizar los documentos relacionados."
        msg.Mensaje = "Error al asociar despachos y actualizar los documentos relacionados."
        Dim SqlQuery As String = $"INSERT INTO {_Global_BaseBk}Zw_Despachos_Doc (
    Id_Despacho, 
    Nro_Despacho, 
    Archidrst, 
    Idrst, 
    Tido, 
    Nudo, 
    CantC, 
    CantD, 
    CantE, 
    CantR, 
    CantDesp, 
    Activo, 
    Nudonodefi, 
    Id_Documentos_Padre, 
    Reasignado
)
SELECT 
    DESP.Id_Despacho,
    DESP.Nro_Despacho,
    DESP.Archidrst,      -- Mantiene 'MAEEDO' del registro base (puedes cambiarlo a 'MAEDDO' si lo requieres)
    MAE2.IDMAEEDO,       -- Nuevo Idrst: IDMAEDDO de cada detalle (MAE2)
    DESP.Tido,
    MAE2.NUDO,           -- Nuevo Nudo: Número de documento de cada detalle
    EDO2.CAPRCO,         -- Nuevo CantC: CAPRCO del documento individual
    DESP.CantD,
    DESP.CantE,
    DESP.CantR,
    DESP.CantDesp,
    1,
    DESP.Nudonodefi,
    DESP.Id_Documentos_Padre,
    DESP.Reasignado
FROM MAEDDO MAE
INNER JOIN MAEDDO MAE2 ON MAE2.IDRST = MAE.IDMAEDDO
INNER JOIN MAEEDO EDO2 ON EDO2.IDMAEEDO = MAE2.IDMAEEDO
CROSS JOIN {_Global_BaseBk}Zw_Despachos_Doc DESP
WHERE MAE.IDMAEEDO = {Idmaeedo}
  AND MAE2.TIDO = 'NVV'
  AND DESP.Archidrst = 'MAEEDO'
  AND DESP.Idrst = {Idmaeedo}
  AND NOT EXISTS (SELECT 1 FROM {_Global_BaseBk}Zw_Despachos_Doc X WHERE X.Idrst = MAE2.IDMAEEDO);"

        Dim SqlQuery_2 = $"INSERT INTO {_Global_BaseBk}Zw_Despachos_Doc_Det (
    [Id_Documentos], 
    [Id_Despacho],
    [Nro_Despacho],
    [Empresa],
    [Sucursal],
    [Bodega],
    [Idmaeedo],
    [Idmaeddo],
    [Tido],
    [Nudo],
    [Codigo],
    [Descripcion],
    [Untrans],
    [UdTrans],
    [Rtu],
    [CantCUd1],
    [CantCUd2],
    [CantDUd1],
    [CantDUd2],
    [CantEUd1],
    [CantEUd2],
    [CantRUd1],
    [CantRUd2],
    [DespUd1],
    [DespUd2],
    [CodFuncionario_Desp],
    [Archirst],
    [Idrst],
    [Activo]
)
SELECT 
    DE.Id_Documentos,
    DET.[Id_Despacho],
    DET.[Nro_Despacho],
    DET.[Empresa],
    DET.[Sucursal],
    DET.[Bodega],
    MAE2.IDMAEEDO,       -- Nuevo Idmaeedo del detalle hijo
    MAE2.IDMAEDDO,       -- Nuevo Idmaeddo del detalle hijo
    DET.[Tido],
    MAE2.NUDO,           -- Nuevo Nudo del detalle hijo
    DET.[Codigo],        -- Mantiene el código original
    DET.[Descripcion],   -- Mantiene la descripción original
    MAE2.UDTRPR,
    DET.[UdTrans],
    MAE2.RLUDPR,
    MAE2.CAPRCO1,        -- Nuevo CantCUd1 
    MAE2.CAPRCO2,        -- Nuevo CantCUd2 
    DET.[CantDUd1],
    DET.[CantDUd2],
    DET.[CantEUd1],
    DET.[CantEUd2],
    DET.[CantRUd1],
    DET.[CantRUd2],
    DET.[DespUd1],
    DET.[DespUd2],
    DET.[CodFuncionario_Desp],
    DET.[Archirst],
    DET.[Idrst],       
    1
FROM MAEDDO MAE
INNER JOIN MAEDDO MAE2 ON MAE2.IDRST = MAE.IDMAEDDO
INNER JOIN {_Global_BaseBk}Zw_Despachos_Doc_Det DET ON DET.Idmaeddo = MAE.IDMAEDDO
INNER JOIN {_Global_BaseBk}Zw_Despachos_Doc DE on MAE2.IDMAEEDO = DE.Idrst
WHERE MAE.IDMAEEDO = {Idmaeedo}
  AND MAE2.TIDO = 'NVV'
  AND NOT EXISTS (SELECT 1 FROM {_Global_BaseBk}Zw_Despachos_Doc_Det X WHERE X.Idmaeedo = MAE2.IDMAEEDO);"


        Dim sqlQuery3 = $"UPDATE Hijo
SET 
    Hijo.HabilitadaFac = Padre.HabilitadaFac,
    Hijo.FunAutorizaFac = Padre.FunAutorizaFac,
    Hijo.FechaHoraAutoriza = Padre.FechaHoraAutoriza,
    Hijo.Estaenwms = Padre.Estaenwms,
    Hijo.Customizable = Padre.Customizable,
    Hijo.PreVenta = Padre.PreVenta,
    Hijo.IdCont = Padre.IdCont,
    Hijo.Contenedor = Padre.Contenedor,
    Hijo.SobreStock = Padre.SobreStock,
    Hijo.PdaRMovil = Padre.PdaRMovil,
    Hijo.Idpdaenca = Padre.Idpdaenca,
    Hijo.Empresa_Ori = Padre.Empresa_Ori,
    Hijo.Idmaeedo_Clon = Padre.Idmaeedo_Clon,
    Hijo.LeyendaMorosidad = Padre.LeyendaMorosidad,
    Hijo.B2B = Padre.B2B,
    Hijo.UsaCiaSeguro = Padre.UsaCiaSeguro,
    Hijo.CodEntidad_Cia = Padre.CodEntidad_Cia,
    Hijo.CodSucEntidad_Cia = Padre.CodSucEntidad_Cia,
    Hijo.Cn_TipoCompra = Padre.Cn_TipoCompra,
    Hijo.TipoCompra = Padre.TipoCompra,
    Hijo.Id_Despacho = Padre.Id_Despacho,
    Hijo.Id_Enc_InterStock = Padre.Id_Enc_InterStock,
    Hijo.Venta_Feria = Padre.Venta_Feria,
    Hijo.Id_Feria = Padre.Id_Feria,
    Hijo.TipoCarga = Padre.TipoCarga
FROM {_Global_BaseBk}Zw_Docu_Ent Hijo
CROSS JOIN (
    SELECT * 
    FROM {_Global_BaseBk}Zw_Docu_Ent 
    WHERE Idmaeedo ={Idmaeedo}
) Padre
WHERE Hijo.Idmaeedo IN (
    SELECT MAE2.IDMAEEDO 
    FROM MAEDDO MAE 
    INNER JOIN MAEDDO MAE2 ON MAE2.IDRST = MAE.IDMAEDDO 
    WHERE MAE.IDMAEEDO = {Idmaeedo}
);"

        Dim SqlQuery4 = $"UPDATE Hijo
SET 
    Hijo.RtuVariable = Padre.RtuVariable, 
    Hijo.IdCont = Padre.IdCont, 
    Hijo.Contenedor = Padre.Contenedor, 
    Hijo.Grupo = Padre.Grupo, 
    Hijo.SobreStock = Padre.SobreStock, 
    Hijo.Id_SobreStock = Padre.Id_SobreStock, 
    Hijo.Moneda_SobreStock = Padre.Moneda_SobreStock, 
    Hijo.Precio_SobreStock = Padre.Precio_SobreStock, 
    Hijo.Qty_SobreStock = Padre.Qty_SobreStock, 
    Hijo.Qty_SobreStockD = Padre.Qty_SobreStockD, 
    Hijo.Qty_SobreStockE = Padre.Qty_SobreStockE, 
    Hijo.Qty_SobreStockDv = Padre.Qty_SobreStockDv, 
    Hijo.Id_Det_SincroStock = Padre.Id_Det_SincroStock, 
    Hijo.Id_Feria = Padre.Id_Feria, 
    Hijo.TipoCarga = Padre.TipoCarga
FROM {_Global_BaseBk}Zw_Docu_Det Hijo
INNER JOIN MAEDDO MAE_Hijo ON MAE_Hijo.IDMAEDDO = Hijo.Idmaeddo
INNER JOIN MAEDDO MAE_Padre ON MAE_Padre.IDMAEDDO = MAE_Hijo.IDRST
INNER JOIN {_Global_BaseBk}Zw_Docu_Det Padre ON Padre.Idmaeddo = MAE_Padre.IDMAEDDO
WHERE MAE_Padre.IDMAEEDO = {Idmaeedo};"
        Dim SqlQuery5 = $"INSERT INTO {_Global_BaseBk}Zw_Docu_Archivos (Idmaeedo, Nombre_Archivo, Archivo, Fecha, CodFuncionario)
SELECT 
    Hijos.IDMAEEDO,
    Padre.Nombre_Archivo,
    Padre.Archivo,
    Padre.Fecha,
    Padre.CodFuncionario
FROM {_Global_BaseBk}Zw_Docu_Archivos Padre
CROSS JOIN (
    SELECT DISTINCT MAE2.IDMAEEDO 
    FROM MAEDDO MAE 
    INNER JOIN MAEDDO MAE2 ON MAE2.IDRST = MAE.IDMAEDDO 
    WHERE MAE.IDMAEEDO = {Idmaeedo}
) Hijos
WHERE Padre.Idmaeedo = {Idmaeedo};"

        ' Concatenar todas las sentencias en un solo bloque de ejecución
        Dim consultaCompleta As String = SqlQuery & vbCrLf & SqlQuery_2 & vbCrLf & sqlQuery3 & vbCrLf & SqlQuery4

        ' Ejecutar el bloque completo
        Dim result As Boolean = Sql.Fx_Eje_Condulta_Insert_Update_Delte_TRANSACCION(consultaCompleta)

        If Not result Then
            msg.Mensaje = "Error en la transaccion"
            Return msg
        End If
        msg.Mensaje = "Proceso de asociacion de despachos y actualizacion de documentos completado exitosamente."
        msg.EsCorrecto = True
        Return msg
    End Function

    ''' <summary>
    ''' Desactiva los despachos de la NVV madre. Solo debe llamarse cuando no quedan hijas pendientes.
    ''' </summary>
    Private Function Fx_Desactivar_Despachos_Madre(Idmaeedo As Integer) As Boolean

        Dim Consulta_sql As String = $"Update {_Global_BaseBk}Zw_Despachos_Doc Set Activo = 0 Where Archidrst = 'MAEEDO' And Idrst = {Idmaeedo}
Update {_Global_BaseBk}Zw_Despachos_Doc_Det Set Activo = 0 Where Idmaeedo = {Idmaeedo}"

        Return Sql.Fx_Eje_Condulta_Insert_Update_Delte_TRANSACCION(Consulta_sql)

    End Function

    ''' <summary>
    ''' Convierte la NVV madre en COV y ajusta el TIDOPA de TODAS sus NVV hijas, en una sola transacción.
    ''' Solo debe llamarse cuando la madre no tiene clasificaciones pendientes por generar.
    ''' </summary>
    Public Function Fx_Convertir_Madre_A_COV(Idmaeedo As Integer) As LsValiciones.Mensajes

        Dim _Mensaje As New LsValiciones.Mensajes
        Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)

        Try

            If Not Fx_Tiene_Hijas(Idmaeedo.ToString) Then
                Throw New Exception("La NVV no tiene hijas generadas, no se puede convertir a COV.")
            End If

            Dim Consulta_sql As String = $"
-- 1. Las hijas pasan a apuntar a COV (todas, incluidas las de ejecuciones anteriores)
Update H Set H.TIDOPA = 'COV'
From MAEDDO H
Inner Join MAEDDO P On H.IDRST = P.IDMAEDDO
Where P.IDMAEEDO = {Idmaeedo}
And H.IDMAEEDO <> P.IDMAEEDO
And H.TIDO = 'NVV'
And H.TIDOPA <> ''

-- 2. La madre sale del flujo de picking
Update {_Global_BaseBk}Zw_Docu_Ent Set Pickear = 0 Where Idmaeedo = {Idmaeedo}

-- 3. La madre pasa a COV
Update MAEEDO Set TIDO = 'COV' Where IDMAEEDO = {Idmaeedo}
Update MAEDDO Set TIDO = 'COV' Where IDMAEEDO = {Idmaeedo}
Update {_Global_BaseBk}Zw_Docu_Ent Set Tido = 'COV' Where Idmaeedo = {Idmaeedo}
Update {_Global_BaseBk}Zw_Docu_Det Set Tido = 'COV' Where Idmaeedo = {Idmaeedo}"

            If _Sql.Fx_Eje_Condulta_Insert_Update_Delte_TRANSACCION(Consulta_sql) Then
                _Mensaje.EsCorrecto = True
                _Mensaje.Mensaje = "NVV madre convertida a COV."
            Else
                Throw New Exception("Error en la transacción: " & _Sql.Pro_Error)
            End If

        Catch ex As Exception
            _Mensaje.EsCorrecto = False
            _Mensaje.Mensaje = "No se pudo convertir la NVV madre a COV."
            _Mensaje.Detalle = ex.Message
        End Try

        Return _Mensaje

    End Function

End Class










