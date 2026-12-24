Imports System.Data.SqlClient
Imports BkSpecialPrograms.My.Resources
Imports DevComponents.DotNetBar

Public Class Frm_Crear_Entidad_Mt

    Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
    Dim Consulta_sql As String

    Dim _Crear_Sucursal As Boolean

    Dim TipoSuc As String = "P"
    Dim _Sql_BlocDesb_VtayCmp As String
    Dim _Sql_BlocDesb_Compra As String
    Dim _BlocDesb_VtayCmp, _BlocDesb_Compra As Boolean

    Dim _Tbl_Maeencta As DataTable
    Dim _Tbl_Maeenmail As DataTable
    Dim _Cmb_TipoPago As New DataGridViewComboBoxColumn
    Dim _Cmb_Banco As New DataGridViewComboBoxColumn

    Dim _Existe_Tbl_Entidades_Bakapp As Boolean

    Public Property Cl_Maeen_Ori As New Tablas_Entidades.Maeen
    Public Property Cl_Maeen_Edit As New Tablas_Entidades.Maeen
    Public Property Zw_Entidades As New Zw_Entidades

    Private _Zw_Entidades_Ori As Zw_Entidades


    Public Property CreaNuevaEntidad() As Boolean
    Public Property CrearEntidad() As Boolean
    Public Property EditarEntidad() As Boolean
    Public Property Grabar() As Boolean
    Public Property Elimnar() As Boolean
    Public Property ClientePuntos As Boolean


    Dim _List_Zw_Entidades_Asociacion As New List(Of Zw_Entidades_Asociacion)

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        Sb_Formato_Generico_Grilla(Grilla_Cuentas, 18, New Font("Tahoma", 8), Color.AliceBlue, ScrollBars.Vertical, False, False, False)
        Sb_Formato_Generico_Grilla(Grilla_Maeenmail, 18, New Font("Tahoma", 8), Color.AliceBlue, ScrollBars.Vertical, False, False, False)

        Sb_Llena_Combos_Con_Arreglos()

        _Existe_Tbl_Entidades_Bakapp = _Sql.Fx_Existe_Tabla(_Global_BaseBk & "Zw_Entidades")

        caract_combo(Cmb_Zoen)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOZO AS Padre,NOKOZO AS Hijo FROM TABZO ORDER BY Padre" ' WHERE SEMILLA = " & Actividad
        Cmb_Zoen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        caract_combo(Cmb_Lcen)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOLT AS Padre,'TABPP'+KOLT+' '+NOKOLT AS Hijo FROM TABPP WHERE TILT = 'C' ORDER BY Hijo "
        Cmb_Lcen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)
        Cmb_Lcen.SelectedValue = Mod_ListaPrecioCosto


        caract_combo(Cmb_Lven)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOLT AS Padre,'TABPP'+KOLT+' '+NOKOLT AS Hijo FROM TABPP WHERE TILT = 'P' ORDER BY Hijo "
        Cmb_Lven.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)
        Cmb_Lven.SelectedValue = Mod_ListaPrecioVenta

        Dim _Filtro_Vendedores = String.Empty

        If Fx_Tiene_Permiso(Nothing, "NO00022",, False) Then

            Dim _Kogru As String = _Sql.Fx_Trae_Dato(_Global_BaseBk & "Zw_Usuarios", "Kogru_Ventas", "CodFuncionario = '" & FUNCIONARIO & "'")

            If Not _Kogru.Contains("'") Then
                _Kogru = "'" & _Kogru & "'"
            End If

            _Filtro_Vendedores = "Where TABFU.KOFU In (Select d.KOFU From TABFUGD d Left Join TABFUGE e On e.KOGRU = d.KOGRU Where d.KOGRU In (" & _Kogru & "))"

        End If


        caract_combo(Cmb_Kofuen)
        Consulta_sql = "Select '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "Select TABFU.KOFU AS Padre,TABFU.KOFU+'-'+NOKOFU AS Hijo" & vbCrLf &
                       "From TABFU" & vbCrLf &
                       "Inner Join TABFUEM On TABFUEM.KOFU=TABFU.KOFU And TABFUEM.EMPRESA='" & Mod_Empresa & "'" & vbCrLf & _Filtro_Vendedores & vbCrLf &
                       "Order BY Hijo"
        Cmb_Kofuen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        If Fx_Tiene_Permiso(Me, "CfEnt014", , False) Then
            Cmb_Kofuen.SelectedValue = FUNCIONARIO
        Else
            Cmb_Kofuen.SelectedValue = ""
        End If

        caract_combo(Cmb_Cobrador)
        Consulta_sql = "Select '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "Select TABFU.KOFU AS Padre,TABFU.KOFU+'-'+NOKOFU AS Hijo" & vbCrLf &
                       "From TABFU" & vbCrLf &
                       "Inner Join TABFUEM On TABFUEM.KOFU=TABFU.KOFU And TABFUEM.EMPRESA='" & Mod_Empresa & "'" & vbCrLf &
                       "Order BY Hijo"
        Cmb_Cobrador.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        If Fx_Tiene_Permiso(Me, "CfEnt015", , False) Then
            Cmb_Cobrador.SelectedValue = FUNCIONARIO
        Else
            Cmb_Cobrador.SelectedValue = ""
        End If

        caract_combo(CmbxMoneda)
        Consulta_sql = "SELECT KOMO AS Padre,LTRIM(LTRIM(KOMO))+' '+NOKOMO AS Hijo FROM TABMO" ' WHERE SEMILLA = " & Actividad
        CmbxMoneda.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        Dtp_Fecreen.Value = FechaDelServidor()

        caract_combo(Cmb_Actien)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'ACTIVIDADE' ORDER BY Padre"
        Cmb_Actien.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        caract_combo(Cmb_Ruen)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KORU AS Padre,NOKORU AS Hijo FROM TABRU ORDER BY Padre"
        Cmb_Ruen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        caract_combo(Cmb_Tamaen)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'TAMA¥OEMPR' ORDER BY Padre"
        Cmb_Tamaen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        caract_combo(Cmb_Tien)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'TIPOENTIDA' ORDER BY Padre"
        Cmb_Tien.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        caract_combo(Cmb_Transpoen)
        Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                       "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'TRANSPORTE' ORDER BY Padre"
        Cmb_Transpoen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        _CreaNuevaEntidad = False


        Dim _Creditos_Mod As DataTable

        Consulta_sql = "SELECT CRTO,CRSD,CRCH,CRLT,CRPA FROM CONFIEST WITH (NOLOCK) WHERE MODALIDAD = '" & Mod_Modalidad & "'"
        _Creditos_Mod = _Sql.Fx_Get_DataTable(Consulta_sql)

        Txt_Crto.Text = _Creditos_Mod.Rows(0).Item("CRTO")
        Txt_Crsd.Text = _Creditos_Mod.Rows(0).Item("CRSD")
        Txt_Crch.Text = _Creditos_Mod.Rows(0).Item("CRCH")
        Txt_Crlt.Text = _Creditos_Mod.Rows(0).Item("CRLT")
        Txt_Crpa.Text = _Creditos_Mod.Rows(0).Item("CRPA")


        AddHandler Txt_Koen.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Suen.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Rten.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Nokoen.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Sien.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Dien.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Gien.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Foen.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Faen.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Email.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Emailcomer.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Cpostal.KeyPress, AddressOf PresionaEnter

        AddHandler Cmb_Tiposuc.KeyPress, AddressOf PresionaEnter
        AddHandler Cmb_Zoen.KeyPress, AddressOf PresionaEnter

        AddHandler Txt_Crsd.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Crch.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Crlt.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Crpa.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Crto.KeyPress, AddressOf PresionaEnter

        AddHandler Txt_Nuvecre.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Dipreve.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Diasvenci.KeyPress, AddressOf PresionaEnter
        AddHandler Txt_Dimoper.KeyPress, AddressOf PresionaEnter

        AddHandler Txt_MontoMinCompra.KeyPress, AddressOf PresionaEnter

        AddHandler Txt_Crsd.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros
        AddHandler Txt_Crch.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros
        AddHandler Txt_Crlt.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros
        AddHandler Txt_Crpa.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros
        AddHandler Txt_Crto.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros
        AddHandler Txt_Nuvecre.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros_Enteros
        AddHandler Txt_Dipreve.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros_Enteros
        AddHandler Txt_Diasvenci.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros_Enteros
        AddHandler Txt_Dimoper.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros_Enteros
        AddHandler Txt_Popicr.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros

        AddHandler Txt_MontoMinCompra.KeyPress, AddressOf Sb_Txt_KeyPress_Solo_Numeros

        AddHandler Txt_Crsd.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Crch.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Crlt.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Crpa.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Crto.Validated, AddressOf Sb_Txt_Nros_Validated

        AddHandler Txt_MontoMinCompra.Validated, AddressOf Sb_Txt_Nros_Validated

        AddHandler Txt_Nuvecre.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Dipreve.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Diasvenci.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Dimoper.Validated, AddressOf Sb_Txt_Nros_Validated
        AddHandler Txt_Popicr.Validated, AddressOf Sb_Txt_Nros_Validated

        AddHandler Txt_Crsd.Enter, AddressOf Sb_Txt_Nros_Enter
        AddHandler Txt_Crch.Enter, AddressOf Sb_Txt_Nros_Enter
        AddHandler Txt_Crlt.Enter, AddressOf Sb_Txt_Nros_Enter
        AddHandler Txt_Crpa.Enter, AddressOf Sb_Txt_Nros_Enter
        AddHandler Txt_Crto.Enter, AddressOf Sb_Txt_Nros_Enter

        AddHandler Txt_MontoMinCompra.Enter, AddressOf Sb_Txt_Nros_Enter

        Sb_Color_Botones_Barra(Bar1)

        Chk_RevFincred.Visible = _Global_Row_Configuracion_General.Item("Fincred_Usar")
        Btn_Modificar_RevCredFincred.Visible = _Global_Row_Configuracion_General.Item("Fincred_Usar")

    End Sub

    Private Sub Frm_Crear_Entidad_Mt_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        'Btn_CiasCegurosAsociadas.Visible = True

        Chk_Libera_NVV.Visible = _Existe_Tbl_Entidades_Bakapp
        Btn_ProductosExcluidos.Visible = False
        Btn_ProdCanMinCompra.Visible = False

        If CrearEntidad Then

            BtnContactosEntidad.Enabled = False
            BtnEliminarUser.Enabled = False
            Btn_ComentariosCtaCte.Enabled = False
            Btn_Anotaciones_a_la_entidad.Enabled = False
            Btn_Agregar_CtaCte.Enabled = False
            Cmb_Kofuen.Enabled = True
            BtnModVendedor.Enabled = False
            Cmb_Cobrador.Enabled = True
            BtnModCobrador.Enabled = False
            Btn_Direcciones_Despachos.Enabled = False
            Btn_Puntos.Enabled = False

            If String.IsNullOrEmpty(Trim(Txt_Koen.Text)) Then
                Me.ActiveControl = Txt_Koen
            Else
                Me.Text += " CREAR SUCURSAL"
                If String.IsNullOrEmpty(Txt_Suen.Text) Then
                    Me.ActiveControl = Txt_Suen
                Else
                    Me.ActiveControl = Txt_Dien
                End If
            End If

            Btn_Asociar_Marcas.Enabled = False

            Grilla_Cuentas.DataSource = Nothing

            If ClientePuntos Then
                Txt_Dien.Text = "PUNTOS"
                Txt_Gien.Text = "PARTICULAR"
                Cmb_Tiposuc.SelectedValue = "C"
            End If

        ElseIf EditarEntidad Then

            Dtp_Fecreen.Enabled = False
            Txt_Koen.Enabled = False
            Txt_Suen.Enabled = False
            BtnContactosEntidad.Enabled = True
            'BtnEliminarUser.Enabled = True

            Me.ActiveControl = Txt_Dien
            Txt_Dien.Focus()

            _BlocDesb_VtayCmp = Chk_Bloqueado.Checked
            _BlocDesb_Compra = Chk_Bloqencom.Checked

            If _Sql.Fx_Existe_Tabla(_Global_BaseBk & "Zw_Entidades_ProdExcluidos") Then
                Btn_ProductosExcluidos.Visible = True
            End If

            If _Sql.Fx_Existe_Tabla(_Global_BaseBk & "Zw_Entidades_ProdMinCompra") Then
                Btn_ProdCanMinCompra.Visible = True
            End If

        End If

        AddHandler Chk_Bloqueado.CheckValueChanged, AddressOf Sb_ChkxBloqueadaVyC
        AddHandler Chk_Bloqencom.CheckValueChanged, AddressOf Sb_ChkxBlocCompras

        Sb_Llenar_Grilla_Ctas_Ctes()

        If _Sql.Fx_Existe_Tabla("MAEENMAIL") Then
            Sb_Llenar_Grilla_Emial_Notificaciones()
            TabItem8.Visible = True
        Else
            TabItem8.Visible = False
        End If

        AddHandler Grilla_Cuentas.CellEndEdit, AddressOf Grilla_Cuentas_CellValueChanged
        AddHandler Grilla_Cuentas.MouseDown, AddressOf Sb_Grilla_Cuentas_MouseDown
        AddHandler Grilla_Maeenmail.MouseDown, AddressOf Sb_Grilla_Maennmail_MouseDown
        AddHandler Chk_Libera_NVV.CheckedChanged, AddressOf Chk_Libera_NVV_CheckedChanged

        AddHandler Txt_Dien.Validating, AddressOf TxtxDireccion_Validating

        Btn_Direcciones_Despachos.Visible = True

    End Sub

    Private Sub Sb_Llenar_Grilla_Ctas_Ctes()

        Consulta_sql = "Select KOEN,TIPOPAGO,EMISOR,CUENTA,RUT,NORUT,BLOQUEADA,Cast(Case When BLOQUEADA = 0 Then 1 Else 0 End As Bit) As Activo,SUCURSAL," &
               "TIPOPAGO +' - '+Isnull((Select top 1 NOKOENDP From TABENDP " &
               "Where KOENDP = EMISOR And EMPRESA = '" & Mod_Empresa & "' And TIDPEN = SUBSTRING(TIPOPAGO,1,2)),'') As BANCO" & vbCrLf &
               "From MAEENCTA" & vbCrLf &
               "Where KOEN = '" & Txt_Koen.Text & "'"

        _Tbl_Maeencta = _Sql.Fx_Get_DataTable(Consulta_sql)

        Grilla_Cuentas.DataSource = _Tbl_Maeencta

        Grilla_Cuentas.Columns.Add(_Cmb_Banco)

        With Grilla_Cuentas

            OcultarEncabezadoGrilla(Grilla_Cuentas)

            .Columns("BANCO").HeaderText = "Emisor (Descripción)"
            .Columns("BANCO").Width = 250
            .Columns("BANCO").Visible = True
            .Columns("BANCO").ReadOnly = True
            .Columns("BANCO").DisplayIndex = 1

            .Columns("SUCURSAL").HeaderText = "Suc."
            .Columns("SUCURSAL").Width = 30
            .Columns("SUCURSAL").Visible = True
            .Columns("SUCURSAL").ReadOnly = True
            .Columns("SUCURSAL").DisplayIndex = 2

            .Columns("CUENTA").HeaderText = "Cuenta"
            .Columns("CUENTA").Width = 100
            .Columns("CUENTA").Visible = True
            .Columns("CUENTA").DisplayIndex = 3

            .Columns("Activo").HeaderText = "?"
            .Columns("Activo").Width = 20
            .Columns("Activo").Visible = True
            .Columns("Activo").DisplayIndex = 4

            .Columns("RUT").HeaderText = "Rut"
            .Columns("RUT").Width = 80
            .Columns("RUT").Visible = True
            .Columns("RUT").DisplayIndex = 5

            .Columns("NORUT").HeaderText = "Nombre"
            .Columns("NORUT").Width = 150
            .Columns("NORUT").Visible = True
            .Columns("NORUT").DisplayIndex = 6

        End With

    End Sub

    Private Sub Sb_Llenar_Grilla_Emial_Notificaciones()

        Consulta_sql = "Select Cast(0 As Int) As ID,KOEN,KOMAIL,Cast(Case KOMAIL 
                         When '001' Then 'Envío de correo con PDF/XML de documentos tributarios electrónicos' 
                         When '004' Then 'Informe de facturas impagas con mas de N días a fecha de emisión'
                         When 'CAM' Then 'Campañas promocionales'
                         When 'ODS' Then 'Envío de notificaciones por ordenes de servicio'
                         Else ''
                        End As Varchar(100)) As NAME_KOMAIL,MAILTO,NAMETO,MAILCC,NAMECC,MAILCC2,NAMECC2,MAILBCC,NAMEBCC,MAILINI,SUEN
                        From MAEENMAIL
                        Where KOEN = '" & Txt_Koen.Text & "'"

        _Tbl_Maeenmail = _Sql.Fx_Get_DataTable(Consulta_sql)

        Grilla_Maeenmail.DataSource = _Tbl_Maeenmail

        With Grilla_Maeenmail

            OcultarEncabezadoGrilla(Grilla_Maeenmail)

            Dim _DisplayIndex = 0

            .Columns("SUEN").HeaderText = "Suc."
            .Columns("SUEN").Width = 60
            .Columns("SUEN").Visible = True
            .Columns("SUEN").ReadOnly = True
            .Columns("SUEN").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("KOMAIL").HeaderText = "Tipo"
            .Columns("KOMAIL").Width = 60
            .Columns("KOMAIL").Visible = True
            .Columns("KOMAIL").ReadOnly = True
            .Columns("KOMAIL").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("MAILTO").HeaderText = "Email"
            .Columns("MAILTO").Width = 200
            .Columns("MAILTO").Visible = True
            .Columns("MAILTO").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("NAMETO").HeaderText = "Nombre Destinatario"
            .Columns("NAMETO").Width = 100
            .Columns("NAMETO").Visible = True
            .Columns("NAMETO").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("MAILCC").HeaderText = "Copia Email"
            .Columns("MAILCC").Width = 200
            .Columns("MAILCC").Visible = True
            .Columns("MAILCC").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1


        End With

        Dim _Id = 0

        For Each _Fila As DataGridViewRow In Grilla_Maeenmail.Rows

            _Fila.Cells("ID").Value = _Id
            _Id += 1

        Next

    End Sub

    Function Fx_Nueva_Linea_Cta(_Tbl As DataTable,
                                _Koen As String,
                                _Tipopago As String,
                                _Emisor As String,
                                _Cuenta As String,
                                _Rut As String,
                                _Norut As String,
                                _Bloqueada As Boolean,
                                _Sucursal As String,
                                _Banco As String) As DataRow
        Dim NewFila As DataRow
        NewFila = _Tbl.NewRow
        With NewFila

            .Item("KOEN") = _Koen
            .Item("TIPOPAGO") = _Tipopago
            .Item("EMISOR") = _Emisor
            .Item("CUENTA") = _Cuenta
            .Item("RUT") = _Rut
            .Item("NORUT") = _Norut
            .Item("BLOQUEADA") = _Bloqueada
            .Item("Activo") = Not _Bloqueada
            .Item("SUCURSAL") = _Sucursal
            .Item("BANCO") = _Banco

            _Tbl.Rows.Add(NewFila)

        End With

        Return NewFila

    End Function

    Function Fx_Nueva_Linea_Notificacion(_Tbl As DataTable,
                                         _Koen As String,
                                         _Suen As String,
                                         _Komail As String,
                                         _Name_komail As String,
                                         _Mailto As String,
                                         _Nameto As String,
                                         _Mailcc As String,
                                         _Namecc As String,
                                         _Mailcc2 As String,
                                         _Namecc2 As String,
                                         _Mailbcc As String,
                                         _Namebcc As String,
                                         _Mailini As Date) As DataRow

        Dim _Id = 0

        If Grilla_Maeenmail.Rows.Count > 0 Then
            _Id = Grilla_Maeenmail.Rows(Grilla_Maeenmail.Rows.Count - 1).Cells("ID").Value + 1
        End If

        Dim NewFila As DataRow
        NewFila = _Tbl.NewRow
        With NewFila

            .Item("ID") = _Id
            .Item("KOEN") = _Koen
            .Item("SUEN") = _Suen
            .Item("KOMAIL") = _Komail
            .Item("NAME_KOMAIL") = _Name_komail
            .Item("MAILTO") = _Mailto
            .Item("NAMETO") = _Nameto
            .Item("MAILCC") = _Mailcc
            .Item("NAMECC") = _Namecc
            .Item("MAILCC2") = _Mailcc2
            .Item("NAMECC2") = _Namecc2
            .Item("MAILBCC") = _Mailbcc
            .Item("NAMEBCC") = _Namebcc
            .Item("MAILINI") = _Mailini

            _Tbl.Rows.Add(NewFila)

        End With

        Return NewFila

    End Function

    Private Sub BtnxGrabar_Click(sender As System.Object, e As System.EventArgs) Handles BtnxGrabar.Click

        Dim _Koen As String = Txt_Koen.Text
        Dim _Suen As String = Txt_Suen.Text

        Me.Refresh()

        If CrearEntidad Then

            If String.IsNullOrEmpty(Txt_Koen.Text.Trim) Then

                MessageBoxEx.Show(Me, "Código de entidad vacio, debe completar datos", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Koen.Focus()
                Return

            End If

            Dim _EncuetraEnt As Boolean = CBool(_Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "' And SUEN = '" & Txt_Suen.Text & "'"))

            If _EncuetraEnt Then

                MessageBoxEx.Show(Me, "¡Entidad ya existe!" & vbCrLf &
                              "No es posible grabar", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Txt_Koen.SelectAll()
                Txt_Suen.SelectAll()
                Txt_Koen.Focus()

                Return

            End If

            If String.IsNullOrEmpty(Cmb_Tiposuc.Text.Trim) Then
                MessageBoxEx.Show("Falta el tipo de entidad", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Cmb_Tiposuc.Focus()
                Return
            End If

            If String.IsNullOrEmpty(Txt_Nokoen.Text.Trim) Then
                MessageBoxEx.Show("Faltan la razón social", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Nokoen.Focus()
                Return
            End If

            If String.IsNullOrEmpty(Txt_Dien.Text.Trim) Then
                MessageBoxEx.Show("Faltan la dirección", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Dien.Focus()
                Return
            End If

            If String.IsNullOrEmpty(Txt_Gien.Text.Trim) Then
                MessageBoxEx.Show("Faltan el giro", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Gien.Focus()
                Return
            End If

            If String.IsNullOrEmpty(Txt_Foen.Text.Trim) Then
                MessageBoxEx.Show("Falta el teléfono de la entidad", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Foen.Focus()
                Return
            End If

            If IsNothing(Cl_Maeen_Edit.PAEN) Then Cl_Maeen_Edit.PAEN = String.Empty
            If IsNothing(Cl_Maeen_Edit.CIEN) Then Cl_Maeen_Edit.CIEN = String.Empty
            If IsNothing(Cl_Maeen_Edit.CMEN) Then Cl_Maeen_Edit.CMEN = String.Empty

            If String.IsNullOrEmpty(Cl_Maeen_Edit.PAEN.Trim) Or String.IsNullOrEmpty(Cl_Maeen_Edit.CIEN) Or String.IsNullOrEmpty(Cl_Maeen_Edit.CMEN.Trim) Then
                MessageBoxEx.Show("Faltan pais, ciudad o comuna", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Call Btn_Buscar_Comuna_Click(Nothing, Nothing)
            End If

            If String.IsNullOrEmpty(Cl_Maeen_Edit.PAEN.Trim) Or String.IsNullOrEmpty(Cl_Maeen_Edit.CIEN.Trim) Or String.IsNullOrEmpty(Cl_Maeen_Edit.CMEN.Trim) Then Return

        End If

        If Not VerificaDigito(Txt_Rten.Text) Then
            MessageBoxEx.Show(Me, "Rut invalido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Txt_Rten.SelectAll()
            Txt_Rten.Focus()
            Return
        End If

        If Not String.IsNullOrEmpty(Txt_Email.Text) Then
            If Not Fx_Validar_Email(Txt_Email.Text) Then
                MessageBoxEx.Show(Me, "El correo de principal, receptor electrónico: [" & Txt_Email.Text & "] no es una cuenta de correos valida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Email.Focus()
                Return
            End If
        End If

        If Not String.IsNullOrEmpty(Txt_Emailcomer.Text) Then
            If Not Fx_Validar_Email(Txt_Emailcomer.Text) Then
                MessageBoxEx.Show(Me, "El correo secundario, comercial: [" & Txt_Emailcomer.Text & "] no es una cuenta de correos valida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Emailcomer.Focus()
                Return
            End If
        End If

        If ClientePuntos Then

            If String.IsNullOrEmpty(Txt_Emailcomer.Text) Then
                MessageBoxEx.Show("Falta el correo secundario, comercial", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 0
                Txt_Emailcomer.Focus()
                Return
            End If

            Try
                Grilla_Maeenmail.Rows.RemoveAt(Grilla_Maeenmail.RowCount - 1)
            Catch ex As Exception

            End Try

            Dim _NewFila As DataRow = Fx_Nueva_Linea_Notificacion(_Tbl_Maeenmail,
                                                                  Txt_Koen.Text, "", "001", "", Txt_Emailcomer.Text, "", "", "", "", "", "", "", Date.Now)

            With Zw_Entidades
                .JuntaPuntos = True
                .EmailPuntos = Txt_Emailcomer.Text
                .FechaInscripPuntos = Date.Now
                .CodFuncionario_Enrola = FUNCIONARIO
            End With

        End If

        If _Sql.Fx_Exite_Campo(_Global_BaseBk & "Zw_Entidades", "EmailCompras") Then
            If Not String.IsNullOrEmpty(Txt_EmailCompras.Text) Then
                Txt_EmailCompras.Text = Txt_EmailCompras.Text.Trim
                If Not Fx_Validar_Email(Txt_EmailCompras.Text) Then
                    MessageBoxEx.Show(Me, "el correo de Email Compras [" & Txt_EmailCompras.Text & "] no es una cuenta de correos valida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    TabControl1.SelectedTabIndex = 5
                    Txt_EmailCompras.Focus()
                    Return
                End If
            End If
        End If

        If _Existe_Tbl_Entidades_Bakapp Then

            Dim _CRTO As Double = Txt_Crto.Text
            Dim _CRSD As Double = Txt_Crsd.Text
            Dim _CRCH As Double = Txt_Crch.Text
            Dim _CRLT As Double = Txt_Crlt.Text
            Dim _CRPA As Double = Txt_Crpa.Text

            Dim _Suma As Double = _CRTO + _CRSD + _CRCH + _CRLT + _CRPA

            If Chk_Libera_NVV.Checked And _Suma > 0 Then

                TabControl1.SelectedTabIndex = 3

                MessageBoxEx.Show(Me, "No puede dejar Libera NVV en [SI] cuando la entidad tiene créditos asociados" & vbCrLf &
                                      "Para poder dejar en [SI] debe dejar todos los créditos en cero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TabControl1.SelectedTabIndex = 3
                Return

            End If

        End If

        If Chk_ImpNoCobraVta.Checked AndAlso String.IsNullOrEmpty(Txt_ImpNoCobraVtaStr.Text) Then

            MessageBoxEx.Show(Me, "Debe indicar el impuesto que no cobra en ventas", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Stop)
            TabControl1.SelectedTabIndex = 1
            Txt_ImpNoCobraVtaStr.Focus()
            Return

        End If

        Dim _ObligaClasBakappEnEntidades As Boolean = _Global_Row_Configuracion_General.Item("ObligaClasBakappEnEntidades")

        If _ObligaClasBakappEnEntidades Then

            If _List_Zw_Entidades_Asociacion.Count = 0 Then
                TabControl1.SelectedTabIndex = 1
                MessageBoxEx.Show(Me,
                                  "Debe marcar al menos una clasificación de Bakapp.",
                                  "Validación",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Stop)
                Call Btn_ClasificacionesBakpp_Click(Nothing, Nothing)
                Return
            End If

            Consulta_sql = $"Select Codigo_Nodo From {_Global_BaseBk}Zw_TblArbol_Asociaciones" & vbCrLf &
                           "Where ParaEntidad = 1 And Identificacdor_NodoPadre = 0"

            Dim _Tbl_Asociaciones As DataTable = _Sql.Fx_Get_DataTable(Consulta_sql)

            If _Tbl_Asociaciones.Rows.Count > 0 Then

                Dim _CodigosMarcados As New System.Collections.Generic.HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

                For Each _Fila As DataRow In _Tbl_Asociaciones.Rows

                    Dim _Codigo_Nodo As String = _Fila.Item("Codigo_Nodo").ToString().Trim()

                    For Each _Nodo As Zw_Entidades_Asociacion In _List_Zw_Entidades_Asociacion

                        If String.Equals(If(_Nodo.Codigo_Nodo, String.Empty).Trim(),
                                         _Codigo_Nodo,
                                         StringComparison.OrdinalIgnoreCase) Then
                            _CodigosMarcados.Add(_Codigo_Nodo)
                            Exit For
                        End If

                    Next

                Next

                Dim _MinimoNodosMarcados As Integer = If(_Tbl_Asociaciones.Rows.Count > 1, 2, 1)

                If _CodigosMarcados.Count < _MinimoNodosMarcados Then
                    TabControl1.SelectedTabIndex = 1
                    MessageBoxEx.Show(Me,
                                      "Debe marcar al menos " & _MinimoNodosMarcados &
                                      " nodo(s) de las clasificaciones requeridas.",
                                      "Validación",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Stop)
                    Call Btn_ClasificacionesBakpp_Click(Nothing, Nothing)
                    Return
                End If

            End If

        End If


        TabControl1.Tabs(2).Visible = False

        Txt_Rten.Text = Replace(Txt_Rten.Text, ".", "")
        Dim Rut(1) As String

        Rut = Split(Txt_Rten.Text, "-")

        Dim myTrans As SqlClient.SqlTransaction
        Dim Comando As SqlClient.SqlCommand

        If _Crear_Sucursal Then

            Dim _Existe_Suc As Boolean

            _Existe_Suc = CBool(_Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "' And SUEN = '" & Txt_Suen.Text & "'"))

            If _Existe_Suc Then
                MessageBoxEx.Show(Me, "La sucursal con el código " & Txt_Suen.Text & " ya existe para esta entidad", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Return
            End If

        End If

        Dim cn2 As New SqlConnection
        Dim SQL_ServerClass As New Class_SQL(Cadena_ConexionSQL_Server)

        SQL_ServerClass.Sb_Abrir_Conexion(cn2)

        Try
            myTrans = cn2.BeginTransaction()

            If CrearEntidad Then

                If _Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "'") > 1 Then TipoSuc = "S"

                Consulta_sql = BkSpecialPrograms.RecursosEnt.Insertar_Entidad_MAEEN.ToString
                Consulta_sql = Replace(Consulta_sql, "#KOEN#", Txt_Koen.Text)
                Consulta_sql = Replace(Consulta_sql, "#TIEN#", Cmb_Tiposuc.SelectedValue)
                Consulta_sql = Replace(Consulta_sql, "#RTEN#", Trim(numero_(Rut(0), 8)))
                Consulta_sql = Replace(Consulta_sql, "#SUEN#", _Suen)

                Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                Comando.Transaction = myTrans
                Comando.ExecuteNonQuery()

                Dim _Idmaeen

                Comando = New SqlCommand("SELECT @@IDENTITY AS 'Identity'", cn2)
                Comando.Transaction = myTrans
                Dim dfd1 As SqlDataReader = Comando.ExecuteReader()
                While dfd1.Read()
                    _Idmaeen = dfd1("Identity")
                End While
                dfd1.Close()

                Comando = New SqlCommand("SELECT * From MAEEN Where IDMAEEN = " & _Idmaeen, cn2)
                Comando.Transaction = myTrans
                dfd1 = Comando.ExecuteReader()
                While dfd1.Read()
                    If Txt_Suen.Text <> dfd1("SUEN") Then
                        _Suen = dfd1("SUEN")
                        Exit While
                    End If
                End While
                dfd1.Close()


                Consulta_sql = "DELETE FROM MAEENCON WHERE KOEN=''-- tabla de contactos por empresa" & vbCrLf &
                               "DELETE FROM MAEENPRO WHERE KOEN='" & _Koen & "' AND SUEN='" & _Suen & "' -- Tabla de proyectos por empresa" & vbCrLf &
                               "INSERT INTO MAEENPRO (KOEN,SUEN,PROYECTO) VALUES ('" & _Koen & "','" & _Suen & "','') " & vbCrLf &
                               "DELETE FROM MAEENCTA WHERE KOEN='" & _Koen & "' --  Tabla de cuentas corrientes asociadas a la entidad"
                Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                Comando.Transaction = myTrans
                Comando.ExecuteNonQuery()


            End If

            'Dim Zona = Cmb_Zoen.SelectedValue

            With Cl_Maeen_Edit
                .KOEN = Txt_Koen.Text
                .TIEN = UCase(Trim(Cmb_Tiposuc.SelectedValue))
                .RTEN = UCase(Trim(numero_(Rut(0), 8)))
                .SUEN = Txt_Suen.Text
                .TIPOSUC = TipoSuc
                .NOKOEN = UCase(Trim(Txt_Nokoen.Text))
                .SIEN = UCase(Trim(Txt_Sien.Text))
                .GIEN = UCase(Trim(Txt_Gien.Text))
                .EMAIL = Txt_Email.Text.Trim
                .EMAILCOMER = Txt_Emailcomer.Text.Trim
                .DIEN = UCase(Trim(Txt_Dien.Text)).Trim
                .ZOEN = Cmb_Zoen.SelectedValue
                .FOEN = UCase(Trim(Txt_Foen.Text)).Trim
                .FAEN = UCase(Trim(Txt_Faen.Text)).Trim
                .CPOSTAL = Txt_Cpostal.Text.Trim
                .NOKOENAMP = Txt_Nokoenamp.Text
                .KOFUEN = Cmb_Kofuen.SelectedValue
                .COBRADOR = Cmb_Cobrador.SelectedValue
                .LCEN = "TABPP" & Cmb_Lcen.SelectedValue
                .LVEN = "TABPP" & Cmb_Lven.SelectedValue
                .RUEN = Cmb_Ruen.SelectedValue
                .TIPOEN = Cmb_Tien.SelectedValue
                .TAMAEN = Cmb_Tamaen.SelectedValue
                .TRANSPOEN = Cmb_Transpoen.SelectedValue
                .OBEN = UCase(Trim(TxtxObservacionesDoc.Text))
                .CRTO = Txt_Crto.Tag
                .CRSD = Txt_Crsd.Tag
                .CRCH = Txt_Crch.Tag
                .CRLT = Txt_Crlt.Tag
                .CRPA = Txt_Crpa.Tag
                .NUVECR = Txt_Nuvecre.Tag
                .DIPRVE = Txt_Dipreve.Tag
                .DIASVENCI = Txt_Diasvenci.Tag
                .DIMOPER = Txt_Dimoper.Tag

                .FEULTR = Now.Date

                If Dtp_Fecreen.Value = #1/1/0001 12:00:00 AM# Then
                    .FECREEN = Nothing
                Else
                    .FECREEN = Dtp_Fecreen.Value
                End If

                If Dtp_Fevecren.Value = #1/1/0001 12:00:00 AM# Then
                    .FEVECREN = Nothing
                Else
                    .FEVECREN = Dtp_Fevecren.Value
                End If

                .CPEN = Txt_Cpen.Text.ToUpper.Trim
                .NVVPIDEPIE = Chk_Nvvpidepie.Checked
                .POPICR = Txt_Popicr.Tag
                .BLOQUEADO = Chk_Bloqueado.Checked
                .BLOQENCOM = Chk_Bloqencom.Checked
                .PREFEN = Chk_Prefen.Checked
                .NOTRAEDEUD = Chk_Notraedeud.Checked
                .OCCOBLI = Chk_Occobli.Checked
                .FEREFAUTO = Chk_Ferefauto.Checked
                .MOCTAEN = CmbxMoneda.SelectedValue
                .DIACOBRA = Fx_DiaCobra()
                .CUENTABCO = Txt_Cuentabco.Text
                .KOENDPEN = Txt_Koendpen.Text
                .SUENDPEN = Txt_Suendpen.Text
                .ACTECOBCO = Txt_Actecobco.Text
                .RUTALUN = Input_Rutalun.Value
                .RUTAMAR = Input_Rutamar.Value
                .RUTAMIE = Input_Rutamie.Value
                .RUTAJUE = Input_Rutajue.Value
                .RUTAVIE = Input_Rutavie.Value
                .RUTASAB = Input_Rutasab.Value
                .RUTADOM = Input_Rutadom.Value
                .RECEPELECT = Chk_Recepelect.Checked

                If Dtp_Fecnacen.Value = #1/1/0001 12:00:00 AM# Then
                    .FECNACEN = Nothing
                Else
                    .FECNACEN = Dtp_Fecnacen.Value
                End If

                .ESTCIVEN = Cmb_Estciven.SelectedValue
                .SEXOEN = Cmb_Sexoen.SelectedValue
                .RELACIEN = Cmb_Relacien.SelectedValue
                .RUTCONEN = Txt_Rutconen.Text
                .RUTSOCEN = Rutsocen.Text
                .ANEXEN1 = Txt_Anexen1.Text
                .ANEXEN2 = Txt_Anexen2.Text
                .ANEXEN3 = Txt_Anexen3.Text
            End With

            Dim _ListCamposModificados As New List(Of String)
            Dim _ListCamposModificados_Zw_Entidades As New List(Of String)

            _ListCamposModificados = Fx_ObtenerCamposModificados_Maeen()

            Consulta_sql = BkSpecialPrograms.RecursosEnt.Actualiza_Entidad_MAEEN

            Consulta_sql = Replace(Consulta_sql, "#KOEN#", Txt_Koen.Text)
            Consulta_sql = Replace(Consulta_sql, "#TIEN#", UCase(Trim(Cmb_Tiposuc.SelectedValue)))
            Consulta_sql = Replace(Consulta_sql, "#RTEN#", UCase(Trim(numero_(Rut(0), 8))))
            Consulta_sql = Replace(Consulta_sql, "#SUEN#", _Suen)
            Consulta_sql = Replace(Consulta_sql, "#TIPOSUC#", TipoSuc)
            Consulta_sql = Replace(Consulta_sql, "#NOKOEN#", UCase(Trim(Txt_Nokoen.Text)))
            Consulta_sql = Replace(Consulta_sql, "#SIEN#", UCase(Trim(Txt_Sien.Text)))
            Consulta_sql = Replace(Consulta_sql, "#GIEN#", UCase(Trim(Txt_Gien.Text)))
            Consulta_sql = Replace(Consulta_sql, "#EMAIL#", Txt_Email.Text)
            Consulta_sql = Replace(Consulta_sql, "#EMAILCOMER#", Txt_Emailcomer.Text)
            Consulta_sql = Replace(Consulta_sql, "#PAEN#", Cl_Maeen_Edit.PAEN)
            Consulta_sql = Replace(Consulta_sql, "#CIEN#", Cl_Maeen_Edit.CIEN)
            Consulta_sql = Replace(Consulta_sql, "#CMEN#", Cl_Maeen_Edit.CMEN)
            Consulta_sql = Replace(Consulta_sql, "#DIEN#", UCase(Trim(Txt_Dien.Text)))
            Consulta_sql = Replace(Consulta_sql, "#ZOEN#", Cl_Maeen_Edit.ZOEN)
            Consulta_sql = Replace(Consulta_sql, "#FOEN#", UCase(Trim(Txt_Foen.Text)))
            Consulta_sql = Replace(Consulta_sql, "#FAEN#", UCase(Trim(Txt_Faen.Text)))
            Consulta_sql = Replace(Consulta_sql, "#CPOSTAL#", Txt_Cpostal.Text)
            Consulta_sql = Replace(Consulta_sql, "#NOKOENAMP#", Txt_Nokoenamp.Text)
            Consulta_sql = Replace(Consulta_sql, "#KOFUEN#", Cmb_Kofuen.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#COBRADOR#", Cmb_Cobrador.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#LCEN#", "TABPP" & Cmb_Lcen.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#LVEN#", "TABPP" & Cmb_Lven.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#RUEN#", Cmb_Ruen.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#TIPOEN#", Cmb_Tien.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#ACTIEN#", Cmb_Actien.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#TAMAEN#", Cmb_Tamaen.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#TRANSPOEN#", Cmb_Transpoen.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#OBEN#", UCase(Trim(TxtxObservacionesDoc.Text)))

            Consulta_sql = Replace(Consulta_sql, "#CRTO#", De_Num_a_Tx_01(Txt_Crto.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#CRSD#", De_Num_a_Tx_01(Txt_Crsd.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#CRCH#", De_Num_a_Tx_01(Txt_Crch.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#CRLT#", De_Num_a_Tx_01(Txt_Crlt.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#CRPA#", De_Num_a_Tx_01(Txt_Crpa.Tag, False, 5))

            Consulta_sql = Replace(Consulta_sql, "#NUVECR#", De_Num_a_Tx_01(Txt_Nuvecre.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#DIPRVE#", De_Num_a_Tx_01(Txt_Dipreve.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#DIASVENCI#", De_Num_a_Tx_01(Txt_Diasvenci.Tag, False, 5))
            Consulta_sql = Replace(Consulta_sql, "#DIMOPER#", De_Num_a_Tx_01(Txt_Dimoper.Tag, False, 5))

            Consulta_sql = Replace(Consulta_sql, "#FEULTR#", Format(Now.Date, "yyyyMMdd"))
            Consulta_sql = Replace(Consulta_sql, "#FECREEN#", Format(Dtp_Fecreen.Value, "yyyyMMdd"))

            Dim _Fevecren As String

            If FormatDateTime(Dtp_Fevecren.Value, DateFormat.ShortDate) = #01-01-0001# Or IsNothing(Dtp_Fevecren.Value) Or IsDBNull(Dtp_Fevecren.Value) Then
                If _Global_Row_Configuracion_General.Item("RestringirFechaVencimientoClientes") Then
                    _Fevecren = "'" & Format(FechaDelServidor, "yyyyMMdd") & "'"
                Else
                    _Fevecren = "Null"
                End If
            Else
                _Fevecren = "'" & Format(Dtp_Fevecren.Value, "yyyyMMdd") & "'"
            End If


            Consulta_sql = Replace(Consulta_sql, "'#FEVECREN#'", _Fevecren)

            Consulta_sql = Replace(Consulta_sql, "#CPEN#", UCase(Trim(Txt_Cpen.Text)))

            Consulta_sql = Replace(Consulta_sql, "#NVVPIDEPIE#", Val(Chk_Nvvpidepie.Checked))
            Consulta_sql = Replace(Consulta_sql, "#POPICR#", De_Num_a_Tx_01(Txt_Popicr.Tag, False, 5))

            Consulta_sql = Replace(Consulta_sql, "#BLOQUEADO#", Val(Chk_Bloqueado.Checked))
            Consulta_sql = Replace(Consulta_sql, "#BLOQENCOM#", Val(Chk_Bloqencom.Checked))

            Consulta_sql = Replace(Consulta_sql, "#PREFEN#", Val(Chk_Prefen.Checked))
            Consulta_sql = Replace(Consulta_sql, "#NOTRAEDEUD#", Val(Chk_Notraedeud.Checked))

            Consulta_sql = Replace(Consulta_sql, "#OCCOBLI#", Val(Chk_Occobli.Checked))
            Consulta_sql = Replace(Consulta_sql, "#FEREFAUTO#", Val(Chk_Ferefauto.Checked))

            Consulta_sql = Replace(Consulta_sql, "#MOCTAEN#", CmbxMoneda.SelectedValue)

            Dim _Dia_Cobra As String = Fx_DiaCobra()

            Consulta_sql = Replace(Consulta_sql, "#DIACOBRA#", _Dia_Cobra)

            '--CUENTABCO =  Nro Cta Cte  (20)
            '--KOENDPEN  =  Código del banco (13)
            '--SUENDPEN  =  Plaza o sucursal bancaria (3)
            '--ACTECOBCO =  Código de actividad economica   (10)

            Consulta_sql = Replace(Consulta_sql, "#CUENTABCO#", Txt_Cuentabco.Text)
            Consulta_sql = Replace(Consulta_sql, "#KOENDPEN#", Txt_Koendpen.Text)
            Consulta_sql = Replace(Consulta_sql, "#SUENDPEN#", Txt_Suendpen.Text)
            Consulta_sql = Replace(Consulta_sql, "#ACTECOBCO#", Txt_Actecobco.Text)

            Consulta_sql = Replace(Consulta_sql, "#RUTALUN#", Input_Rutalun.Value)
            Consulta_sql = Replace(Consulta_sql, "#RUTAMAR#", Input_Rutamar.Value)
            Consulta_sql = Replace(Consulta_sql, "#RUTAMIE#", Input_Rutamie.Value)
            Consulta_sql = Replace(Consulta_sql, "#RUTAJUE#", Input_Rutajue.Value)
            Consulta_sql = Replace(Consulta_sql, "#RUTAVIE#", Input_Rutavie.Value)
            Consulta_sql = Replace(Consulta_sql, "#RUTASAB#", Input_Rutasab.Value)
            Consulta_sql = Replace(Consulta_sql, "#RUTADOM#", Input_Rutadom.Value)

            Consulta_sql = Replace(Consulta_sql, "#RECEPELECT#", Val(Chk_Recepelect.Checked))

            Dim _Fecnacen As String

            If FormatDateTime(Dtp_Fecnacen.Value, DateFormat.ShortDate) = #01-01-0001# Or IsNothing(Dtp_Fecnacen.Value) Or IsDBNull(Dtp_Fecnacen.Value) Then
                _Fecnacen = "Null"
            Else
                _Fecnacen = "'" & Format(Dtp_Fecnacen.Value, "yyyyMMdd") & "'"
            End If

            Consulta_sql = Replace(Consulta_sql, "#NACIONEN#", Txt_Nacionen.Text)
            Consulta_sql = Replace(Consulta_sql, "#PROFECEN#", Txt_Profecen.Text)
            Consulta_sql = Replace(Consulta_sql, "#DIRPAREN#", Txt_Dirparen.Text)
            Consulta_sql = Replace(Consulta_sql, "'#FECNACEN#'", _Fecnacen)
            Consulta_sql = Replace(Consulta_sql, "#ESTCIVEN#", Cmb_Estciven.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#SEXOEN#", Cmb_Sexoen.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#RELACIEN#", Cmb_Relacien.SelectedValue)
            Consulta_sql = Replace(Consulta_sql, "#CONYUGEN#", Txt_Conyugen.Text)
            Consulta_sql = Replace(Consulta_sql, "#RUTCONEN#", Txt_Rutconen.Text)
            Consulta_sql = Replace(Consulta_sql, "#RUTSOCEN#", Rutsocen.Text)
            Consulta_sql = Replace(Consulta_sql, "#ANEXEN1#", Txt_Anexen1.Text)
            Consulta_sql = Replace(Consulta_sql, "#ANEXEN2#", Txt_Anexen2.Text)
            Consulta_sql = Replace(Consulta_sql, "#ANEXEN3#", Txt_Anexen3.Text)

            Dim _Reg As Boolean
            '
            _Reg = CBool(_Sql.Fx_Cuenta_Registros("INFORMATION_SCHEMA.COLUMNS",
                                          "COLUMN_NAME = 'CATLEGRET' AND TABLE_NAME = 'MAEEN'"))
            If _Reg Then Consulta_sql += "Update MAEEN Set CATLEGRET=@catlegret WHERE KOEN=@koen AND SUEN=@suen" & vbCrLf


            '
            _Reg = CBool(_Sql.Fx_Cuenta_Registros("INFORMATION_SCHEMA.COLUMNS",
                                          "COLUMN_NAME = 'IMPTORET' AND TABLE_NAME = 'MAEEN'"))
            If _Reg Then Consulta_sql += "Update MAEEN Set IMPTORET=@imptoret WHERE KOEN=@koen AND SUEN=@suen" & vbCrLf


            '
            _Reg = CBool(_Sql.Fx_Cuenta_Registros("INFORMATION_SCHEMA.COLUMNS",
                                          "COLUMN_NAME = 'ENTILIGA' AND TABLE_NAME = 'MAEEN'"))
            If _Reg Then Consulta_sql += "Update MAEEN Set ENTILIGA=@entiliga WHERE KOEN=@koen AND SUEN=@suen" & vbCrLf


            '
            _Reg = CBool(_Sql.Fx_Cuenta_Registros("INFORMATION_SCHEMA.COLUMNS",
                                          "COLUMN_NAME = 'PORCELIGA' AND TABLE_NAME = 'MAEEN'"))
            If _Reg Then Consulta_sql += "Update MAEEN Set PORCELIGA=@porceliga WHERE KOEN=@koen AND SUEN=@suen" & vbCrLf


            '
            _Reg = CBool(_Sql.Fx_Cuenta_Registros("INFORMATION_SCHEMA.COLUMNS",
                                          "COLUMN_NAME = 'ACTECOBCO' AND TABLE_NAME = 'MAEEN'"))
            If _Reg Then Consulta_sql += "Update MAEEN Set ACTECOBCO=@actecobco WHERE KOEN=@koen AND SUEN=@suen" & vbCrLf


            Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
            Comando.Transaction = myTrans
            Comando.ExecuteNonQuery()


            If CrearEntidad Then

                _CreaNuevaEntidad = True

            ElseIf EditarEntidad Then

                If Chk_Bloqueado.Checked <> _BlocDesb_VtayCmp Then
                    Consulta_sql += vbCrLf & vbCrLf & _Sql_BlocDesb_VtayCmp
                End If

                If Chk_Bloqencom.Checked <> _BlocDesb_Compra Then
                    Consulta_sql += vbCrLf & vbCrLf & _Sql_BlocDesb_Compra
                End If

                _Reg = CBool(_Sql.Fx_Cuenta_Registros("INFORMATION_SCHEMA.COLUMNS",
                                          "COLUMN_NAME = 'FEMOEN' AND TABLE_NAME = 'MAEEN'"))
                If _Reg Then Consulta_sql += "Update MAEEN Set FEMOEN = Getdate() WHERE KOEN=@koen AND SUEN=@suen" & vbCrLf

                Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                Comando.Transaction = myTrans
                Comando.ExecuteNonQuery()

            End If

            Consulta_sql = "Delete MAEENCTA Where KOEN = '" & Txt_Koen.Text & "'" & vbCrLf & vbCrLf

            For Each _Fila As DataRow In _Tbl_Maeencta.Rows

                If _Fila.RowState <> DataRowState.Deleted Then

                    Dim _Tipopago = _Fila.Item("TIPOPAGO")
                    Dim _Emisor = _Fila.Item("EMISOR")
                    Dim _Cuenta = _Fila.Item("CUENTA")
                    Dim _Rut = _Fila.Item("RUT")
                    Dim _Norut = _Fila.Item("NORUT")
                    Dim _Bloqueada = CInt(_Fila.Item("BLOQUEADA")) * -1
                    Dim _Sucursal = _Fila.Item("SUCURSAL")

                    If Not String.IsNullOrEmpty(_Koen) Then

                        Consulta_sql += "Insert Into MAEENCTA (KOEN,TIPOPAGO,EMISOR,CUENTA,RUT,NORUT,BLOQUEADA,SUCURSAL) Values " & vbCrLf &
                                        "('" & _Koen & "','" & _Tipopago & "','" & _Emisor & "','" & _Cuenta &
                                        "','" & _Rut & "','" & _Norut & "'," & _Bloqueada & ",'" & _Sucursal & "')" & vbCrLf
                    End If

                End If

            Next

            Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
            Comando.Transaction = myTrans
            Comando.ExecuteNonQuery()

            If _Sql.Fx_Existe_Tabla("MAEENMAIL") Then

                Consulta_sql = "Delete MAEENMAIL Where KOEN = '" & Txt_Koen.Text & "'" & vbCrLf & vbCrLf

                For Each _Fila As DataRow In _Tbl_Maeenmail.Rows

                    Dim _Komail As String = _Fila.Item("KOMAIL")
                    Dim _Name_komail As String = _Fila.Item("NAME_KOMAIL")

                    Dim _Mailto As String = _Fila.Item("MAILTO")
                    Dim _Nameto As String = _Fila.Item("NAMETO")
                    Dim _Mailcc As String = _Fila.Item("MAILCC")
                    Dim _Namecc As String = _Fila.Item("NAMECC")
                    Dim _Mailcc2 As String = _Fila.Item("MAILCC2")
                    Dim _Namecc2 As String = _Fila.Item("NAMECC2")
                    Dim _Mailbcc As String = _Fila.Item("MAILBCC")
                    Dim _Namebcc As String = _Fila.Item("NAMEBCC")
                    Dim _Mailini As Date = _Fila.Item("MAILINI")

                    Consulta_sql += "Insert Into MAEENMAIL (KOEN,KOMAIL,MAILTO,NAMETO,MAILCC,NAMECC,MAILCC2,NAMECC2,MAILBCC,NAMEBCC,MAILINI,SUEN) Values " &
                                    "('" & _Koen & "','" & _Komail & "','" & _Mailto & "','" & _Nameto & "','" & _Mailcc & "','" & _Namecc & "'" &
                                    ",'" & _Mailcc2 & "','" & _Namecc2 & "','" & _Mailbcc & "','" & _Namebcc & "'" &
                                    ",'" & Format(_Mailini, "yyyyMMdd") & "','" & _Suen & "')" & vbCrLf

                Next

                Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                Comando.Transaction = myTrans
                Comando.ExecuteNonQuery()

            End If

            If _Existe_Tbl_Entidades_Bakapp Then

                With Zw_Entidades

                    .CodEntidad = _Koen
                    .CodSucEntidad = _Suen
                    .EmailCompras = Txt_EmailCompras.Text
                    .Libera_NVV = Chk_Libera_NVV.Checked
                    .FacAuto = Chk_FacAuto.Checked
                    .RevFincred = Chk_RevFincred.Checked
                    .MontoMinCompra = Txt_MontoMinCompra.Tag
                    .NoResMtoMinComAsCompraAuto = Chk_NoResMtoMinComAsCompraAuto.Checked
                    .CodHolding = Txt_CodHolding.Tag
                    .CodPagador = Txt_CodPagador.Tag
                    .PreMayMinXHolding = Chk_PreMayMinXHolding.Checked
                    .NoCobrarPallet = Chk_NoCobrarPallet.Checked
                    .ImpNoCobraVta = Chk_ImpNoCobraVta.Checked
                    .ImpNoCobraVtaStr = Txt_ImpNoCobraVtaStr.Tag
                    .EsCiaSeguro = Chk_EsCiaSeguro.Checked
                    .NoCobrarDespachoAuto = Chk_NoCobrarDespachoAuto.Checked

                    If _CreaNuevaEntidad Then

                        Consulta_sql = "Delete " & _Global_BaseBk & "Zw_Entidades Where CodEntidad = '" & _Koen & "' And CodSucEntidad = '" & _Suen & "'"
                        Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                        Comando.Transaction = myTrans
                        Comando.ExecuteNonQuery()

                        Consulta_sql = "Insert Into " & _Global_BaseBk & "Zw_Entidades (CodEntidad,CodSucEntidad,Libera_NVV) Values ('" & _Koen & "','" & _Suen & "',0)"
                        Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                        Comando.Transaction = myTrans
                        Comando.ExecuteNonQuery()

                    End If

                    '.FechaInscripPuntos = NuloPorNro(.FechaInscripPuntos, #01-01-0001#)

                    Consulta_sql = "Update " & _Global_BaseBk & "Zw_Entidades Set " & vbCrLf &
                                   "Libera_NVV = " & Convert.ToInt32(.Libera_NVV) & vbCrLf &
                                   ",FacAuto = " & Convert.ToInt32(.FacAuto) & vbCrLf &
                                   ",RevFincred = " & Convert.ToInt32(.RevFincred) & vbCrLf &
                                   ",EmailCompras = '" & .EmailCompras & "'" & vbCrLf &
                                   ",MontoMinCompra = " & .MontoMinCompra & vbCrLf &
                                   ",NoResMtoMinComAsCompraAuto = " & Convert.ToInt32(.NoResMtoMinComAsCompraAuto) & vbCrLf &
                                   ",CodHolding = '" & .CodHolding & "'" & vbCrLf &
                                   ",PreMayMinXHolding = " & Convert.ToInt32(.PreMayMinXHolding) & vbCrLf &
                                   ",CodPagador = '" & .CodPagador & "'" & vbCrLf &
                                   ",NoCobrarPallet = " & Convert.ToInt32(.NoCobrarPallet) & vbCrLf &
                                   ",ImpNoCobraVta = " & Convert.ToInt32(.ImpNoCobraVta) & vbCrLf &
                                   ",ImpNoCobraVtaStr = '" & .ImpNoCobraVtaStr & "'" & vbCrLf &
                                   ",EsCiaSeguro = " & Convert.ToInt32(.EsCiaSeguro) & vbCrLf &
                                   ",NoCobrarDespachoAuto = " & Convert.ToInt32(.NoCobrarDespachoAuto) & vbCrLf &
                                   "Where CodEntidad = '" & .CodEntidad & "' And CodSucEntidad = '" & .CodSucEntidad & "'"

                    Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                    Comando.Transaction = myTrans
                    Comando.ExecuteNonQuery()

                    If ClientePuntos Then

                        Consulta_sql = "Update " & _Global_BaseBk & "Zw_Entidades Set " & vbCrLf &
                                       "JuntaPuntos = " & Convert.ToInt32(.JuntaPuntos) & vbCrLf &
                                       ",EmailPuntos = '" & .EmailPuntos.Trim & "'" & vbCrLf &
                                       ",CodFuncionario_Enrola = '" & .CodFuncionario_Enrola & "'" & vbCrLf &
                                       "Where CodEntidad = '" & .CodEntidad & "' And CodSucEntidad = '" & .CodSucEntidad & "'"

                        Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
                        Comando.Transaction = myTrans
                        Comando.ExecuteNonQuery()

                    End If

                End With

                _ListCamposModificados_Zw_Entidades = Fx_ObtenerCamposModificados_Zw_Entidades(_Zw_Entidades_Ori, Zw_Entidades)

            End If

            Dim _Tabla As String = _Global_BaseBk & "Zw_Entidades_Asociacion"

            Consulta_sql = "Delete " & _Tabla & vbCrLf &
            "Where CodEntidad = '" & _Koen & "'" & vbCrLf &
            "And CodSucEntidad = '" & _Suen & "'" & vbCrLf &
            "And Para_filtro = 1" & vbCrLf &
            "And Codigo_Nodo In (Select Codigo_Nodo From " & _Global_BaseBk & "Zw_TblArbol_Asociaciones Where Clas_Unica_X_Producto = 1)" & vbCrLf

            For Each _Nodo As Zw_Entidades_Asociacion In _List_Zw_Entidades_Asociacion

                Dim _Codigo_Nodo As String = _Nodo.Codigo_Nodo
                Dim _DescripcionBusqueda As String = _Nodo.DescripcionBusqueda
                Dim _Codigo_Madre As String = _Nodo.Codigo_Madre

                Consulta_sql &= "Insert Into " & _Tabla &
                 " (CodEntidad,CodSucEntidad,Codigo_Nodo,DescripcionBusqueda,Para_filtro,Nodo_origen,Clas_unica,Codigo_Madre)" &
                 " Values ('" & _Koen & "','" & _Suen & "','" &
                 _Codigo_Nodo & "','" & _DescripcionBusqueda & "',1,0,1,'" & _Codigo_Madre & "');" & vbCrLf

            Next

            Comando = New SqlClient.SqlCommand(Consulta_sql, cn2)
            Comando.Transaction = myTrans
            Comando.ExecuteNonQuery()


            myTrans.Commit()
            SQL_ServerClass.Sb_Cerrar_Conexion(cn2)

            If CrearEntidad Then
                Fx_Add_Log_Gestion(FUNCIONARIO, Mod_Modalidad, "", 0, "CreaEntidad", "Codigo: " & Txt_Koen.Text, "", "", Txt_Koen.Text.Trim, Txt_Suen.Text.Trim, False, FUNCIONARIO, False, 0, "")
                Fx_Add_Log_Gestion(FUNCIONARIO, Mod_Modalidad, "", 0, "CreaEntidad", "Sucursal: " & Txt_Suen.Text, "", "", Txt_Koen.Text.Trim, Txt_Suen.Text.Trim, False, FUNCIONARIO, False, 0, "")
                Fx_Add_Log_Gestion(FUNCIONARIO, Mod_Modalidad, "", 0, "CreaEntidad", "Rut: " & Txt_Rten.Text, "", "", Txt_Koen.Text.Trim, Txt_Suen.Text.Trim, False, FUNCIONARIO, False, 0, "")
            Else
                For Each _Log As String In _ListCamposModificados
                    Fx_Add_Log_Gestion(FUNCIONARIO, Mod_Modalidad, "", 0, "ModEntidad", _Log, "", "", Txt_Koen.Text.Trim, Txt_Suen.Text.Trim, False, FUNCIONARIO, False, 0, "")
                Next
                For Each _Log As String In _ListCamposModificados_Zw_Entidades
                    Fx_Add_Log_Gestion(FUNCIONARIO, Mod_Modalidad, "", 0, "ModEntidad", _Log, "", "", Txt_Koen.Text.Trim, Txt_Suen.Text.Trim, False, FUNCIONARIO, False, 0, "")
                Next
            End If

            _Grabar = True
            Me.Close()

        Catch ex As Exception
            myTrans.Rollback()
            MessageBoxEx.Show(ex.Message, "Transaccion desecha", MessageBoxButtons.OK, MessageBoxIcon.Error)
            SQL_ServerClass.Sb_Cerrar_Conexion(cn2)
            _Grabar = False
        End Try

    End Sub


    Private Function Fx_ObtenerCamposModificados_Maeen() As List(Of String)

        Dim _CamposModificados As New List(Of String)

        Dim _Propiedades = GetType(Tablas_Entidades.Maeen).GetProperties()

        For Each _Propiedad In _Propiedades

            Dim _ValorOriginal = _Propiedad.GetValue(Cl_Maeen_Ori)
            Dim _ValorEditado = _Propiedad.GetValue(Cl_Maeen_Edit)

            ' Si la propiedad es de tipo String, aplicar Trim() para eliminar espacios al final
            If TypeOf _ValorOriginal Is String Then
                _ValorOriginal = _ValorOriginal.ToString().Trim()
            End If

            If TypeOf _ValorEditado Is String Then
                _ValorEditado = _ValorEditado.ToString().Trim()
            End If

            ' Si la propiedad es de tipo Date, asignar #1/1/0001 12:00:00 AM# si es Nothing o nulo
            If TypeOf _ValorOriginal Is Date Then
                _ValorOriginal = If(_ValorOriginal Is Nothing, #1/1/0001 12:00:00 AM#, _ValorOriginal)
            End If

            If TypeOf _ValorEditado Is Date Then
                _ValorEditado = If(_ValorEditado Is Nothing, #1/1/0001 12:00:00 AM#, _ValorEditado)
            End If

            ' Si ambos valores son #1/1/0001 12:00:00 AM#, se consideran iguales y no se agregan como modificados
            If TypeOf _ValorOriginal Is Date AndAlso TypeOf _ValorEditado Is Date Then
                If _ValorOriginal = #1/1/0001 12:00:00 AM# AndAlso _ValorEditado = #1/1/0001 12:00:00 AM# Then
                    Continue For
                End If
            End If

            If Not Object.Equals(_ValorOriginal, _ValorEditado) Then
                _CamposModificados.Add($"Campo: {_Propiedad.Name}, Original: {_ValorOriginal}, Modificado: {_ValorEditado}")
            End If
        Next

        Return _CamposModificados
    End Function

    Private Function Fx_Clonar_Zw_Entidades(_Entidad As Zw_Entidades) As Zw_Entidades

        Dim _Copia As New Zw_Entidades

        For Each _Propiedad In GetType(Zw_Entidades).GetProperties()
            _Propiedad.SetValue(_Copia, _Propiedad.GetValue(_Entidad))
        Next

        Return _Copia
    End Function

    Private Function Fx_ObtenerCamposModificados_Zw_Entidades(
    _Original As Zw_Entidades,
    _Editada As Zw_Entidades) As List(Of String)

        Dim _CamposModificados As New List(Of String)

        If _Original Is Nothing OrElse _Editada Is Nothing Then
            Return _CamposModificados
        End If

        For Each _Propiedad In GetType(Zw_Entidades).GetProperties()

            Dim _ValorOriginal = _Propiedad.GetValue(_Original)
            Dim _ValorEditado = _Propiedad.GetValue(_Editada)

            If TypeOf _ValorOriginal Is String Then
                _ValorOriginal = _ValorOriginal.ToString().Trim()
            End If

            If TypeOf _ValorEditado Is String Then
                _ValorEditado = _ValorEditado.ToString().Trim()
            End If

            If Not Object.Equals(_ValorOriginal, _ValorEditado) Then
                _CamposModificados.Add(
                $"Campo: {_Propiedad.Name}, Original: {_ValorOriginal}, Modificado: {_ValorEditado}")
            End If
        Next

        Return _CamposModificados
    End Function
    Function Fx_DiaCobra() As String

        Dim _Diacobra As String

        If Chk_Lunes.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        If Chk_Martes.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        If Chk_Miercoles.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        If Chk_Jueves.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        If Chk_Viernes.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        If Chk_Sabado.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        If Chk_Domingo.Checked Then
            _Diacobra += "X"
        Else
            _Diacobra += " "
        End If

        Return _Diacobra

    End Function

    Sub Sb_Llena_Combos_Con_Arreglos()

        Dim _Arr_Tipo_Entidad(,) As String = {{"", ""},
                                             {"C", "Cliente"},
                                             {"P", "Proveedor"},
                                             {"A", "ambos"}}
        Sb_Llenar_Combos(_Arr_Tipo_Entidad, Cmb_Tiposuc)
        Cmb_Tiposuc.SelectedValue = "A"


        Dim _Arr_Estado_Civil(,) As String = {{"", ""},
                                     {"S", "Soltero"},
                                     {"C", "Casado"},
                                     {"V", "Viudo"},
                                     {"D", "Divorsiado"},
                                     {"O", "Otro"}}
        Sb_Llenar_Combos(_Arr_Estado_Civil, Cmb_Estciven)
        Cmb_Estciven.SelectedValue = ""

        Dim _Arr_Sexo(,) As String = {{"", ""},
                                     {"M", "Masculino"},
                                     {"F", "Femenino"}}
        Sb_Llenar_Combos(_Arr_Sexo, Cmb_Sexoen)
        Cmb_Sexoen.SelectedValue = ""

        Dim _Arr_Relacionado(,) As String = {{"", ""},
                                     {"S", "Si"},
                                     {"N", "No"}}
        Sb_Llenar_Combos(_Arr_Relacionado, Cmb_Relacien)
        Cmb_Relacien.SelectedValue = ""

    End Sub

    Sub Sb_Llena_Combo_Tipo_Pago(_Cmb As DataGridViewComboBoxColumn)

        _Cmb.ValueMember = "Padre"
        _Cmb.DisplayMember = "Hijo"

        Dim dt As New DataTable("Tabla1")
        Dim dr As DataRow
        Dim rs As New DataSet("Ds")

        'creamos las mismas columnas que hay en el dataset
        dt.Columns.Add("Padre", System.Type.[GetType]("System.String"))
        dt.Columns.Add("Hijo", System.Type.[GetType]("System.String"))
        ',,,,,,

        dr = dt.NewRow() : dr("Padre") = "" : dr("Hijo") = "" : dt.Rows.Add(dr)
        dr = dt.NewRow() : dr("Padre") = "CH" : dr("Hijo") = "CHV" : dt.Rows.Add(dr)
        dr = dt.NewRow() : dr("Padre") = "TJ" : dr("Hijo") = "TJV" : dt.Rows.Add(dr)
        dr = dt.NewRow() : dr("Padre") = "LT" : dr("Hijo") = "LTV" : dt.Rows.Add(dr)
        'cerramos el datareader y la conexión
        'añadimos la tabla al dataset
        rs.Tables.Add(dt)

        With _Cmb
            .DataSource = Nothing
            .DataSource = dt
        End With

    End Sub

    Private Sub TxtxRazonSocial_TextChanged(sender As System.Object, e As System.EventArgs) Handles Txt_Nokoen.TextChanged
        Txt_Nokoenamp.Text = Txt_Nokoen.Text
    End Sub

    Private Sub TxtxRut_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs) Handles Txt_Rten.Validating

        Dim _Rut As String

        If EditarEntidad Then

            _Rut = Cl_Maeen_Ori.RTEN.Trim & "-" & RutDigito(Cl_Maeen_Ori.RTEN.Trim) '_RowEntidad.Item("RTEN").ToString.Trim & "-" & RutDigito(_RowEntidad.Item("RTEN").ToString.Trim)

            If _Rut = Txt_Rten.Text Then
                Return
            End If

        End If

        If String.IsNullOrEmpty(Trim(Txt_Rten.Text)) Then
            MessageBoxEx.Show(Me, "El Rut no puede estar vacio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            BtnxGrabar.Enabled = False
            Return
        End If

        Txt_Rten.Text = Replace(Txt_Rten.Text, ".", "")
        Dim Rut(1) As String
        Rut = Split(Txt_Rten.Text, "-")
        Dim Rt = numero_(Rut(0), 8)

        If Not VerificaDigito(Txt_Rten.Text) Then
            MessageBoxEx.Show(Me, "Rut invalido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Txt_Rten.SelectAll()
            Txt_Rten.Focus()
            e.Cancel = True
            BtnxGrabar.Enabled = False
            Return
        Else
            Txt_Rten.Text = Rt & "-" & Rut(1)
            BtnxGrabar.Enabled = True
        End If

        If Rt = Trim(Txt_Koen.Text) Then
            BtnxGrabar.Enabled = True
        Else

            If Not Fx_Tiene_Permiso(Me, "CfEnt005") Then

                MessageBoxEx.Show(Me, "El código de la entidad es distinto al Rut" & vbCrLf &
                                  "Recuerde que los Rut de menos de 10.000.000 debe anteponer un 0 para rellenar",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                If EditarEntidad Then
                    Txt_Rten.Text = _Rut
                Else
                    Txt_Rten.Text = String.Empty
                    BtnxGrabar.Enabled = False
                    Txt_Rten.Focus()
                End If

            End If

        End If

    End Sub

    Private Sub TxtxSucursal_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs) Handles Txt_Suen.Validating


        Dim EncuetraEnt As Integer = _Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "' And SUEN = '" & Txt_Suen.Text & "'")

        If EncuetraEnt > 0 Then

            MessageBoxEx.Show(Me, "Entidad/Sucursal ya existe." & vbCrLf &
                              "Digite otro código de sucursal", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            e.Cancel = True
            Txt_Suen.SelectAll()

            Return

        End If

    End Sub

    Private Sub TxtxRazonSocial_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs) Handles Txt_Nokoen.Validating
        If String.IsNullOrEmpty(Trim(Txt_Nokoen.Text)) Then
            MessageBoxEx.Show("La razón social no puede estar vacía", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            e.Cancel = True
        End If
    End Sub

    Private Sub TxtxDireccion_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs)
        If String.IsNullOrEmpty(Trim(Txt_Dien.Text)) Then
            MessageBoxEx.Show("La dirección no puede estar vacía", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            e.Cancel = True
        End If
    End Sub

    Private Sub TxtxGiro_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs) Handles Txt_Gien.Validating
        If String.IsNullOrEmpty(Trim(Txt_Gien.Text)) Then
            MessageBoxEx.Show("El Giro no puede estar vacío", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            e.Cancel = True
            Return
        End If

        If Len(Trim(Txt_Gien.Text)) < 10 Then
            MessageBoxEx.Show("El Giro es sospechoso", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            e.Cancel = True
        End If

    End Sub

    Private Sub BtnModVendedor_Click(sender As System.Object, e As System.EventArgs) Handles BtnModVendedor.Click

        Cmb_Kofuen.Enabled = Fx_Tiene_Permiso(Me, "CfEnt006",,,,, Txt_Koen.Text, Txt_Suen.Text)
        BtnModVendedor.Enabled = Not Cmb_Kofuen.Enabled

        If Cmb_Kofuen.Enabled Then
            If Fx_Tiene_Permiso(Nothing, "NO00022",, False) Then
                MessageBoxEx.Show(Me, "Solo se mostraran vendedores asosiados a sus Grupos de vendedores", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If

    End Sub

    Private Sub BtnModListas_Click(sender As System.Object, e As System.EventArgs) Handles BtnModListas.Click
        Cmb_Lcen.Enabled = Fx_Tiene_Permiso(Me, "CfEnt008",,,,, Txt_Koen.Text, Txt_Suen.Text)
        Cmb_Lven.Enabled = Cmb_Lcen.Enabled
        BtnModListas.Enabled = Not Cmb_Lcen.Enabled
    End Sub

    Private Sub BtnModCobrador_Click(sender As System.Object, e As System.EventArgs) Handles BtnModCobrador.Click
        Cmb_Cobrador.Enabled = Fx_Tiene_Permiso(Me, "CfEnt007",,,,, Txt_Koen.Text, Txt_Suen.Text)
        BtnModCobrador.Enabled = Not Cmb_Cobrador.Enabled
    End Sub

    Private Sub BtnModCredito_Click(sender As System.Object, e As System.EventArgs) Handles BtnModCredito.Click

        Dim _Enable As Boolean = Fx_Tiene_Permiso(Me, "CfEnt009",,,,, Txt_Koen.Text, Txt_Suen.Text)

        Txt_Crch.Enabled = _Enable
        Txt_Crlt.Enabled = _Enable
        Txt_Crpa.Enabled = _Enable
        Txt_Crsd.Enabled = _Enable
        Txt_Crto.Enabled = _Enable

        Txt_Nuvecre.Enabled = _Enable
        Txt_Dipreve.Enabled = _Enable
        Txt_Diasvenci.Enabled = _Enable
        Txt_Dimoper.Enabled = _Enable

        Chk_Libera_NVV.Enabled = _Enable
        Dtp_Fevecren.Enabled = _Enable

        If _Enable Then

            Txt_Crto.Focus()

            If Btn_CiasCegurosAsociadas.Visible Then

                Dim _Reg As Integer = _Sql.Fx_Cuenta_Registros(_Global_BaseBk & "Zw_Entidad_CiaSeguro",
                                                       $"CodEntidad = '{Txt_Koen.Text}' And CodSucEntidad = '{Txt_Suen.Text}' And Activa = 1")

                If CBool(_Reg) Then
                    Txt_Crto.ReadOnly = True
                    Txt_Crto.ButtonCustom.Visible = True
                    Txt_Crsd.Focus()
                End If

            End If

        End If

    End Sub

    Public Function Fx_Llenar_Entidad(_Koen As String, _Suen As String) As Boolean

        Try

            Dim _Cl_Entidad As New Cl_Entidades

            Cl_Maeen_Ori = _Cl_Entidad.Fx_Llenar_Maeen(_Koen, _Suen)

            If IsNothing(Cl_Maeen_Ori) Then
                MessageBoxEx.Show(Me, "Entidad no existe", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Return False
            End If

            Cl_Maeen_Edit = _Cl_Entidad.Fx_Llenar_Maeen(_Koen, _Suen)

            With Cl_Maeen_Ori

                Txt_Koen.Text = _Koen
                Txt_Suen.Text = _Suen
                TipoSuc = .TIPOSUC

                'Try
                '    Txt_Rten.Text = .RTEN.ToString.Trim & "-" & RutDigito(.RTEN).ToString.Trim
                'Catch ex As Exception
                '    Txt_Rten.Text = .RTEN.ToString.Trim
                'End Try

                Dim _Rut As String = .RTEN.ToString.Trim
                Dim _Rten = _Rut
                Dim _Dv As String

                If _Rut.Contains("-") Then
                    Dim _Rt = Split(_Rut, "-")
                    _Rut = _Rt(0)
                End If
                Try
                    _Dv = RutDigito(_Rut)
                    _Rut = _Rut & "-" & _Dv
                Catch ex As Exception
                    _Rut = _Rten
                End Try

                Txt_Rten.Text = _Rut

                Cmb_Tiposuc.SelectedValue = .TIEN
                Txt_Nokoen.Text = .NOKOEN.Trim
                Txt_Dien.Text = .DIEN.Trim
                Txt_Sien.Text = .SIEN.Trim
                Txt_Gien.Text = .GIEN.Trim
                Txt_Cpostal.Text = .CPOSTAL.Trim
                Txt_Foen.Text = .FOEN.Trim
                Txt_Faen.Text = .FAEN.Trim
                Txt_Email.Text = .EMAIL.Trim

                Try
                    Txt_Emailcomer.Text = .EMAILCOMER.Trim
                Catch ex As Exception
                    Txt_Emailcomer.Text = String.Empty
                    Txt_Emailcomer.Enabled = False
                End Try

                Consulta_sql = "Select Pa.KOPA,Pa.NOKOPA,Ci.KOCI,Ci.NOKOCI,Cm.KOCM,Cm.NOKOCM,
                        Rtrim(Ltrim(Pa.NOKOPA))+' - '+Rtrim(Ltrim(Ci.NOKOCI))+' - '+Rtrim(Ltrim(Cm.NOKOCM)) As Localidad	
                        From TABCM Cm 
                        Inner Join TABCI Ci On Ci.KOPA = Cm.KOPA And Ci.KOCI = Cm.KOCI
                        Inner Join TABPA Pa On Pa.KOPA = Cm.KOPA
                        Where Pa.KOPA = '" & .PAEN & "' And Ci.KOCI = '" & .CIEN & "' And Cm.KOCM = '" & .CMEN & "'"

                Dim _Row_Localidad As DataRow = _Sql.Fx_Get_DataRow(Consulta_sql)

                Dim _NPais As String
                Dim _NCiudad As String
                Dim _NComuna As String

                If Not IsNothing(_Row_Localidad) Then
                    _NPais = _Row_Localidad.Item("NOKOPA").ToString.Trim
                    _NCiudad = _Row_Localidad.Item("NOKOCI").ToString.Trim
                    _NComuna = _Row_Localidad.Item("NOKOCM").ToString.Trim
                End If

                Txt_Comuna.Text = _NComuna & ", " & _NCiudad & " - " & _NPais

                Btn_Buscar_Comuna.Text = "Cambiar comuna..."

                Cmb_Zoen.SelectedValue = .ZOEN.Trim
                Txt_Nokoenamp.Text = .NOKOENAMP.Trim
                Cmb_Kofuen.SelectedValue = .KOFUEN.Trim
                Cmb_Cobrador.SelectedValue = .COBRADOR.Trim

                Dim _Lcen As String = .LCEN.Replace("TABPP", "")
                Dim _Lven As String = .LVEN.Replace("TABPP", "")

                Cmb_Lcen.SelectedValue = Trim(_Lcen)
                Cmb_Lven.SelectedValue = Trim(_Lven)


                Cmb_Ruen.SelectedValue = .RUEN.Trim
                Cmb_Tien.SelectedValue = .TIPOEN.Trim
                Cmb_Actien.SelectedValue = .ACTIEN.Trim
                Cmb_Tamaen.SelectedValue = .TAMAEN.Trim
                Cmb_Transpoen.SelectedValue = .TRANSPOEN.Trim
                TxtxObservacionesDoc.Text = .OBEN.Trim

                Txt_Crto.Tag = .CRTO
                Txt_Crsd.Tag = .CRSD
                Txt_Crch.Tag = .CRCH
                Txt_Crlt.Tag = .CRLT
                Txt_Crpa.Tag = .CRPA

                Txt_Crto.Text = FormatNumber(Txt_Crto.Tag, 0)
                Txt_Crsd.Text = FormatNumber(Txt_Crsd.Tag, 0)
                Txt_Crch.Text = FormatNumber(Txt_Crch.Tag, 0)
                Txt_Crlt.Text = FormatNumber(Txt_Crlt.Tag, 0)
                Txt_Crpa.Text = FormatNumber(Txt_Crpa.Tag, 0)

                Txt_Nuvecre.Tag = .NUVECR
                Txt_Dipreve.Tag = .DIPRVE
                Txt_Diasvenci.Tag = .DIASVENCI
                Txt_Dimoper.Tag = .DIMOPER

                Txt_Nuvecre.Text = FormatNumber(Txt_Nuvecre.Tag, 0)
                Txt_Dipreve.Text = FormatNumber(Txt_Dipreve.Tag, 0)
                Txt_Diasvenci.Text = FormatNumber(Txt_Diasvenci.Tag, 0)
                Txt_Dimoper.Text = FormatNumber(Txt_Dimoper.Tag, 0)

                Dtp_Fecreen.Value = NuloPorNro(.FECREEN, Now.Date)
                Dtp_Fevecren.Value = NuloPorNro(.FEVECREN, #01-01-0001#)

                Txt_Cpen.Text = .CPEN.Trim

                Chk_Bloqueado.Checked = .BLOQUEADO
                Chk_Bloqencom.Checked = .BLOQENCOM
                CmbxMoneda.SelectedValue = .MOCTAEN

                Chk_Recepelect.Checked = .RECEPELECT
                Chk_Ferefauto.Checked = .FEREFAUTO
                Chk_Notraedeud.Checked = .NOTRAEDEUD
                Chk_Prefen.Checked = .PREFEN
                Chk_Occobli.Checked = .OCCOBLI

                Chk_Nvvpidepie.Checked = .NVVPIDEPIE

                Txt_Popicr.Tag = .POPICR
                Txt_Popicr.Text = FormatNumber(Txt_Popicr.Tag, 0)

                '-- DIACOBRA CON EXISTE EN LA TABLA MAEEN

                Dim _DiaCobra As String = .DIACOBRA ' 

                If Mid(_DiaCobra, 1, 1) = "X" Then Chk_Lunes.Checked = True
                If Mid(_DiaCobra, 2, 1) = "X" Then Chk_Martes.Checked = True
                If Mid(_DiaCobra, 3, 1) = "X" Then Chk_Miercoles.Checked = True
                If Mid(_DiaCobra, 4, 1) = "X" Then Chk_Jueves.Checked = True
                If Mid(_DiaCobra, 5, 1) = "X" Then Chk_Viernes.Checked = True
                If Mid(_DiaCobra, 6, 1) = "X" Then Chk_Sabado.Checked = True
                If Mid(_DiaCobra, 7, 1) = "X" Then Chk_Domingo.Checked = True

                Txt_Cuentabco.Text = .CUENTABCO.Trim
                Txt_Koendpen.Text = .KOENDPEN.Trim
                Txt_Suendpen.Text = .SUENDPEN.Trim
                Txt_Actecobco.Text = .ACTECOBCO.Trim

                Txt_Nacionen.Text = .NACIONEN.Trim
                Txt_Profecen.Text = .PROFECEN.Trim
                Txt_Dirparen.Text = .DIRPAREN.Trim
                Dtp_Fecnacen.Value = NuloPorNro(Cl_Maeen_Ori.FECNACEN, #01-01-0001#)
                Cmb_Estciven.SelectedValue = .ESTCIVEN
                Cmb_Sexoen.SelectedValue = .SEXOEN
                Cmb_Relacien.SelectedValue = .RELACIEN
                Txt_Conyugen.Text = .CONYUGEN
                Txt_Rutconen.Text = .RUTCONEN.Trim
                Rutsocen.Text = .RUTSOCEN.Trim
                Txt_Anexen1.Text = .ANEXEN1.Trim
                Txt_Anexen2.Text = .ANEXEN2.Trim
                Txt_Anexen3.Text = .ANEXEN3.Trim

                Input_Rutalun.Value = .RUTALUN
                Input_Rutamar.Value = .RUTAMAR
                Input_Rutamie.Value = .RUTAMIE
                Input_Rutajue.Value = .RUTAJUE
                Input_Rutavie.Value = .RUTAVIE
                Input_Rutasab.Value = .RUTASAB
                Input_Rutadom.Value = .RUTADOM

            End With

            If _Existe_Tbl_Entidades_Bakapp Then

                Zw_Entidades = _Cl_Entidad.Fx_Llenar_Zw_Entidades(_Koen, _Suen)
                _Zw_Entidades_Ori = Fx_Clonar_Zw_Entidades(Zw_Entidades)

                If IsNothing(Zw_Entidades) Then

                    Consulta_sql = "Insert Into " & _Global_BaseBk & "Zw_Entidades (CodEntidad,CodSucEntidad,Libera_NVV) Values ('" & _Koen & "','" & _Suen & "',0)"
                    _Sql.Ej_consulta_IDU(Consulta_sql)

                    Zw_Entidades = _Cl_Entidad.Fx_Llenar_Zw_Entidades(_Koen, _Suen)

                End If

                With Zw_Entidades

                    Chk_Libera_NVV.Checked = .Libera_NVV
                    Chk_FacAuto.Checked = .FacAuto
                    Chk_RevFincred.Checked = .RevFincred

                    If _Sql.Fx_Exite_Campo(_Global_BaseBk & "Zw_Entidades", "EmailCompras") Then
                        Txt_EmailCompras.Text = .EmailCompras
                    Else
                        Label31.Visible = False
                        Txt_EmailCompras.Visible = False
                    End If

                    Txt_MontoMinCompra.Tag = .MontoMinCompra
                    Txt_MontoMinCompra.Text = FormatNumber(Txt_MontoMinCompra.Tag, 0)

                    Chk_NoResMtoMinComAsCompraAuto.Checked = .NoResMtoMinComAsCompraAuto

                    Txt_CodHolding.Tag = .CodHolding
                    Txt_CodHolding.Text = .CodHolding
                    Txt_CodPagador.Tag = .CodPagador
                    Txt_CodPagador.Text = .CodPagador
                    Chk_PreMayMinXHolding.Checked = .PreMayMinXHolding
                    Chk_NoCobrarPallet.Checked = .NoCobrarPallet
                    Chk_ImpNoCobraVta.Checked = .ImpNoCobraVta
                    Txt_ImpNoCobraVtaStr.Tag = .ImpNoCobraVtaStr
                    Chk_EsCiaSeguro.Checked = .EsCiaSeguro
                    Chk_NoCobrarDespachoAuto.Checked = .NoCobrarDespachoAuto

                    If .ImpNoCobraVta Then
                        Txt_ImpNoCobraVtaStr.Text = .ImpNoCobraVtaStr & " - " & _Sql.Fx_Trae_Dato("TABIM", "NOKOIM", "KOIM = '" & Txt_ImpNoCobraVtaStr.Tag & "'")
                    End If

                    Dim _Cl_TablaCaracterizaciones As New Cl_TablaCaractierizaciones
                    Dim _Mensaje As LsValiciones.Mensajes
                    Dim _Zw As Zw_TablaDeCaracterizaciones

                    _Mensaje = _Cl_TablaCaracterizaciones.Fx_Llenar_Zw_TablaDeCaracterizaciones("ENTIDADES_HOLDING", .CodHolding)

                    If _Mensaje.EsCorrecto Then
                        _Zw = _Mensaje.Tag
                        Txt_CodHolding.Text = _Zw.CodigoTabla.Trim & " - " & _Zw.NombreTabla.Trim
                    End If

                    _Mensaje = _Cl_TablaCaracterizaciones.Fx_Llenar_Zw_TablaDeCaracterizaciones("ENTIDADES_PAGADOR", .CodPagador)

                    If _Mensaje.EsCorrecto Then
                        _Zw = _Mensaje.Tag
                        Txt_CodPagador.Text = _Zw.CodigoTabla.Trim & " - " & _Zw.NombreTabla.Trim
                    End If

                End With

            End If


            Consulta_sql = "Select Id,CodEntidad,CodSucEntidad,Codigo_Nodo,DescripcionBusqueda,Para_filtro,Nodo_origen,Clas_unica,Codigo_Madre" & vbCrLf &
                       "From " & _Global_BaseBk & "Zw_Entidades_Asociacion" & vbCrLf &
                       "Where CodEntidad = '" & _Koen & "'" & vbCrLf &
                       "And CodSucEntidad = '" & _Suen & "'" & vbCrLf &
                       "And Para_filtro = 1"

            Dim _TblEntidad As DataTable = _Sql.Fx_Get_DataTable(Consulta_sql)

            For Each _Row As DataRow In _TblEntidad.Rows

                Dim _Asociacion As New Zw_Entidades_Asociacion With {
                .Id = Convert.ToInt32(_Row.Item("Id")),
                .CodEntidad = _Row.Item("CodEntidad").ToString(),
                .CodSucEntidad = _Row.Item("CodSucEntidad").ToString(),
                .Codigo_Nodo = _Row.Item("Codigo_Nodo").ToString(),
                .DescripcionBusqueda = _Row.Item("DescripcionBusqueda").ToString(),
                .Para_filtro = Convert.ToBoolean(_Row.Item("Para_filtro")),
                .Nodo_origen = Convert.ToInt32(_Row.Item("Nodo_origen")),
                .Clas_unica = Convert.ToBoolean(_Row.Item("Clas_unica")),
                .Codigo_Madre = _Row.Item("Codigo_Nodo").ToString()
            }

                _List_Zw_Entidades_Asociacion.Add(_Asociacion)

            Next


            Return True

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Function

    Private Sub BtnCrearContacto_Click(sender As System.Object, e As System.EventArgs)
        Dim Fm As New Frm_Crear_Entidad_Mt_Crear_Contactos
        Fm._CodEntidad = Txt_Koen.Text
        Fm.ShowDialog(Me)
    End Sub

    Sub PresionaEnter(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            SendKeys.Send("{TAB}")
            e.Handled = True
        End If
    End Sub

    Private Sub TxtxCodEntidad_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs) Handles Txt_Koen.Validating

        If String.IsNullOrEmpty(Trim(Txt_Koen.Text)) Then

            If TabControl1.SelectedTabIndex = 0 Then

                MessageBoxEx.Show(Me, "Código de entidad vacio, debe completar datos", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Stop)

            End If

            e.Cancel = True

        End If


        Dim _EncuetraEnt As Integer = _Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "'")

        If CBool(_EncuetraEnt) Then
            If MessageBoxEx.Show(Me, "Esta entidad ya existe en el sistema" & vbCrLf &
                                "¿Desea crear una sucursal para la entidad?",
                                "Validación", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) = Windows.Forms.DialogResult.Yes Then

                Sb_Crear_Sucursal()

            Else
                Txt_Koen.Text = String.Empty
                e.Cancel = True
            End If
        Else
            _Crear_Sucursal = False
        End If

    End Sub

    Public Sub Sb_Crear_Sucursal()

        Dim _TblEnt As DataTable

        'Consulta_sql = "Select * FROM MAEEN" & vbCrLf &
        '               "Where KOEN = '" & Txt_Koen.Text & "'" & vbCrLf &
        '               "Order by TIPOSUC"

        Consulta_sql = $"Select En.*,Pa.NOKOPA,Ci.NOKOCI,Cm.NOKOCM
                        From MAEEN En
                        Left Join TABPA Pa On Pa.KOPA = En.PAEN
                        Left Join TABCI Ci On Ci.KOPA = En.PAEN And Ci.KOCI = En.CIEN
                        Left Join TABCM Cm On Cm.KOPA = En.PAEN And Cm.KOCI = En.CIEN And Cm.KOCM = En.CMEN
                        Where KOEN = '{Txt_Koen.Text}'
                        Order by TIPOSUC"

        _TblEnt = _Sql.Fx_Get_DataTable(Consulta_sql)

        If CBool(_TblEnt.Rows.Count) Then

            Dim _Row_Entidad As DataRow = _TblEnt.Rows(0)

            Dim Rut As String = _Row_Entidad.Item("RTEN").ToString
            Txt_Rten.Text = Trim(Rut) & "-" & RutDigito(Rut)
            Txt_Rten.Enabled = False

            Dim _Carac As String = _Sql.Fx_Trae_Dato("MAEEN", "SUEN", "KOEN = '" & Txt_Koen.Text & "' Order By IDMAEEN Desc").ToString.Trim
            Dim _Digito = 2

            If Not String.IsNullOrEmpty(_Carac) Then
                _Digito = _Carac.Length
            End If

            Dim _Sucursales As Integer = _Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "'")
            Dim _Existe_Suc As Boolean

            Do
                _Sucursales += 1
                Txt_Suen.Text = numero_(_Sucursales, _Digito)
                _Existe_Suc = CBool(_Sql.Fx_Cuenta_Registros("MAEEN", "KOEN = '" & Txt_Koen.Text & "'" & vbCrLf &
                                           "And SUEN = '" & Txt_Suen.Text & "'"))
            Loop While (_Existe_Suc)

            Txt_Nokoen.Text = _Row_Entidad.Item("NOKOEN").ToString.Trim
            Txt_Nokoenamp.Text = _Row_Entidad.Item("NOKOEN").ToString.Trim
            Cmb_Tiposuc.SelectedValue = _Row_Entidad.Item("TIEN").ToString.Trim
            Txt_Gien.Text = _Row_Entidad.Item("GIEN").ToString.Trim

            If MessageBoxEx.Show(Me, "¿Desea cargar todos los datos desde la empresa principal en esta sucursal?",
                                 "Llenar datos", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                Txt_Dien.Text = _Row_Entidad.Item("DIEN").ToString.Trim

                Cl_Maeen_Edit.PAEN = _Row_Entidad.Item("PAEN")
                Cl_Maeen_Edit.CIEN = _Row_Entidad.Item("CIEN")
                Cl_Maeen_Edit.CMEN = _Row_Entidad.Item("CMEN")

                Dim _NPais = _Row_Entidad.Item("NOKOPA")
                Dim _NCiudad = _Row_Entidad.Item("NOKOCI")
                Dim _NComuna = _Row_Entidad.Item("NOKOCM")

                Txt_Comuna.Text = _NComuna.Trim & ", " & _NCiudad.Trim & " - " & _NPais

                Cmb_Actien.SelectedValue = _Row_Entidad.Item("ACTIEN")
                Cmb_Lcen.SelectedValue = Replace(_Row_Entidad.Item("LCEN"), "TABPP", "")
                Cmb_Lven.SelectedValue = Replace(_Row_Entidad.Item("LVEN"), "TABPP", "")
                Cmb_Ruen.SelectedValue = _Row_Entidad.Item("RUEN")
                Cmb_Tamaen.SelectedValue = _Row_Entidad.Item("TAMAEN")
                Cmb_Transpoen.SelectedValue = _Row_Entidad.Item("TRANSPOEN")
                Cmb_Tien.SelectedValue = _Row_Entidad.Item("TIPOEN")

                If Not _Global_Row_Configuracion_General.Item("NoCopiarCreditosSucEnt") Then

                    Txt_Crto.Tag = _Row_Entidad.Item("CRTO")
                    Txt_Crto.Text = _Row_Entidad.Item("CRTO")

                    Txt_Crsd.Tag = _Row_Entidad.Item("CRSD")
                    Txt_Crsd.Text = _Row_Entidad.Item("CRSD")

                    Txt_Crch.Tag = _Row_Entidad.Item("CRCH")
                    Txt_Crch.Text = _Row_Entidad.Item("CRCH")

                    Txt_Crlt.Tag = _Row_Entidad.Item("CRLT")
                    Txt_Crlt.Text = _Row_Entidad.Item("CRLT")

                    Txt_Crpa.Tag = _Row_Entidad.Item("CRPA")
                    Txt_Crpa.Text = _Row_Entidad.Item("CRPA")

                    Txt_Nuvecre.Tag = _Row_Entidad.Item("NUVECR")
                    Txt_Nuvecre.Text = _Row_Entidad.Item("NUVECR")
                    Txt_Dipreve.Tag = _Row_Entidad.Item("DIPRVE")
                    Txt_Dipreve.Text = _Row_Entidad.Item("DIPRVE")
                    Txt_Diasvenci.Tag = _Row_Entidad.Item("DIASVENCI")
                    Txt_Diasvenci.Text = _Row_Entidad.Item("DIASVENCI")
                    Txt_Dimoper.Tag = _Row_Entidad.Item("DIMOPER")
                    Txt_Dimoper.Text = _Row_Entidad.Item("DIMOPER")

                End If

            End If



            Txt_Koen.Enabled = False

            If MessageBoxEx.Show(Me, "¿Confirma el código sugerido para la sucursal?" & vbCrLf & vbCrLf &
                             "Código sugerido: " & Txt_Suen.Text, "Sucursal",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                             MessageBoxDefaultButton.Button1, True) <> DialogResult.Yes Then
                Txt_Suen.Text = String.Empty
                Txt_Suen.Focus()
            Else
                Txt_Dien.Focus()
            End If

            TipoSuc = "S"
            _Crear_Sucursal = True

        Else
            MessageBoxEx.Show(Me, "Alguien elimino la entidad", "Validación",
                      MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Me.Close()
        End If

    End Sub

    Private Sub BtnContactosEntidad_Click(sender As System.Object, e As System.EventArgs) Handles BtnContactosEntidad.Click

        Dim Fm As New Frm_Crear_Entidad_Mt_Lista_contactos(False)
        Fm.Pro_CodEntidad = Txt_Koen.Text
        Fm.Pro_SucEntidad = Txt_Suen.Text
        Fm.ShowDialog(Me)
        Fm.Dispose()

    End Sub

    Private Sub ChkxExigeNVV_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Chk_Nvvpidepie.CheckedChanged
        Txt_Popicr.Enabled = Chk_Nvvpidepie.Checked
    End Sub

    Private Sub BtnEliminarUser_Click(sender As System.Object, e As System.EventArgs) Handles BtnEliminarUser.Click
        If Fx_Eliminar_Entidad(Txt_Koen.Text, Txt_Suen.Text, Me) Then
            Elimnar = True
            Me.Close()
        End If
    End Sub

    Private Sub Btn_ComentariosCtaCte_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ComentariosCtaCte.Click
        Dim Fm As New Frm_Crear_Entidad_Mt_Obs_CtaCte
        Fm.Pro_CodEntidad = Txt_Koen.Text
        Fm.Pro_SucEntidad = Txt_Suen.Text
        Fm.ShowDialog(Me)
    End Sub

    Private Sub Sb_ChkxBloqueadaVyC(sender As System.Object, e As System.EventArgs)

        Dim _Palabra As String
        Dim _BloDes As String

        If Not Chk_Bloqueado.Checked Then
            _Palabra = "Desbloqueo"
            _BloDes = "Bloq.Comp/Vta decía : SI ahora dice : NO, "
        Else
            _Palabra = "Bloqueo"
            _BloDes = "Bloq.Comp/Vta decía : NO ahora dice : SI, "
        End If

        Dim _HoraGrab = Hora_Grab_fx(False)
        Dim _Observacion = String.Empty

        If MessageBoxEx.Show(Me, "¿Desea agregar un comentario con respecto al " & _Palabra & "?", "Comentario",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

            Dim _Aceptar As Boolean = InputBox_Bk(Me, "Ingrese una observación",
                                                 "Observación", _Observacion, True, _Tipo_Mayus_Minus.Mayusculas, 200 - _BloDes.Length)


            If Not String.IsNullOrEmpty(Trim(_Observacion)) Then
                _Observacion = Replace(_Observacion, vbCrLf, " ")
            Else
                _Observacion = String.Empty
            End If
        End If

        ' Concatenar prefijo y observación, eliminar saltos de línea y limitar a 200 caracteres
        _Observacion = _BloDes & _Observacion
        _Observacion = Replace(_Observacion, vbCrLf, " ")
        _Observacion = _Observacion.Trim()

        If _Observacion.Length > 200 Then
            _Observacion = _Observacion.Substring(0, 200)
        End If

        _Sql_BlocDesb_VtayCmp = "Insert Into MAEENOBS (KOEN,SUEN,KOFU,FECHA,HORAGRAB,POSIT) Values " & vbCrLf &
                                "('" & Txt_Koen.Text & "','" & Txt_Suen.Text & "','" & FUNCIONARIO & "','" & Format(FechaDelServidor, "yyyyMMdd") &
                                "'," & _HoraGrab & ",'" & _Observacion & "')"

    End Sub

    Private Sub Sb_ChkxBlocCompras(sender As System.Object, e As System.EventArgs)

        Dim _Palabra As String
        Dim _BloDes As String

        If Not Chk_Bloqencom.Checked Then
            _Palabra = "Desbloqueo"
            _BloDes = "Bloq.Compras decía : SI ahora dice : NO, "
        Else
            _Palabra = "Bloqueo"
            _BloDes = "Bloq.Compras decía : NO ahora dice : SI, "
        End If

        Dim _HoraGrab = Hora_Grab_fx(False)
        Dim _Observacion = String.Empty

        If MessageBoxEx.Show(Me, "¿Desea agregar un comentario con respecto al " & _Palabra & "?", "Comentario",
                             MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then

            _Observacion = InputBox_Bk(Me, "Ingrese una observación",
                                                 "Observación", "", True, _Tipo_Mayus_Minus.Mayusculas)


            If Not String.IsNullOrEmpty(Trim(_Observacion)) Then
                _Observacion = Replace(_Observacion, vbCrLf, " ")
            Else
                _Observacion = String.Empty
            End If

        End If

        _Observacion = _BloDes & _Observacion

        _Sql_BlocDesb_Compra = "Insert Into MAEENOBS (KOEN,SUEN,KOFU,FECHA,HORAGRAB,POSIT) Values " & vbCrLf &
                               "('" & Txt_Koen.Text & "','" & Txt_Suen.Text & "','" & FUNCIONARIO & "','" & Format(FechaDelServidor, "yyyyMMdd") &
                               "'," & _HoraGrab & ",'" & _Observacion & "')"


    End Sub

    Private Sub Btn_TipoEntidad_Click(sender As System.Object, e As System.EventArgs) Handles Btn_TipoEntidad.Click
        If Fx_Tiene_Permiso(Me, "Tbl00015") Then
            Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.Tipoentidad,
                                                                 Frm_Tabla_Caracterizaciones_01_Listado.Accion.Mantencion_Tabla)
            Fm.Text = "TIPO DE ENTIDAD"
            Fm.ShowDialog(Me)
            Fm.Dispose()

            caract_combo(Cmb_Tien)
            Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                           "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'TIPOENTIDA' ORDER BY Padre"
            Cmb_Tien.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        End If
    End Sub

    Private Sub Btn_TamnoEmpresa_Click(sender As System.Object, e As System.EventArgs) Handles Btn_TamnoEmpresa.Click
        If Fx_Tiene_Permiso(Me, "Tbl00013") Then
            Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.Tamanoempr,
                                                                  Frm_Tabla_Caracterizaciones_01_Listado.Accion.Mantencion_Tabla)
            Fm.Text = "TAMAÑO EMPRESA"
            Fm.ShowDialog(Me)
            Fm.Dispose()

            caract_combo(Cmb_Tamaen)
            Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                           "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'TAMA¥OEMPR' ORDER BY Padre"
            Cmb_Tamaen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        End If
    End Sub

    Private Sub Btn_Rubro_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Rubro.Click
        If Fx_Tiene_Permiso(Me, "Tbl00017") Then
            Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.Rubros,
                                                                 Frm_Tabla_Caracterizaciones_01_Listado.Accion.Mantencion_Tabla)
            Fm.Text = "RUBROS"
            Fm.ShowDialog(Me)
            Fm.Dispose()

            caract_combo(Cmb_Ruen)
            Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                           "SELECT KORU AS Padre,NOKORU AS Hijo FROM TABRU ORDER BY Padre"
            Cmb_Ruen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        End If
    End Sub

    Private Sub Btn_ActividadEconomica_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ActividadEconomica.Click
        If Fx_Tiene_Permiso(Me, "Tbl00012") Then
            Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.Actividade,
                                                                 Frm_Tabla_Caracterizaciones_01_Listado.Accion.Mantencion_Tabla)
            Fm.Text = "ACTIVIDAD ECONOMICA"
            Fm.ShowDialog(Me)
            Fm.Dispose()

            caract_combo(Cmb_Actien)
            Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                           "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'ACTIVIDADE' ORDER BY Padre"
            Cmb_Actien.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)


        End If
    End Sub

    Private Sub Btn_Transportista_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Transportista.Click

        If Fx_Tiene_Permiso(Me, "") Then
            Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.Transporte,
                                                                 Frm_Tabla_Caracterizaciones_01_Listado.Accion.Mantencion_Tabla)
            Fm.Text = "TRANSPORTE"
            Fm.ShowDialog(Me)
            Fm.Dispose()

            caract_combo(Cmb_Transpoen)
            Consulta_sql = "SELECT '' AS Padre,'' AS Hijo " & vbCrLf & "Union" & vbCrLf &
                           "SELECT KOCARAC AS Padre,NOKOCARAC AS Hijo FROM TABCARAC WHERE KOTABLA = 'TRANSPORTE' ORDER BY Padre"
            Cmb_Transpoen.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)
        End If
    End Sub

    Private Sub Btn_Asociar_Marcas_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Asociar_Marcas.Click

        Dim Fm As New Frm_ProveedoresVSMarcas
        Fm.TxtCodigo.Text = Txt_Koen.Text
        Fm.Txtdescripcion.Text = Txt_Nokoen.Text

        Fm.ShowDialog(Me)
        Fm.Dispose()

    End Sub

    Private Sub Btn_Anotaciones_a_la_entidad_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Anotaciones_a_la_entidad.Click

        Dim _Idmaeen As Integer = Cl_Maeen_Ori.IDMAEEN ' _RowEntidad.Item("IDMAEEN")

        Dim Fm As New Frm_Anotaciones_Ver_Anotaciones(_Idmaeen, Frm_Anotaciones_Ver_Anotaciones.Tipo_Tabla.MAEEN)
        Fm.ShowDialog(Me)
        Fm.Dispose()

    End Sub

    Private Sub Btn_Agregar_CtaCte_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Agregar_CtaCte.Click

        Dim _Koen = Txt_Koen.Text

        Dim _Emisor = String.Empty
        Dim _Nombre_Emisor = String.Empty
        Dim _Tipopago = String.Empty
        Dim _Sucursal = String.Empty
        Dim _Cuenta = String.Empty
        Dim _Banco = String.Empty

        If Not String.IsNullOrEmpty(_Koen) Then

            Dim _Filtro_Extra_Sql = "And CodigoTabla In ('CHV','TJV','LTV')"

            Dim Fm_Tp As New Frm_Pagos_Seleccion_Tipo_Pago(Frm_Pagos_Seleccion_Tipo_Pago.Enum_Cliente_Proveedor.TIDP_Cli)
            Fm_Tp.Pro_Filtro_Extra_Sql = _Filtro_Extra_Sql
            Fm_Tp.ShowDialog(Me)
            Dim _Tidp_Seleccionado As Boolean = Fm_Tp.Pro_Precio_Tidp_Seleccionado
            Dim _Row_Tidp As DataRow = Fm_Tp.Pro_Row_Tidp
            Fm_Tp.Dispose()

            If _Tidp_Seleccionado Then

                Dim _Tipo_Pago As Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago

                _Tipopago = _Row_Tidp.Item("TIDP")

                If _Tipopago = "CHV" Then _Tipo_Pago = Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago.CH
                If _Tipopago = "TJV" Then _Tipo_Pago = Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago.TJ
                If _Tipopago = "LTV" Then _Tipo_Pago = Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago.LT


                Dim _Aceptar As Boolean
                Dim _Rut, _Norut As String

                Dim Fm_Cta As New Frm_Pagos_Agregar_Cte_Maeencta
                Fm_Cta.Emisor = _Emisor
                Fm_Cta.Nombre_Emisor = _Nombre_Emisor
                Fm_Cta.Sucursal = _Sucursal

                Fm_Cta.Tidpen = _Tipo_Pago
                Fm_Cta.ShowDialog(Me)

                _Aceptar = Fm_Cta.Aceptar
                _Rut = Fm_Cta.Rut
                _Norut = Fm_Cta.Norut
                _Emisor = Fm_Cta.Emisor
                _Sucursal = Fm_Cta.Sucursal
                _Cuenta = Fm_Cta.Cuenta
                _Banco = _Tipopago & " - " & Fm_Cta.Nombre_Emisor

                Fm_Cta.Dispose()

                If _Aceptar Then

                    Dim _NewFila As DataRow = Fx_Nueva_Linea_Cta(_Tbl_Maeencta, _Koen, _Tipopago, _Emisor, _Cuenta, _Rut, _Norut, False, _Sucursal, _Banco)

                    MessageBoxEx.Show(Me, "Registro incorporado correctamente a la lista", "Insertar nueva Cuenta",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Grilla_Cuentas.Rows(Grilla_Cuentas.Rows.Count - 1).DefaultCellStyle.ForeColor = Color.Black
                    Grilla_Cuentas.Rows(Grilla_Cuentas.Rows.Count - 1).DefaultCellStyle.BackColor = Color.LightYellow

                    Lbl_Warning_Ctas.Visible = EditarEntidad
                    Img_Warning_Ctas.Visible = EditarEntidad

                End If

            End If

        End If

    End Sub

#Region "COMBOBOX EN DATAGRIDVIEW"

    Sub Sb_Act_Cta_Banco()

        For Each _Fila As DataGridViewRow In Grilla_Cuentas.Rows
            Dim _TIPOPAGO = Mid(_Fila.Cells("TIPOPAGO").Value, 1, 2)
            _Fila.Cells("_TIPOPAGO").Value = _TIPOPAGO

            Dim _Cmb As New DataGridViewComboBoxCell

            Sb_Llena_Combo_Tipo_Pago_Cell(_Cmb)

            _Cmb.Value = _TIPOPAGO
            Grilla_Cuentas.Item("BANCO", _Fila.Index) = _Cmb


            Dim _Koendp = _Fila.Cells("EMISOR").Value
            Sb_TipoPago(_Fila)
            Grilla_Cuentas.EndEdit()
            Sb_Cell_Banco(_Fila, _Koendp)
        Next

    End Sub

    Sub Sb_Llena_Combo_Tipo_Pago_Cell(_Cmb As DataGridViewComboBoxCell)

        'caract_combo(_Cmb)
        _Cmb.ValueMember = "Padre"
        _Cmb.DisplayMember = "Hijo"

        Dim dt As New DataTable("Tabla1")
        Dim dr As DataRow
        Dim rs As New DataSet("Ds")

        'creamos las mismas columnas que hay en el dataset
        dt.Columns.Add("Padre", System.Type.[GetType]("System.String"))
        dt.Columns.Add("Hijo", System.Type.[GetType]("System.String"))
        ',,,,,,

        dr = dt.NewRow() : dr("Padre") = "" : dr("Hijo") = "" : dt.Rows.Add(dr)
        dr = dt.NewRow() : dr("Padre") = "CH" : dr("Hijo") = "CHV" : dt.Rows.Add(dr)
        dr = dt.NewRow() : dr("Padre") = "TJ" : dr("Hijo") = "TJV" : dt.Rows.Add(dr)
        dr = dt.NewRow() : dr("Padre") = "LT" : dr("Hijo") = "LTV" : dt.Rows.Add(dr)
        'cerramos el datareader y la conexión
        'añadimos la tabla al dataset
        rs.Tables.Add(dt)

        With _Cmb
            .DataSource = Nothing
            .DataSource = dt
        End With

    End Sub

    Sub Sb_Cell_Banco(_Fila As DataGridViewRow, _Koendp As String)

        'Dim _Koendp = Trim(_Fila.Cells("BANCO").Value)
        Dim _Tidepen = _Fila.Cells("_TIPOPAGO").Value
        Dim _TipoPago = _Fila.Cells("_TIPOPAGO").FormattedValue

        Consulta_sql = "Select top 1 * From TABENDP" & vbCrLf &
                       "Where EMPRESA = '" & Mod_Empresa & "' And KOENDP = '" & Trim(_Koendp) & "' And TIDPEN = '" & _Tidepen & "'"
        Dim _Tbl As DataTable = _Sql.Fx_Get_DataTable(Consulta_sql)

        _Fila.Cells("KOEN").Value = Txt_Koen.Text
        _Fila.Cells("EMISOR").Value = _Tbl.Rows(0).Item("KOENDP")
        _Fila.Cells("SUCURSAL").Value = _Tbl.Rows(0).Item("SUENDP")
        _Fila.Cells("TIPOPAGO").Value = _TipoPago

    End Sub

    Private Sub Grilla_Cuentas_CellMouseUp(sender As System.Object, e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles Grilla_Cuentas.CellMouseUp

        Try
            Dim _Cabeza = Grilla_Cuentas.Columns(Grilla_Cuentas.CurrentCell.ColumnIndex).Name

            If _Cabeza = "BLOQUEADO" Then
                Grilla_Cuentas.EndEdit()
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub Grilla_Cuentas_CellValueChanged(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs)
        'Handles Grilla_Cuentas.CellValueChanged
        Dim _Cabeza = Grilla_Cuentas.Columns(Grilla_Cuentas.CurrentCell.ColumnIndex).Name

        If _Cabeza = "_TIPOPAGO" Then

            Dim _Fila As DataGridViewRow = Grilla_Cuentas.Rows(Grilla_Cuentas.CurrentRow.Index)

            Sb_TipoPago(_Fila)

            'End If

        End If
    End Sub

    Private Sub Btn_Cta_Editar_Click(sender As Object, e As EventArgs) Handles Btn_Cta_Editar.Click

        Call Grilla_Cuentas_CellDoubleClick(Nothing, Nothing)

    End Sub

    Private Sub Btn_Agregar_Notif_Click(sender As Object, e As EventArgs) Handles Btn_Agregar_Notif.Click

        Dim _NewFila As DataRow = Fx_Nueva_Linea_Notificacion(_Tbl_Maeenmail, Txt_Koen.Text, "", "", "", "", "", "", "", "", "", "", "", Date.Now)
        Dim _Aceptar As Boolean

        Dim Fm As New Frm_Crear_Entidad_Mt_Noficicaiones(_NewFila)
        Fm.ShowDialog(Me)
        _Aceptar = Fm.Aceptar
        Fm.Dispose()

        If Not _Aceptar Then

            Grilla_Maeenmail.Rows.RemoveAt(Grilla_Maeenmail.RowCount - 1)
            Lbl_Warning_Notif.Visible = EditarEntidad
            Img_Warning_Notif.Visible = EditarEntidad

            If CBool(Grilla_Maeenmail.Rows.Count) Then
                Grilla_Maeenmail.Rows(Grilla_Cuentas.Rows.Count - 1).DefaultCellStyle.ForeColor = Color.Black
                Grilla_Maeenmail.Rows(Grilla_Cuentas.Rows.Count - 1).DefaultCellStyle.BackColor = Color.LightYellow
            End If

        End If

    End Sub

    Private Sub Grilla_Maeenmail_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles Grilla_Maeenmail.CellEnter

        Try

            Dim _Fila As DataGridViewRow = Grilla_Maeenmail.Rows(Grilla_Maeenmail.CurrentRow.Index)

            Dim _Name_komail As String = _Fila.Cells("NAME_KOMAIL").Value

            Lbl_Notificacion.Text = _Name_komail

        Catch ex As Exception
            Lbl_Notificacion.Text = String.Empty
        End Try

    End Sub

    Sub Sb_TipoPago(_Fila As DataGridViewRow)

        Dim _TP = _Fila.Cells("_TIPOPAGO")
        Dim _TipoPago = _Fila.Cells("_TIPOPAGO").Value

        Dim _Cmb_Banco As New DataGridViewComboBoxCell
        '_Cmb_Banco.Name = "BANCO"

        'caract_combo(_Cmb)
        _Cmb_Banco.ValueMember = "Padre"
        _Cmb_Banco.DisplayMember = "Hijo"

        Consulta_sql = "Select KOENDP AS Padre,NOKOENDP as Hijo From TABENDP" & vbCrLf &
                       "Where TIDPEN = '" & _TipoPago & "'"

        _Cmb_Banco.DataSource = _Sql.Fx_Get_DataTable(Consulta_sql)

        Grilla_Cuentas.Item("BANCO", _Fila.Index) = _Cmb_Banco

    End Sub

    Private Sub Grilla_Maeenmail_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grilla_Maeenmail.CellDoubleClick

        Dim _Fila As DataGridViewRow = Grilla_Maeenmail.Rows(Grilla_Maeenmail.CurrentRow.Index)
        Dim _Id = _Fila.Cells("ID").Value

        Dim _NewFila As DataRow '= Fx_Nueva_Linea_Notificacion(_Tbl_Maeenmail, TxtxCodEntidad.Text, "", "", "", "", "", "", "", "", "", "", "", Date.Now)
        Dim _Aceptar As Boolean

        For Each _Row As DataRow In _Tbl_Maeenmail.Rows

            Dim _IdR = _Row.Item("ID")

            If _Id = _IdR Then
                _NewFila = _Row
                Exit For
            End If

        Next

        Dim Fm As New Frm_Crear_Entidad_Mt_Noficicaiones(_NewFila)
        Fm.ShowDialog(Me)
        _Aceptar = Fm.Aceptar
        Fm.Dispose()

        If _Aceptar Then

            Lbl_Warning_Notif.Visible = EditarEntidad
            Img_Warning_Notif.Visible = EditarEntidad

            If CBool(Grilla_Maeenmail.Rows.Count) Then

                Grilla_Maeenmail.Rows(Grilla_Maeenmail.CurrentRow.Index).DefaultCellStyle.ForeColor = Color.Black
                Grilla_Maeenmail.Rows(Grilla_Maeenmail.CurrentRow.Index).DefaultCellStyle.BackColor = Color.LightYellow

            End If

        End If

    End Sub

    Private Sub Btn_Notif_Editar_Click(sender As Object, e As EventArgs) Handles Btn_Notif_Editar.Click

        Call Grilla_Maeenmail_CellDoubleClick(Nothing, Nothing)

    End Sub

    Private Sub Btn_Notif_Eliminar_Click(sender As Object, e As EventArgs) Handles Btn_Notif_Eliminar.Click

        If MessageBoxEx.Show(Me, "¿Confirma la eliminación de la cuenta?", "Eliminar cuenta",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Grilla_Maeenmail.Rows.RemoveAt(Grilla_Maeenmail.RowCount - 1)

            Lbl_Warning_Notif.Visible = EditarEntidad
            Img_Warning_Notif.Visible = EditarEntidad

        End If

    End Sub

    Private Sub Btn_Direcciones_Despachos_Click(sender As Object, e As EventArgs) Handles Btn_Direcciones_Despachos.Click

        Dim Fm As New Frm_Direc_Cli_Lista(Txt_Koen.Text, Txt_Suen.Text)
        Fm.ShowDialog(Me)
        Fm.Dispose()

    End Sub

    Private Sub Btn_Buscar_Comuna_Click(sender As Object, e As EventArgs) Handles Btn_Buscar_Comuna.Click

        Dim Fm As New Frm_PaCiCm_Lista
        Fm.ShowDialog(Me)

        If Not IsNothing(Fm.Row_Localidad) Then

            Cl_Maeen_Edit.PAEN = Fm.Row_Localidad.Item("KOPA")
            Cl_Maeen_Edit.CIEN = Fm.Row_Localidad.Item("KOCI")
            Cl_Maeen_Edit.CMEN = Fm.Row_Localidad.Item("KOCM")

            Dim _NPais = Fm.Row_Localidad.Item("NOKOPA")
            Dim _NCiudad = Fm.Row_Localidad.Item("NOKOCI")
            Dim _NComuna = Fm.Row_Localidad.Item("NOKOCM")

            Txt_Comuna.Text = _NComuna.Trim & ", " & _NCiudad.Trim & " - " & _NPais

        End If

        Fm.Dispose()

    End Sub


#End Region

    Private Sub Grilla_Cuentas_CellDoubleClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Grilla_Cuentas.CellDoubleClick

        Dim _Cabeza = Grilla_Cuentas.Columns(Grilla_Cuentas.CurrentCell.ColumnIndex).Name
        Dim _Fila As DataGridViewRow = Grilla_Cuentas.Rows(Grilla_Cuentas.CurrentRow.Index)

        Dim _Koen = Txt_Koen.Text

        Dim _Tipopago = _Fila.Cells("TIPOPAGO").Value
        Dim _Emisor = _Fila.Cells("EMISOR").Value
        Dim _Sucursal = _Fila.Cells("SUCURSAL").Value
        Dim _Cuenta = _Fila.Cells("CUENTA").Value
        Dim _Banco = _Fila.Cells("BANCO").Value.ToString.Trim
        Dim _Nombre_Emisor = Replace(_Banco, _Tipopago & " - ", "")
        Dim _Rut = _Fila.Cells("RUT").Value
        Dim _Norut = _Fila.Cells("NORUT").Value

        If Not String.IsNullOrEmpty(_Koen) Then

            Dim _Tipo_Pago As Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago

            If _Tipopago = "CHV" Then _Tipo_Pago = Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago.CH
            If _Tipopago = "TJV" Then _Tipo_Pago = Frm_Pagos_Seleccionar_CH_TJ.Enum_Tipo_Pago.TJ

            Dim _Aceptar As Boolean

            Dim Fm_Cta As New Frm_Pagos_Agregar_Cte_Maeencta
            Fm_Cta.Btn_Buscar_Emisor.Enabled = False
            Fm_Cta.Txt_EMDP_Documento.Enabled = False
            Fm_Cta.Txt_SUEMDP_Sucursal.Enabled = False
            Fm_Cta.Emisor = _Emisor
            Fm_Cta.Nombre_Emisor = _Nombre_Emisor
            Fm_Cta.Sucursal = _Sucursal
            Fm_Cta.Cuenta = _Cuenta
            Fm_Cta.Rut = _Rut
            Fm_Cta.Norut = _Norut

            Fm_Cta.Tidpen = _Tipo_Pago
            Fm_Cta.ShowDialog(Me)

            _Aceptar = Fm_Cta.Aceptar
            _Rut = Fm_Cta.Rut
            _Norut = Fm_Cta.Norut
            _Emisor = Fm_Cta.Emisor
            _Sucursal = Fm_Cta.Sucursal
            _Cuenta = Fm_Cta.Cuenta
            _Banco = _Tipopago & " - " & Fm_Cta.Nombre_Emisor

            Fm_Cta.Dispose()

            If _Aceptar Then

                _Fila.Cells("TIPOPAGO").Value = _Tipopago
                _Fila.Cells("EMISOR").Value = _Emisor
                _Fila.Cells("SUCURSAL").Value = _Sucursal
                _Fila.Cells("CUENTA").Value = _Cuenta
                _Fila.Cells("BANCO").Value = _Banco
                _Fila.Cells("RUT").Value = _Rut
                _Fila.Cells("NORUT").Value = _Norut

                _Fila.DefaultCellStyle.ForeColor = Color.Black
                _Fila.DefaultCellStyle.BackColor = Color.LightGreen

                Lbl_Warning_Ctas.Visible = EditarEntidad
                Img_Warning_Ctas.Visible = EditarEntidad

            End If

        End If

    End Sub

    Private Sub Sb_Txt_Nros_Validated(sender As Object, e As EventArgs)
        CType(sender, Controls.TextBoxX).Tag = Val(CType(sender, Controls.TextBoxX).Text)
        CType(sender, Controls.TextBoxX).Text = FormatNumber(CType(sender, Controls.TextBoxX).Tag, 0)
    End Sub

    Private Sub Sb_Txt_Nros_Enter(sender As Object, e As EventArgs)
        CType(sender, Controls.TextBoxX).Text = CType(sender, Controls.TextBoxX).Tag
    End Sub

    Private Sub Chk_Libera_NVV_CheckedChanged(sender As Object, e As EventArgs)

        If Chk_Libera_NVV.Checked Then

            Dim _CRTO As Double = Txt_Crto.Tag
            Dim _CRSD As Double = Txt_Crsd.Tag
            Dim _CRCH As Double = Txt_Crch.Tag
            Dim _CRLT As Double = Txt_Crlt.Tag
            Dim _CRPA As Double = Txt_Crpa.Tag

            Dim _Suma = _CRTO + _CRSD + _CRCH + _CRLT + _CRPA

            If _Suma > 0 Then
                MessageBoxEx.Show(Me, "No puede dejar Libera NVV en [SI] cuando la entidad tiene créditos asociados" & vbCrLf &
                                  "Para poder dejar en [SI] debe dejar todos los créditos en cero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Chk_Libera_NVV.Checked = False
            End If

        End If

    End Sub

    Private Sub Btn_Modificar_FacAuto_Click(sender As Object, e As EventArgs) Handles Btn_Modificar_FacAuto.Click
        Chk_FacAuto.Enabled = Fx_Tiene_Permiso(Me, "CfEnt028")
        Btn_Modificar_FacAuto.Enabled = Not Chk_FacAuto.Enabled
    End Sub

    Private Sub Btn_Modificar_RevCredFincred_Click(sender As Object, e As EventArgs) Handles Btn_Modificar_RevCredFincred.Click
        Chk_RevFincred.Enabled = Fx_Tiene_Permiso(Me, "CfEnt029")
        Btn_Modificar_RevCredFincred.Enabled = Not Chk_RevFincred.Enabled
    End Sub

    Private Sub Btn_ProductosExcluidos_Click(sender As Object, e As EventArgs) Handles Btn_ProductosExcluidos.Click

        Dim Fm As New Frm_Crear_Entidad_Mt_ProdExcluidosCompra(Txt_Koen.Text, Txt_Suen.Text)
        Fm.ShowDialog(Me)
        Fm.Dispose()

    End Sub

    Private Sub Btn_ProdCanMinCompra_Click(sender As Object, e As EventArgs) Handles Btn_ProdCanMinCompra.Click

        Dim Fm As New Frm_Crear_Entidad_Mt_ProdCanMinXProv(Txt_Koen.Text, Txt_Suen.Text)
        Fm.ShowDialog(Me)
        Fm.Dispose()

    End Sub


    Private Sub Btn_Cta_Eliminar_Click(sender As System.Object, e As System.EventArgs) Handles Btn_Cta_Eliminar.Click

        If MessageBoxEx.Show(Me, "¿Confirma la eliminación de la cuenta?", "Eliminar cuenta",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Grilla_Cuentas.Rows.RemoveAt(Grilla_Cuentas.CurrentRow.Index)

            Lbl_Warning_Ctas.Visible = EditarEntidad
            Img_Warning_Ctas.Visible = EditarEntidad

        End If

    End Sub

    Private Sub Sb_Grilla_Cuentas_MouseDown(sender As System.Object, e As System.Windows.Forms.MouseEventArgs)
        If e.Button = Windows.Forms.MouseButtons.Right Then
            With sender
                Dim Hitest As DataGridView.HitTestInfo = .HitTest(e.X, e.Y)
                If Hitest.Type = DataGridViewHitTestType.Cell Then
                    .CurrentCell = .Rows(Hitest.RowIndex).Cells(Hitest.ColumnIndex)

                    ShowContextMenu(Menu_Contextual_02)

                End If
            End With
        End If
    End Sub

    Private Sub Btn_Puntos_Click(sender As Object, e As EventArgs) Handles Btn_Puntos.Click

        Dim _Cl_Puntos As New Cl_Puntos()
        _Cl_Puntos.Zw_PtsVta_Configuracion = _Cl_Puntos.Fx_Llenar_Zw_PtsVta_Configuracion(Mod_Empresa)

        If Not _Cl_Puntos.Zw_PtsVta_Configuracion.Activo Then
            MessageBoxEx.Show(Me, "Sistema de fidelización de clientes inactivo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        ShowContextMenu(Menu_Contextual_04_Puntos)

    End Sub

    Private Sub Btn_VerPuntosCliente_Click(sender As Object, e As EventArgs) Handles Btn_VerPuntosCliente.Click

        Dim Fmptos As New Frm_InformePtosClientes(Txt_Koen.Text, Txt_Suen.Text)
        Fmptos.ShowDialog(Me)
        Fmptos.Dispose()

    End Sub

    Private Sub Btn_EditarConfPuntosCliente_Click(sender As Object, e As EventArgs) Handles Btn_EditarConfPuntosCliente.Click

        With Zw_Entidades

            Dim Fm As New Frm_Crear_Entidad_Mt_Puntos(Txt_Koen.Text, Txt_Suen.Text)
            Fm.Txt_EmailPuntos.Text = .EmailPuntos.Trim
            Fm.Chk_JuntaPuntos.Checked = .JuntaPuntos
            Fm.Dtp_FechaInscripPuntos.Value = NuloPorNro(.FechaInscripPuntos, Now.Date)
            Fm.ShowDialog(Me)

            If Fm.Aceptar Then
                .JuntaPuntos = Fm.Chk_JuntaPuntos.Checked
                .EmailPuntos = Fm.Txt_EmailPuntos.Text.Trim
                .FechaInscripPuntos = Fm.Dtp_FechaInscripPuntos.Value
            End If

            Fm.Dispose()

        End With

    End Sub

    Private Sub Txt_Comuna_KeyDown(sender As Object, e As KeyEventArgs) Handles Txt_Comuna.KeyDown
        If e.KeyValue = Keys.Enter Then
            Call Btn_Buscar_Comuna_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub Txt_CodHolding_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_CodHolding.ButtonCustomClick
        'If String.IsNullOrEmpty(Txt_CodHolding.Tag) Then
        'Call Btn_Mnu_HoldingAgregar_Click(Nothing, Nothing)
        'Else
        ShowContextMenu(Menu_Contextual_Holding)
        'End If
    End Sub

    Private Sub Txt_CodHolding_ButtonCustom2Click(sender As Object, e As EventArgs) Handles Txt_CodHolding.ButtonCustom2Click

        Txt_CodHolding.Text = String.Empty
        Txt_CodHolding.Tag = String.Empty

    End Sub

    Private Sub Txt_CodPagador_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_CodPagador.ButtonCustomClick
        'If String.IsNullOrEmpty(Txt_CodPagador.Tag) Then
        'Call Btn_Mnu_PagadorAgregar_Click(Nothing, Nothing)
        'Else
        ShowContextMenu(Menu_Contextual_Pagador)
        'End If
    End Sub

    Private Sub Txt_CodPagador_ButtonCustom2Click(sender As Object, e As EventArgs) Handles Txt_CodPagador.ButtonCustom2Click

        Txt_CodPagador.Text = String.Empty
        Txt_CodPagador.Tag = String.Empty

    End Sub

    Private Sub Btn_Mnu_HoldingAgregar_Click(sender As Object, e As EventArgs) Handles Btn_Mnu_HoldingAgregar.Click

        Dim _FilaSeleccionada_Zw As New Zw_TablaDeCaracterizaciones
        Dim _Seleccionar As Boolean

        Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.Holding,
                                                             Frm_Tabla_Caracterizaciones_01_Listado.Accion.Seleccionar)
        Fm.Permiso = "CfEnt033"
        Fm.Text = "HOLDING"
        Fm.ShowDialog(Me)
        _Seleccionar = Fm.Pro_Seleccion_Realizada
        _FilaSeleccionada_Zw = Fm.FilaSeleccionada_Zw
        Fm.Dispose()

        If _Seleccionar Then
            Txt_CodHolding.Tag = _FilaSeleccionada_Zw.CodigoTabla
            Txt_CodHolding.Text = _FilaSeleccionada_Zw.CodigoTabla.ToString.Trim & " - " & _FilaSeleccionada_Zw.NombreTabla.ToString.Trim
        End If

    End Sub

    Private Sub Btn_Mnu_PagadorAgregar_Click(sender As Object, e As EventArgs) Handles Btn_Mnu_PagadorAgregar.Click

        Dim _FilaSeleccionada_Zw As New Zw_TablaDeCaracterizaciones
        Dim _Seleccionar As Boolean

        Dim Fm As New Frm_Tabla_Caracterizaciones_01_Listado(Frm_Tabla_Caracterizaciones_01_Listado.Enum_Tablas_Random.PagadorEntidad,
                                                     Frm_Tabla_Caracterizaciones_01_Listado.Accion.Seleccionar)
        Fm.Text = "PAGADOR ENTIDAD"
        Fm.Permiso = "CfEnt034"
        Fm.ShowDialog(Me)
        _Seleccionar = Fm.Pro_Seleccion_Realizada
        _FilaSeleccionada_Zw = Fm.FilaSeleccionada_Zw
        Fm.Dispose()

        If _Seleccionar Then
            Txt_CodPagador.Tag = _FilaSeleccionada_Zw.CodigoTabla
            Txt_CodPagador.Text = _FilaSeleccionada_Zw.CodigoTabla.ToString.Trim & " - " & _FilaSeleccionada_Zw.NombreTabla.ToString.Trim
        End If

    End Sub

    Private Sub Btn_Mnu_HoldingVerEntidades_Click(sender As Object, e As EventArgs) Handles Btn_Mnu_HoldingVerEntidades.Click

        If String.IsNullOrWhiteSpace(Txt_CodHolding.Tag) Then
            MessageBoxEx.Show(Me, "Falta el Holding", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim _Reg As Integer = _Sql.Fx_Cuenta_Registros(_Global_BaseBk & "Zw_Entidades", "CodHolding = '" & Txt_CodHolding.Tag & "'")

        If Not CBool(_Reg) Then
            MessageBoxEx.Show(Me, "No existen entidades asociadas al Holding", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim _Sql_Filtro_Condicion_Extra = "And KOEN+SUEN In " &
                                          "(Select Distinct CodEntidad+CodSucEntidad From " & _Global_BaseBk & "Zw_Entidades " &
                                          "Where CodHolding = '" & Txt_CodHolding.Tag & "')"

        Dim _Filtrar As New Clas_Filtros_Random(Me)
        _Filtrar.Fx_Filtrar(Nothing, Clas_Filtros_Random.Enum_Tabla_Fl._Entidades, _Sql_Filtro_Condicion_Extra, False, False,, False)

    End Sub

    Private Sub Btn_Mnu_PagadorVerEntidades_Click(sender As Object, e As EventArgs) Handles Btn_Mnu_PagadorVerEntidades.Click

        If String.IsNullOrWhiteSpace(Txt_CodPagador.Tag) Then
            MessageBoxEx.Show(Me, "Falta el Pagador", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim _Reg As Integer = _Sql.Fx_Cuenta_Registros(_Global_BaseBk & "Zw_Entidades", "CodPagador = '" & Txt_CodPagador.Tag & "'")

        If Not CBool(_Reg) Then
            MessageBoxEx.Show(Me, "No existen entidades asociadas al Pagador", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim _Sql_Filtro_Condicion_Extra = "And KOEN+SUEN In " &
                                          "(Select Distinct CodEntidad+CodSucEntidad From " & _Global_BaseBk & "Zw_Entidades " &
                                          "Where CodPagador = '" & Txt_CodPagador.Tag & "')"

        Dim _Filtrar As New Clas_Filtros_Random(Me)
        _Filtrar.Fx_Filtrar(Nothing, Clas_Filtros_Random.Enum_Tabla_Fl._Entidades, _Sql_Filtro_Condicion_Extra, False, False,, False)

    End Sub

    Private Sub Btn_Modificar_Holding_Click(sender As Object, e As EventArgs) Handles Btn_Modificar_Holding.Click

        If Not Fx_Tiene_Permiso(Me, "CfEnt032") Then
            Return
        End If

        Lbl_Holding.Enabled = True
        Txt_CodHolding.ButtonCustom2.Enabled = True
        Btn_Mnu_HoldingAgregar.Enabled = True
        Btn_Modificar_Holding.Enabled = False
        Chk_PreMayMinXHolding.Enabled = True

    End Sub

    Private Sub Btn_Modificar_Pagador_Click(sender As Object, e As EventArgs) Handles Btn_Modificar_Pagador.Click

        If Not Fx_Tiene_Permiso(Me, "CfEnt035") Then
            Return
        End If

        Lbl_Pagador.Enabled = True
        Txt_CodPagador.ButtonCustom2.Enabled = True
        Btn_Mnu_PagadorAgregar.Enabled = True
        Btn_Modificar_Pagador.Enabled = False

    End Sub

    Private Sub Txt_ImpNoCobraVtaStr_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_ImpNoCobraVtaStr.ButtonCustomClick

        Dim _Filtrar As New Clas_Filtros_Random(Me)

        _Filtrar.Pro_Nombre_Encabezado_Informe = "IMPUESTOS ESPECIFICOS"

        _Filtrar.Tabla = "TABIM"
        _Filtrar.Campo = "KOIM"
        _Filtrar.Descripcion = "NOKOIM"

        If _Filtrar.Fx_Filtrar(Nothing,
                               Clas_Filtros_Random.Enum_Tabla_Fl._Otra, "",
                               Nothing, False, True) Then

            Dim _Row As DataRow = _Filtrar.Pro_Tbl_Filtro.Rows(0)

            Dim _Codigo As String = _Row.Item("Codigo").ToString.Trim
            Dim _Descripcion As String = _Row.Item("Descripcion").ToString.Trim

            Txt_ImpNoCobraVtaStr.Tag = _Codigo
            Txt_ImpNoCobraVtaStr.Text = _Codigo & " - " & _Descripcion

        End If

    End Sub

    Private Sub Txt_ImpNoCobraVtaStr_ButtonCustom2Click(sender As Object, e As EventArgs) Handles Txt_ImpNoCobraVtaStr.ButtonCustom2Click
        Txt_ImpNoCobraVtaStr.Text = String.Empty
        Txt_ImpNoCobraVtaStr.Tag = String.Empty
    End Sub

    Private Sub Btn_Modificar_RetieneImp_Click(sender As Object, e As EventArgs) Handles Btn_Modificar_RetieneImp.Click

        If Not Fx_Tiene_Permiso(Me, "CfEnt036") Then
            Return
        End If

        Btn_Modificar_RetieneImp.Enabled = False
        Chk_ImpNoCobraVta.Enabled = True
        Txt_ImpNoCobraVtaStr.ButtonCustom.Enabled = True
        Txt_ImpNoCobraVtaStr.ButtonCustom2.Enabled = True

    End Sub

    Private Sub Chk_ImpNoCobraVta_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_ImpNoCobraVta.CheckedChanged
        If Not Chk_ImpNoCobraVta.Checked Then
            Txt_ImpNoCobraVtaStr.Text = String.Empty
            Txt_ImpNoCobraVtaStr.Tag = String.Empty
        End If
    End Sub

    Private Sub Btn_CiasCegurosAsociadas_Click(sender As Object, e As EventArgs) Handles Btn_CiasCegurosAsociadas.Click

        If Not Fx_Tiene_Permiso(Me, "CfEnt038") Then
            Return
        End If

        Dim _MontoCreditoTotal As Double

        Dim Fm As New Frm_Crear_Entidad_Mt_CiasSeguro(Txt_Koen.Text, Txt_Suen.Text, Txt_Crto.Tag)
        Fm.ShowDialog(Me)
        _MontoCreditoTotal = Fm.MontoCreditoTotal
        Fm.Dispose()

        If _MontoCreditoTotal = 0 Then
            Txt_Crto.ButtonCustom.Visible = False
            Txt_Crto.ReadOnly = False
            TabControl1.SelectedTabIndex = 3
            MessageBoxEx.Show(Me, "El crédito total se ha dejado en cero, ahora puede modificarlo manualmente",
                              "Crédito total", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If Txt_Crto.Tag <> _MontoCreditoTotal Then
            Txt_Crto.Tag = _MontoCreditoTotal
            MessageBoxEx.Show(Me, "Se cambio el crédito total", "Crédito total", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call BtnxGrabar_Click(Nothing, Nothing)
            Me.Close()
        End If

    End Sub

    Private Sub Txt_Crto_ButtonCustomClick(sender As Object, e As EventArgs) Handles Txt_Crto.ButtonCustomClick

        MessageBoxEx.Show(Me, "El crédito total se calcula en base a las compañías de seguros asociadas a la entidad" & vbCrLf &
                          "Para modificar el crédito total debe agregar o eliminar compañías de seguros" & vbCrLf &
                          "asociadas a la entidad desde el botón ""Compañias de seguro asociadas a la entidad""",
                          "Crédito total", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Private Sub Btn_ClasificacionesBakpp_Click(sender As Object, e As EventArgs) Handles Btn_ClasificacionesBakpp.Click

        Dim _DialogResult As DialogResult

        Dim Fm As New Frm_Arbol_Lista(True)
        Fm.List_Zw_Entidades_Asociacion = _List_Zw_Entidades_Asociacion
        Fm.CodEntidad = Cl_Maeen_Edit.KOEN
        Fm.CodSucEntidad = Cl_Maeen_Edit.SUEN
        Fm.ModoEntidad = True
        Fm.ModoRadioButton = True
        Fm.ObligaGrabarConSeleccion = True
        'Fm.ModoSeleccion = True
        Fm.ShowDialog(Me)
        _DialogResult = Fm.DialogResult

        If Fm.DialogResult = DialogResult.OK Then
            _List_Zw_Entidades_Asociacion = Fm.List_Zw_Entidades_Asociacion
        End If

        Fm.Dispose()

    End Sub

    Private Sub Btn_Modificar_NoCobrarDespAuto_Click(sender As Object, e As EventArgs) Handles Btn_Modificar_NoCobrarDespAuto.Click
        Chk_NoCobrarDespachoAuto.Enabled = Fx_Tiene_Permiso(Me, "CfEnt040")
        Btn_Modificar_NoCobrarDespAuto.Enabled = Not Chk_NoCobrarDespachoAuto.Enabled
    End Sub

    Private Sub Sb_Grilla_Maennmail_MouseDown(sender As System.Object, e As System.Windows.Forms.MouseEventArgs)
        If e.Button = Windows.Forms.MouseButtons.Right Then
            With sender
                Dim Hitest As DataGridView.HitTestInfo = .HitTest(e.X, e.Y)
                If Hitest.Type = DataGridViewHitTestType.Cell Then
                    .CurrentCell = .Rows(Hitest.RowIndex).Cells(Hitest.ColumnIndex)

                    ShowContextMenu(Menu_Contextual_03)

                End If
            End With
        End If
    End Sub

End Class
