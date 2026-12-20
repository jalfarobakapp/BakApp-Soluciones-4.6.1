Imports BkSpecialPrograms.LsValiciones
Imports DevComponents.DotNetBar

Public Class Frm_Formulario_Observaciones

    Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
    Dim Consulta_sql As String

    Dim _Ds_Matriz_Documentos As DataSet

    Dim _Row_Entidad As DataRow
    Dim _Row_Encabezado As DataRow
    Dim _Row_Observaciones As DataRow
    Dim _Row_PermisosNecesarios As DataRow

    Dim _Grabar As Boolean
    Dim _Preguntar_Grabar_Sin_Observaciones As Boolean
    Dim _TblObservaciones As DataTable
    Dim _Tipo_Documento As csGlobales.Enum_Tipo_Documento
    Dim _Grabar_Doc_Reserva_OCC As Boolean
    Dim _Solo_Grabar As Boolean
    Dim _Grabar_Y_Pagar_Vale As Boolean

    Dim _Class_Referencias_DTE As Class_Referencias_DTE

    'Public Property GrabaNVVCustomizable As Boolean
    Public Property Zw_Transporte_Dte As New Zw_Transporte_Dte

    Public ReadOnly Property Pro_Grabar() As Boolean
        Get
            Return _Grabar
        End Get
    End Property
    Public Property Pro_Preguntar_Grabar_Sin_Observaciones() As Boolean
        Get
            Return _Preguntar_Grabar_Sin_Observaciones
        End Get
        Set(value As Boolean)
            _Preguntar_Grabar_Sin_Observaciones = value
        End Set
    End Property

    Public Property Pro_Class_Referencias_DTE As Class_Referencias_DTE
        Get
            Return _Class_Referencias_DTE
        End Get
        Set(value As Class_Referencias_DTE)
            _Class_Referencias_DTE = value
        End Set
    End Property

    Public Property Grabar_Doc_Reserva_OCC As Boolean
        Get
            Return _Grabar_Doc_Reserva_OCC
        End Get
        Set(value As Boolean)
            _Grabar_Doc_Reserva_OCC = value
        End Set
    End Property

    Public Property Solo_Grabar As Boolean
        Get
            Return _Solo_Grabar
        End Get
        Set(value As Boolean)
            _Solo_Grabar = value
        End Set
    End Property

    Public Property Grabar_Y_Pagar_Vale As Boolean
        Get
            Return _Grabar_Y_Pagar_Vale
        End Get
        Set(value As Boolean)
            _Grabar_Y_Pagar_Vale = value
        End Set
    End Property

    Public Property GrabaNVVCustomizable As Boolean
        Get
            Return Chk_GrabaNVVCustomizable.Checked
        End Get
        Set(value As Boolean)
            Chk_GrabaNVVCustomizable.Checked = value
        End Set
    End Property

    Public Property TieneOrdenDeDespacho As Boolean
    Public Property CambiarFechaEnDetalle As Boolean
    Public Property SobreStock As Boolean

    Public Sub New(Ds_Matriz_Documentos As DataSet,
                   Row_Entidad As DataRow,
                   Tipo_Documento As csGlobales.Enum_Tipo_Documento,
                   Documento_Autorizado As Boolean)


        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        Sb_Formato_Generico_Grilla(Grilla_Obs_Adicionales, 18, New Font("Tahoma", 8), Color.AliceBlue, ScrollBars.Vertical, True, False, False)

        _Tipo_Documento = Tipo_Documento

        _Ds_Matriz_Documentos = Ds_Matriz_Documentos
        _Row_Entidad = Row_Entidad

        _Row_Encabezado = _Ds_Matriz_Documentos.Tables("Encabezado_Doc").Rows(0)
        _Row_Observaciones = _Ds_Matriz_Documentos.Tables("Observaciones_Doc").Rows(0)

        DtpFechaEntrega.Value = NuloPorNro(_Row_Encabezado.Item("FechaRecepcion"), Now.Date)

        TxtObservaciones.Text = _Row_Observaciones.Item("Observaciones")
        TxtFormadepago.Text = _Row_Observaciones.Item("Forma_pago")
        TxtOrdendecompra.Text = _Row_Observaciones.Item("Orden_compra")

        Txt_MotivoNCV.Tag = _Row_Observaciones.Item("Placa")
        Txt_MotivoNCV.Text = _Sql.Fx_Trae_Dato("TABCARAC", "NOKOCARAC", "KOTABLA = 'MOTIVOSNCV' And KOCARAC = '" & Txt_MotivoNCV.Tag & "'")

        Txt_Placa.Text = _Row_Observaciones.Item("Placa")
        Txt_CodRetirador.Text = _Row_Observaciones.Item("CodRetirador")
        Lbl_Nombre_Retirador_Mercaderia.Text = _Sql.Fx_Trae_Dato("TABRETI", "NORETI", "KORETI = '" & Txt_CodRetirador.Text & "'")

        Dim _Vizado = _Row_Encabezado.Item("Vizado")

        DtpFechaEntrega.Enabled = Not _Vizado

        _TblObservaciones = Fx_Crear_Tabla()

        Txt_MotivoNCV.Enabled = False
        LabelX6.Enabled = False

        Dim _Tido = _Row_Encabezado.Item("TipoDoc")

        If _Tido = "NCV" Then
            If Not Fx_Tiene_Permiso(Me, "Doc00074",, False) Then
                Documento_Autorizado = False
            End If
            Txt_MotivoNCV.Enabled = True
            LabelX6.Enabled = True
        End If

        If Global_Thema = Enum_Themas.Oscuro Then

            If Not Documento_Autorizado Then
                Btn_Grabar_e_Imprimir.ImageAlt = My.Resources.Recursos_Documento.save_warning___copia
                Btn_Solo_Grabar.ImageAlt = My.Resources.Recursos_Documento.save_warning___copia
            End If

        Else

            If Not Documento_Autorizado Then
                Btn_Grabar_e_Imprimir.Image = My.Resources.Recursos_Documento.save_warning
                Btn_Solo_Grabar.Image = My.Resources.Recursos_Documento.save_warning
            End If

        End If

        If _Row_Encabezado.Item("SubTido") <> "SOC" Then
            Warning_Visado.Visible = _Row_Encabezado.Item("Vizado")
        End If

        Sb_Color_Botones_Barra(Bar2)

        Btn_Solo_Grabar.Visible = Btn_Grabar_e_Imprimir.Visible

        TxtObservaciones.CharacterCasing = CharacterCasing.Upper

    End Sub

    Private Sub Frm_Formulario_Observaciones_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Btn_QuitarTransporte.Visible = False
        Sb_ActualizarEstadoBtnQuitarTransporte()

        AddHandler Grilla_Obs_Adicionales.RowPostPaint, AddressOf Sb_Grilla_Detalle_RowPostPaint

        If _Row_Encabezado.Item("SubTido") <> "SOC" Then

            If Warning_Visado.Visible Then
                Warning_Visado.Visible = _Row_Encabezado.Item("Vizado")
            End If

        End If

        With Grilla_Obs_Adicionales

            .DataSource = _TblObservaciones

            OcultarEncabezadoGrilla(Grilla_Obs_Adicionales, True)

            .Columns("Descripcion").HeaderText = "Descripción observaciones"
            .Columns("Descripcion").Visible = True
            .Columns("Descripcion").Width = 600
            .Columns("Descripcion").ReadOnly = True

        End With

        Me.ActiveControl = TxtObservaciones

        Btn_Referencias_DTE.Visible = (_Row_Encabezado.Item("Tipo_Documento") = csGlobales.Enum_Tipo_Documento.Venta.ToString)

        If _Row_Encabezado.Item("TipoDoc") = "BLV" Then
            Btn_Referencias_DTE.Visible = False
        End If

        If Not IsNothing(_Class_Referencias_DTE) Then

            Dim _Row() = _Class_Referencias_DTE.Tbl_Referencias.Select("TpoDocRef = '801'")

            TxtOrdendecompra.Enabled = Not Convert.ToBoolean(_Row.Count)

        End If

        If _Grabar_Doc_Reserva_OCC Then
            Btn_Grabar_e_Imprimir.Text = "RESERVAR"
            Btn_Grabar_e_Imprimir.Tooltip = "Grabar Reservar Nro. de orden de compra"
        End If

        If Btn_Grabar_Pagar.Visible Then
            If _Global_Row_EstacionBk.Item("ImprDespGrabarCaja") Then
                Btn_Grabar_Pagar.Text = "Grabar, Pagar e Imprimir"
            End If
        End If

        If CBool(_Row_Encabezado.Item("Es_ValeTransitorio")) Then

            Btn_Grabar_e_Imprimir.Tooltip = "Grabar Vale Transitorio e imprimir"
            Btn_Grabar_e_Imprimir.Image = My.Resources.Recursos_Documento.bill_credit_card_printer
            Btn_Grabar_e_Imprimir.ImageAlt = My.Resources.Recursos_Documento.bill_credit_card_printer___copia

            Btn_Solo_Grabar.Tooltip = "Grabar Vale Transitorio - ( Sin imprimir )"
            Btn_Solo_Grabar.Image = My.Resources.Recursos_Documento.bill_credit_card_save
            Btn_Solo_Grabar.ImageAlt = My.Resources.Recursos_Documento.bill_credit_card_save___copia

        End If

        Btn_GDI_GTI.Visible = False

        If _Row_Encabezado.Item("TipoDoc") = "GDI" Then

            Btn_GDI_GTI.Visible = True

            If _Row_Encabezado.Item("Subtido") = "GTI" Then

                Consulta_sql = "Select Top 1 KOBO,NOKOBO From TABBO Where EMPRESA = '" & _Row_Encabezado.Item("Empresa") & "' And KOBO = '" & _Row_Encabezado.Item("Bodega_Destino") & "'"
                Dim _Row_Bodega_Destino As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql)

                If IsNothing(_Row_Bodega_Destino) Then

                    Btn_GDI_GTI.Text = "Se grabara GDI modo traspaso interno" & vbCrLf &
                                   "No se ha seleccionado ninguna bodega de destino"

                Else

                    Btn_GDI_GTI.Text = "Se grabara GDI modo traspaso interno" & vbCrLf &
                                   "Destino: " & _Row_Bodega_Destino.Item("KOBO").ToString.Trim & " - " & _Row_Bodega_Destino.Item("NOKOBO").ToString.Trim

                End If

            Else
                If _Row_Encabezado.Item("Subtido") = "AJU" Then
                    Btn_GDI_GTI.Visible = False
                Else
                    Btn_GDI_GTI.Text = "Grabar GDI modo traspaso interno"
                End If
            End If

        End If

        If _Sql.Fx_Exite_Campo(_Global_BaseBk & "Zw_Configuracion_Formatos_X_Modalidad", "Deshabilitar_ObsAdicionales") Then
            Dim _Tido = _Row_Encabezado.Item("TipoDoc")
            Chk_Deshabilitar_ObsAdicionales.Checked = Not CBool(_Sql.Fx_Trae_Dato(_Global_BaseBk & "Zw_Configuracion_Formatos_X_Modalidad",
                                                      "Deshabilitar_ObsAdicionales",
                                                      "Empresa = '" & Mod_Empresa & "' And Modalidad = '" & Mod_Modalidad & "' And TipoDoc = '" & _Tido & "'",,,, True))
        End If

        Grupo_OtrasObservaciones.Enabled = Chk_Deshabilitar_ObsAdicionales.Checked

        AddHandler Chk_Deshabilitar_ObsAdicionales.CheckedChanged, AddressOf Chk_Deshabilitar_ObsAdicionales_CheckedChanged

        Chk_Deshabilitar_ObsAdicionales.Enabled = Not Chk_Deshabilitar_ObsAdicionales.Checked

        Try
            Lbl_TipoCompra.Enabled = _Global_Row_Configuracion_General.Item("ActivaTipoCompra")
            Txt_TipoCompra.Enabled = _Global_Row_Configuracion_General.Item("ActivaTipoCompra")
        Catch ex As Exception
            Lbl_TipoCompra.Enabled = False
            Txt_TipoCompra.Enabled = False
        End Try

        Txt_TipoCompra.Tag = _Row_Encabezado.Item("Cn_TipoCompra")
        Txt_TipoCompra.Text = _Row_Encabezado.Item("TipoCompra")

    End Sub


    Function Fx_Grabar_Observaciones() As Boolean

        Dim _Caracteres As Integer = Len(Trim(TxtObservaciones.Text))
        Dim _Con_Observaciones = 0

        Dim _FechaEmision As Date = FormatDateTime(_Row_Encabezado.Item("FechaEmision"), DateFormat.ShortDate)
        Dim _FechaRecepcion As Date = FormatDateTime(_Row_Encabezado.Item("FechaRecepcion"), DateFormat.ShortDate)
        Dim _FechaEntregaRecepcion As Date = FormatDateTime(DtpFechaEntrega.Value, DateFormat.ShortDate)
        Dim _FechaMaxRecepcion As Date = _Row_Encabezado.Item("FechaMaxRecepcion")

        Dim _TblPermisos As DataTable = _Ds_Matriz_Documentos.Tables("Permisos_Doc")

        If _FechaEntregaRecepcion < _FechaEmision Then

            MessageBoxEx.Show(Me, "La fecha de recepción/despacho no puede ser menor a la fecha de emisión del documento", "Validación",
                                              MessageBoxButtons.OK, MessageBoxIcon.Stop)
            DtpFechaEntrega.Value = _Row_Encabezado.Item("FechaRecepcion")
            Return False

        End If

        Dim _TblDetalle As DataTable = _Ds_Matriz_Documentos.Tables("Detalle_Doc")

        For Each _Fila As DataRow In _TblDetalle.Rows

            Try

                If CambiarFechaEnDetalle Or
                    (FormatDateTime(DtpFechaEntrega.Value, DateFormat.ShortDate) <> FormatDateTime(_Row_Encabezado.Item("FechaRecepcion"), DateFormat.ShortDate)) Then
                    _Fila.Item("FechaRecepcion") = DtpFechaEntrega.Value
                Else
                    Dim _Feerli = NuloPorNro(_Fila.Item("FechaRecepcion"), "Nulo")

                    If _Feerli = "Nulo" Then
                        _Fila.Item("FechaRecepcion") = DtpFechaEntrega.Value
                    End If
                End If

            Catch ex As Exception

            End Try

        Next

        If _Caracteres <= 250 Then

            Dim _i = 0

            With _Row_Observaciones

                Dim _Tido = _Row_Encabezado.Item("TipoDoc")

                Select Case _Tido
                    Case "NCV"
                        If Not Fx_Agregar_Permiso_Otorgado_Al_Documento(Me, _TblPermisos, "Doc00074", _Ds_Matriz_Documentos, "", "") Then
                            Return False
                        End If
                End Select

                Select Case _Tido

                    Case "BLV", "FCV", "NVV"

                        'If _FechaEntregaRecepcion > _FechaMaxRecepcion Then

                        '    MessageBoxEx.Show(Me, "La fecha de recepción/despacho no puede se mayor a " & _FechaMaxRecepcion & vbCrLf &
                        '                      "Debera solicitar permiso para grabar el documento.", "Validación",
                        '                      MessageBoxButtons.OK, MessageBoxIcon.Stop)

                        'End If


                        TxtOrdendecompra.Text = TxtOrdendecompra.Text.Trim

                        If String.IsNullOrEmpty(TxtOrdendecompra.Text) Then

                            If Not Fx_Agregar_Permiso_Otorgado_Al_Documento(Me, _TblPermisos, "Doc00024", _Ds_Matriz_Documentos, "", "") Then
                                _Class_Referencias_DTE.Sb_Eliminar_Todas_Las_Referencias()

                                TxtOrdendecompra.Focus()
                                Return False
                            End If

                            'If Not Fx_Tiene_Permiso(Me, "Doc00024") Then

                            '    _Class_Referencias_DTE.Sb_Eliminar_Todas_Las_Referencias()

                            '    TxtOrdendecompra.Focus()
                            '    Return False

                            'End If

                        Else

                            Consulta_sql = "Select Top 1 Edo.TIDO,Tdo.NOTIDO,Edo.NUDO,Edo.ENDO,Edo.FEEMDO,Edo.KOFUDO,Tf.NOKOFU" & vbCrLf &
                                           "From MAEEDO Edo" & vbCrLf &
                                           "Inner Join MAEEDOOB Obs On Edo.IDMAEEDO = Obs.IDMAEEDO" & vbCrLf &
                                           "Left Join TABFU Tf On Tf.KOFU = Edo.KOFUDO" & vbCrLf &
                                           "Left Join TABTIDO Tdo On Tdo.TIDO = Edo.TIDO" & vbCrLf &
                                           "Where Edo.TIDO In ('NVV','FCV','GDV','BLV') And Edo.ENDO = '" & _Row_Entidad.Item("KOEN") & "' And Obs.OCDO = '" & TxtOrdendecompra.Text.Trim & "'" & vbCrLf &
                                           "Order By Edo.IDMAEEDO"

                            Dim _RowNVVConOCC As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql)

                            If Not IsNothing(_RowNVVConOCC) Then

                                Dim _Msg1 = "La orden ingresada ya fue registrada en otra " & _RowNVVConOCC.Item("NOTIDO").ToString.Trim.ToLower
                                Dim _Msg2 = "Documento: " & _RowNVVConOCC.Item("TIDO") & "-" & _RowNVVConOCC.Item("NUDO") & " " &
                                            FormatDateTime(_RowNVVConOCC.Item("FEEMDO"), DateFormat.ShortDate) & vbCrLf &
                                            "Responsable: " & _RowNVVConOCC.Item("KOFUDO") & " - " & _RowNVVConOCC.Item("NOKOFU") & vbCrLf & vbCrLf &
                                            "¿DESEA CONTINUAR CON LA GRABACIÓN?"

                                Dim _Mensaje As LsValiciones.Mensajes = Fx_Confirmar_LecturaSINO(_Msg1, _Msg2, eTaskDialogIcon.Exclamation,
                                                                                                 "Alerta (Orden N° " & TxtOrdendecompra.Text.Trim & ")", False, , False)

                                If CType(_Mensaje.Tag, eTaskDialogResult) <> eTaskDialogResult.Yes Then
                                    Return False
                                End If

                                'If MessageBoxEx.Show(Me, "El número de orden de compra ya fue relacionado anteriormente a otro documento" & vbCrLf & vbCrLf &
                                '                 "Documento: " & _RowNVVConOCC.Item("TIDO") & "-" & _RowNVVConOCC.Item("NUDO") & " " &
                                '                 FormatDateTime(_RowNVVConOCC.Item("FEEMDO"), DateFormat.ShortDate) &
                                '                 ", Resp. " & _RowNVVConOCC.Item("KOFUDO") & " - " & _RowNVVConOCC.Item("NOKOFU") & vbCrLf & vbCrLf &
                                '                 "¿Desea continuar con la grabación?", "Validación",
                                '                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                                '    TxtOrdendecompra.Focus()
                                '    Return False
                                'End If

                            End If

                            Dim _Row = _Class_Referencias_DTE.Tbl_Referencias.Select("TpoDocRef = '801' And FolioRef = '" & TxtOrdendecompra.Text & "'")

                            If False Then

                                MessageBoxEx.Show(Me, "Debe confirmar los datos de la Orden de compra para la referencia DTE", "Ref. Orden de Compra",
                                                      MessageBoxButtons.OK, MessageBoxIcon.Information)

                                Dim _NroLinRef = _Class_Referencias_DTE.Tbl_Referencias.Rows.Count + 1

                                Dim _Row_Referencia As DataRow = _Class_Referencias_DTE.Fx_Row_Nueva_Referencia(0, 0, "", "", _NroLinRef,
                                                                                                                    801, TxtOrdendecompra.Text,
                                                                                                                    "", "", Now.Date, 0, "Orden de compra")

                                Dim _Grabar As Boolean
                                Dim _Habilita_CodRef = (_Tido = "NCV")

                                Dim Fm As New Frm_Referencia_DTE_Det(_Row_Referencia, _Habilita_CodRef)
                                Fm.Cmb_TpoDocRef.Enabled = False
                                Fm.Txt_FolioRef.Enabled = False
                                Fm.ShowDialog(Me)
                                _Grabar = Fm.Grabar
                                Fm.Dispose()

                                If Not _Grabar Then

                                    _Class_Referencias_DTE.Sb_Eliminar_Todas_Las_Referencias()

                                    MessageBoxEx.Show(Me, "Debe confirmar la grabación de las referencias (orden de compra) para el documento", "Validación",
                                                          MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                    Return False

                                End If

                                If False Then

                                    Dim _Eliminar_Referencias As Boolean

                                    If _Grabar Then

                                        If MessageBoxEx.Show(Me, "La referencia se incorporo correctamente." & vbCrLf & vbCrLf &
                                                         "¿Desea agregar otras referencias adicionales?",
                                                          "Referencias", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then

                                            Dim Fmr As New Frm_Referencia_DTE_Enc(0, _Habilita_CodRef)
                                            Fmr.Class_Referencias_DTE = _Class_Referencias_DTE
                                            Fmr.ShowDialog(Me)
                                            _Class_Referencias_DTE = Fmr.Class_Referencias_DTE
                                            Fmr.Dispose()

                                            _Row = _Class_Referencias_DTE.Tbl_Referencias.Select("TpoDocRef = '801'")

                                            If Convert.ToBoolean(_Row.Count) Then

                                                TxtOrdendecompra.Enabled = False

                                            Else

                                                _Eliminar_Referencias = True

                                            End If

                                        End If

                                    Else

                                        _Eliminar_Referencias = True

                                    End If

                                    If _Eliminar_Referencias Then

                                        'TxtOrdendecompra.Text = String.Empty
                                        'TxtOrdendecompra.Enabled = True

                                        _Class_Referencias_DTE.Sb_Eliminar_Todas_Las_Referencias()
                                        MessageBoxEx.Show(Me, "Debe confirmar la grabación de las referencias para el documento", "Validación",
                                                          MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                        Return False

                                    End If

                                End If

                            End If

                        End If

                    Case "GDI"

                        If String.IsNullOrEmpty(_Row_Encabezado.Item("Subtido")) Then

                            If Not Fx_Agregar_Permiso_Otorgado_Al_Documento(Me, _TblPermisos, "Doc00094", _Ds_Matriz_Documentos, "", "") Then
                                Return False
                            End If

                        Else

                            If String.IsNullOrEmpty(_Row_Encabezado.Item("Bodega_Destino")) Then

                                If Not Fx_Agregar_Permiso_Otorgado_Al_Documento(Me, _TblPermisos, "Doc00095", _Ds_Matriz_Documentos, "", "") Then
                                    Return False
                                End If

                            End If

                        End If


                        If Btn_GDI_GTI.Visible Then

                            Dim _SinSubtido As Boolean = String.IsNullOrEmpty(_Row_Encabezado.Item("Subtido").ToString.Trim)
                            Dim _SinBodegaDestino As Boolean = String.IsNullOrEmpty(_Row_Encabezado.Item("Bodega_Destino").ToString.Trim)

                            If _SinSubtido Then

                                If MessageBoxEx.Show(Me, "El documento no esta definido para ser grabado como GDI modo traspaso interno" & vbCrLf &
                                                     "¿Desea continuar con la grabación?", "Validación",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                                    Return False
                                End If

                            Else

                                If _SinBodegaDestino Then

                                    If MessageBoxEx.Show(Me, "El documento no tiene definida la bodega destino" & vbCrLf &
                                                     "¿Desea continuar con la grabación?", "Validación",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                                        Return False
                                    End If

                                End If

                            End If

                        End If

                End Select

                .Item("Observaciones") = TxtObservaciones.Text
                .Item("Forma_pago") = TxtFormadepago.Text
                .Item("Orden_compra") = TxtOrdendecompra.Text
                .Item("Motivo") = Txt_MotivoNCV.Tag

                .Item("Placa") = Txt_Placa.Text
                .Item("CodRetirador") = Txt_CodRetirador.Text

                For Each _Fila As DataRow In _TblObservaciones.Rows

                    Dim _Observacion As String = Trim(_Fila.Item("Descripcion"))

                    _i += 1
                    .Item("Obs" & _i) = Mid(_Observacion, 1, 80)

                    If Not String.IsNullOrEmpty(_Observacion) Then
                        _Con_Observaciones += 1
                    End If

                Next

            End With

            If CBool(_Caracteres) Then _Con_Observaciones += 1
            If Not String.IsNullOrEmpty(Trim(TxtFormadepago.Text)) Then _Con_Observaciones += 1
            If Not String.IsNullOrEmpty(Trim(TxtOrdendecompra.Text)) Then _Con_Observaciones += 1

            If _Con_Observaciones = 0 Then
                If _Preguntar_Grabar_Sin_Observaciones Then
                    If MessageBoxEx.Show(Me, "¿Confirma grabar sin observaciones?", "Confirmación",
                                         MessageBoxButtons.YesNoCancel,
                                         MessageBoxIcon.Question) <> Windows.Forms.DialogResult.Yes Then
                        Return False
                    End If
                End If
            End If

            Dim _Tido2 = _Row_Encabezado.Item("TipoDoc")

            If _Sql.Fx_Exite_Campo(_Global_BaseBk & "Zw_Configuracion_Formatos_X_Modalidad", "Obliga_Transportista") Then

                Consulta_sql = "Select * From " & _Global_BaseBk & "Zw_Configuracion_Formatos_X_Modalidad 
                                Where Empresa = '" & Mod_Empresa & "' And Modalidad = '" & Mod_Modalidad & "' And TipoDoc = '" & _Tido2 & "'"
                Dim _Row_Formato_Modalidad As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql)

                If Not IsNothing(_Row_Formato_Modalidad) Then

                    Dim _Obliga_Transportista As Boolean = _Row_Formato_Modalidad.Item("Obliga_Transportista")

                    If _Obliga_Transportista Then

                        If String.IsNullOrEmpty(Txt_Placa.Text) Or String.IsNullOrEmpty(Txt_CodRetirador.Text) Then

                            If Not Fx_Agregar_Permiso_Otorgado_Al_Documento(Me, _TblPermisos, "Doc00066", _Ds_Matriz_Documentos, "", "") Then
                                Return False
                            End If

                        End If

                    End If

                End If

            End If

            _Row_Encabezado.Item("FechaRecepcion") = DtpFechaEntrega.Value
            Return True

        Else
            MessageBoxEx.Show(Me, "El máximo de caracteres para la observación es de 250",
                                  "Exede el máximo de caracteres en la observación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return False
        End If

    End Function

    Function Fx_Crear_Tabla()

        Dim dt As New DataTable("Tabla1")
        Dim dr As DataRow

        'creamos las mismas columnas que hay en el dataset
        dt.Columns.Add("Nom_Columna", System.Type.[GetType]("System.String"))
        dt.Columns.Add("Campo", System.Type.[GetType]("System.String"))

        Dim _Columna_d As New DataColumn

        _Columna_d.ColumnName = "Descripcion"
        _Columna_d.DataType = System.Type.[GetType]("System.String")
        _Columna_d.MaxLength = 80
        _Columna_d.DefaultValue = ""

        dt.Columns.Add(_Columna_d) '"Descripcion", System.Type.[GetType]("System.String"))
        ',,,,,,


        For _i = 1 To 35

            'If _Campo = "TEXTO" & _i Then
            dr = dt.NewRow()
            dr("Nom_Columna") = "TEXTO" & _i
            dr("Campo") = "Texto adicional " & numero_(_i, 2)
            dr("Descripcion") = NuloPorNro(_Row_Observaciones.Item("Obs" & _i), "") '_Sql.Fx_Trae_Dato(, "TEXTO" & _i, "MAEEDOOB", "IDMAEEDO = " & _Idmaeedo)
            dt.Rows.Add(dr)

        Next

        Return dt

    End Function

    Private Sub Frm_Formulario_Observaciones_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyValue = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub Grilla_Obs_Adicionales_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles Grilla_Obs_Adicionales.KeyDown

        If e.KeyValue = Keys.Enter Then
            If Not TxtObservaciones.ReadOnly Then
                Grilla_Obs_Adicionales.Columns("Descripcion").ReadOnly = False
                Grilla_Obs_Adicionales.BeginEdit(True)
                e.SuppressKeyPress = False
                e.Handled = True
            End If
        End If

    End Sub

    Private Sub Grilla_Obs_Adicionales_CellEndEdit(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Grilla_Obs_Adicionales.CellEndEdit
        Grilla_Obs_Adicionales.Columns("Descripcion").ReadOnly = True
    End Sub

    Private Sub Btn_Grabar_Observaciones_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Grabar_Observaciones.Click
        Sb_Grabar(False, False)
    End Sub

    Private Sub Warning_Visado_OptionsClick(sender As System.Object, e As System.EventArgs) Handles Warning_Visado.OptionsClick

        Dim Fm_p As New Frm_Formulario_Permisos_Asociados_New(_Ds_Matriz_Documentos, _Row_Entidad, _Tipo_Documento) ', _RowEntidad, _Tipo_Documento)
        Fm_p.Btn_Enviar_Solicitudes_Cadenas_Remotas.Visible = False
        Fm_p.ShowDialog(Me)

    End Sub

    Private Sub Btn_Referencias_DTE_Click(sender As Object, e As EventArgs) Handles Btn_Referencias_DTE.Click

        Dim _Tido = _Row_Encabezado.Item("TipoDoc")
        Dim _Habilita_CodRef = (_Tido = "NCV")

        Dim Fm As New Frm_Referencia_DTE_Enc(0, _Habilita_CodRef)
        Fm.Class_Referencias_DTE = _Class_Referencias_DTE
        Fm.ShowDialog(Me)
        _Class_Referencias_DTE = Fm.Class_Referencias_DTE
        Fm.Dispose()

        If _Tido <> "NCV" Then

            Dim _Row() = _Class_Referencias_DTE.Tbl_Referencias.Select("TpoDocRef = '801'")

            If Convert.ToBoolean(_Row.Count) Then
                For Each _Fila As DataRow In _Class_Referencias_DTE.Tbl_Referencias.Rows
                    If _Fila.Item("TpoDocRef") = "801" Then
                        TxtOrdendecompra.Text = _Fila.Item("FolioRef")
                        TxtOrdendecompra.Enabled = False
                        Exit For
                    End If
                Next
            Else
                'TxtOrdendecompra.Text = String.Empty
                TxtOrdendecompra.Enabled = True
            End If

        End If

    End Sub

    Private Sub Txt_CodRetirador_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_CodRetirador.KeyDown
        'If e.KeyValue = Keys.Delete Then
        '    Txt_CodRetirador.Tag = String.Empty
        '    Txt_CodRetirador.Text = String.Empty
        '    Lbl_Nombre_Retirador_Mercaderia.Text = String.Empty
        'ElseIf e.KeyValue = Keys.Enter And String.IsNullOrEmpty(Txt_CodRetirador.Text.Trim) Then
        '    Call Txt_CodRetirador_ButtonCustom2Click(Nothing, Nothing)
        'End If
        If e.KeyValue = Keys.Enter And String.IsNullOrEmpty(Txt_CodRetirador.Text.Trim) Then
            Call Txt_CodRetirador_ButtonCustom2Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub Txt_Placa_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_Placa.KeyDown
        'If e.KeyValue = Keys.Delete Then
        '    Txt_Placa.Tag = String.Empty
        '    Txt_Placa.Text = String.Empty
        'ElseIf e.KeyValue = Keys.Enter And String.IsNullOrEmpty(Txt_Placa.Text.Trim) Then
        '    Sb_Placa_Patente()
        'End If
        If e.KeyValue = Keys.Enter And String.IsNullOrEmpty(Txt_Placa.Text.Trim) Then
            Sb_Placa_Patente()
        End If
    End Sub

    Private Sub Btn_Grabar_e_Imprimir_Click(sender As Object, e As EventArgs) Handles Btn_Grabar_e_Imprimir.Click
        Sb_Grabar(True, False)
    End Sub
    Private Sub Btn_Solo_Grabar_Click(sender As Object, e As EventArgs) Handles Btn_Solo_Grabar.Click
        Sb_Grabar(False, False)
    End Sub
    Sub Sb_Grabar(_Grabar_e_Imprimir As Boolean, _Grabar_Y_Pagar As Boolean)

        If Chk_GrabaNVVCustomizable.Checked Then
            If Not Fx_Tiene_Permiso(Me, "Doc00099") Then
                Return
            End If
        End If

        If _Global_Row_Configuracion_General.Item("ActivaTipoCompra") Then

            If String.IsNullOrEmpty(Txt_TipoCompra.Text) Then
                If MessageBoxEx.Show(Me, "¿Confirma grabar la orden de compra sin Tipo de compra?", "Tipo de compra",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) <> DialogResult.Yes Then
                    Return
                End If
                If Not Fx_Tiene_Permiso(Me, "Doc00172") Then
                    Return
                End If
            End If

        End If

        If Fx_Grabar_Observaciones() Then

            If _Grabar_Doc_Reserva_OCC Then

                If MessageBoxEx.Show(Me, "Este documento se guardara sin detalles, ya que es solo para que usted pueda utilizar el número en el futuro." & vbCrLf &
                             "De igual forma este número quedara tomado en Random y no podrá ser utilizado por otro usuario que no sea usted." & vbCrLf & vbCrLf &
                             "¿Confirma la grabación de la reserva de número de orden de compra?", "Reserva de número de Orden de compra",
                             MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) = DialogResult.Yes Then

                    _Grabar = True

                End If

            Else

                _Grabar = True

            End If

            _Grabar_Y_Pagar_Vale = _Grabar_Y_Pagar
            _Solo_Grabar = Not _Grabar_e_Imprimir

            GrabaNVVCustomizable = Chk_GrabaNVVCustomizable.checked

            If _Grabar Then Me.Close()

        End If

    End Sub

    Private Sub TxtOrdendecompra_TextChanged(sender As Object, e As EventArgs) Handles TxtOrdendecompra.TextChanged
        TxtOrdendecompra.Tag = TxtOrdendecompra.Text
    End Sub

    Private Sub Frm_Formulario_Observaciones_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        If Not _Grabar Then

            Dim _i = 0

            With _Row_Observaciones

                .Item("Observaciones") = TxtObservaciones.Text
                .Item("Forma_pago") = TxtFormadepago.Text
                .Item("Orden_compra") = TxtOrdendecompra.Text

                .Item("Placa") = Txt_Placa.Text
                .Item("CodRetirador") = Txt_CodRetirador.Text

                For Each _Fila As DataRow In _TblObservaciones.Rows

                    Dim _Observacion As String = Trim(_Fila.Item("Descripcion"))

                    _i += 1
                    .Item("Obs" & _i) = Mid(_Observacion, 1, 80)

                Next

            End With

        End If

    End Sub

    Private Sub Btn_Grabar_Pagar_Click(sender As Object, e As EventArgs) Handles Btn_Grabar_Pagar.Click
        Sb_Grabar(True, True)
    End Sub

    Private Sub DtpFechaEntrega_ButtonDropDownClick(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles DtpFechaEntrega.ButtonDropDownClick

        Dim _Msj As String = String.Empty

        If TieneOrdenDeDespacho Then
            _Msj = "El documento tiene orden de despacho" & vbCrLf & "Debe cambiar este datos desde la orden de despacho"
        End If

        If SobreStock Then
            _Msj = "El documento es especial" & vbCrLf & "Debe cambiar este dato desde el formulario anterior"
        End If

        If SobreStock OrElse TieneOrdenDeDespacho Then
            MessageBoxEx.Show(Me, _Msj, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, True)
            e.Cancel = True
        End If

    End Sub

    Private Sub Btn_GDI_GTI_Click(sender As Object, e As EventArgs) Handles Btn_GDI_GTI.Click

        Dim _Row_Bodega_Destino As DataRow
        Dim _SeleccionarBodega As Boolean

        Dim _Respuesta As New DialogResult

        _Respuesta = MessageBoxEx.Show(Me, "Se solicitara bodega de destino para traspaso interno [Si]." & vbCrLf & vbCrLf &
                             "Usted puede omitir esta opción [No]." & vbCrLf &
                             "Lo que indicaria que esta guía pueda ser recibida en" & vbCrLf &
                             "cualquier bodega sin restricciones", "Validación",
                             MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information)

        If _Respuesta = DialogResult.Yes Then
            _SeleccionarBodega = True
        ElseIf _Respuesta = DialogResult.No Then
            ' poner un permiso
        Else
            Return
        End If

        If _SeleccionarBodega Then

            Dim Fm_Bd As New Frm_Seleccionar_Bodega_Grilla("")
            Fm_Bd.Pro_Pedir_Permiso = False
            Fm_Bd.Text = "SELECCIONE LA BODEGA DE DESTINO (Bodega que recibira los productos)"
            Fm_Bd.ShowDialog(Me)
            _Row_Bodega_Destino = Fm_Bd.Pro_Row_Bodega
            Fm_Bd.Dispose()

            If IsNothing(_Row_Bodega_Destino) Then
                MessageBoxEx.Show(Me, "No se ha seleccionado ninguna bodega de destino." & vbCrLf &
                                  "Esta acción requerirá permiso al grabar el documento.", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If

            _Row_Encabezado.Item("Bodega_Destino") = _Row_Bodega_Destino.Item("KOBO")

        End If

        If MessageBoxEx.Show(Me, "¿Confirma grabar GDI modo Traspaso Interno?" & vbCrLf &
                             "(la confirmación dejara en espera la recepción de este documento)",
                             "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            _Row_Encabezado.Item("Subtido") = "GTI"

            If IsNothing(_Row_Bodega_Destino) Then

                Btn_GDI_GTI.Text = "Se grabara GDI modo traspaso interno" & vbCrLf &
                                   "No se ha seleccionado ninguna bodega de destino"

            Else

                Btn_GDI_GTI.Text = "Se grabara GDI modo traspaso interno" & vbCrLf &
                                   "Destino: " & _Row_Bodega_Destino.Item("KOBO") & " - " & _Row_Bodega_Destino.Item("NOKOBO")

            End If

            If String.IsNullOrEmpty(_Row_Encabezado.Item("Bodega_Destino")) Then
                MessageBoxEx.Show(Me, "No se ha seleccionado ninguna bodega de destino." & vbCrLf &
                                  "Esta acción requerirá permiso al grabar el documento.",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If

        Else
            _Row_Encabezado.Item("Subtido") = String.Empty
            _Row_Encabezado.Item("Bodega_Destino") = String.Empty
            Btn_GDI_GTI.Text = "Grabar GDI modo traspaso interno"

            MessageBoxEx.Show(Me, "Se ha cancelado la grabación de GDI modo traspaso interno." & vbCrLf &
                              "Esta acción requerirá permiso al grabar el documento.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End If

    End Sub

    Private Sub Txt_MotivoNCV_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_MotivoNCV.ButtonCustomClick
        Dim _Filtrar As New Clas_Filtros_Random(Me)

        If _Filtrar.Fx_Filtrar(Nothing,
                               Clas_Filtros_Random.Enum_Tabla_Fl._Tabla_Tabcarac, "And KOTABLA = 'MOTIVOSNCV'", Nothing,, True, False) Then

            Txt_MotivoNCV.Tag = _Filtrar.Pro_Tbl_Filtro.Rows(0).Item("Codigo")
            Txt_MotivoNCV.Text = _Filtrar.Pro_Tbl_Filtro.Rows(0).Item("Descripcion")

        End If
    End Sub

    Private Sub Txt_MotivoNCV_ButtonCustom2Click(sender As Object, e As EventArgs) Handles Txt_MotivoNCV.ButtonCustom2Click
        Txt_MotivoNCV.Tag = String.Empty
        Txt_MotivoNCV.Text = String.Empty
    End Sub

    Private Sub Txt_Placa_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_Placa.ButtonCustomClick
        Sb_Placa_Patente()
    End Sub

    Sub Sb_Placa_Patente()

        Call Txt_CodRetirador_ButtonCustom2Click(Nothing, Nothing)

        Return

        Dim _Koenresp As String = _Sql.Fx_Trae_Dato("TABRETI", "KOENRESP", "KORETI = '" & Txt_CodRetirador.Tag & "'")

        Dim _Sql_Filtro_Condicion_Extra As String

        If Not String.IsNullOrEmpty(_Koenresp.Trim) Then

            _Sql_Filtro_Condicion_Extra = "And KOENRESP = '" & _Koenresp & "'"

        End If

        Dim _Filtrar As New Clas_Filtros_Random(Me)

        _Filtrar.Tabla = "TABPLACA"
        _Filtrar.Campo = "PLACA"
        _Filtrar.Descripcion = "DESCRIP"

        Dim _Koen As String = _Row_Encabezado.Item("CodEntidad")

        _Filtrar.Pro_Nombre_Encabezado_Informe = "PLACAS PATENTE"

        If _Filtrar.Fx_Filtrar(Nothing,
                               Clas_Filtros_Random.Enum_Tabla_Fl._Otra, _Sql_Filtro_Condicion_Extra,
                               Nothing, False, True) Then

            Dim _Tbl_Placa As DataTable = _Filtrar.Pro_Tbl_Filtro

            Dim _Row As DataRow = _Tbl_Placa.Rows(0)

            Dim _Codigo = _Row.Item("Codigo").ToString.Trim
            Dim _Descripcion = _Row.Item("Descripcion").ToString.Trim

            Txt_Placa.Tag = _Codigo
            Txt_Placa.Text = _Codigo

        End If

    End Sub

    Private Sub Txt_CodRetirador_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_CodRetirador.ButtonCustomClick

        Dim _TblPermisos As DataTable = _Ds_Matriz_Documentos.Tables("Permisos_Doc")

        If Fx_Agregar_Permiso_Otorgado_Al_Documento(Me, _TblPermisos, "Tbl00045", _Ds_Matriz_Documentos, "", "") Then

            Dim Fm As New Frm_Retirador_Mercaderia("")
            Fm.ShowDialog(Me)
            If Fm.Grabar Then
                Dim _Row As DataRow = Fm.Row_Tabreti

                Dim _Codigo = _Row.Item("KORETI")
                Dim _Descripcion = _Row.Item("NORETI").ToString.Trim

                Txt_CodRetirador.Tag = _Codigo
                Txt_CodRetirador.Text = _Codigo
                Lbl_Nombre_Retirador_Mercaderia.Text = _Descripcion
            End If
            Fm.Dispose()

        End If

    End Sub

    Private Sub Txt_CodRetirador_ButtonCustom2Click(sender As Object, e As EventArgs) Handles Txt_CodRetirador.ButtonCustom2Click

        Dim _Mensaje As New LsValiciones.Mensajes

        Dim _Koen As String = _Row_Encabezado.Item("CodEntidad")
        Dim _Suen As String = _Row_Encabezado.Item("CodSucEntidad")

        _Mensaje = Fx_AgregarDatosTransporte(Me, _Koen, _Suen, Zw_Transporte_Dte)

        If Not _Mensaje.EsCorrecto Then
            'MessageBoxEx.Show(Me, "Faltan los datos del transportista", "Validación",
            '                                      MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Zw_Transporte_Dte = _Mensaje.Tag

        Txt_CodRetirador.Text = Zw_Transporte_Dte.RUTChofer
        Lbl_Nombre_Retirador_Mercaderia.Text = Zw_Transporte_Dte.Chofer
        Txt_Placa.Text = Zw_Transporte_Dte.Patente

        Sb_ActualizarEstadoBtnQuitarTransporte()

        Return

        'Try

        '    Dim _Filtrar As New Clas_Filtros_Random(Me)

        '    _Filtrar.Tabla = "TABRETI"
        '    _Filtrar.Campo = "KORETI"
        '    _Filtrar.Descripcion = "NORETI"

        '    _Filtrar.Pro_Nombre_Encabezado_Informe = "RETIRADORES DE MERCADERIA"

        '    If _Filtrar.Fx_Filtrar(Nothing,
        '                           Clas_Filtros_Random.Enum_Tabla_Fl._Otra, "",
        '                           Nothing, False, True) Then

        '        Dim _Tbl_Retirador As DataTable = _Filtrar.Pro_Tbl_Filtro

        '        Dim _Row As DataRow = _Tbl_Retirador.Rows(0)

        '        Dim _Codigo = _Row.Item("Codigo").ToString.Trim
        '        Dim _Descripcion = _Row.Item("Descripcion").ToString.Trim

        '        Txt_CodRetirador.Tag = _Codigo
        '        Txt_CodRetirador.Text = _Codigo
        '        Lbl_Nombre_Retirador_Mercaderia.Text = _Descripcion

        '    End If
        'Catch ex As Exception
        '    MessageBoxEx.Show(Me, ex.Message, "Problema", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        'End Try

    End Sub

    Private Sub Chk_Deshabilitar_ObsAdicionales_CheckedChanged(sender As Object, e As EventArgs)
        If Chk_Deshabilitar_ObsAdicionales.Checked Then
            If Not Fx_Tiene_Permiso(Me, "Doc00162") Then
                Chk_Deshabilitar_ObsAdicionales.Checked = False
            End If
        End If
        Grupo_OtrasObservaciones.Enabled = Chk_Deshabilitar_ObsAdicionales.Checked
    End Sub

    Private Sub Txt_TipoCompra_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_TipoCompra.ButtonCustomClick

        Dim _Filtrar As New Clas_Filtros_Random(Me)

        _Filtrar.Tabla = _Global_BaseBk & "Zw_TblArbol_Asociaciones"
        _Filtrar.Campo = "Codigo_Nodo"
        _Filtrar.Descripcion = "Descripcion"

        Dim _Identificacdor_NodoPadre As Integer = _Sql.Fx_Trae_Dato(_Global_BaseBk & "Zw_TblArbol_Asociaciones", "Codigo_Nodo",
                                                                     "Codigo_Madre = 'TIPOCOMPRA'", True)

        If _Identificacdor_NodoPadre = 0 Then
            MessageBoxEx.Show(Me, "Falta registrar el Tipo de compra en las clasificaciones únicas de Bakapp." & vbCrLf &
                                  "Debe grabarse la categoría TIPOCOMPRA dentro de dichas clasificaciones.", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If _Filtrar.Fx_Filtrar(Nothing,
                               Clas_Filtros_Random.Enum_Tabla_Fl._Otra, $"And Identificacdor_NodoPadre = {_Identificacdor_NodoPadre}",
                               Nothing, False, True, False) Then

            Txt_TipoCompra.Tag = _Filtrar.Pro_Tbl_Filtro.Rows(0).Item("Codigo")
            Txt_TipoCompra.Text = _Filtrar.Pro_Tbl_Filtro.Rows(0).Item("Descripcion")

        End If

    End Sub

    Private Sub Txt_TipoCompra_ButtonCustom2Click(sender As Object, e As EventArgs) Handles Txt_TipoCompra.ButtonCustom2Click
        Txt_TipoCompra.Tag = 0
        Txt_TipoCompra.Text = String.Empty
    End Sub

    Private Sub Btn_QuitarTransporte_Click(sender As Object, e As EventArgs) Handles Btn_QuitarTransporte.Click

        If MessageBoxEx.Show(Me, "¿Confirma quitar los datos del transportista, se borrarán todos esos registros?",
                         "Quitar Transportista", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        If Zw_Transporte_Dte IsNot Nothing Then
            With Zw_Transporte_Dte
                .Patente = Nothing
                .PatenteCarro = String.Empty
                .RUTTrans = String.Empty
                .Chofer = String.Empty
                .RUTChofer = String.Empty
                .DirDest = String.Empty
                .CmnaDest = String.Empty
                .CiudadDest = String.Empty
                .FchSalida = Nothing
                .HraSalida = Nothing
                .FchLlegada = Nothing
            End With
        End If

        Txt_CodRetirador.Text = String.Empty
        Txt_CodRetirador.Tag = String.Empty
        Lbl_Nombre_Retirador_Mercaderia.Text = String.Empty
        Txt_Placa.Text = String.Empty

        Sb_ActualizarEstadoBtnQuitarTransporte()

    End Sub

    Private Sub Sb_ActualizarEstadoBtnQuitarTransporte()
        Btn_QuitarTransporte.Visible =
            Zw_Transporte_Dte IsNot Nothing AndAlso
            Not String.IsNullOrWhiteSpace(Zw_Transporte_Dte.Patente)
    End Sub

End Class
