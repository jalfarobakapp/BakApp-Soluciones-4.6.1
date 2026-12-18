<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Demonio_Configuraciones
    Inherits DevComponents.DotNetBar.Metro.MetroForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Demonio_Configuraciones))
        Me.SuperTab = New DevComponents.DotNetBar.SuperTabControl()
        Me.SuperTabControlPanel1 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Chk_CerrarDocEmpresas = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Btn_ConfCorreo_CierreOCC = New DevComponents.DotNetBar.ButtonX()
        Me.TableLayoutPanel9 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_OCC_FDespacho = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_OCC_FEmision = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Btn_ConfCorreo_CierreOCI = New DevComponents.DotNetBar.ButtonX()
        Me.TableLayoutPanel8 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_OCI_FDespacho = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_OCI_FEmision = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Btn_ConfCorreo_CierreNVI = New DevComponents.DotNetBar.ButtonX()
        Me.TableLayoutPanel6 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_NVI_FDespacho = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_NVI_FEmision = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Btn_ConfCorreo_CierreCOV = New DevComponents.DotNetBar.ButtonX()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_COV_FDespacho = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_COV_FEmision = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_DiasOCI = New DevComponents.Editors.IntegerInput()
        Me.Input_DiasOCC = New DevComponents.Editors.IntegerInput()
        Me.Input_DiasNVI = New DevComponents.Editors.IntegerInput()
        Me.Input_DiasCOV = New DevComponents.Editors.IntegerInput()
        Me.Input_DiasNVV = New DevComponents.Editors.IntegerInput()
        Me.Btn_ConfCorreo_CierreNVV = New DevComponents.DotNetBar.ButtonX()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_NVV_FDespacho = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_NVV_FEmision = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line14 = New DevComponents.DotNetBar.Controls.Line()
        Me.Chk_OCCCerrar = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_OCICerrar = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_NVVCerrar = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_NVICerrar = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_COVCerrar = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX19 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX11 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_CierreDoc = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.PictureBox12 = New System.Windows.Forms.PictureBox()
        Me.Sp_CierreDoc = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel4 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Line17 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX21 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_EnvDocSinRecep = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Txt_ParaEnvDocSinRecep = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX27 = New DevComponents.DotNetBar.LabelX()
        Me.Txt_CtaCorreoEnvDocSinRecep = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX26 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_EnvDocSinRecep_GDI = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_EnvDocSinRecep_DiasGDI = New DevComponents.Editors.IntegerInput()
        Me.Chk_EnvDocSinRecep_GTI = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_EnvDocSinRecep_DiasGTI = New DevComponents.Editors.IntegerInput()
        Me.Chk_EnvDocSinRecep_OCC = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_EnvDocSinRecep_DiasOCC = New DevComponents.Editors.IntegerInput()
        Me.Chk_EnvDocSinRecep_OCI = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_EnvDocSinRecep_DiasOCI = New DevComponents.Editors.IntegerInput()
        Me.Chk_EnvDocSinRecep_NVV = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_EnvDocSinRecep_DiasNVV = New DevComponents.Editors.IntegerInput()
        Me.Chk_EnvDocSinRecep_NVI = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_EnvDocSinRecep_DiasNVI = New DevComponents.Editors.IntegerInput()
        Me.Chk_EnvDocSinRecep_COV = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX24 = New DevComponents.DotNetBar.LabelX()
        Me.Input_EnvDocSinRecep_DiasCOV = New DevComponents.Editors.IntegerInput()
        Me.Sp_EnvDocSinRecep = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel3 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX17 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_AsistenteCompras = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.GroupPanel1 = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Grilla_AsistenteCompras = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Btn_AgregarConfAsisCompra = New DevComponents.DotNetBar.ButtonX()
        Me.Sp_AsistenteCompras = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel17 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Txt_NvvAuto_Modalidad = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX25 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX28 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_NVVAuto = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line18 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_NVVAuto = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel18 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX44 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_RecalculoPPP = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line19 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_RecalculoPPP = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel2 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Btn_Rutas_PDF = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Rutas_PDF_Facturas = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Rutas_PDF_Boletas = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Rutas_PDF_Guias = New DevComponents.DotNetBar.ButtonItem()
        Me.LabelX43 = New DevComponents.DotNetBar.LabelX()
        Me.Txt_FacAuto_CodFunFactura = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX41 = New DevComponents.DotNetBar.LabelX()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_FcOrden_Llegada = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_FcOrden_ItemMenosMas = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Input_CantDocFacturanXProceso = New DevComponents.Editors.IntegerInput()
        Me.LabelX40 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX23 = New DevComponents.DotNetBar.LabelX()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_FacAuto_SoloDeSucModalidad = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_FacAuto_CualquierNVV = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Txt_FacAuto_Modalidad = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX20 = New DevComponents.DotNetBar.LabelX()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_FacAuto_Todas = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_FacAuto_Mes = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_FacAuto_Sem = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_FacAuto_Dia = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX22 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX42 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_FacAuto = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line15 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_FacAuto = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel14 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Line12 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX8 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_Wordpress_Stock = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Sp_Wordpress_Stock = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel13 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Line9 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX38 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_Wordpress_Prod = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Sp_Wordpress_Prod = New DevComponents.DotNetBar.SuperTabItem()
        Me.Panel_01 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_ConsStock = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Rdb_Cons_Stock_Mov_Hoy = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Rdb_Cons_Stock_Todos = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX7 = New DevComponents.DotNetBar.LabelX()
        Me.PictureBox6 = New System.Windows.Forms.PictureBox()
        Me.Line11 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_ConsStock = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel16 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX37 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_ListasProgramadas = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line16 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_ListasProgramadas = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel12 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Txt_DirArchivarDoc = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX36 = New DevComponents.DotNetBar.LabelX()
        Me.Line8 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX35 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_ArchivarDoc = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Sp_ArchivarDoc = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel11 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Line7 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX33 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_ImporDTESII = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Sp_ImporDTESII = New DevComponents.DotNetBar.SuperTabItem()
        Me.Panel_02 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Line10 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX10 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_Prestashop_Total = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Sp_Prestashop_Total = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel10 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Line6 = New DevComponents.DotNetBar.Controls.Line()
        Me.LabelX34 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_Prestashop_Order = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Sp_Prestashop_Order = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel8 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX18 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Filtro_Doc_Prestashop = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX29 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_Prestashop_Prod = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line4 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_Prestashop_Prod = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel7 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Txt_ImpSolProdBod = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX12 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_SolProdBod = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line3 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_SolProdBod = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel9 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX30 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX31 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX32 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Filtro_Doc_Picking_X_Usuario = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Filtro_Doc_Picking = New DevComponents.DotNetBar.ButtonX()
        Me.Chk_ColaImpPick = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line5 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_ColaImpPick = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel15 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Chk_ColaImpImprmirTodoNodejarCola = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX13 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX14 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX16 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Filtro_Doc_Impresion_X_Usuario = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Filtro_Doc_Impresion = New DevComponents.DotNetBar.ButtonX()
        Me.Chk_ColaImpDoc = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line13 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_ColaImpDoc = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel5 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.Txt_CorreoMayoristaMinorista = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.LabelX39 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_ActualizarListaMayoristaMinorista = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_EnviarSiempreLosCorreosDTE = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Filtro_Doc_Correo = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX15 = New DevComponents.DotNetBar.LabelX()
        Me.Input_CantCorreo = New DevComponents.Editors.IntegerInput()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_EnvioCorreo = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line2 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_EnvioCorreo = New DevComponents.DotNetBar.SuperTabItem()
        Me.SuperTabControlPanel6 = New DevComponents.DotNetBar.SuperTabControlPanel()
        Me.LabelX9 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.CheckBoxX1 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Line1 = New DevComponents.DotNetBar.Controls.Line()
        Me.Sp_ImpDocumentos = New DevComponents.DotNetBar.SuperTabItem()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Btn_Grabar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Carpeta_Imagenes = New DevComponents.DotNetBar.ButtonItem()
        Me.BtnCambiarDeUsuario = New DevComponents.DotNetBar.ButtonItem()
        Me.Imagenes_16X16 = New System.Windows.Forms.ImageList(Me.components)
        Me.Grupo_Resumen = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_ConfProgramacion = New DevComponents.DotNetBar.ButtonX()
        Me.Txt_Resumen = New DevComponents.DotNetBar.Controls.TextBoxX()
        Me.Chk_Ejecutar_Automaticamente = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_MovDiaAnterior = New DevComponents.DotNetBar.Controls.CheckBoxX()
        CType(Me.SuperTab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTab.SuspendLayout()
        Me.SuperTabControlPanel1.SuspendLayout()
        Me.TableLayoutPanel9.SuspendLayout()
        Me.TableLayoutPanel8.SuspendLayout()
        Me.TableLayoutPanel6.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        CType(Me.Input_DiasOCI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_DiasOCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_DiasNVI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_DiasCOV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_DiasNVV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel4.SuspendLayout()
        CType(Me.PictureBox12, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel4.SuspendLayout()
        CType(Me.Input_EnvDocSinRecep_DiasGDI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_EnvDocSinRecep_DiasGTI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_EnvDocSinRecep_DiasOCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_EnvDocSinRecep_DiasOCI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_EnvDocSinRecep_DiasNVV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_EnvDocSinRecep_DiasNVI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_EnvDocSinRecep_DiasCOV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel3.SuspendLayout()
        Me.GroupPanel1.SuspendLayout()
        CType(Me.Grilla_AsistenteCompras, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel17.SuspendLayout()
        Me.SuperTabControlPanel18.SuspendLayout()
        Me.SuperTabControlPanel2.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        CType(Me.Input_CantDocFacturanXProceso, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        Me.SuperTabControlPanel14.SuspendLayout()
        Me.SuperTabControlPanel13.SuspendLayout()
        Me.Panel_01.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel16.SuspendLayout()
        Me.SuperTabControlPanel12.SuspendLayout()
        Me.SuperTabControlPanel11.SuspendLayout()
        Me.Panel_02.SuspendLayout()
        Me.SuperTabControlPanel10.SuspendLayout()
        Me.SuperTabControlPanel8.SuspendLayout()
        Me.SuperTabControlPanel7.SuspendLayout()
        Me.SuperTabControlPanel9.SuspendLayout()
        Me.SuperTabControlPanel15.SuspendLayout()
        Me.SuperTabControlPanel5.SuspendLayout()
        CType(Me.Input_CantCorreo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuperTabControlPanel6.SuspendLayout()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_Resumen.SuspendLayout()
        Me.SuspendLayout()
        '
        'SuperTab
        '
        Me.SuperTab.BackColor = System.Drawing.Color.White
        '
        '
        '
        '
        '
        '
        Me.SuperTab.ControlBox.CloseBox.Name = ""
        '
        '
        '
        Me.SuperTab.ControlBox.MenuBox.Name = ""
        Me.SuperTab.ControlBox.Name = ""
        Me.SuperTab.ControlBox.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.SuperTab.ControlBox.MenuBox, Me.SuperTab.ControlBox.CloseBox})
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel18)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel15)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel9)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel7)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel8)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel10)
        Me.SuperTab.Controls.Add(Me.Panel_02)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel11)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel3)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel4)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel17)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel5)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel1)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel2)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel14)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel13)
        Me.SuperTab.Controls.Add(Me.Panel_01)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel16)
        Me.SuperTab.Controls.Add(Me.SuperTabControlPanel12)
        Me.SuperTab.ForeColor = System.Drawing.Color.Black
        Me.SuperTab.Location = New System.Drawing.Point(12, 12)
        Me.SuperTab.Name = "SuperTab"
        Me.SuperTab.ReorderTabsEnabled = False
        Me.SuperTab.SelectedTabFont = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.SuperTab.SelectedTabIndex = 0
        Me.SuperTab.Size = New System.Drawing.Size(615, 474)
        Me.SuperTab.TabAlignment = DevComponents.DotNetBar.eTabStripAlignment.Left
        Me.SuperTab.TabFont = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SuperTab.TabHorizontalSpacing = 10
        Me.SuperTab.TabIndex = 125
        Me.SuperTab.Tabs.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Sp_EnvioCorreo, Me.Sp_ColaImpDoc, Me.Sp_ColaImpPick, Me.Sp_SolProdBod, Me.Sp_Prestashop_Prod, Me.Sp_Prestashop_Order, Me.Sp_Prestashop_Total, Me.Sp_ImporDTESII, Me.Sp_ArchivarDoc, Me.Sp_ListasProgramadas, Me.Sp_ConsStock, Me.Sp_Wordpress_Prod, Me.Sp_Wordpress_Stock, Me.Sp_CierreDoc, Me.Sp_FacAuto, Me.Sp_AsistenteCompras, Me.Sp_EnvDocSinRecep, Me.Sp_NVVAuto, Me.Sp_RecalculoPPP})
        Me.SuperTab.TabVerticalSpacing = 3
        Me.SuperTab.Text = "Archivar documentos"
        '
        'SuperTabControlPanel1
        '
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_CerrarDocEmpresas)
        Me.SuperTabControlPanel1.Controls.Add(Me.Btn_ConfCorreo_CierreOCC)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel9)
        Me.SuperTabControlPanel1.Controls.Add(Me.Btn_ConfCorreo_CierreOCI)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel8)
        Me.SuperTabControlPanel1.Controls.Add(Me.Btn_ConfCorreo_CierreNVI)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel6)
        Me.SuperTabControlPanel1.Controls.Add(Me.Btn_ConfCorreo_CierreCOV)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel5)
        Me.SuperTabControlPanel1.Controls.Add(Me.Input_DiasOCI)
        Me.SuperTabControlPanel1.Controls.Add(Me.Input_DiasOCC)
        Me.SuperTabControlPanel1.Controls.Add(Me.Input_DiasNVI)
        Me.SuperTabControlPanel1.Controls.Add(Me.Input_DiasCOV)
        Me.SuperTabControlPanel1.Controls.Add(Me.Input_DiasNVV)
        Me.SuperTabControlPanel1.Controls.Add(Me.Btn_ConfCorreo_CierreNVV)
        Me.SuperTabControlPanel1.Controls.Add(Me.TableLayoutPanel4)
        Me.SuperTabControlPanel1.Controls.Add(Me.Line14)
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_OCCCerrar)
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_OCICerrar)
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_NVVCerrar)
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_NVICerrar)
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_COVCerrar)
        Me.SuperTabControlPanel1.Controls.Add(Me.LabelX19)
        Me.SuperTabControlPanel1.Controls.Add(Me.LabelX11)
        Me.SuperTabControlPanel1.Controls.Add(Me.Chk_CierreDoc)
        Me.SuperTabControlPanel1.Controls.Add(Me.PictureBox12)
        Me.SuperTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel1.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel1.Name = "SuperTabControlPanel1"
        Me.SuperTabControlPanel1.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel1.TabIndex = 0
        Me.SuperTabControlPanel1.TabItem = Me.Sp_CierreDoc
        '
        'Chk_CerrarDocEmpresas
        '
        Me.Chk_CerrarDocEmpresas.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_CerrarDocEmpresas.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_CerrarDocEmpresas.CheckBoxImageChecked = CType(resources.GetObject("Chk_CerrarDocEmpresas.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_CerrarDocEmpresas.FocusCuesEnabled = False
        Me.Chk_CerrarDocEmpresas.ForeColor = System.Drawing.Color.Black
        Me.Chk_CerrarDocEmpresas.Location = New System.Drawing.Point(6, 269)
        Me.Chk_CerrarDocEmpresas.Name = "Chk_CerrarDocEmpresas"
        Me.Chk_CerrarDocEmpresas.Size = New System.Drawing.Size(215, 22)
        Me.Chk_CerrarDocEmpresas.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_CerrarDocEmpresas.TabIndex = 10029
        Me.Chk_CerrarDocEmpresas.Text = "Cerrar documentos de toda la empresa"
        '
        'Btn_ConfCorreo_CierreOCC
        '
        Me.Btn_ConfCorreo_CierreOCC.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ConfCorreo_CierreOCC.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ConfCorreo_CierreOCC.Location = New System.Drawing.Point(313, 224)
        Me.Btn_ConfCorreo_CierreOCC.Name = "Btn_ConfCorreo_CierreOCC"
        Me.Btn_ConfCorreo_CierreOCC.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ConfCorreo_CierreOCC.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ConfCorreo_CierreOCC.TabIndex = 10028
        Me.Btn_ConfCorreo_CierreOCC.Text = "Conf. Correo"
        Me.Btn_ConfCorreo_CierreOCC.Visible = False
        '
        'TableLayoutPanel9
        '
        Me.TableLayoutPanel9.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel9.ColumnCount = 2
        Me.TableLayoutPanel9.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.54976!))
        Me.TableLayoutPanel9.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.45024!))
        Me.TableLayoutPanel9.Controls.Add(Me.Rdb_OCC_FDespacho, 1, 0)
        Me.TableLayoutPanel9.Controls.Add(Me.Rdb_OCC_FEmision, 0, 0)
        Me.TableLayoutPanel9.Location = New System.Drawing.Point(99, 225)
        Me.TableLayoutPanel9.Name = "TableLayoutPanel9"
        Me.TableLayoutPanel9.RowCount = 1
        Me.TableLayoutPanel9.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.Size = New System.Drawing.Size(211, 22)
        Me.TableLayoutPanel9.TabIndex = 10027
        '
        'Rdb_OCC_FDespacho
        '
        Me.Rdb_OCC_FDespacho.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_OCC_FDespacho.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_OCC_FDespacho.CheckBoxImageChecked = CType(resources.GetObject("Rdb_OCC_FDespacho.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_OCC_FDespacho.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_OCC_FDespacho.FocusCuesEnabled = False
        Me.Rdb_OCC_FDespacho.ForeColor = System.Drawing.Color.Black
        Me.Rdb_OCC_FDespacho.Location = New System.Drawing.Point(96, 3)
        Me.Rdb_OCC_FDespacho.Name = "Rdb_OCC_FDespacho"
        Me.Rdb_OCC_FDespacho.Size = New System.Drawing.Size(94, 16)
        Me.Rdb_OCC_FDespacho.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_OCC_FDespacho.TabIndex = 10021
        Me.Rdb_OCC_FDespacho.Text = "Fecha despacho"
        '
        'Rdb_OCC_FEmision
        '
        Me.Rdb_OCC_FEmision.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_OCC_FEmision.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_OCC_FEmision.CheckBoxImageChecked = CType(resources.GetObject("Rdb_OCC_FEmision.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_OCC_FEmision.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_OCC_FEmision.Checked = True
        Me.Rdb_OCC_FEmision.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_OCC_FEmision.CheckValue = "Y"
        Me.Rdb_OCC_FEmision.FocusCuesEnabled = False
        Me.Rdb_OCC_FEmision.ForeColor = System.Drawing.Color.Black
        Me.Rdb_OCC_FEmision.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_OCC_FEmision.Name = "Rdb_OCC_FEmision"
        Me.Rdb_OCC_FEmision.Size = New System.Drawing.Size(87, 16)
        Me.Rdb_OCC_FEmision.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_OCC_FEmision.TabIndex = 10020
        Me.Rdb_OCC_FEmision.Text = "Fecha emisión"
        '
        'Btn_ConfCorreo_CierreOCI
        '
        Me.Btn_ConfCorreo_CierreOCI.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ConfCorreo_CierreOCI.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ConfCorreo_CierreOCI.Location = New System.Drawing.Point(313, 196)
        Me.Btn_ConfCorreo_CierreOCI.Name = "Btn_ConfCorreo_CierreOCI"
        Me.Btn_ConfCorreo_CierreOCI.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ConfCorreo_CierreOCI.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ConfCorreo_CierreOCI.TabIndex = 10026
        Me.Btn_ConfCorreo_CierreOCI.Text = "Conf. Correo"
        Me.Btn_ConfCorreo_CierreOCI.Visible = False
        '
        'TableLayoutPanel8
        '
        Me.TableLayoutPanel8.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel8.ColumnCount = 2
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.54976!))
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.45024!))
        Me.TableLayoutPanel8.Controls.Add(Me.Rdb_OCI_FDespacho, 1, 0)
        Me.TableLayoutPanel8.Controls.Add(Me.Rdb_OCI_FEmision, 0, 0)
        Me.TableLayoutPanel8.Location = New System.Drawing.Point(99, 197)
        Me.TableLayoutPanel8.Name = "TableLayoutPanel8"
        Me.TableLayoutPanel8.RowCount = 1
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel8.Size = New System.Drawing.Size(211, 22)
        Me.TableLayoutPanel8.TabIndex = 10025
        '
        'Rdb_OCI_FDespacho
        '
        Me.Rdb_OCI_FDespacho.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_OCI_FDespacho.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_OCI_FDespacho.CheckBoxImageChecked = CType(resources.GetObject("Rdb_OCI_FDespacho.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_OCI_FDespacho.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_OCI_FDespacho.FocusCuesEnabled = False
        Me.Rdb_OCI_FDespacho.ForeColor = System.Drawing.Color.Black
        Me.Rdb_OCI_FDespacho.Location = New System.Drawing.Point(96, 3)
        Me.Rdb_OCI_FDespacho.Name = "Rdb_OCI_FDespacho"
        Me.Rdb_OCI_FDespacho.Size = New System.Drawing.Size(94, 16)
        Me.Rdb_OCI_FDespacho.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_OCI_FDespacho.TabIndex = 10021
        Me.Rdb_OCI_FDespacho.Text = "Fecha despacho"
        '
        'Rdb_OCI_FEmision
        '
        Me.Rdb_OCI_FEmision.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_OCI_FEmision.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_OCI_FEmision.CheckBoxImageChecked = CType(resources.GetObject("Rdb_OCI_FEmision.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_OCI_FEmision.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_OCI_FEmision.Checked = True
        Me.Rdb_OCI_FEmision.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_OCI_FEmision.CheckValue = "Y"
        Me.Rdb_OCI_FEmision.FocusCuesEnabled = False
        Me.Rdb_OCI_FEmision.ForeColor = System.Drawing.Color.Black
        Me.Rdb_OCI_FEmision.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_OCI_FEmision.Name = "Rdb_OCI_FEmision"
        Me.Rdb_OCI_FEmision.Size = New System.Drawing.Size(87, 16)
        Me.Rdb_OCI_FEmision.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_OCI_FEmision.TabIndex = 10020
        Me.Rdb_OCI_FEmision.Text = "Fecha emisión"
        '
        'Btn_ConfCorreo_CierreNVI
        '
        Me.Btn_ConfCorreo_CierreNVI.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ConfCorreo_CierreNVI.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ConfCorreo_CierreNVI.Location = New System.Drawing.Point(313, 138)
        Me.Btn_ConfCorreo_CierreNVI.Name = "Btn_ConfCorreo_CierreNVI"
        Me.Btn_ConfCorreo_CierreNVI.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ConfCorreo_CierreNVI.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ConfCorreo_CierreNVI.TabIndex = 10024
        Me.Btn_ConfCorreo_CierreNVI.Text = "Conf. Correo"
        Me.Btn_ConfCorreo_CierreNVI.Visible = False
        '
        'TableLayoutPanel6
        '
        Me.TableLayoutPanel6.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel6.ColumnCount = 2
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.54976!))
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.45024!))
        Me.TableLayoutPanel6.Controls.Add(Me.Rdb_NVI_FDespacho, 1, 0)
        Me.TableLayoutPanel6.Controls.Add(Me.Rdb_NVI_FEmision, 0, 0)
        Me.TableLayoutPanel6.Location = New System.Drawing.Point(99, 139)
        Me.TableLayoutPanel6.Name = "TableLayoutPanel6"
        Me.TableLayoutPanel6.RowCount = 1
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.Size = New System.Drawing.Size(211, 22)
        Me.TableLayoutPanel6.TabIndex = 10023
        '
        'Rdb_NVI_FDespacho
        '
        Me.Rdb_NVI_FDespacho.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_NVI_FDespacho.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_NVI_FDespacho.CheckBoxImageChecked = CType(resources.GetObject("Rdb_NVI_FDespacho.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_NVI_FDespacho.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_NVI_FDespacho.FocusCuesEnabled = False
        Me.Rdb_NVI_FDespacho.ForeColor = System.Drawing.Color.Black
        Me.Rdb_NVI_FDespacho.Location = New System.Drawing.Point(96, 3)
        Me.Rdb_NVI_FDespacho.Name = "Rdb_NVI_FDespacho"
        Me.Rdb_NVI_FDespacho.Size = New System.Drawing.Size(94, 16)
        Me.Rdb_NVI_FDespacho.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_NVI_FDespacho.TabIndex = 10021
        Me.Rdb_NVI_FDespacho.Text = "Fecha despacho"
        '
        'Rdb_NVI_FEmision
        '
        Me.Rdb_NVI_FEmision.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_NVI_FEmision.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_NVI_FEmision.CheckBoxImageChecked = CType(resources.GetObject("Rdb_NVI_FEmision.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_NVI_FEmision.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_NVI_FEmision.Checked = True
        Me.Rdb_NVI_FEmision.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_NVI_FEmision.CheckValue = "Y"
        Me.Rdb_NVI_FEmision.FocusCuesEnabled = False
        Me.Rdb_NVI_FEmision.ForeColor = System.Drawing.Color.Black
        Me.Rdb_NVI_FEmision.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_NVI_FEmision.Name = "Rdb_NVI_FEmision"
        Me.Rdb_NVI_FEmision.Size = New System.Drawing.Size(87, 16)
        Me.Rdb_NVI_FEmision.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_NVI_FEmision.TabIndex = 10020
        Me.Rdb_NVI_FEmision.Text = "Fecha emisión"
        '
        'Btn_ConfCorreo_CierreCOV
        '
        Me.Btn_ConfCorreo_CierreCOV.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ConfCorreo_CierreCOV.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ConfCorreo_CierreCOV.Location = New System.Drawing.Point(313, 110)
        Me.Btn_ConfCorreo_CierreCOV.Name = "Btn_ConfCorreo_CierreCOV"
        Me.Btn_ConfCorreo_CierreCOV.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ConfCorreo_CierreCOV.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ConfCorreo_CierreCOV.TabIndex = 10022
        Me.Btn_ConfCorreo_CierreCOV.Text = "Conf. Correo"
        Me.Btn_ConfCorreo_CierreCOV.Visible = False
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel5.ColumnCount = 2
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.54976!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.45024!))
        Me.TableLayoutPanel5.Controls.Add(Me.Rdb_COV_FDespacho, 1, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.Rdb_COV_FEmision, 0, 0)
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(99, 110)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 1
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(211, 22)
        Me.TableLayoutPanel5.TabIndex = 10021
        '
        'Rdb_COV_FDespacho
        '
        Me.Rdb_COV_FDespacho.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_COV_FDespacho.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_COV_FDespacho.CheckBoxImageChecked = CType(resources.GetObject("Rdb_COV_FDespacho.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_COV_FDespacho.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_COV_FDespacho.FocusCuesEnabled = False
        Me.Rdb_COV_FDespacho.ForeColor = System.Drawing.Color.Black
        Me.Rdb_COV_FDespacho.Location = New System.Drawing.Point(96, 3)
        Me.Rdb_COV_FDespacho.Name = "Rdb_COV_FDespacho"
        Me.Rdb_COV_FDespacho.Size = New System.Drawing.Size(94, 16)
        Me.Rdb_COV_FDespacho.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_COV_FDespacho.TabIndex = 10021
        Me.Rdb_COV_FDespacho.Text = "Fecha despacho"
        '
        'Rdb_COV_FEmision
        '
        Me.Rdb_COV_FEmision.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_COV_FEmision.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_COV_FEmision.CheckBoxImageChecked = CType(resources.GetObject("Rdb_COV_FEmision.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_COV_FEmision.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_COV_FEmision.Checked = True
        Me.Rdb_COV_FEmision.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_COV_FEmision.CheckValue = "Y"
        Me.Rdb_COV_FEmision.FocusCuesEnabled = False
        Me.Rdb_COV_FEmision.ForeColor = System.Drawing.Color.Black
        Me.Rdb_COV_FEmision.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_COV_FEmision.Name = "Rdb_COV_FEmision"
        Me.Rdb_COV_FEmision.Size = New System.Drawing.Size(87, 16)
        Me.Rdb_COV_FEmision.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_COV_FEmision.TabIndex = 10020
        Me.Rdb_COV_FEmision.Text = "Fecha emisión"
        '
        'Input_DiasOCI
        '
        Me.Input_DiasOCI.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_DiasOCI.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_DiasOCI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_DiasOCI.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_DiasOCI.ForeColor = System.Drawing.Color.Black
        Me.Input_DiasOCI.Location = New System.Drawing.Point(55, 197)
        Me.Input_DiasOCI.MaxValue = 30
        Me.Input_DiasOCI.MinValue = 1
        Me.Input_DiasOCI.Name = "Input_DiasOCI"
        Me.Input_DiasOCI.ShowUpDown = True
        Me.Input_DiasOCI.Size = New System.Drawing.Size(38, 22)
        Me.Input_DiasOCI.TabIndex = 182
        Me.Input_DiasOCI.Value = 1
        '
        'Input_DiasOCC
        '
        Me.Input_DiasOCC.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_DiasOCC.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_DiasOCC.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_DiasOCC.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_DiasOCC.ForeColor = System.Drawing.Color.Black
        Me.Input_DiasOCC.Location = New System.Drawing.Point(55, 225)
        Me.Input_DiasOCC.MaxValue = 30
        Me.Input_DiasOCC.MinValue = 1
        Me.Input_DiasOCC.Name = "Input_DiasOCC"
        Me.Input_DiasOCC.ShowUpDown = True
        Me.Input_DiasOCC.Size = New System.Drawing.Size(38, 22)
        Me.Input_DiasOCC.TabIndex = 184
        Me.Input_DiasOCC.Value = 1
        '
        'Input_DiasNVI
        '
        Me.Input_DiasNVI.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_DiasNVI.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_DiasNVI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_DiasNVI.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_DiasNVI.ForeColor = System.Drawing.Color.Black
        Me.Input_DiasNVI.Location = New System.Drawing.Point(55, 141)
        Me.Input_DiasNVI.MaxValue = 30
        Me.Input_DiasNVI.MinValue = 1
        Me.Input_DiasNVI.Name = "Input_DiasNVI"
        Me.Input_DiasNVI.ShowUpDown = True
        Me.Input_DiasNVI.Size = New System.Drawing.Size(38, 22)
        Me.Input_DiasNVI.TabIndex = 178
        Me.Input_DiasNVI.Value = 1
        '
        'Input_DiasCOV
        '
        Me.Input_DiasCOV.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_DiasCOV.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_DiasCOV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_DiasCOV.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_DiasCOV.ForeColor = System.Drawing.Color.Black
        Me.Input_DiasCOV.Location = New System.Drawing.Point(55, 111)
        Me.Input_DiasCOV.MaxValue = 30
        Me.Input_DiasCOV.MinValue = 1
        Me.Input_DiasCOV.Name = "Input_DiasCOV"
        Me.Input_DiasCOV.ShowUpDown = True
        Me.Input_DiasCOV.Size = New System.Drawing.Size(38, 22)
        Me.Input_DiasCOV.TabIndex = 175
        Me.Input_DiasCOV.Value = 1
        '
        'Input_DiasNVV
        '
        Me.Input_DiasNVV.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_DiasNVV.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_DiasNVV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_DiasNVV.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_DiasNVV.ForeColor = System.Drawing.Color.Black
        Me.Input_DiasNVV.Location = New System.Drawing.Point(55, 169)
        Me.Input_DiasNVV.MaxValue = 30
        Me.Input_DiasNVV.MinValue = 1
        Me.Input_DiasNVV.Name = "Input_DiasNVV"
        Me.Input_DiasNVV.ShowUpDown = True
        Me.Input_DiasNVV.Size = New System.Drawing.Size(38, 22)
        Me.Input_DiasNVV.TabIndex = 180
        Me.Input_DiasNVV.Value = 1
        '
        'Btn_ConfCorreo_CierreNVV
        '
        Me.Btn_ConfCorreo_CierreNVV.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ConfCorreo_CierreNVV.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ConfCorreo_CierreNVV.Location = New System.Drawing.Point(313, 168)
        Me.Btn_ConfCorreo_CierreNVV.Name = "Btn_ConfCorreo_CierreNVV"
        Me.Btn_ConfCorreo_CierreNVV.Size = New System.Drawing.Size(84, 23)
        Me.Btn_ConfCorreo_CierreNVV.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ConfCorreo_CierreNVV.TabIndex = 10020
        Me.Btn_ConfCorreo_CierreNVV.Text = "Conf. Correo"
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel4.ColumnCount = 2
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.54976!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.45024!))
        Me.TableLayoutPanel4.Controls.Add(Me.Rdb_NVV_FDespacho, 1, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.Rdb_NVV_FEmision, 0, 0)
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(99, 169)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(211, 22)
        Me.TableLayoutPanel4.TabIndex = 10019
        '
        'Rdb_NVV_FDespacho
        '
        Me.Rdb_NVV_FDespacho.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_NVV_FDespacho.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_NVV_FDespacho.CheckBoxImageChecked = CType(resources.GetObject("Rdb_NVV_FDespacho.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_NVV_FDespacho.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_NVV_FDespacho.FocusCuesEnabled = False
        Me.Rdb_NVV_FDespacho.ForeColor = System.Drawing.Color.Black
        Me.Rdb_NVV_FDespacho.Location = New System.Drawing.Point(96, 3)
        Me.Rdb_NVV_FDespacho.Name = "Rdb_NVV_FDespacho"
        Me.Rdb_NVV_FDespacho.Size = New System.Drawing.Size(94, 16)
        Me.Rdb_NVV_FDespacho.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_NVV_FDespacho.TabIndex = 10021
        Me.Rdb_NVV_FDespacho.Text = "Fecha despacho"
        '
        'Rdb_NVV_FEmision
        '
        Me.Rdb_NVV_FEmision.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_NVV_FEmision.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_NVV_FEmision.CheckBoxImageChecked = CType(resources.GetObject("Rdb_NVV_FEmision.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_NVV_FEmision.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_NVV_FEmision.Checked = True
        Me.Rdb_NVV_FEmision.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_NVV_FEmision.CheckValue = "Y"
        Me.Rdb_NVV_FEmision.FocusCuesEnabled = False
        Me.Rdb_NVV_FEmision.ForeColor = System.Drawing.Color.Black
        Me.Rdb_NVV_FEmision.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_NVV_FEmision.Name = "Rdb_NVV_FEmision"
        Me.Rdb_NVV_FEmision.Size = New System.Drawing.Size(87, 16)
        Me.Rdb_NVV_FEmision.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_NVV_FEmision.TabIndex = 10020
        Me.Rdb_NVV_FEmision.Text = "Fecha emisión"
        '
        'Line14
        '
        Me.Line14.BackColor = System.Drawing.Color.Transparent
        Me.Line14.ForeColor = System.Drawing.Color.Black
        Me.Line14.Location = New System.Drawing.Point(3, 61)
        Me.Line14.Name = "Line14"
        Me.Line14.Size = New System.Drawing.Size(426, 23)
        Me.Line14.TabIndex = 186
        Me.Line14.Text = "Line14"
        '
        'Chk_OCCCerrar
        '
        Me.Chk_OCCCerrar.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_OCCCerrar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_OCCCerrar.CheckBoxImageChecked = CType(resources.GetObject("Chk_OCCCerrar.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_OCCCerrar.FocusCuesEnabled = False
        Me.Chk_OCCCerrar.ForeColor = System.Drawing.Color.Black
        Me.Chk_OCCCerrar.Location = New System.Drawing.Point(6, 225)
        Me.Chk_OCCCerrar.Name = "Chk_OCCCerrar"
        Me.Chk_OCCCerrar.Size = New System.Drawing.Size(51, 22)
        Me.Chk_OCCCerrar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_OCCCerrar.TabIndex = 185
        Me.Chk_OCCCerrar.Text = "OCC"
        '
        'Chk_OCICerrar
        '
        Me.Chk_OCICerrar.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_OCICerrar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_OCICerrar.CheckBoxImageChecked = CType(resources.GetObject("Chk_OCICerrar.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_OCICerrar.FocusCuesEnabled = False
        Me.Chk_OCICerrar.ForeColor = System.Drawing.Color.Black
        Me.Chk_OCICerrar.Location = New System.Drawing.Point(6, 197)
        Me.Chk_OCICerrar.Name = "Chk_OCICerrar"
        Me.Chk_OCICerrar.Size = New System.Drawing.Size(37, 22)
        Me.Chk_OCICerrar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_OCICerrar.TabIndex = 183
        Me.Chk_OCICerrar.Text = "OCI"
        '
        'Chk_NVVCerrar
        '
        Me.Chk_NVVCerrar.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_NVVCerrar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_NVVCerrar.CheckBoxImageChecked = CType(resources.GetObject("Chk_NVVCerrar.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_NVVCerrar.FocusCuesEnabled = False
        Me.Chk_NVVCerrar.ForeColor = System.Drawing.Color.Black
        Me.Chk_NVVCerrar.Location = New System.Drawing.Point(6, 168)
        Me.Chk_NVVCerrar.Name = "Chk_NVVCerrar"
        Me.Chk_NVVCerrar.Size = New System.Drawing.Size(51, 23)
        Me.Chk_NVVCerrar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_NVVCerrar.TabIndex = 181
        Me.Chk_NVVCerrar.Text = "NVV"
        '
        'Chk_NVICerrar
        '
        Me.Chk_NVICerrar.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_NVICerrar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_NVICerrar.CheckBoxImageChecked = CType(resources.GetObject("Chk_NVICerrar.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_NVICerrar.FocusCuesEnabled = False
        Me.Chk_NVICerrar.ForeColor = System.Drawing.Color.Black
        Me.Chk_NVICerrar.Location = New System.Drawing.Point(6, 139)
        Me.Chk_NVICerrar.Name = "Chk_NVICerrar"
        Me.Chk_NVICerrar.Size = New System.Drawing.Size(51, 23)
        Me.Chk_NVICerrar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_NVICerrar.TabIndex = 179
        Me.Chk_NVICerrar.Text = "NVI"
        '
        'Chk_COVCerrar
        '
        Me.Chk_COVCerrar.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_COVCerrar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_COVCerrar.CheckBoxImageChecked = CType(resources.GetObject("Chk_COVCerrar.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_COVCerrar.FocusCuesEnabled = False
        Me.Chk_COVCerrar.ForeColor = System.Drawing.Color.Black
        Me.Chk_COVCerrar.Location = New System.Drawing.Point(6, 110)
        Me.Chk_COVCerrar.Name = "Chk_COVCerrar"
        Me.Chk_COVCerrar.Size = New System.Drawing.Size(51, 23)
        Me.Chk_COVCerrar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_COVCerrar.TabIndex = 177
        Me.Chk_COVCerrar.Text = "COV"
        '
        'LabelX19
        '
        Me.LabelX19.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX19.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX19.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX19.ForeColor = System.Drawing.Color.Black
        Me.LabelX19.Location = New System.Drawing.Point(55, 82)
        Me.LabelX19.Name = "LabelX19"
        Me.LabelX19.Size = New System.Drawing.Size(324, 23)
        Me.LabelX19.TabIndex = 176
        Me.LabelX19.Text = "Días hasta el cierre automático despues de la fecha indicada"
        '
        'LabelX11
        '
        Me.LabelX11.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX11.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX11.ForeColor = System.Drawing.Color.Black
        Me.LabelX11.Location = New System.Drawing.Point(0, 0)
        Me.LabelX11.Name = "LabelX11"
        Me.LabelX11.Size = New System.Drawing.Size(410, 19)
        Me.LabelX11.TabIndex = 174
        Me.LabelX11.Text = "CIERRE DE DOCUMENTOS"
        '
        'Chk_CierreDoc
        '
        Me.Chk_CierreDoc.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_CierreDoc.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_CierreDoc.FocusCuesEnabled = False
        Me.Chk_CierreDoc.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_CierreDoc.ForeColor = System.Drawing.Color.Black
        Me.Chk_CierreDoc.Location = New System.Drawing.Point(3, 25)
        Me.Chk_CierreDoc.Name = "Chk_CierreDoc"
        Me.Chk_CierreDoc.Size = New System.Drawing.Size(273, 19)
        Me.Chk_CierreDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_CierreDoc.TabIndex = 172
        Me.Chk_CierreDoc.Tag = "11"
        Me.Chk_CierreDoc.Text = "Habilitado"
        '
        'PictureBox12
        '
        Me.PictureBox12.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox12.ForeColor = System.Drawing.Color.Black
        Me.PictureBox12.Image = CType(resources.GetObject("PictureBox12.Image"), System.Drawing.Image)
        Me.PictureBox12.Location = New System.Drawing.Point(512, 14)
        Me.PictureBox12.Name = "PictureBox12"
        Me.PictureBox12.Size = New System.Drawing.Size(19, 14)
        Me.PictureBox12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox12.TabIndex = 125
        Me.PictureBox12.TabStop = False
        '
        'Sp_CierreDoc
        '
        Me.Sp_CierreDoc.AttachedControl = Me.SuperTabControlPanel1
        Me.Sp_CierreDoc.GlobalItem = False
        Me.Sp_CierreDoc.Name = "Sp_CierreDoc"
        Me.Sp_CierreDoc.Tag = "11"
        Me.Sp_CierreDoc.Text = "Cierre Documentos"
        '
        'SuperTabControlPanel4
        '
        Me.SuperTabControlPanel4.Controls.Add(Me.Line17)
        Me.SuperTabControlPanel4.Controls.Add(Me.LabelX21)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep)
        Me.SuperTabControlPanel4.Controls.Add(Me.Txt_ParaEnvDocSinRecep)
        Me.SuperTabControlPanel4.Controls.Add(Me.LabelX27)
        Me.SuperTabControlPanel4.Controls.Add(Me.Txt_CtaCorreoEnvDocSinRecep)
        Me.SuperTabControlPanel4.Controls.Add(Me.LabelX26)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_GDI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasGDI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_GTI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasGTI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_OCC)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasOCC)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_OCI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasOCI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_NVV)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasNVV)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_NVI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasNVI)
        Me.SuperTabControlPanel4.Controls.Add(Me.Chk_EnvDocSinRecep_COV)
        Me.SuperTabControlPanel4.Controls.Add(Me.LabelX24)
        Me.SuperTabControlPanel4.Controls.Add(Me.Input_EnvDocSinRecep_DiasCOV)
        Me.SuperTabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel4.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel4.Name = "SuperTabControlPanel4"
        Me.SuperTabControlPanel4.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel4.TabIndex = 0
        Me.SuperTabControlPanel4.TabItem = Me.Sp_EnvDocSinRecep
        '
        'Line17
        '
        Me.Line17.BackColor = System.Drawing.Color.Transparent
        Me.Line17.ForeColor = System.Drawing.Color.Black
        Me.Line17.Location = New System.Drawing.Point(0, 50)
        Me.Line17.Name = "Line17"
        Me.Line17.Size = New System.Drawing.Size(426, 23)
        Me.Line17.TabIndex = 10019
        Me.Line17.Text = "Line17"
        '
        'LabelX21
        '
        Me.LabelX21.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX21.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX21.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX21.ForeColor = System.Drawing.Color.Black
        Me.LabelX21.Location = New System.Drawing.Point(0, 0)
        Me.LabelX21.Name = "LabelX21"
        Me.LabelX21.Size = New System.Drawing.Size(410, 19)
        Me.LabelX21.TabIndex = 10018
        Me.LabelX21.Text = "ENVIO DE CORREOS"
        '
        'Chk_EnvDocSinRecep
        '
        Me.Chk_EnvDocSinRecep.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep.FocusCuesEnabled = False
        Me.Chk_EnvDocSinRecep.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_EnvDocSinRecep.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep.Location = New System.Drawing.Point(0, 25)
        Me.Chk_EnvDocSinRecep.Name = "Chk_EnvDocSinRecep"
        Me.Chk_EnvDocSinRecep.Size = New System.Drawing.Size(273, 19)
        Me.Chk_EnvDocSinRecep.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep.TabIndex = 10017
        Me.Chk_EnvDocSinRecep.Tag = "14"
        Me.Chk_EnvDocSinRecep.Text = "Habilitado"
        '
        'Txt_ParaEnvDocSinRecep
        '
        Me.Txt_ParaEnvDocSinRecep.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_ParaEnvDocSinRecep.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_ParaEnvDocSinRecep.Border.Class = "TextBoxBorder"
        Me.Txt_ParaEnvDocSinRecep.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_ParaEnvDocSinRecep.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_ParaEnvDocSinRecep.ForeColor = System.Drawing.Color.Black
        Me.Txt_ParaEnvDocSinRecep.Location = New System.Drawing.Point(90, 237)
        Me.Txt_ParaEnvDocSinRecep.Name = "Txt_ParaEnvDocSinRecep"
        Me.Txt_ParaEnvDocSinRecep.PreventEnterBeep = True
        Me.Txt_ParaEnvDocSinRecep.Size = New System.Drawing.Size(314, 22)
        Me.Txt_ParaEnvDocSinRecep.TabIndex = 10016
        '
        'LabelX27
        '
        Me.LabelX27.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX27.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX27.ForeColor = System.Drawing.Color.Black
        Me.LabelX27.Location = New System.Drawing.Point(6, 236)
        Me.LabelX27.Name = "LabelX27"
        Me.LabelX27.SingleLineColor = System.Drawing.Color.Transparent
        Me.LabelX27.Size = New System.Drawing.Size(87, 23)
        Me.LabelX27.TabIndex = 10015
        Me.LabelX27.Text = "Enviar a "
        '
        'Txt_CtaCorreoEnvDocSinRecep
        '
        Me.Txt_CtaCorreoEnvDocSinRecep.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_CtaCorreoEnvDocSinRecep.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_CtaCorreoEnvDocSinRecep.Border.Class = "TextBoxBorder"
        Me.Txt_CtaCorreoEnvDocSinRecep.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_CtaCorreoEnvDocSinRecep.ButtonCustom.Image = CType(resources.GetObject("Txt_CtaCorreoEnvDocSinRecep.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_CtaCorreoEnvDocSinRecep.ButtonCustom.Visible = True
        Me.Txt_CtaCorreoEnvDocSinRecep.ButtonCustom2.Image = CType(resources.GetObject("Txt_CtaCorreoEnvDocSinRecep.ButtonCustom2.Image"), System.Drawing.Image)
        Me.Txt_CtaCorreoEnvDocSinRecep.ButtonCustom2.Visible = True
        Me.Txt_CtaCorreoEnvDocSinRecep.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_CtaCorreoEnvDocSinRecep.ForeColor = System.Drawing.Color.Black
        Me.Txt_CtaCorreoEnvDocSinRecep.Location = New System.Drawing.Point(90, 265)
        Me.Txt_CtaCorreoEnvDocSinRecep.Name = "Txt_CtaCorreoEnvDocSinRecep"
        Me.Txt_CtaCorreoEnvDocSinRecep.PreventEnterBeep = True
        Me.Txt_CtaCorreoEnvDocSinRecep.ReadOnly = True
        Me.Txt_CtaCorreoEnvDocSinRecep.Size = New System.Drawing.Size(313, 22)
        Me.Txt_CtaCorreoEnvDocSinRecep.TabIndex = 10013
        Me.Txt_CtaCorreoEnvDocSinRecep.Tag = "9999"
        Me.Txt_CtaCorreoEnvDocSinRecep.WatermarkText = "Sino hay correo en esta casilla no se enviaran correos..."
        '
        'LabelX26
        '
        Me.LabelX26.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX26.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX26.ForeColor = System.Drawing.Color.Black
        Me.LabelX26.Location = New System.Drawing.Point(6, 262)
        Me.LabelX26.Name = "LabelX26"
        Me.LabelX26.SingleLineColor = System.Drawing.Color.Transparent
        Me.LabelX26.Size = New System.Drawing.Size(87, 23)
        Me.LabelX26.TabIndex = 10014
        Me.LabelX26.Text = "Correo de envío"
        '
        'Chk_EnvDocSinRecep_GDI
        '
        Me.Chk_EnvDocSinRecep_GDI.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_GDI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_GDI.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_GDI.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_GDI.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_GDI.Location = New System.Drawing.Point(14, 185)
        Me.Chk_EnvDocSinRecep_GDI.Name = "Chk_EnvDocSinRecep_GDI"
        Me.Chk_EnvDocSinRecep_GDI.Size = New System.Drawing.Size(43, 23)
        Me.Chk_EnvDocSinRecep_GDI.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_GDI.TabIndex = 146
        Me.Chk_EnvDocSinRecep_GDI.Text = "GDI"
        '
        'Input_EnvDocSinRecep_DiasGDI
        '
        Me.Input_EnvDocSinRecep_DiasGDI.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasGDI.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasGDI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasGDI.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasGDI.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasGDI.Location = New System.Drawing.Point(63, 186)
        Me.Input_EnvDocSinRecep_DiasGDI.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasGDI.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasGDI.Name = "Input_EnvDocSinRecep_DiasGDI"
        Me.Input_EnvDocSinRecep_DiasGDI.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasGDI.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasGDI.TabIndex = 145
        Me.Input_EnvDocSinRecep_DiasGDI.Value = 1
        '
        'Chk_EnvDocSinRecep_GTI
        '
        Me.Chk_EnvDocSinRecep_GTI.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_GTI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_GTI.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_GTI.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_GTI.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_GTI.Location = New System.Drawing.Point(210, 155)
        Me.Chk_EnvDocSinRecep_GTI.Name = "Chk_EnvDocSinRecep_GTI"
        Me.Chk_EnvDocSinRecep_GTI.Size = New System.Drawing.Size(43, 23)
        Me.Chk_EnvDocSinRecep_GTI.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_GTI.TabIndex = 144
        Me.Chk_EnvDocSinRecep_GTI.Text = "GTI"
        '
        'Input_EnvDocSinRecep_DiasGTI
        '
        Me.Input_EnvDocSinRecep_DiasGTI.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasGTI.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasGTI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasGTI.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasGTI.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasGTI.Location = New System.Drawing.Point(259, 156)
        Me.Input_EnvDocSinRecep_DiasGTI.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasGTI.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasGTI.Name = "Input_EnvDocSinRecep_DiasGTI"
        Me.Input_EnvDocSinRecep_DiasGTI.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasGTI.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasGTI.TabIndex = 143
        Me.Input_EnvDocSinRecep_DiasGTI.Value = 1
        '
        'Chk_EnvDocSinRecep_OCC
        '
        Me.Chk_EnvDocSinRecep_OCC.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_OCC.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_OCC.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_OCC.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_OCC.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_OCC.Location = New System.Drawing.Point(112, 156)
        Me.Chk_EnvDocSinRecep_OCC.Name = "Chk_EnvDocSinRecep_OCC"
        Me.Chk_EnvDocSinRecep_OCC.Size = New System.Drawing.Size(43, 22)
        Me.Chk_EnvDocSinRecep_OCC.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_OCC.TabIndex = 141
        Me.Chk_EnvDocSinRecep_OCC.Text = "OCC"
        '
        'Input_EnvDocSinRecep_DiasOCC
        '
        Me.Input_EnvDocSinRecep_DiasOCC.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasOCC.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasOCC.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasOCC.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasOCC.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasOCC.Location = New System.Drawing.Point(161, 156)
        Me.Input_EnvDocSinRecep_DiasOCC.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasOCC.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasOCC.Name = "Input_EnvDocSinRecep_DiasOCC"
        Me.Input_EnvDocSinRecep_DiasOCC.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasOCC.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasOCC.TabIndex = 140
        Me.Input_EnvDocSinRecep_DiasOCC.Value = 1
        '
        'Chk_EnvDocSinRecep_OCI
        '
        Me.Chk_EnvDocSinRecep_OCI.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_OCI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_OCI.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_OCI.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_OCI.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_OCI.Location = New System.Drawing.Point(14, 156)
        Me.Chk_EnvDocSinRecep_OCI.Name = "Chk_EnvDocSinRecep_OCI"
        Me.Chk_EnvDocSinRecep_OCI.Size = New System.Drawing.Size(43, 22)
        Me.Chk_EnvDocSinRecep_OCI.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_OCI.TabIndex = 139
        Me.Chk_EnvDocSinRecep_OCI.Text = "OCI"
        '
        'Input_EnvDocSinRecep_DiasOCI
        '
        Me.Input_EnvDocSinRecep_DiasOCI.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasOCI.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasOCI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasOCI.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasOCI.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasOCI.Location = New System.Drawing.Point(63, 156)
        Me.Input_EnvDocSinRecep_DiasOCI.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasOCI.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasOCI.Name = "Input_EnvDocSinRecep_DiasOCI"
        Me.Input_EnvDocSinRecep_DiasOCI.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasOCI.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasOCI.TabIndex = 138
        Me.Input_EnvDocSinRecep_DiasOCI.Value = 1
        '
        'Chk_EnvDocSinRecep_NVV
        '
        Me.Chk_EnvDocSinRecep_NVV.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_NVV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_NVV.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_NVV.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_NVV.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_NVV.Location = New System.Drawing.Point(210, 123)
        Me.Chk_EnvDocSinRecep_NVV.Name = "Chk_EnvDocSinRecep_NVV"
        Me.Chk_EnvDocSinRecep_NVV.Size = New System.Drawing.Size(43, 23)
        Me.Chk_EnvDocSinRecep_NVV.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_NVV.TabIndex = 137
        Me.Chk_EnvDocSinRecep_NVV.Text = "NVV"
        '
        'Input_EnvDocSinRecep_DiasNVV
        '
        Me.Input_EnvDocSinRecep_DiasNVV.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasNVV.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasNVV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasNVV.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasNVV.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasNVV.Location = New System.Drawing.Point(259, 124)
        Me.Input_EnvDocSinRecep_DiasNVV.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasNVV.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasNVV.Name = "Input_EnvDocSinRecep_DiasNVV"
        Me.Input_EnvDocSinRecep_DiasNVV.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasNVV.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasNVV.TabIndex = 136
        Me.Input_EnvDocSinRecep_DiasNVV.Value = 1
        '
        'Chk_EnvDocSinRecep_NVI
        '
        Me.Chk_EnvDocSinRecep_NVI.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_NVI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_NVI.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_NVI.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_NVI.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_NVI.Location = New System.Drawing.Point(112, 123)
        Me.Chk_EnvDocSinRecep_NVI.Name = "Chk_EnvDocSinRecep_NVI"
        Me.Chk_EnvDocSinRecep_NVI.Size = New System.Drawing.Size(43, 23)
        Me.Chk_EnvDocSinRecep_NVI.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_NVI.TabIndex = 135
        Me.Chk_EnvDocSinRecep_NVI.Text = "NVI"
        '
        'Input_EnvDocSinRecep_DiasNVI
        '
        Me.Input_EnvDocSinRecep_DiasNVI.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasNVI.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasNVI.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasNVI.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasNVI.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasNVI.Location = New System.Drawing.Point(161, 124)
        Me.Input_EnvDocSinRecep_DiasNVI.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasNVI.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasNVI.Name = "Input_EnvDocSinRecep_DiasNVI"
        Me.Input_EnvDocSinRecep_DiasNVI.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasNVI.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasNVI.TabIndex = 134
        Me.Input_EnvDocSinRecep_DiasNVI.Value = 1
        '
        'Chk_EnvDocSinRecep_COV
        '
        Me.Chk_EnvDocSinRecep_COV.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvDocSinRecep_COV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvDocSinRecep_COV.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvDocSinRecep_COV.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvDocSinRecep_COV.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvDocSinRecep_COV.Location = New System.Drawing.Point(14, 123)
        Me.Chk_EnvDocSinRecep_COV.Name = "Chk_EnvDocSinRecep_COV"
        Me.Chk_EnvDocSinRecep_COV.Size = New System.Drawing.Size(43, 23)
        Me.Chk_EnvDocSinRecep_COV.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvDocSinRecep_COV.TabIndex = 133
        Me.Chk_EnvDocSinRecep_COV.Text = "COV"
        '
        'LabelX24
        '
        Me.LabelX24.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX24.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX24.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX24.ForeColor = System.Drawing.Color.Black
        Me.LabelX24.Location = New System.Drawing.Point(14, 94)
        Me.LabelX24.Name = "LabelX24"
        Me.LabelX24.Size = New System.Drawing.Size(284, 23)
        Me.LabelX24.TabIndex = 132
        Me.LabelX24.Text = "Días a restar a la fecha de envío de cada documento"
        '
        'Input_EnvDocSinRecep_DiasCOV
        '
        Me.Input_EnvDocSinRecep_DiasCOV.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_EnvDocSinRecep_DiasCOV.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_EnvDocSinRecep_DiasCOV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_EnvDocSinRecep_DiasCOV.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_EnvDocSinRecep_DiasCOV.ForeColor = System.Drawing.Color.Black
        Me.Input_EnvDocSinRecep_DiasCOV.Location = New System.Drawing.Point(63, 124)
        Me.Input_EnvDocSinRecep_DiasCOV.MaxValue = 30
        Me.Input_EnvDocSinRecep_DiasCOV.MinValue = 1
        Me.Input_EnvDocSinRecep_DiasCOV.Name = "Input_EnvDocSinRecep_DiasCOV"
        Me.Input_EnvDocSinRecep_DiasCOV.ShowUpDown = True
        Me.Input_EnvDocSinRecep_DiasCOV.Size = New System.Drawing.Size(36, 22)
        Me.Input_EnvDocSinRecep_DiasCOV.TabIndex = 131
        Me.Input_EnvDocSinRecep_DiasCOV.Value = 1
        '
        'Sp_EnvDocSinRecep
        '
        Me.Sp_EnvDocSinRecep.AttachedControl = Me.SuperTabControlPanel4
        Me.Sp_EnvDocSinRecep.GlobalItem = False
        Me.Sp_EnvDocSinRecep.Name = "Sp_EnvDocSinRecep"
        Me.Sp_EnvDocSinRecep.Tag = "14"
        Me.Sp_EnvDocSinRecep.Text = "Aviso documentos sin recepción"
        '
        'SuperTabControlPanel3
        '
        Me.SuperTabControlPanel3.Controls.Add(Me.LabelX17)
        Me.SuperTabControlPanel3.Controls.Add(Me.Chk_AsistenteCompras)
        Me.SuperTabControlPanel3.Controls.Add(Me.GroupPanel1)
        Me.SuperTabControlPanel3.Controls.Add(Me.Btn_AgregarConfAsisCompra)
        Me.SuperTabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel3.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel3.Name = "SuperTabControlPanel3"
        Me.SuperTabControlPanel3.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel3.TabIndex = 0
        Me.SuperTabControlPanel3.TabItem = Me.Sp_AsistenteCompras
        '
        'LabelX17
        '
        Me.LabelX17.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX17.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX17.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX17.ForeColor = System.Drawing.Color.Black
        Me.LabelX17.Location = New System.Drawing.Point(0, 0)
        Me.LabelX17.Name = "LabelX17"
        Me.LabelX17.Size = New System.Drawing.Size(410, 19)
        Me.LabelX17.TabIndex = 136
        Me.LabelX17.Text = "ENVIO DE CORREOS"
        '
        'Chk_AsistenteCompras
        '
        Me.Chk_AsistenteCompras.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_AsistenteCompras.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_AsistenteCompras.FocusCuesEnabled = False
        Me.Chk_AsistenteCompras.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_AsistenteCompras.ForeColor = System.Drawing.Color.Black
        Me.Chk_AsistenteCompras.Location = New System.Drawing.Point(3, 25)
        Me.Chk_AsistenteCompras.Name = "Chk_AsistenteCompras"
        Me.Chk_AsistenteCompras.Size = New System.Drawing.Size(273, 19)
        Me.Chk_AsistenteCompras.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_AsistenteCompras.TabIndex = 135
        Me.Chk_AsistenteCompras.Tag = "14"
        Me.Chk_AsistenteCompras.Text = "Habilitado"
        '
        'GroupPanel1
        '
        Me.GroupPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupPanel1.BackColor = System.Drawing.Color.White
        Me.GroupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.GroupPanel1.Controls.Add(Me.Grilla_AsistenteCompras)
        Me.GroupPanel1.DisabledBackColor = System.Drawing.Color.Empty
        Me.GroupPanel1.Location = New System.Drawing.Point(3, 50)
        Me.GroupPanel1.Name = "GroupPanel1"
        Me.GroupPanel1.Size = New System.Drawing.Size(400, 360)
        '
        '
        '
        Me.GroupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.GroupPanel1.Style.BackColorGradientAngle = 90
        Me.GroupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.GroupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderBottomWidth = 1
        Me.GroupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.GroupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderLeftWidth = 1
        Me.GroupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderRightWidth = 1
        Me.GroupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.GroupPanel1.Style.BorderTopWidth = 1
        Me.GroupPanel1.Style.CornerDiameter = 4
        Me.GroupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.GroupPanel1.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.GroupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.GroupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.GroupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.GroupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.GroupPanel1.TabIndex = 134
        Me.GroupPanel1.Text = "Programación"
        '
        'Grilla_AsistenteCompras
        '
        Me.Grilla_AsistenteCompras.AllowUserToAddRows = False
        Me.Grilla_AsistenteCompras.AllowUserToDeleteRows = False
        Me.Grilla_AsistenteCompras.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Grilla_AsistenteCompras.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.Grilla_AsistenteCompras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Grilla_AsistenteCompras.DefaultCellStyle = DataGridViewCellStyle2
        Me.Grilla_AsistenteCompras.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grilla_AsistenteCompras.EnableHeadersVisualStyles = False
        Me.Grilla_AsistenteCompras.GridColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Grilla_AsistenteCompras.Location = New System.Drawing.Point(0, 0)
        Me.Grilla_AsistenteCompras.Name = "Grilla_AsistenteCompras"
        Me.Grilla_AsistenteCompras.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Grilla_AsistenteCompras.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.Grilla_AsistenteCompras.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.Grilla_AsistenteCompras.Size = New System.Drawing.Size(394, 337)
        Me.Grilla_AsistenteCompras.TabIndex = 85
        '
        'Btn_AgregarConfAsisCompra
        '
        Me.Btn_AgregarConfAsisCompra.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_AgregarConfAsisCompra.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_AgregarConfAsisCompra.Location = New System.Drawing.Point(6, 414)
        Me.Btn_AgregarConfAsisCompra.Name = "Btn_AgregarConfAsisCompra"
        Me.Btn_AgregarConfAsisCompra.Size = New System.Drawing.Size(156, 21)
        Me.Btn_AgregarConfAsisCompra.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_AgregarConfAsisCompra.TabIndex = 133
        Me.Btn_AgregarConfAsisCompra.Text = "Agregar configuración"
        '
        'Sp_AsistenteCompras
        '
        Me.Sp_AsistenteCompras.AttachedControl = Me.SuperTabControlPanel3
        Me.Sp_AsistenteCompras.GlobalItem = False
        Me.Sp_AsistenteCompras.Name = "Sp_AsistenteCompras"
        Me.Sp_AsistenteCompras.Tag = "14"
        Me.Sp_AsistenteCompras.Text = "Asistente de compras"
        '
        'SuperTabControlPanel17
        '
        Me.SuperTabControlPanel17.Controls.Add(Me.Txt_NvvAuto_Modalidad)
        Me.SuperTabControlPanel17.Controls.Add(Me.LabelX25)
        Me.SuperTabControlPanel17.Controls.Add(Me.LabelX28)
        Me.SuperTabControlPanel17.Controls.Add(Me.Chk_NVVAuto)
        Me.SuperTabControlPanel17.Controls.Add(Me.Line18)
        Me.SuperTabControlPanel17.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel17.Location = New System.Drawing.Point(214, 0)
        Me.SuperTabControlPanel17.Name = "SuperTabControlPanel17"
        Me.SuperTabControlPanel17.Size = New System.Drawing.Size(401, 474)
        Me.SuperTabControlPanel17.TabIndex = 2
        Me.SuperTabControlPanel17.TabItem = Me.Sp_NVVAuto
        '
        'Txt_NvvAuto_Modalidad
        '
        Me.Txt_NvvAuto_Modalidad.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_NvvAuto_Modalidad.Border.Class = "TextBoxBorder"
        Me.Txt_NvvAuto_Modalidad.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_NvvAuto_Modalidad.ButtonCustom.Image = CType(resources.GetObject("Txt_NvvAuto_Modalidad.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_NvvAuto_Modalidad.ButtonCustom.Visible = True
        Me.Txt_NvvAuto_Modalidad.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_NvvAuto_Modalidad.ForeColor = System.Drawing.Color.Black
        Me.Txt_NvvAuto_Modalidad.Location = New System.Drawing.Point(132, 82)
        Me.Txt_NvvAuto_Modalidad.MaxLength = 16
        Me.Txt_NvvAuto_Modalidad.Name = "Txt_NvvAuto_Modalidad"
        Me.Txt_NvvAuto_Modalidad.PreventEnterBeep = True
        Me.Txt_NvvAuto_Modalidad.ReadOnly = True
        Me.Txt_NvvAuto_Modalidad.Size = New System.Drawing.Size(90, 22)
        Me.Txt_NvvAuto_Modalidad.TabIndex = 182
        Me.Txt_NvvAuto_Modalidad.TabStop = False
        Me.Txt_NvvAuto_Modalidad.Text = " "
        '
        'LabelX25
        '
        Me.LabelX25.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX25.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX25.ForeColor = System.Drawing.Color.Black
        Me.LabelX25.Location = New System.Drawing.Point(9, 85)
        Me.LabelX25.Name = "LabelX25"
        Me.LabelX25.Size = New System.Drawing.Size(119, 19)
        Me.LabelX25.TabIndex = 181
        Me.LabelX25.Text = "Modalidad que factura"
        '
        'LabelX28
        '
        Me.LabelX28.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX28.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX28.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX28.ForeColor = System.Drawing.Color.Black
        Me.LabelX28.Location = New System.Drawing.Point(0, 0)
        Me.LabelX28.Name = "LabelX28"
        Me.LabelX28.Size = New System.Drawing.Size(401, 19)
        Me.LabelX28.TabIndex = 180
        Me.LabelX28.Text = "NOTAS DE VENTA AUTOMATICAS"
        '
        'Chk_NVVAuto
        '
        Me.Chk_NVVAuto.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_NVVAuto.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_NVVAuto.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_NVVAuto.ForeColor = System.Drawing.Color.Black
        Me.Chk_NVVAuto.Location = New System.Drawing.Point(3, 25)
        Me.Chk_NVVAuto.Name = "Chk_NVVAuto"
        Me.Chk_NVVAuto.Size = New System.Drawing.Size(273, 19)
        Me.Chk_NVVAuto.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_NVVAuto.TabIndex = 178
        Me.Chk_NVVAuto.Tag = "12"
        Me.Chk_NVVAuto.Text = "Habilitado"
        '
        'Line18
        '
        Me.Line18.BackColor = System.Drawing.Color.Transparent
        Me.Line18.ForeColor = System.Drawing.Color.Black
        Me.Line18.Location = New System.Drawing.Point(3, 61)
        Me.Line18.Name = "Line18"
        Me.Line18.Size = New System.Drawing.Size(426, 23)
        Me.Line18.TabIndex = 187
        Me.Line18.Text = "Line18"
        '
        'Sp_NVVAuto
        '
        Me.Sp_NVVAuto.AttachedControl = Me.SuperTabControlPanel17
        Me.Sp_NVVAuto.GlobalItem = False
        Me.Sp_NVVAuto.Name = "Sp_NVVAuto"
        Me.Sp_NVVAuto.Tag = "12"
        Me.Sp_NVVAuto.Text = "Notas de venta desde OCC externa"
        '
        'SuperTabControlPanel18
        '
        Me.SuperTabControlPanel18.Controls.Add(Me.Chk_MovDiaAnterior)
        Me.SuperTabControlPanel18.Controls.Add(Me.LabelX44)
        Me.SuperTabControlPanel18.Controls.Add(Me.Chk_RecalculoPPP)
        Me.SuperTabControlPanel18.Controls.Add(Me.Line19)
        Me.SuperTabControlPanel18.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel18.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel18.Name = "SuperTabControlPanel18"
        Me.SuperTabControlPanel18.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel18.TabIndex = 0
        Me.SuperTabControlPanel18.TabItem = Me.Sp_RecalculoPPP
        '
        'LabelX44
        '
        Me.LabelX44.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX44.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX44.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX44.ForeColor = System.Drawing.Color.Black
        Me.LabelX44.Location = New System.Drawing.Point(0, 0)
        Me.LabelX44.Name = "LabelX44"
        Me.LabelX44.Size = New System.Drawing.Size(410, 19)
        Me.LabelX44.TabIndex = 160
        Me.LabelX44.Text = "CONSOLIDACION DE STOCK"
        '
        'Chk_RecalculoPPP
        '
        Me.Chk_RecalculoPPP.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_RecalculoPPP.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_RecalculoPPP.FocusCuesEnabled = False
        Me.Chk_RecalculoPPP.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_RecalculoPPP.ForeColor = System.Drawing.Color.Black
        Me.Chk_RecalculoPPP.Location = New System.Drawing.Point(3, 25)
        Me.Chk_RecalculoPPP.Name = "Chk_RecalculoPPP"
        Me.Chk_RecalculoPPP.Size = New System.Drawing.Size(273, 19)
        Me.Chk_RecalculoPPP.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_RecalculoPPP.TabIndex = 159
        Me.Chk_RecalculoPPP.Tag = "8"
        Me.Chk_RecalculoPPP.Text = "Habilitado"
        '
        'Line19
        '
        Me.Line19.BackColor = System.Drawing.Color.Transparent
        Me.Line19.ForeColor = System.Drawing.Color.Black
        Me.Line19.Location = New System.Drawing.Point(3, 61)
        Me.Line19.Name = "Line19"
        Me.Line19.Size = New System.Drawing.Size(433, 23)
        Me.Line19.TabIndex = 161
        Me.Line19.Text = "Line19"
        '
        'Sp_RecalculoPPP
        '
        Me.Sp_RecalculoPPP.AttachedControl = Me.SuperTabControlPanel18
        Me.Sp_RecalculoPPP.GlobalItem = False
        Me.Sp_RecalculoPPP.Name = "Sp_RecalculoPPP"
        Me.Sp_RecalculoPPP.Text = "Recalculo PPP"
        '
        'SuperTabControlPanel2
        '
        Me.SuperTabControlPanel2.Controls.Add(Me.Btn_Rutas_PDF)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX43)
        Me.SuperTabControlPanel2.Controls.Add(Me.Txt_FacAuto_CodFunFactura)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX41)
        Me.SuperTabControlPanel2.Controls.Add(Me.TableLayoutPanel3)
        Me.SuperTabControlPanel2.Controls.Add(Me.Input_CantDocFacturanXProceso)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX40)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX23)
        Me.SuperTabControlPanel2.Controls.Add(Me.TableLayoutPanel2)
        Me.SuperTabControlPanel2.Controls.Add(Me.Txt_FacAuto_Modalidad)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX20)
        Me.SuperTabControlPanel2.Controls.Add(Me.TableLayoutPanel7)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX22)
        Me.SuperTabControlPanel2.Controls.Add(Me.LabelX42)
        Me.SuperTabControlPanel2.Controls.Add(Me.Chk_FacAuto)
        Me.SuperTabControlPanel2.Controls.Add(Me.Line15)
        Me.SuperTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel2.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel2.Name = "SuperTabControlPanel2"
        Me.SuperTabControlPanel2.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel2.TabIndex = 0
        Me.SuperTabControlPanel2.TabItem = Me.Sp_FacAuto
        '
        'Btn_Rutas_PDF
        '
        Me.Btn_Rutas_PDF.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Rutas_PDF.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Rutas_PDF.Location = New System.Drawing.Point(322, 53)
        Me.Btn_Rutas_PDF.Name = "Btn_Rutas_PDF"
        Me.Btn_Rutas_PDF.Size = New System.Drawing.Size(75, 23)
        Me.Btn_Rutas_PDF.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Rutas_PDF.SubItems.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Rutas_PDF_Facturas, Me.Btn_Rutas_PDF_Boletas, Me.Btn_Rutas_PDF_Guias})
        Me.Btn_Rutas_PDF.TabIndex = 197
        Me.Btn_Rutas_PDF.Text = "Ruta PDF"
        Me.Btn_Rutas_PDF.Tooltip = "Ruta para guardar PDF automático"
        '
        'Btn_Rutas_PDF_Facturas
        '
        Me.Btn_Rutas_PDF_Facturas.GlobalItem = False
        Me.Btn_Rutas_PDF_Facturas.Name = "Btn_Rutas_PDF_Facturas"
        Me.Btn_Rutas_PDF_Facturas.Text = "Facturas"
        '
        'Btn_Rutas_PDF_Boletas
        '
        Me.Btn_Rutas_PDF_Boletas.GlobalItem = False
        Me.Btn_Rutas_PDF_Boletas.Name = "Btn_Rutas_PDF_Boletas"
        Me.Btn_Rutas_PDF_Boletas.Text = "Boletas"
        '
        'Btn_Rutas_PDF_Guias
        '
        Me.Btn_Rutas_PDF_Guias.GlobalItem = False
        Me.Btn_Rutas_PDF_Guias.Name = "Btn_Rutas_PDF_Guias"
        Me.Btn_Rutas_PDF_Guias.Text = "Guías"
        '
        'LabelX43
        '
        Me.LabelX43.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX43.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX43.ForeColor = System.Drawing.Color.Black
        Me.LabelX43.Location = New System.Drawing.Point(6, 262)
        Me.LabelX43.Name = "LabelX43"
        Me.LabelX43.Size = New System.Drawing.Size(305, 19)
        Me.LabelX43.TabIndex = 196
        Me.LabelX43.Text = "Facturar solo documentos de estos funcionarios (solo picking)"
        '
        'Txt_FacAuto_CodFunFactura
        '
        Me.Txt_FacAuto_CodFunFactura.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_FacAuto_CodFunFactura.Border.Class = "TextBoxBorder"
        Me.Txt_FacAuto_CodFunFactura.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_FacAuto_CodFunFactura.ButtonCustom.Image = CType(resources.GetObject("Txt_FacAuto_CodFunFactura.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_FacAuto_CodFunFactura.ButtonCustom.Visible = True
        Me.Txt_FacAuto_CodFunFactura.ButtonCustom2.Image = CType(resources.GetObject("Txt_FacAuto_CodFunFactura.ButtonCustom2.Image"), System.Drawing.Image)
        Me.Txt_FacAuto_CodFunFactura.ButtonCustom2.Visible = True
        Me.Txt_FacAuto_CodFunFactura.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_FacAuto_CodFunFactura.ForeColor = System.Drawing.Color.Black
        Me.Txt_FacAuto_CodFunFactura.Location = New System.Drawing.Point(6, 282)
        Me.Txt_FacAuto_CodFunFactura.Name = "Txt_FacAuto_CodFunFactura"
        Me.Txt_FacAuto_CodFunFactura.PreventEnterBeep = True
        Me.Txt_FacAuto_CodFunFactura.ReadOnly = True
        Me.Txt_FacAuto_CodFunFactura.Size = New System.Drawing.Size(385, 22)
        Me.Txt_FacAuto_CodFunFactura.TabIndex = 195
        Me.Txt_FacAuto_CodFunFactura.WatermarkText = "Funcionario que factura.."
        '
        'LabelX41
        '
        Me.LabelX41.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX41.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX41.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX41.ForeColor = System.Drawing.Color.Black
        Me.LabelX41.Location = New System.Drawing.Point(10, 345)
        Me.LabelX41.Name = "LabelX41"
        Me.LabelX41.Size = New System.Drawing.Size(227, 19)
        Me.LabelX41.TabIndex = 193
        Me.LabelX41.Text = "Orden de facturación de notas de venta"
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel3.ColumnCount = 1
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.Rdb_FcOrden_Llegada, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Rdb_FcOrden_ItemMenosMas, 0, 1)
        Me.TableLayoutPanel3.ForeColor = System.Drawing.Color.Black
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(6, 364)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 2
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(382, 42)
        Me.TableLayoutPanel3.TabIndex = 192
        '
        'Rdb_FcOrden_Llegada
        '
        Me.Rdb_FcOrden_Llegada.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FcOrden_Llegada.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FcOrden_Llegada.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FcOrden_Llegada.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FcOrden_Llegada.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FcOrden_Llegada.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FcOrden_Llegada.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FcOrden_Llegada.Checked = True
        Me.Rdb_FcOrden_Llegada.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_FcOrden_Llegada.CheckValue = "Y"
        Me.Rdb_FcOrden_Llegada.FocusCuesEnabled = False
        Me.Rdb_FcOrden_Llegada.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FcOrden_Llegada.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_FcOrden_Llegada.Name = "Rdb_FcOrden_Llegada"
        Me.Rdb_FcOrden_Llegada.Size = New System.Drawing.Size(224, 15)
        Me.Rdb_FcOrden_Llegada.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FcOrden_Llegada.TabIndex = 141
        Me.Rdb_FcOrden_Llegada.Text = "Orden de llegada de NVV"
        '
        'Rdb_FcOrden_ItemMenosMas
        '
        Me.Rdb_FcOrden_ItemMenosMas.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FcOrden_ItemMenosMas.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FcOrden_ItemMenosMas.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FcOrden_ItemMenosMas.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FcOrden_ItemMenosMas.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FcOrden_ItemMenosMas.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FcOrden_ItemMenosMas.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FcOrden_ItemMenosMas.FocusCuesEnabled = False
        Me.Rdb_FcOrden_ItemMenosMas.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FcOrden_ItemMenosMas.Location = New System.Drawing.Point(3, 24)
        Me.Rdb_FcOrden_ItemMenosMas.Name = "Rdb_FcOrden_ItemMenosMas"
        Me.Rdb_FcOrden_ItemMenosMas.Size = New System.Drawing.Size(376, 15)
        Me.Rdb_FcOrden_ItemMenosMas.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FcOrden_ItemMenosMas.TabIndex = 143
        Me.Rdb_FcOrden_ItemMenosMas.Text = "Ordenar por cantidad de Item, de menos a mas"
        '
        'Input_CantDocFacturanXProceso
        '
        '
        '
        '
        Me.Input_CantDocFacturanXProceso.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_CantDocFacturanXProceso.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_CantDocFacturanXProceso.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_CantDocFacturanXProceso.Location = New System.Drawing.Point(302, 317)
        Me.Input_CantDocFacturanXProceso.MaxValue = 20
        Me.Input_CantDocFacturanXProceso.MinValue = 1
        Me.Input_CantDocFacturanXProceso.Name = "Input_CantDocFacturanXProceso"
        Me.Input_CantDocFacturanXProceso.ShowUpDown = True
        Me.Input_CantDocFacturanXProceso.Size = New System.Drawing.Size(41, 22)
        Me.Input_CantDocFacturanXProceso.TabIndex = 191
        Me.Input_CantDocFacturanXProceso.Value = 20
        '
        'LabelX40
        '
        Me.LabelX40.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX40.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX40.ForeColor = System.Drawing.Color.Black
        Me.LabelX40.Location = New System.Drawing.Point(9, 320)
        Me.LabelX40.Name = "LabelX40"
        Me.LabelX40.Size = New System.Drawing.Size(287, 19)
        Me.LabelX40.TabIndex = 190
        Me.LabelX40.Text = "Cantidad de documentos que se facturan en cada proceso"
        '
        'LabelX23
        '
        Me.LabelX23.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX23.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX23.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX23.ForeColor = System.Drawing.Color.Black
        Me.LabelX23.Location = New System.Drawing.Point(6, 189)
        Me.LabelX23.Name = "LabelX23"
        Me.LabelX23.Size = New System.Drawing.Size(227, 19)
        Me.LabelX23.TabIndex = 189
        Me.LabelX23.Text = "Seleccionar NVV para facturar"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.Rdb_FacAuto_SoloDeSucModalidad, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Rdb_FacAuto_CualquierNVV, 0, 0)
        Me.TableLayoutPanel2.ForeColor = System.Drawing.Color.Black
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(6, 208)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 2
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(385, 48)
        Me.TableLayoutPanel2.TabIndex = 188
        '
        'Rdb_FacAuto_SoloDeSucModalidad
        '
        Me.Rdb_FacAuto_SoloDeSucModalidad.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FacAuto_SoloDeSucModalidad.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FacAuto_SoloDeSucModalidad.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FacAuto_SoloDeSucModalidad.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_SoloDeSucModalidad.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FacAuto_SoloDeSucModalidad.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_SoloDeSucModalidad.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FacAuto_SoloDeSucModalidad.FocusCuesEnabled = False
        Me.Rdb_FacAuto_SoloDeSucModalidad.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FacAuto_SoloDeSucModalidad.Location = New System.Drawing.Point(3, 27)
        Me.Rdb_FacAuto_SoloDeSucModalidad.Name = "Rdb_FacAuto_SoloDeSucModalidad"
        Me.Rdb_FacAuto_SoloDeSucModalidad.Size = New System.Drawing.Size(379, 18)
        Me.Rdb_FacAuto_SoloDeSucModalidad.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FacAuto_SoloDeSucModalidad.TabIndex = 142
        Me.Rdb_FacAuto_SoloDeSucModalidad.Text = "Solo de la sucursal de la modalidad que factura"
        '
        'Rdb_FacAuto_CualquierNVV
        '
        Me.Rdb_FacAuto_CualquierNVV.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FacAuto_CualquierNVV.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FacAuto_CualquierNVV.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FacAuto_CualquierNVV.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_CualquierNVV.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FacAuto_CualquierNVV.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_CualquierNVV.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FacAuto_CualquierNVV.Checked = True
        Me.Rdb_FacAuto_CualquierNVV.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_FacAuto_CualquierNVV.CheckValue = "Y"
        Me.Rdb_FacAuto_CualquierNVV.FocusCuesEnabled = False
        Me.Rdb_FacAuto_CualquierNVV.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FacAuto_CualquierNVV.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_FacAuto_CualquierNVV.Name = "Rdb_FacAuto_CualquierNVV"
        Me.Rdb_FacAuto_CualquierNVV.Size = New System.Drawing.Size(224, 18)
        Me.Rdb_FacAuto_CualquierNVV.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FacAuto_CualquierNVV.TabIndex = 141
        Me.Rdb_FacAuto_CualquierNVV.Text = "Todas las NVV cualquier sucursal"
        '
        'Txt_FacAuto_Modalidad
        '
        Me.Txt_FacAuto_Modalidad.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_FacAuto_Modalidad.Border.Class = "TextBoxBorder"
        Me.Txt_FacAuto_Modalidad.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_FacAuto_Modalidad.ButtonCustom.Image = CType(resources.GetObject("Txt_FacAuto_Modalidad.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_FacAuto_Modalidad.ButtonCustom.Visible = True
        Me.Txt_FacAuto_Modalidad.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_FacAuto_Modalidad.ForeColor = System.Drawing.Color.Black
        Me.Txt_FacAuto_Modalidad.Location = New System.Drawing.Point(126, 53)
        Me.Txt_FacAuto_Modalidad.MaxLength = 16
        Me.Txt_FacAuto_Modalidad.Name = "Txt_FacAuto_Modalidad"
        Me.Txt_FacAuto_Modalidad.PreventEnterBeep = True
        Me.Txt_FacAuto_Modalidad.ReadOnly = True
        Me.Txt_FacAuto_Modalidad.Size = New System.Drawing.Size(90, 22)
        Me.Txt_FacAuto_Modalidad.TabIndex = 182
        Me.Txt_FacAuto_Modalidad.TabStop = False
        Me.Txt_FacAuto_Modalidad.Text = " "
        '
        'LabelX20
        '
        Me.LabelX20.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX20.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX20.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelX20.ForeColor = System.Drawing.Color.Black
        Me.LabelX20.Location = New System.Drawing.Point(6, 81)
        Me.LabelX20.Name = "LabelX20"
        Me.LabelX20.Size = New System.Drawing.Size(227, 19)
        Me.LabelX20.TabIndex = 184
        Me.LabelX20.Text = "Seleccionar NVV para facturar"
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel7.ColumnCount = 1
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel7.Controls.Add(Me.Rdb_FacAuto_Todas, 0, 3)
        Me.TableLayoutPanel7.Controls.Add(Me.Rdb_FacAuto_Mes, 0, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.Rdb_FacAuto_Sem, 0, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.Rdb_FacAuto_Dia, 0, 0)
        Me.TableLayoutPanel7.ForeColor = System.Drawing.Color.Black
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(6, 100)
        Me.TableLayoutPanel7.Name = "TableLayoutPanel7"
        Me.TableLayoutPanel7.RowCount = 4
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel7.Size = New System.Drawing.Size(267, 82)
        Me.TableLayoutPanel7.TabIndex = 183
        '
        'Rdb_FacAuto_Todas
        '
        Me.Rdb_FacAuto_Todas.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FacAuto_Todas.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FacAuto_Todas.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FacAuto_Todas.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Todas.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FacAuto_Todas.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Todas.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FacAuto_Todas.FocusCuesEnabled = False
        Me.Rdb_FacAuto_Todas.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FacAuto_Todas.Location = New System.Drawing.Point(3, 63)
        Me.Rdb_FacAuto_Todas.Name = "Rdb_FacAuto_Todas"
        Me.Rdb_FacAuto_Todas.Size = New System.Drawing.Size(224, 16)
        Me.Rdb_FacAuto_Todas.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FacAuto_Todas.TabIndex = 145
        Me.Rdb_FacAuto_Todas.Text = "Todas"
        '
        'Rdb_FacAuto_Mes
        '
        Me.Rdb_FacAuto_Mes.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FacAuto_Mes.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FacAuto_Mes.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FacAuto_Mes.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Mes.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FacAuto_Mes.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Mes.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FacAuto_Mes.FocusCuesEnabled = False
        Me.Rdb_FacAuto_Mes.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FacAuto_Mes.Location = New System.Drawing.Point(3, 43)
        Me.Rdb_FacAuto_Mes.Name = "Rdb_FacAuto_Mes"
        Me.Rdb_FacAuto_Mes.Size = New System.Drawing.Size(199, 14)
        Me.Rdb_FacAuto_Mes.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FacAuto_Mes.TabIndex = 143
        Me.Rdb_FacAuto_Mes.Text = "Un mes  (desde fecha asignada)"
        '
        'Rdb_FacAuto_Sem
        '
        Me.Rdb_FacAuto_Sem.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FacAuto_Sem.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FacAuto_Sem.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FacAuto_Sem.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Sem.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FacAuto_Sem.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Sem.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FacAuto_Sem.FocusCuesEnabled = False
        Me.Rdb_FacAuto_Sem.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FacAuto_Sem.Location = New System.Drawing.Point(3, 23)
        Me.Rdb_FacAuto_Sem.Name = "Rdb_FacAuto_Sem"
        Me.Rdb_FacAuto_Sem.Size = New System.Drawing.Size(224, 14)
        Me.Rdb_FacAuto_Sem.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FacAuto_Sem.TabIndex = 142
        Me.Rdb_FacAuto_Sem.Text = "Una semana  (desde fecha asignada)"
        '
        'Rdb_FacAuto_Dia
        '
        Me.Rdb_FacAuto_Dia.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_FacAuto_Dia.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_FacAuto_Dia.CheckBoxImageChecked = CType(resources.GetObject("Rdb_FacAuto_Dia.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Dia.CheckBoxImageUnChecked = CType(resources.GetObject("Rdb_FacAuto_Dia.CheckBoxImageUnChecked"), System.Drawing.Image)
        Me.Rdb_FacAuto_Dia.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_FacAuto_Dia.Checked = True
        Me.Rdb_FacAuto_Dia.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_FacAuto_Dia.CheckValue = "Y"
        Me.Rdb_FacAuto_Dia.FocusCuesEnabled = False
        Me.Rdb_FacAuto_Dia.ForeColor = System.Drawing.Color.Black
        Me.Rdb_FacAuto_Dia.Location = New System.Drawing.Point(3, 3)
        Me.Rdb_FacAuto_Dia.Name = "Rdb_FacAuto_Dia"
        Me.Rdb_FacAuto_Dia.Size = New System.Drawing.Size(224, 14)
        Me.Rdb_FacAuto_Dia.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_FacAuto_Dia.TabIndex = 141
        Me.Rdb_FacAuto_Dia.Text = "solo las de la fecha asignada (un día)"
        '
        'LabelX22
        '
        Me.LabelX22.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX22.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX22.ForeColor = System.Drawing.Color.Black
        Me.LabelX22.Location = New System.Drawing.Point(3, 56)
        Me.LabelX22.Name = "LabelX22"
        Me.LabelX22.Size = New System.Drawing.Size(119, 19)
        Me.LabelX22.TabIndex = 181
        Me.LabelX22.Text = "Modalidad que factura"
        '
        'LabelX42
        '
        Me.LabelX42.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX42.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX42.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX42.ForeColor = System.Drawing.Color.Black
        Me.LabelX42.Location = New System.Drawing.Point(0, 0)
        Me.LabelX42.Name = "LabelX42"
        Me.LabelX42.Size = New System.Drawing.Size(410, 19)
        Me.LabelX42.TabIndex = 180
        Me.LabelX42.Text = "CIERRE DE DOCUMENTOS"
        '
        'Chk_FacAuto
        '
        Me.Chk_FacAuto.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_FacAuto.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_FacAuto.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_FacAuto.ForeColor = System.Drawing.Color.Black
        Me.Chk_FacAuto.Location = New System.Drawing.Point(3, 25)
        Me.Chk_FacAuto.Name = "Chk_FacAuto"
        Me.Chk_FacAuto.Size = New System.Drawing.Size(273, 19)
        Me.Chk_FacAuto.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_FacAuto.TabIndex = 178
        Me.Chk_FacAuto.Tag = "12"
        Me.Chk_FacAuto.Text = "Habilitado"
        '
        'Line15
        '
        Me.Line15.BackColor = System.Drawing.Color.Transparent
        Me.Line15.ForeColor = System.Drawing.Color.Black
        Me.Line15.Location = New System.Drawing.Point(3, 36)
        Me.Line15.Name = "Line15"
        Me.Line15.Size = New System.Drawing.Size(426, 23)
        Me.Line15.TabIndex = 187
        Me.Line15.Text = "Line15"
        '
        'Sp_FacAuto
        '
        Me.Sp_FacAuto.AttachedControl = Me.SuperTabControlPanel2
        Me.Sp_FacAuto.GlobalItem = False
        Me.Sp_FacAuto.Name = "Sp_FacAuto"
        Me.Sp_FacAuto.Tag = "12"
        Me.Sp_FacAuto.Text = "Facturación automática"
        '
        'SuperTabControlPanel14
        '
        Me.SuperTabControlPanel14.Controls.Add(Me.Line12)
        Me.SuperTabControlPanel14.Controls.Add(Me.LabelX8)
        Me.SuperTabControlPanel14.Controls.Add(Me.Chk_Wordpress_Stock)
        Me.SuperTabControlPanel14.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel14.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel14.Name = "SuperTabControlPanel14"
        Me.SuperTabControlPanel14.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel14.TabIndex = 0
        Me.SuperTabControlPanel14.TabItem = Me.Sp_Wordpress_Stock
        '
        'Line12
        '
        Me.Line12.BackColor = System.Drawing.Color.Transparent
        Me.Line12.ForeColor = System.Drawing.Color.Black
        Me.Line12.Location = New System.Drawing.Point(3, 61)
        Me.Line12.Name = "Line12"
        Me.Line12.Size = New System.Drawing.Size(426, 23)
        Me.Line12.TabIndex = 171
        Me.Line12.Text = "Line12"
        '
        'LabelX8
        '
        Me.LabelX8.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX8.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX8.ForeColor = System.Drawing.Color.Black
        Me.LabelX8.Location = New System.Drawing.Point(0, 0)
        Me.LabelX8.Name = "LabelX8"
        Me.LabelX8.Size = New System.Drawing.Size(410, 19)
        Me.LabelX8.TabIndex = 170
        Me.LabelX8.Text = "WORDPRESS STOCK"
        '
        'Chk_Wordpress_Stock
        '
        Me.Chk_Wordpress_Stock.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_Wordpress_Stock.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_Wordpress_Stock.FocusCuesEnabled = False
        Me.Chk_Wordpress_Stock.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_Wordpress_Stock.ForeColor = System.Drawing.Color.Black
        Me.Chk_Wordpress_Stock.Location = New System.Drawing.Point(3, 25)
        Me.Chk_Wordpress_Stock.Name = "Chk_Wordpress_Stock"
        Me.Chk_Wordpress_Stock.Size = New System.Drawing.Size(273, 19)
        Me.Chk_Wordpress_Stock.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_Wordpress_Stock.TabIndex = 168
        Me.Chk_Wordpress_Stock.Tag = "10"
        Me.Chk_Wordpress_Stock.Text = "Habilitado"
        '
        'Sp_Wordpress_Stock
        '
        Me.Sp_Wordpress_Stock.AttachedControl = Me.SuperTabControlPanel14
        Me.Sp_Wordpress_Stock.GlobalItem = False
        Me.Sp_Wordpress_Stock.Name = "Sp_Wordpress_Stock"
        Me.Sp_Wordpress_Stock.Tag = "10"
        Me.Sp_Wordpress_Stock.Text = "Wordpress stock"
        '
        'SuperTabControlPanel13
        '
        Me.SuperTabControlPanel13.Controls.Add(Me.Line9)
        Me.SuperTabControlPanel13.Controls.Add(Me.LabelX38)
        Me.SuperTabControlPanel13.Controls.Add(Me.Chk_Wordpress_Prod)
        Me.SuperTabControlPanel13.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel13.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel13.Name = "SuperTabControlPanel13"
        Me.SuperTabControlPanel13.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel13.TabIndex = 0
        Me.SuperTabControlPanel13.TabItem = Me.Sp_Wordpress_Prod
        '
        'Line9
        '
        Me.Line9.BackColor = System.Drawing.Color.Transparent
        Me.Line9.ForeColor = System.Drawing.Color.Black
        Me.Line9.Location = New System.Drawing.Point(3, 61)
        Me.Line9.Name = "Line9"
        Me.Line9.Size = New System.Drawing.Size(426, 23)
        Me.Line9.TabIndex = 167
        Me.Line9.Text = "Line9"
        '
        'LabelX38
        '
        Me.LabelX38.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX38.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX38.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX38.ForeColor = System.Drawing.Color.Black
        Me.LabelX38.Location = New System.Drawing.Point(0, 0)
        Me.LabelX38.Name = "LabelX38"
        Me.LabelX38.Size = New System.Drawing.Size(410, 19)
        Me.LabelX38.TabIndex = 166
        Me.LabelX38.Text = "WORDPREESS SINCRONIZAR PRODUCTOS"
        '
        'Chk_Wordpress_Prod
        '
        Me.Chk_Wordpress_Prod.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_Wordpress_Prod.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_Wordpress_Prod.FocusCuesEnabled = False
        Me.Chk_Wordpress_Prod.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_Wordpress_Prod.ForeColor = System.Drawing.Color.Black
        Me.Chk_Wordpress_Prod.Location = New System.Drawing.Point(3, 25)
        Me.Chk_Wordpress_Prod.Name = "Chk_Wordpress_Prod"
        Me.Chk_Wordpress_Prod.Size = New System.Drawing.Size(273, 19)
        Me.Chk_Wordpress_Prod.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_Wordpress_Prod.TabIndex = 164
        Me.Chk_Wordpress_Prod.Tag = "9"
        Me.Chk_Wordpress_Prod.Text = "Habilitado"
        '
        'Sp_Wordpress_Prod
        '
        Me.Sp_Wordpress_Prod.AttachedControl = Me.SuperTabControlPanel13
        Me.Sp_Wordpress_Prod.GlobalItem = False
        Me.Sp_Wordpress_Prod.Name = "Sp_Wordpress_Prod"
        Me.Sp_Wordpress_Prod.Tag = "9"
        Me.Sp_Wordpress_Prod.Text = "Wordpress sinc. productos"
        '
        'Panel_01
        '
        Me.Panel_01.CanvasColor = System.Drawing.SystemColors.Control
        Me.Panel_01.Controls.Add(Me.LabelX6)
        Me.Panel_01.Controls.Add(Me.Chk_ConsStock)
        Me.Panel_01.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel_01.Controls.Add(Me.PictureBox6)
        Me.Panel_01.Controls.Add(Me.Line11)
        Me.Panel_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel_01.Location = New System.Drawing.Point(205, 0)
        Me.Panel_01.Name = "Panel_01"
        Me.Panel_01.Size = New System.Drawing.Size(410, 474)
        Me.Panel_01.TabIndex = 1
        Me.Panel_01.TabItem = Me.Sp_ConsStock
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX6.ForeColor = System.Drawing.Color.Black
        Me.LabelX6.Location = New System.Drawing.Point(0, 0)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(410, 19)
        Me.LabelX6.TabIndex = 156
        Me.LabelX6.Text = "CONSOLIDACION DE STOCK"
        '
        'Chk_ConsStock
        '
        Me.Chk_ConsStock.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ConsStock.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ConsStock.FocusCuesEnabled = False
        Me.Chk_ConsStock.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_ConsStock.ForeColor = System.Drawing.Color.Black
        Me.Chk_ConsStock.Location = New System.Drawing.Point(3, 25)
        Me.Chk_ConsStock.Name = "Chk_ConsStock"
        Me.Chk_ConsStock.Size = New System.Drawing.Size(273, 19)
        Me.Chk_ConsStock.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ConsStock.TabIndex = 154
        Me.Chk_ConsStock.Tag = "8"
        Me.Chk_ConsStock.Text = "Habilitado"
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 144.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Rdb_Cons_Stock_Mov_Hoy, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Rdb_Cons_Stock_Todos, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LabelX7, 0, 0)
        Me.TableLayoutPanel1.ForeColor = System.Drawing.Color.Black
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 81)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(298, 27)
        Me.TableLayoutPanel1.TabIndex = 17
        '
        'Rdb_Cons_Stock_Mov_Hoy
        '
        Me.Rdb_Cons_Stock_Mov_Hoy.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_Cons_Stock_Mov_Hoy.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_Cons_Stock_Mov_Hoy.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_Cons_Stock_Mov_Hoy.FocusCuesEnabled = False
        Me.Rdb_Cons_Stock_Mov_Hoy.ForeColor = System.Drawing.Color.Black
        Me.Rdb_Cons_Stock_Mov_Hoy.Location = New System.Drawing.Point(157, 3)
        Me.Rdb_Cons_Stock_Mov_Hoy.Name = "Rdb_Cons_Stock_Mov_Hoy"
        Me.Rdb_Cons_Stock_Mov_Hoy.Size = New System.Drawing.Size(131, 21)
        Me.Rdb_Cons_Stock_Mov_Hoy.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_Cons_Stock_Mov_Hoy.TabIndex = 19
        Me.Rdb_Cons_Stock_Mov_Hoy.Text = "Con movimientos hoy"
        '
        'Rdb_Cons_Stock_Todos
        '
        Me.Rdb_Cons_Stock_Todos.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Rdb_Cons_Stock_Todos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Rdb_Cons_Stock_Todos.CheckBoxStyle = DevComponents.DotNetBar.eCheckBoxStyle.RadioButton
        Me.Rdb_Cons_Stock_Todos.Checked = True
        Me.Rdb_Cons_Stock_Todos.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Rdb_Cons_Stock_Todos.CheckValue = "Y"
        Me.Rdb_Cons_Stock_Todos.FocusCuesEnabled = False
        Me.Rdb_Cons_Stock_Todos.ForeColor = System.Drawing.Color.Black
        Me.Rdb_Cons_Stock_Todos.Location = New System.Drawing.Point(80, 3)
        Me.Rdb_Cons_Stock_Todos.Name = "Rdb_Cons_Stock_Todos"
        Me.Rdb_Cons_Stock_Todos.Size = New System.Drawing.Size(59, 21)
        Me.Rdb_Cons_Stock_Todos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Rdb_Cons_Stock_Todos.TabIndex = 18
        Me.Rdb_Cons_Stock_Todos.Text = "Todos"
        '
        'LabelX7
        '
        Me.LabelX7.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX7.ForeColor = System.Drawing.Color.Black
        Me.LabelX7.Location = New System.Drawing.Point(3, 3)
        Me.LabelX7.Name = "LabelX7"
        Me.LabelX7.Size = New System.Drawing.Size(60, 21)
        Me.LabelX7.TabIndex = 35
        Me.LabelX7.Text = "Productos:"
        '
        'PictureBox6
        '
        Me.PictureBox6.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox6.ForeColor = System.Drawing.Color.Black
        Me.PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), System.Drawing.Image)
        Me.PictureBox6.Location = New System.Drawing.Point(517, 5)
        Me.PictureBox6.Name = "PictureBox6"
        Me.PictureBox6.Size = New System.Drawing.Size(17, 19)
        Me.PictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox6.TabIndex = 59
        Me.PictureBox6.TabStop = False
        '
        'Line11
        '
        Me.Line11.BackColor = System.Drawing.Color.Transparent
        Me.Line11.ForeColor = System.Drawing.Color.Black
        Me.Line11.Location = New System.Drawing.Point(3, 61)
        Me.Line11.Name = "Line11"
        Me.Line11.Size = New System.Drawing.Size(433, 23)
        Me.Line11.TabIndex = 157
        Me.Line11.Text = "Line11"
        '
        'Sp_ConsStock
        '
        Me.Sp_ConsStock.AttachedControl = Me.Panel_01
        Me.Sp_ConsStock.GlobalItem = False
        Me.Sp_ConsStock.Name = "Sp_ConsStock"
        Me.Sp_ConsStock.Tag = "8"
        Me.Sp_ConsStock.Text = "Consolidación de stock"
        '
        'SuperTabControlPanel16
        '
        Me.SuperTabControlPanel16.Controls.Add(Me.LabelX37)
        Me.SuperTabControlPanel16.Controls.Add(Me.Chk_ListasProgramadas)
        Me.SuperTabControlPanel16.Controls.Add(Me.Line16)
        Me.SuperTabControlPanel16.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel16.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel16.Name = "SuperTabControlPanel16"
        Me.SuperTabControlPanel16.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel16.TabIndex = 0
        Me.SuperTabControlPanel16.TabItem = Me.Sp_ListasProgramadas
        '
        'LabelX37
        '
        Me.LabelX37.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX37.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX37.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX37.ForeColor = System.Drawing.Color.Black
        Me.LabelX37.Location = New System.Drawing.Point(0, 0)
        Me.LabelX37.Name = "LabelX37"
        Me.LabelX37.Size = New System.Drawing.Size(410, 19)
        Me.LabelX37.TabIndex = 142
        Me.LabelX37.Text = "LISTAS PROGRAMADAS"
        '
        'Chk_ListasProgramadas
        '
        Me.Chk_ListasProgramadas.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ListasProgramadas.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ListasProgramadas.FocusCuesEnabled = False
        Me.Chk_ListasProgramadas.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_ListasProgramadas.ForeColor = System.Drawing.Color.Black
        Me.Chk_ListasProgramadas.Location = New System.Drawing.Point(3, 25)
        Me.Chk_ListasProgramadas.Name = "Chk_ListasProgramadas"
        Me.Chk_ListasProgramadas.Size = New System.Drawing.Size(273, 19)
        Me.Chk_ListasProgramadas.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ListasProgramadas.TabIndex = 138
        Me.Chk_ListasProgramadas.Tag = "0"
        Me.Chk_ListasProgramadas.Text = "Habilitado"
        '
        'Line16
        '
        Me.Line16.BackColor = System.Drawing.Color.Transparent
        Me.Line16.ForeColor = System.Drawing.Color.Black
        Me.Line16.Location = New System.Drawing.Point(3, 61)
        Me.Line16.Name = "Line16"
        Me.Line16.Size = New System.Drawing.Size(426, 23)
        Me.Line16.TabIndex = 143
        Me.Line16.Text = "Line16"
        '
        'Sp_ListasProgramadas
        '
        Me.Sp_ListasProgramadas.AttachedControl = Me.SuperTabControlPanel16
        Me.Sp_ListasProgramadas.GlobalItem = False
        Me.Sp_ListasProgramadas.Name = "Sp_ListasProgramadas"
        Me.Sp_ListasProgramadas.Text = "Listas programadas"
        '
        'SuperTabControlPanel12
        '
        Me.SuperTabControlPanel12.Controls.Add(Me.Txt_DirArchivarDoc)
        Me.SuperTabControlPanel12.Controls.Add(Me.LabelX36)
        Me.SuperTabControlPanel12.Controls.Add(Me.Line8)
        Me.SuperTabControlPanel12.Controls.Add(Me.LabelX35)
        Me.SuperTabControlPanel12.Controls.Add(Me.Chk_ArchivarDoc)
        Me.SuperTabControlPanel12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel12.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel12.Name = "SuperTabControlPanel12"
        Me.SuperTabControlPanel12.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel12.TabIndex = 0
        Me.SuperTabControlPanel12.TabItem = Me.Sp_ArchivarDoc
        '
        'Txt_DirArchivarDoc
        '
        Me.Txt_DirArchivarDoc.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_DirArchivarDoc.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_DirArchivarDoc.Border.Class = "TextBoxBorder"
        Me.Txt_DirArchivarDoc.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_DirArchivarDoc.ButtonCustom.Image = CType(resources.GetObject("Txt_DirArchivarDoc.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_DirArchivarDoc.ButtonCustom.Visible = True
        Me.Txt_DirArchivarDoc.ButtonCustom2.Image = CType(resources.GetObject("Txt_DirArchivarDoc.ButtonCustom2.Image"), System.Drawing.Image)
        Me.Txt_DirArchivarDoc.ButtonCustom2.Visible = True
        Me.Txt_DirArchivarDoc.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_DirArchivarDoc.ForeColor = System.Drawing.Color.Black
        Me.Txt_DirArchivarDoc.Location = New System.Drawing.Point(3, 97)
        Me.Txt_DirArchivarDoc.Name = "Txt_DirArchivarDoc"
        Me.Txt_DirArchivarDoc.PreventEnterBeep = True
        Me.Txt_DirArchivarDoc.ReadOnly = True
        Me.Txt_DirArchivarDoc.Size = New System.Drawing.Size(191, 22)
        Me.Txt_DirArchivarDoc.TabIndex = 164
        Me.Txt_DirArchivarDoc.TabStop = False
        Me.Txt_DirArchivarDoc.Tag = "Lunes"
        '
        'LabelX36
        '
        Me.LabelX36.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX36.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX36.ForeColor = System.Drawing.Color.Black
        Me.LabelX36.Location = New System.Drawing.Point(3, 79)
        Me.LabelX36.Name = "LabelX36"
        Me.LabelX36.Size = New System.Drawing.Size(376, 23)
        Me.LabelX36.TabIndex = 163
        Me.LabelX36.Text = "Carpeta destino: ..."
        '
        'Line8
        '
        Me.Line8.BackColor = System.Drawing.Color.Transparent
        Me.Line8.ForeColor = System.Drawing.Color.Black
        Me.Line8.Location = New System.Drawing.Point(3, 61)
        Me.Line8.Name = "Line8"
        Me.Line8.Size = New System.Drawing.Size(426, 23)
        Me.Line8.TabIndex = 161
        Me.Line8.Text = "Line8"
        '
        'LabelX35
        '
        Me.LabelX35.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX35.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX35.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX35.ForeColor = System.Drawing.Color.Black
        Me.LabelX35.Location = New System.Drawing.Point(0, 0)
        Me.LabelX35.Name = "LabelX35"
        Me.LabelX35.Size = New System.Drawing.Size(410, 19)
        Me.LabelX35.TabIndex = 160
        Me.LabelX35.Text = "SOLICITUD DE PRODUCTOS A BODEGA"
        '
        'Chk_ArchivarDoc
        '
        Me.Chk_ArchivarDoc.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ArchivarDoc.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ArchivarDoc.FocusCuesEnabled = False
        Me.Chk_ArchivarDoc.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_ArchivarDoc.ForeColor = System.Drawing.Color.Black
        Me.Chk_ArchivarDoc.Location = New System.Drawing.Point(3, 25)
        Me.Chk_ArchivarDoc.Name = "Chk_ArchivarDoc"
        Me.Chk_ArchivarDoc.Size = New System.Drawing.Size(273, 19)
        Me.Chk_ArchivarDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ArchivarDoc.TabIndex = 158
        Me.Chk_ArchivarDoc.Tag = "7"
        Me.Chk_ArchivarDoc.Text = "Habilitado"
        '
        'Sp_ArchivarDoc
        '
        Me.Sp_ArchivarDoc.AttachedControl = Me.SuperTabControlPanel12
        Me.Sp_ArchivarDoc.GlobalItem = False
        Me.Sp_ArchivarDoc.Name = "Sp_ArchivarDoc"
        Me.Sp_ArchivarDoc.Tag = "7"
        Me.Sp_ArchivarDoc.Text = "Archivar documentos"
        '
        'SuperTabControlPanel11
        '
        Me.SuperTabControlPanel11.Controls.Add(Me.Line7)
        Me.SuperTabControlPanel11.Controls.Add(Me.LabelX33)
        Me.SuperTabControlPanel11.Controls.Add(Me.Chk_ImporDTESII)
        Me.SuperTabControlPanel11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel11.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel11.Name = "SuperTabControlPanel11"
        Me.SuperTabControlPanel11.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel11.TabIndex = 0
        Me.SuperTabControlPanel11.TabItem = Me.Sp_ImporDTESII
        '
        'Line7
        '
        Me.Line7.BackColor = System.Drawing.Color.Transparent
        Me.Line7.ForeColor = System.Drawing.Color.Black
        Me.Line7.Location = New System.Drawing.Point(3, 61)
        Me.Line7.Name = "Line7"
        Me.Line7.Size = New System.Drawing.Size(426, 23)
        Me.Line7.TabIndex = 157
        Me.Line7.Text = "Line7"
        '
        'LabelX33
        '
        Me.LabelX33.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX33.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX33.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX33.ForeColor = System.Drawing.Color.Black
        Me.LabelX33.Location = New System.Drawing.Point(0, 0)
        Me.LabelX33.Name = "LabelX33"
        Me.LabelX33.Size = New System.Drawing.Size(410, 19)
        Me.LabelX33.TabIndex = 156
        Me.LabelX33.Text = "IMPORTAR LIBRO SII"
        '
        'Chk_ImporDTESII
        '
        Me.Chk_ImporDTESII.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ImporDTESII.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ImporDTESII.FocusCuesEnabled = False
        Me.Chk_ImporDTESII.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_ImporDTESII.ForeColor = System.Drawing.Color.Black
        Me.Chk_ImporDTESII.Location = New System.Drawing.Point(3, 25)
        Me.Chk_ImporDTESII.Name = "Chk_ImporDTESII"
        Me.Chk_ImporDTESII.Size = New System.Drawing.Size(273, 19)
        Me.Chk_ImporDTESII.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ImporDTESII.TabIndex = 154
        Me.Chk_ImporDTESII.Tag = "6"
        Me.Chk_ImporDTESII.Text = "Habilitado"
        '
        'Sp_ImporDTESII
        '
        Me.Sp_ImporDTESII.AttachedControl = Me.SuperTabControlPanel11
        Me.Sp_ImporDTESII.GlobalItem = False
        Me.Sp_ImporDTESII.Name = "Sp_ImporDTESII"
        Me.Sp_ImporDTESII.Tag = "6"
        Me.Sp_ImporDTESII.Text = "Importar libro SII"
        '
        'Panel_02
        '
        Me.Panel_02.Controls.Add(Me.Line10)
        Me.Panel_02.Controls.Add(Me.LabelX10)
        Me.Panel_02.Controls.Add(Me.Chk_Prestashop_Total)
        Me.Panel_02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel_02.Location = New System.Drawing.Point(205, 0)
        Me.Panel_02.Name = "Panel_02"
        Me.Panel_02.Size = New System.Drawing.Size(410, 474)
        Me.Panel_02.TabIndex = 0
        Me.Panel_02.TabItem = Me.Sp_Prestashop_Total
        '
        'Line10
        '
        Me.Line10.BackColor = System.Drawing.Color.Transparent
        Me.Line10.ForeColor = System.Drawing.Color.Black
        Me.Line10.Location = New System.Drawing.Point(3, 61)
        Me.Line10.Name = "Line10"
        Me.Line10.Size = New System.Drawing.Size(426, 23)
        Me.Line10.TabIndex = 157
        Me.Line10.Text = "Line10"
        '
        'LabelX10
        '
        Me.LabelX10.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX10.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX10.ForeColor = System.Drawing.Color.Black
        Me.LabelX10.Location = New System.Drawing.Point(0, 0)
        Me.LabelX10.Name = "LabelX10"
        Me.LabelX10.Size = New System.Drawing.Size(410, 19)
        Me.LabelX10.TabIndex = 156
        Me.LabelX10.Text = "PRESTASHOP ORDENES"
        '
        'Chk_Prestashop_Total
        '
        Me.Chk_Prestashop_Total.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_Prestashop_Total.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_Prestashop_Total.FocusCuesEnabled = False
        Me.Chk_Prestashop_Total.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_Prestashop_Total.ForeColor = System.Drawing.Color.Black
        Me.Chk_Prestashop_Total.Location = New System.Drawing.Point(3, 25)
        Me.Chk_Prestashop_Total.Name = "Chk_Prestashop_Total"
        Me.Chk_Prestashop_Total.Size = New System.Drawing.Size(273, 19)
        Me.Chk_Prestashop_Total.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_Prestashop_Total.TabIndex = 154
        Me.Chk_Prestashop_Total.Tag = "5"
        Me.Chk_Prestashop_Total.Text = "Habilitado"
        '
        'Sp_Prestashop_Total
        '
        Me.Sp_Prestashop_Total.AttachedControl = Me.Panel_02
        Me.Sp_Prestashop_Total.GlobalItem = False
        Me.Sp_Prestashop_Total.Name = "Sp_Prestashop_Total"
        Me.Sp_Prestashop_Total.Tag = "5"
        Me.Sp_Prestashop_Total.Text = "Prestashop Actualización total"
        '
        'SuperTabControlPanel10
        '
        Me.SuperTabControlPanel10.Controls.Add(Me.Line6)
        Me.SuperTabControlPanel10.Controls.Add(Me.LabelX34)
        Me.SuperTabControlPanel10.Controls.Add(Me.Chk_Prestashop_Order)
        Me.SuperTabControlPanel10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel10.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel10.Name = "SuperTabControlPanel10"
        Me.SuperTabControlPanel10.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel10.TabIndex = 0
        Me.SuperTabControlPanel10.TabItem = Me.Sp_Prestashop_Order
        '
        'Line6
        '
        Me.Line6.BackColor = System.Drawing.Color.Transparent
        Me.Line6.ForeColor = System.Drawing.Color.Black
        Me.Line6.Location = New System.Drawing.Point(3, 61)
        Me.Line6.Name = "Line6"
        Me.Line6.Size = New System.Drawing.Size(426, 23)
        Me.Line6.TabIndex = 153
        Me.Line6.Text = "Line6"
        '
        'LabelX34
        '
        Me.LabelX34.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX34.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX34.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX34.ForeColor = System.Drawing.Color.Black
        Me.LabelX34.Location = New System.Drawing.Point(0, 0)
        Me.LabelX34.Name = "LabelX34"
        Me.LabelX34.Size = New System.Drawing.Size(410, 19)
        Me.LabelX34.TabIndex = 152
        Me.LabelX34.Text = "PRESTASHOP ORDENES"
        '
        'Chk_Prestashop_Order
        '
        Me.Chk_Prestashop_Order.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_Prestashop_Order.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_Prestashop_Order.FocusCuesEnabled = False
        Me.Chk_Prestashop_Order.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_Prestashop_Order.ForeColor = System.Drawing.Color.Black
        Me.Chk_Prestashop_Order.Location = New System.Drawing.Point(3, 25)
        Me.Chk_Prestashop_Order.Name = "Chk_Prestashop_Order"
        Me.Chk_Prestashop_Order.Size = New System.Drawing.Size(273, 19)
        Me.Chk_Prestashop_Order.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_Prestashop_Order.TabIndex = 150
        Me.Chk_Prestashop_Order.Tag = "4"
        Me.Chk_Prestashop_Order.Text = "Habilitado"
        '
        'Sp_Prestashop_Order
        '
        Me.Sp_Prestashop_Order.AttachedControl = Me.SuperTabControlPanel10
        Me.Sp_Prestashop_Order.GlobalItem = False
        Me.Sp_Prestashop_Order.Name = "Sp_Prestashop_Order"
        Me.Sp_Prestashop_Order.Tag = "4"
        Me.Sp_Prestashop_Order.Text = "Prestashop ordenes"
        '
        'SuperTabControlPanel8
        '
        Me.SuperTabControlPanel8.Controls.Add(Me.LabelX18)
        Me.SuperTabControlPanel8.Controls.Add(Me.Btn_Filtro_Doc_Prestashop)
        Me.SuperTabControlPanel8.Controls.Add(Me.LabelX29)
        Me.SuperTabControlPanel8.Controls.Add(Me.Chk_Prestashop_Prod)
        Me.SuperTabControlPanel8.Controls.Add(Me.Line4)
        Me.SuperTabControlPanel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel8.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel8.Name = "SuperTabControlPanel8"
        Me.SuperTabControlPanel8.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel8.TabIndex = 0
        Me.SuperTabControlPanel8.TabItem = Me.Sp_Prestashop_Prod
        '
        'LabelX18
        '
        Me.LabelX18.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX18.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX18.ForeColor = System.Drawing.Color.Black
        Me.LabelX18.Location = New System.Drawing.Point(49, 75)
        Me.LabelX18.Name = "LabelX18"
        Me.LabelX18.Size = New System.Drawing.Size(188, 23)
        Me.LabelX18.TabIndex = 155
        Me.LabelX18.Text = "Configurar documentos"
        '
        'Btn_Filtro_Doc_Prestashop
        '
        Me.Btn_Filtro_Doc_Prestashop.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Filtro_Doc_Prestashop.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Filtro_Doc_Prestashop.Location = New System.Drawing.Point(3, 75)
        Me.Btn_Filtro_Doc_Prestashop.Name = "Btn_Filtro_Doc_Prestashop"
        Me.Btn_Filtro_Doc_Prestashop.Size = New System.Drawing.Size(40, 23)
        Me.Btn_Filtro_Doc_Prestashop.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Filtro_Doc_Prestashop.TabIndex = 154
        Me.Btn_Filtro_Doc_Prestashop.Text = "..."
        '
        'LabelX29
        '
        Me.LabelX29.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX29.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX29.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX29.ForeColor = System.Drawing.Color.Black
        Me.LabelX29.Location = New System.Drawing.Point(0, 0)
        Me.LabelX29.Name = "LabelX29"
        Me.LabelX29.Size = New System.Drawing.Size(410, 19)
        Me.LabelX29.TabIndex = 146
        Me.LabelX29.Text = "PRESTASHOP SINCRONIZAR PRODUCTOS"
        '
        'Chk_Prestashop_Prod
        '
        Me.Chk_Prestashop_Prod.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_Prestashop_Prod.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_Prestashop_Prod.FocusCuesEnabled = False
        Me.Chk_Prestashop_Prod.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_Prestashop_Prod.ForeColor = System.Drawing.Color.Black
        Me.Chk_Prestashop_Prod.Location = New System.Drawing.Point(3, 25)
        Me.Chk_Prestashop_Prod.Name = "Chk_Prestashop_Prod"
        Me.Chk_Prestashop_Prod.Size = New System.Drawing.Size(273, 19)
        Me.Chk_Prestashop_Prod.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_Prestashop_Prod.TabIndex = 144
        Me.Chk_Prestashop_Prod.Tag = "3"
        Me.Chk_Prestashop_Prod.Text = "Habilitado"
        '
        'Line4
        '
        Me.Line4.BackColor = System.Drawing.Color.Transparent
        Me.Line4.ForeColor = System.Drawing.Color.Black
        Me.Line4.Location = New System.Drawing.Point(3, 61)
        Me.Line4.Name = "Line4"
        Me.Line4.Size = New System.Drawing.Size(426, 23)
        Me.Line4.TabIndex = 147
        Me.Line4.Text = "Line4"
        '
        'Sp_Prestashop_Prod
        '
        Me.Sp_Prestashop_Prod.AttachedControl = Me.SuperTabControlPanel8
        Me.Sp_Prestashop_Prod.GlobalItem = False
        Me.Sp_Prestashop_Prod.Name = "Sp_Prestashop_Prod"
        Me.Sp_Prestashop_Prod.Tag = "3"
        Me.Sp_Prestashop_Prod.Text = "Prestashop sinc. productos"
        '
        'SuperTabControlPanel7
        '
        Me.SuperTabControlPanel7.Controls.Add(Me.Txt_ImpSolProdBod)
        Me.SuperTabControlPanel7.Controls.Add(Me.LabelX12)
        Me.SuperTabControlPanel7.Controls.Add(Me.LabelX3)
        Me.SuperTabControlPanel7.Controls.Add(Me.Chk_SolProdBod)
        Me.SuperTabControlPanel7.Controls.Add(Me.Line3)
        Me.SuperTabControlPanel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel7.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel7.Name = "SuperTabControlPanel7"
        Me.SuperTabControlPanel7.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel7.TabIndex = 0
        Me.SuperTabControlPanel7.TabItem = Me.Sp_SolProdBod
        '
        'Txt_ImpSolProdBod
        '
        Me.Txt_ImpSolProdBod.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_ImpSolProdBod.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_ImpSolProdBod.Border.Class = "TextBoxBorder"
        Me.Txt_ImpSolProdBod.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_ImpSolProdBod.ButtonCustom.Image = CType(resources.GetObject("Txt_ImpSolProdBod.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_ImpSolProdBod.ButtonCustom.Visible = True
        Me.Txt_ImpSolProdBod.ButtonCustom2.Image = CType(resources.GetObject("Txt_ImpSolProdBod.ButtonCustom2.Image"), System.Drawing.Image)
        Me.Txt_ImpSolProdBod.ButtonCustom2.Visible = True
        Me.Txt_ImpSolProdBod.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_ImpSolProdBod.ForeColor = System.Drawing.Color.Black
        Me.Txt_ImpSolProdBod.Location = New System.Drawing.Point(3, 97)
        Me.Txt_ImpSolProdBod.Name = "Txt_ImpSolProdBod"
        Me.Txt_ImpSolProdBod.PreventEnterBeep = True
        Me.Txt_ImpSolProdBod.ReadOnly = True
        Me.Txt_ImpSolProdBod.Size = New System.Drawing.Size(394, 22)
        Me.Txt_ImpSolProdBod.TabIndex = 157
        Me.Txt_ImpSolProdBod.TabStop = False
        Me.Txt_ImpSolProdBod.Tag = "Lunes"
        '
        'LabelX12
        '
        Me.LabelX12.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX12.ForeColor = System.Drawing.Color.Black
        Me.LabelX12.Location = New System.Drawing.Point(6, 77)
        Me.LabelX12.Name = "LabelX12"
        Me.LabelX12.Size = New System.Drawing.Size(188, 23)
        Me.LabelX12.TabIndex = 156
        Me.LabelX12.Text = "Impresora"
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX3.ForeColor = System.Drawing.Color.Black
        Me.LabelX3.Location = New System.Drawing.Point(0, 0)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(410, 19)
        Me.LabelX3.TabIndex = 140
        Me.LabelX3.Text = "SOLICITUD DE PRODUCTOS A BODEGA"
        '
        'Chk_SolProdBod
        '
        Me.Chk_SolProdBod.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_SolProdBod.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_SolProdBod.FocusCuesEnabled = False
        Me.Chk_SolProdBod.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_SolProdBod.ForeColor = System.Drawing.Color.Black
        Me.Chk_SolProdBod.Location = New System.Drawing.Point(3, 25)
        Me.Chk_SolProdBod.Name = "Chk_SolProdBod"
        Me.Chk_SolProdBod.Size = New System.Drawing.Size(273, 19)
        Me.Chk_SolProdBod.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_SolProdBod.TabIndex = 136
        Me.Chk_SolProdBod.Tag = "15"
        Me.Chk_SolProdBod.Text = "Habilitado"
        '
        'Line3
        '
        Me.Line3.BackColor = System.Drawing.Color.Transparent
        Me.Line3.ForeColor = System.Drawing.Color.Black
        Me.Line3.Location = New System.Drawing.Point(3, 61)
        Me.Line3.Name = "Line3"
        Me.Line3.Size = New System.Drawing.Size(426, 23)
        Me.Line3.TabIndex = 141
        Me.Line3.Text = "Line3"
        '
        'Sp_SolProdBod
        '
        Me.Sp_SolProdBod.AttachedControl = Me.SuperTabControlPanel7
        Me.Sp_SolProdBod.GlobalItem = False
        Me.Sp_SolProdBod.Name = "Sp_SolProdBod"
        Me.Sp_SolProdBod.Tag = "15"
        Me.Sp_SolProdBod.Text = "Solicitud de productos a bodega"
        '
        'SuperTabControlPanel9
        '
        Me.SuperTabControlPanel9.Controls.Add(Me.LabelX30)
        Me.SuperTabControlPanel9.Controls.Add(Me.LabelX31)
        Me.SuperTabControlPanel9.Controls.Add(Me.LabelX32)
        Me.SuperTabControlPanel9.Controls.Add(Me.Btn_Filtro_Doc_Picking_X_Usuario)
        Me.SuperTabControlPanel9.Controls.Add(Me.Btn_Filtro_Doc_Picking)
        Me.SuperTabControlPanel9.Controls.Add(Me.Chk_ColaImpPick)
        Me.SuperTabControlPanel9.Controls.Add(Me.Line5)
        Me.SuperTabControlPanel9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel9.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel9.Name = "SuperTabControlPanel9"
        Me.SuperTabControlPanel9.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel9.TabIndex = 0
        Me.SuperTabControlPanel9.TabItem = Me.Sp_ColaImpPick
        '
        'LabelX30
        '
        Me.LabelX30.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX30.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX30.ForeColor = System.Drawing.Color.Black
        Me.LabelX30.Location = New System.Drawing.Point(49, 110)
        Me.LabelX30.Name = "LabelX30"
        Me.LabelX30.Size = New System.Drawing.Size(188, 23)
        Me.LabelX30.TabIndex = 147
        Me.LabelX30.Text = "Configurar documentos por usuarios"
        '
        'LabelX31
        '
        Me.LabelX31.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX31.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX31.ForeColor = System.Drawing.Color.Black
        Me.LabelX31.Location = New System.Drawing.Point(49, 81)
        Me.LabelX31.Name = "LabelX31"
        Me.LabelX31.Size = New System.Drawing.Size(188, 23)
        Me.LabelX31.TabIndex = 146
        Me.LabelX31.Text = "Configurar documentos"
        '
        'LabelX32
        '
        Me.LabelX32.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX32.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX32.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX32.ForeColor = System.Drawing.Color.Black
        Me.LabelX32.Location = New System.Drawing.Point(0, 0)
        Me.LabelX32.Name = "LabelX32"
        Me.LabelX32.Size = New System.Drawing.Size(410, 19)
        Me.LabelX32.TabIndex = 144
        Me.LabelX32.Text = "COLA IMPRESION DE PICKING"
        '
        'Btn_Filtro_Doc_Picking_X_Usuario
        '
        Me.Btn_Filtro_Doc_Picking_X_Usuario.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Filtro_Doc_Picking_X_Usuario.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Filtro_Doc_Picking_X_Usuario.Location = New System.Drawing.Point(3, 111)
        Me.Btn_Filtro_Doc_Picking_X_Usuario.Name = "Btn_Filtro_Doc_Picking_X_Usuario"
        Me.Btn_Filtro_Doc_Picking_X_Usuario.Size = New System.Drawing.Size(40, 23)
        Me.Btn_Filtro_Doc_Picking_X_Usuario.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Filtro_Doc_Picking_X_Usuario.TabIndex = 142
        Me.Btn_Filtro_Doc_Picking_X_Usuario.Text = "..."
        '
        'Btn_Filtro_Doc_Picking
        '
        Me.Btn_Filtro_Doc_Picking.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Filtro_Doc_Picking.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Filtro_Doc_Picking.Location = New System.Drawing.Point(3, 81)
        Me.Btn_Filtro_Doc_Picking.Name = "Btn_Filtro_Doc_Picking"
        Me.Btn_Filtro_Doc_Picking.Size = New System.Drawing.Size(40, 23)
        Me.Btn_Filtro_Doc_Picking.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Filtro_Doc_Picking.TabIndex = 141
        Me.Btn_Filtro_Doc_Picking.Text = "..."
        '
        'Chk_ColaImpPick
        '
        Me.Chk_ColaImpPick.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ColaImpPick.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ColaImpPick.FocusCuesEnabled = False
        Me.Chk_ColaImpPick.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_ColaImpPick.ForeColor = System.Drawing.Color.Black
        Me.Chk_ColaImpPick.Location = New System.Drawing.Point(3, 25)
        Me.Chk_ColaImpPick.Name = "Chk_ColaImpPick"
        Me.Chk_ColaImpPick.Size = New System.Drawing.Size(273, 19)
        Me.Chk_ColaImpPick.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ColaImpPick.TabIndex = 140
        Me.Chk_ColaImpPick.Tag = "2"
        Me.Chk_ColaImpPick.Text = "Habilitado"
        '
        'Line5
        '
        Me.Line5.BackColor = System.Drawing.Color.Transparent
        Me.Line5.ForeColor = System.Drawing.Color.Black
        Me.Line5.Location = New System.Drawing.Point(3, 61)
        Me.Line5.Name = "Line5"
        Me.Line5.Size = New System.Drawing.Size(426, 23)
        Me.Line5.TabIndex = 145
        Me.Line5.Text = "Line5"
        '
        'Sp_ColaImpPick
        '
        Me.Sp_ColaImpPick.AttachedControl = Me.SuperTabControlPanel9
        Me.Sp_ColaImpPick.GlobalItem = False
        Me.Sp_ColaImpPick.Name = "Sp_ColaImpPick"
        Me.Sp_ColaImpPick.Tag = "2"
        Me.Sp_ColaImpPick.Text = "Cola impresión picking"
        '
        'SuperTabControlPanel15
        '
        Me.SuperTabControlPanel15.Controls.Add(Me.Chk_ColaImpImprmirTodoNodejarCola)
        Me.SuperTabControlPanel15.Controls.Add(Me.LabelX13)
        Me.SuperTabControlPanel15.Controls.Add(Me.LabelX14)
        Me.SuperTabControlPanel15.Controls.Add(Me.LabelX16)
        Me.SuperTabControlPanel15.Controls.Add(Me.Btn_Filtro_Doc_Impresion_X_Usuario)
        Me.SuperTabControlPanel15.Controls.Add(Me.Btn_Filtro_Doc_Impresion)
        Me.SuperTabControlPanel15.Controls.Add(Me.Chk_ColaImpDoc)
        Me.SuperTabControlPanel15.Controls.Add(Me.Line13)
        Me.SuperTabControlPanel15.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel15.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel15.Name = "SuperTabControlPanel15"
        Me.SuperTabControlPanel15.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel15.TabIndex = 0
        Me.SuperTabControlPanel15.TabItem = Me.Sp_ColaImpDoc
        '
        'Chk_ColaImpImprmirTodoNodejarCola
        '
        Me.Chk_ColaImpImprmirTodoNodejarCola.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ColaImpImprmirTodoNodejarCola.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ColaImpImprmirTodoNodejarCola.CheckBoxImageChecked = CType(resources.GetObject("Chk_ColaImpImprmirTodoNodejarCola.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_ColaImpImprmirTodoNodejarCola.FocusCuesEnabled = False
        Me.Chk_ColaImpImprmirTodoNodejarCola.ForeColor = System.Drawing.Color.Black
        Me.Chk_ColaImpImprmirTodoNodejarCola.Location = New System.Drawing.Point(3, 140)
        Me.Chk_ColaImpImprmirTodoNodejarCola.Name = "Chk_ColaImpImprmirTodoNodejarCola"
        Me.Chk_ColaImpImprmirTodoNodejarCola.Size = New System.Drawing.Size(394, 23)
        Me.Chk_ColaImpImprmirTodoNodejarCola.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ColaImpImprmirTodoNodejarCola.TabIndex = 178
        Me.Chk_ColaImpImprmirTodoNodejarCola.Text = "Imprimir siempre, no dejar documentos en cola"
        '
        'LabelX13
        '
        Me.LabelX13.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX13.ForeColor = System.Drawing.Color.Black
        Me.LabelX13.Location = New System.Drawing.Point(49, 110)
        Me.LabelX13.Name = "LabelX13"
        Me.LabelX13.Size = New System.Drawing.Size(188, 23)
        Me.LabelX13.TabIndex = 154
        Me.LabelX13.Text = "Configurar documentos por usuarios"
        '
        'LabelX14
        '
        Me.LabelX14.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX14.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX14.ForeColor = System.Drawing.Color.Black
        Me.LabelX14.Location = New System.Drawing.Point(49, 81)
        Me.LabelX14.Name = "LabelX14"
        Me.LabelX14.Size = New System.Drawing.Size(188, 23)
        Me.LabelX14.TabIndex = 153
        Me.LabelX14.Text = "Configurar documentos"
        '
        'LabelX16
        '
        Me.LabelX16.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX16.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX16.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX16.ForeColor = System.Drawing.Color.Black
        Me.LabelX16.Location = New System.Drawing.Point(0, 0)
        Me.LabelX16.Name = "LabelX16"
        Me.LabelX16.Size = New System.Drawing.Size(410, 19)
        Me.LabelX16.TabIndex = 151
        Me.LabelX16.Text = "COLA IMPRESION DE DOCUMENTOS"
        '
        'Btn_Filtro_Doc_Impresion_X_Usuario
        '
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.Location = New System.Drawing.Point(3, 111)
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.Name = "Btn_Filtro_Doc_Impresion_X_Usuario"
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.Size = New System.Drawing.Size(40, 23)
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.TabIndex = 150
        Me.Btn_Filtro_Doc_Impresion_X_Usuario.Text = "..."
        '
        'Btn_Filtro_Doc_Impresion
        '
        Me.Btn_Filtro_Doc_Impresion.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Filtro_Doc_Impresion.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Filtro_Doc_Impresion.Location = New System.Drawing.Point(3, 81)
        Me.Btn_Filtro_Doc_Impresion.Name = "Btn_Filtro_Doc_Impresion"
        Me.Btn_Filtro_Doc_Impresion.Size = New System.Drawing.Size(40, 23)
        Me.Btn_Filtro_Doc_Impresion.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Filtro_Doc_Impresion.TabIndex = 149
        Me.Btn_Filtro_Doc_Impresion.Text = "..."
        '
        'Chk_ColaImpDoc
        '
        Me.Chk_ColaImpDoc.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ColaImpDoc.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ColaImpDoc.FocusCuesEnabled = False
        Me.Chk_ColaImpDoc.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_ColaImpDoc.ForeColor = System.Drawing.Color.Black
        Me.Chk_ColaImpDoc.Location = New System.Drawing.Point(3, 25)
        Me.Chk_ColaImpDoc.Name = "Chk_ColaImpDoc"
        Me.Chk_ColaImpDoc.Size = New System.Drawing.Size(273, 19)
        Me.Chk_ColaImpDoc.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ColaImpDoc.TabIndex = 148
        Me.Chk_ColaImpDoc.Tag = "1"
        Me.Chk_ColaImpDoc.Text = "Habilitado"
        '
        'Line13
        '
        Me.Line13.BackColor = System.Drawing.Color.Transparent
        Me.Line13.ForeColor = System.Drawing.Color.Black
        Me.Line13.Location = New System.Drawing.Point(3, 61)
        Me.Line13.Name = "Line13"
        Me.Line13.Size = New System.Drawing.Size(427, 23)
        Me.Line13.TabIndex = 152
        Me.Line13.Text = "Line13"
        '
        'Sp_ColaImpDoc
        '
        Me.Sp_ColaImpDoc.AttachedControl = Me.SuperTabControlPanel15
        Me.Sp_ColaImpDoc.GlobalItem = False
        Me.Sp_ColaImpDoc.Name = "Sp_ColaImpDoc"
        Me.Sp_ColaImpDoc.Tag = "1"
        Me.Sp_ColaImpDoc.Text = "Cola impresión documentos"
        '
        'SuperTabControlPanel5
        '
        Me.SuperTabControlPanel5.Controls.Add(Me.Txt_CorreoMayoristaMinorista)
        Me.SuperTabControlPanel5.Controls.Add(Me.LabelX39)
        Me.SuperTabControlPanel5.Controls.Add(Me.Chk_ActualizarListaMayoristaMinorista)
        Me.SuperTabControlPanel5.Controls.Add(Me.Chk_EnviarSiempreLosCorreosDTE)
        Me.SuperTabControlPanel5.Controls.Add(Me.LabelX4)
        Me.SuperTabControlPanel5.Controls.Add(Me.Btn_Filtro_Doc_Correo)
        Me.SuperTabControlPanel5.Controls.Add(Me.LabelX15)
        Me.SuperTabControlPanel5.Controls.Add(Me.Input_CantCorreo)
        Me.SuperTabControlPanel5.Controls.Add(Me.LabelX1)
        Me.SuperTabControlPanel5.Controls.Add(Me.Chk_EnvioCorreo)
        Me.SuperTabControlPanel5.Controls.Add(Me.Line2)
        Me.SuperTabControlPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel5.Location = New System.Drawing.Point(205, 0)
        Me.SuperTabControlPanel5.Name = "SuperTabControlPanel5"
        Me.SuperTabControlPanel5.Size = New System.Drawing.Size(410, 474)
        Me.SuperTabControlPanel5.TabIndex = 0
        Me.SuperTabControlPanel5.TabItem = Me.Sp_EnvioCorreo
        '
        'Txt_CorreoMayoristaMinorista
        '
        Me.Txt_CorreoMayoristaMinorista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Txt_CorreoMayoristaMinorista.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_CorreoMayoristaMinorista.Border.Class = "TextBoxBorder"
        Me.Txt_CorreoMayoristaMinorista.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_CorreoMayoristaMinorista.ButtonCustom.Image = CType(resources.GetObject("Txt_CorreoMayoristaMinorista.ButtonCustom.Image"), System.Drawing.Image)
        Me.Txt_CorreoMayoristaMinorista.ButtonCustom.Visible = True
        Me.Txt_CorreoMayoristaMinorista.ButtonCustom2.Image = CType(resources.GetObject("Txt_CorreoMayoristaMinorista.ButtonCustom2.Image"), System.Drawing.Image)
        Me.Txt_CorreoMayoristaMinorista.ButtonCustom2.Visible = True
        Me.Txt_CorreoMayoristaMinorista.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_CorreoMayoristaMinorista.ForeColor = System.Drawing.Color.Black
        Me.Txt_CorreoMayoristaMinorista.Location = New System.Drawing.Point(87, 246)
        Me.Txt_CorreoMayoristaMinorista.Name = "Txt_CorreoMayoristaMinorista"
        Me.Txt_CorreoMayoristaMinorista.PreventEnterBeep = True
        Me.Txt_CorreoMayoristaMinorista.ReadOnly = True
        Me.Txt_CorreoMayoristaMinorista.Size = New System.Drawing.Size(313, 22)
        Me.Txt_CorreoMayoristaMinorista.TabIndex = 10015
        Me.Txt_CorreoMayoristaMinorista.Tag = "9999"
        Me.Txt_CorreoMayoristaMinorista.WatermarkText = "Sino hay correo en esta casilla no se enviaran correos..."
        '
        'LabelX39
        '
        Me.LabelX39.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX39.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX39.ForeColor = System.Drawing.Color.Black
        Me.LabelX39.Location = New System.Drawing.Point(3, 243)
        Me.LabelX39.Name = "LabelX39"
        Me.LabelX39.SingleLineColor = System.Drawing.Color.Transparent
        Me.LabelX39.Size = New System.Drawing.Size(87, 23)
        Me.LabelX39.TabIndex = 10016
        Me.LabelX39.Text = "Correo de envío"
        '
        'Chk_ActualizarListaMayoristaMinorista
        '
        Me.Chk_ActualizarListaMayoristaMinorista.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ActualizarListaMayoristaMinorista.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ActualizarListaMayoristaMinorista.CheckBoxImageChecked = CType(resources.GetObject("Chk_ActualizarListaMayoristaMinorista.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_ActualizarListaMayoristaMinorista.ForeColor = System.Drawing.Color.Black
        Me.Chk_ActualizarListaMayoristaMinorista.Location = New System.Drawing.Point(3, 218)
        Me.Chk_ActualizarListaMayoristaMinorista.Name = "Chk_ActualizarListaMayoristaMinorista"
        Me.Chk_ActualizarListaMayoristaMinorista.Size = New System.Drawing.Size(397, 22)
        Me.Chk_ActualizarListaMayoristaMinorista.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ActualizarListaMayoristaMinorista.TabIndex = 187
        Me.Chk_ActualizarListaMayoristaMinorista.Text = "Actualizar listas Mayorista/Minorista y enviar correo de aviso" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Chk_EnviarSiempreLosCorreosDTE
        '
        Me.Chk_EnviarSiempreLosCorreosDTE.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnviarSiempreLosCorreosDTE.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnviarSiempreLosCorreosDTE.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnviarSiempreLosCorreosDTE.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnviarSiempreLosCorreosDTE.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnviarSiempreLosCorreosDTE.Location = New System.Drawing.Point(3, 152)
        Me.Chk_EnviarSiempreLosCorreosDTE.Name = "Chk_EnviarSiempreLosCorreosDTE"
        Me.Chk_EnviarSiempreLosCorreosDTE.Size = New System.Drawing.Size(397, 22)
        Me.Chk_EnviarSiempreLosCorreosDTE.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnviarSiempreLosCorreosDTE.TabIndex = 186
        Me.Chk_EnviarSiempreLosCorreosDTE.Text = "Enviar siempre los correos con DTE sin importar la fecha de emisión."
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.ForeColor = System.Drawing.Color.Black
        Me.LabelX4.Location = New System.Drawing.Point(49, 80)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(213, 23)
        Me.LabelX4.TabIndex = 137
        Me.LabelX4.Text = "Configurar salidas de correos automáticos"
        '
        'Btn_Filtro_Doc_Correo
        '
        Me.Btn_Filtro_Doc_Correo.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Filtro_Doc_Correo.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Filtro_Doc_Correo.FocusCuesEnabled = False
        Me.Btn_Filtro_Doc_Correo.Location = New System.Drawing.Point(3, 80)
        Me.Btn_Filtro_Doc_Correo.Name = "Btn_Filtro_Doc_Correo"
        Me.Btn_Filtro_Doc_Correo.Size = New System.Drawing.Size(40, 23)
        Me.Btn_Filtro_Doc_Correo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Filtro_Doc_Correo.TabIndex = 34
        Me.Btn_Filtro_Doc_Correo.Text = "..."
        '
        'LabelX15
        '
        Me.LabelX15.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX15.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX15.ForeColor = System.Drawing.Color.Black
        Me.LabelX15.Location = New System.Drawing.Point(49, 112)
        Me.LabelX15.Name = "LabelX15"
        Me.LabelX15.Size = New System.Drawing.Size(130, 19)
        Me.LabelX15.TabIndex = 131
        Me.LabelX15.Text = "Cantidad de mail a enviar"
        '
        'Input_CantCorreo
        '
        Me.Input_CantCorreo.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_CantCorreo.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_CantCorreo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_CantCorreo.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_CantCorreo.ForeColor = System.Drawing.Color.Black
        Me.Input_CantCorreo.Location = New System.Drawing.Point(3, 109)
        Me.Input_CantCorreo.MaxValue = 60
        Me.Input_CantCorreo.MinValue = 1
        Me.Input_CantCorreo.Name = "Input_CantCorreo"
        Me.Input_CantCorreo.ShowUpDown = True
        Me.Input_CantCorreo.Size = New System.Drawing.Size(40, 22)
        Me.Input_CantCorreo.TabIndex = 130
        Me.Input_CantCorreo.Value = 30
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX1.ForeColor = System.Drawing.Color.Black
        Me.LabelX1.Location = New System.Drawing.Point(0, 0)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(410, 19)
        Me.LabelX1.TabIndex = 133
        Me.LabelX1.Text = "ENVIO DE CORREOS"
        '
        'Chk_EnvioCorreo
        '
        Me.Chk_EnvioCorreo.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_EnvioCorreo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_EnvioCorreo.CheckBoxImageChecked = CType(resources.GetObject("Chk_EnvioCorreo.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_EnvioCorreo.FocusCuesEnabled = False
        Me.Chk_EnvioCorreo.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_EnvioCorreo.ForeColor = System.Drawing.Color.Black
        Me.Chk_EnvioCorreo.Location = New System.Drawing.Point(3, 25)
        Me.Chk_EnvioCorreo.Name = "Chk_EnvioCorreo"
        Me.Chk_EnvioCorreo.Size = New System.Drawing.Size(273, 19)
        Me.Chk_EnvioCorreo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_EnvioCorreo.TabIndex = 15
        Me.Chk_EnvioCorreo.Tag = "0"
        Me.Chk_EnvioCorreo.Text = "Habilitado"
        '
        'Line2
        '
        Me.Line2.BackColor = System.Drawing.Color.Transparent
        Me.Line2.ForeColor = System.Drawing.Color.Black
        Me.Line2.Location = New System.Drawing.Point(3, 61)
        Me.Line2.Name = "Line2"
        Me.Line2.Size = New System.Drawing.Size(426, 23)
        Me.Line2.TabIndex = 136
        Me.Line2.Text = "Line2"
        '
        'Sp_EnvioCorreo
        '
        Me.Sp_EnvioCorreo.AttachedControl = Me.SuperTabControlPanel5
        Me.Sp_EnvioCorreo.GlobalItem = False
        Me.Sp_EnvioCorreo.Name = "Sp_EnvioCorreo"
        Me.Sp_EnvioCorreo.Tag = "0"
        Me.Sp_EnvioCorreo.Text = "Envío de correos"
        '
        'SuperTabControlPanel6
        '
        Me.SuperTabControlPanel6.Controls.Add(Me.LabelX9)
        Me.SuperTabControlPanel6.Controls.Add(Me.LabelX5)
        Me.SuperTabControlPanel6.Controls.Add(Me.LabelX2)
        Me.SuperTabControlPanel6.Controls.Add(Me.CheckBoxX1)
        Me.SuperTabControlPanel6.Controls.Add(Me.Line1)
        Me.SuperTabControlPanel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SuperTabControlPanel6.Location = New System.Drawing.Point(0, 0)
        Me.SuperTabControlPanel6.Name = "SuperTabControlPanel6"
        Me.SuperTabControlPanel6.Size = New System.Drawing.Size(179, 563)
        Me.SuperTabControlPanel6.TabIndex = 0
        Me.SuperTabControlPanel6.TabItem = Me.Sp_ImpDocumentos
        '
        'LabelX9
        '
        Me.LabelX9.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX9.ForeColor = System.Drawing.Color.Black
        Me.LabelX9.Location = New System.Drawing.Point(49, 110)
        Me.LabelX9.Name = "LabelX9"
        Me.LabelX9.Size = New System.Drawing.Size(188, 23)
        Me.LabelX9.TabIndex = 139
        Me.LabelX9.Text = "Configurar documentos por usuarios"
        '
        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.ForeColor = System.Drawing.Color.Black
        Me.LabelX5.Location = New System.Drawing.Point(49, 81)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(188, 23)
        Me.LabelX5.TabIndex = 138
        Me.LabelX5.Text = "Configurar documentos"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX2.ForeColor = System.Drawing.Color.Black
        Me.LabelX2.Location = New System.Drawing.Point(0, 0)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(179, 19)
        Me.LabelX2.TabIndex = 134
        Me.LabelX2.Text = "COLA IMPRESION DE DOCUMENTOS"
        '
        'CheckBoxX1
        '
        Me.CheckBoxX1.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.CheckBoxX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.CheckBoxX1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBoxX1.ForeColor = System.Drawing.Color.Black
        Me.CheckBoxX1.Location = New System.Drawing.Point(3, 25)
        Me.CheckBoxX1.Name = "CheckBoxX1"
        Me.CheckBoxX1.Size = New System.Drawing.Size(273, 19)
        Me.CheckBoxX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.CheckBoxX1.TabIndex = 16
        Me.CheckBoxX1.Text = "Habilitado"
        '
        'Line1
        '
        Me.Line1.BackColor = System.Drawing.Color.Transparent
        Me.Line1.ForeColor = System.Drawing.Color.Black
        Me.Line1.Location = New System.Drawing.Point(3, 61)
        Me.Line1.Name = "Line1"
        Me.Line1.Size = New System.Drawing.Size(426, 23)
        Me.Line1.TabIndex = 135
        Me.Line1.Text = "Line1"
        '
        'Sp_ImpDocumentos
        '
        Me.Sp_ImpDocumentos.AttachedControl = Me.SuperTabControlPanel6
        Me.Sp_ImpDocumentos.GlobalItem = False
        Me.Sp_ImpDocumentos.Name = "Sp_ImpDocumentos"
        Me.Sp_ImpDocumentos.Text = "Cola impresión documentos"
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Grabar, Me.Btn_Carpeta_Imagenes, Me.BtnCambiarDeUsuario})
        Me.Bar1.Location = New System.Drawing.Point(0, 583)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(642, 41)
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 185
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        '
        'Btn_Grabar
        '
        Me.Btn_Grabar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Grabar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Grabar.Image = CType(resources.GetObject("Btn_Grabar.Image"), System.Drawing.Image)
        Me.Btn_Grabar.ImageAlt = CType(resources.GetObject("Btn_Grabar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Grabar.Name = "Btn_Grabar"
        Me.Btn_Grabar.Tooltip = "Grabar"
        '
        'Btn_Carpeta_Imagenes
        '
        Me.Btn_Carpeta_Imagenes.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Carpeta_Imagenes.ForeColor = System.Drawing.Color.Black
        Me.Btn_Carpeta_Imagenes.Image = CType(resources.GetObject("Btn_Carpeta_Imagenes.Image"), System.Drawing.Image)
        Me.Btn_Carpeta_Imagenes.ImageAlt = CType(resources.GetObject("Btn_Carpeta_Imagenes.ImageAlt"), System.Drawing.Image)
        Me.Btn_Carpeta_Imagenes.Name = "Btn_Carpeta_Imagenes"
        Me.Btn_Carpeta_Imagenes.Tooltip = "Carpeta en donde deben de estar las imagenes"
        '
        'BtnCambiarDeUsuario
        '
        Me.BtnCambiarDeUsuario.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.BtnCambiarDeUsuario.ForeColor = System.Drawing.Color.Black
        Me.BtnCambiarDeUsuario.Image = CType(resources.GetObject("BtnCambiarDeUsuario.Image"), System.Drawing.Image)
        Me.BtnCambiarDeUsuario.ImageAlt = CType(resources.GetObject("BtnCambiarDeUsuario.ImageAlt"), System.Drawing.Image)
        Me.BtnCambiarDeUsuario.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
        Me.BtnCambiarDeUsuario.Name = "BtnCambiarDeUsuario"
        Me.BtnCambiarDeUsuario.Tooltip = "Cambiar de usuario"
        '
        'Imagenes_16X16
        '
        Me.Imagenes_16X16.ImageStream = CType(resources.GetObject("Imagenes_16X16.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.Imagenes_16X16.TransparentColor = System.Drawing.Color.Transparent
        Me.Imagenes_16X16.Images.SetKeyName(0, "symbol-ok.png")
        '
        'Grupo_Resumen
        '
        Me.Grupo_Resumen.BackColor = System.Drawing.Color.White
        Me.Grupo_Resumen.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Resumen.Controls.Add(Me.Btn_ConfProgramacion)
        Me.Grupo_Resumen.Controls.Add(Me.Txt_Resumen)
        Me.Grupo_Resumen.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Resumen.Location = New System.Drawing.Point(195, 492)
        Me.Grupo_Resumen.Name = "Grupo_Resumen"
        Me.Grupo_Resumen.Size = New System.Drawing.Size(432, 84)
        '
        '
        '
        Me.Grupo_Resumen.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Resumen.Style.BackColorGradientAngle = 90
        Me.Grupo_Resumen.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Resumen.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Resumen.Style.BorderBottomWidth = 1
        Me.Grupo_Resumen.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Resumen.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Resumen.Style.BorderLeftWidth = 1
        Me.Grupo_Resumen.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Resumen.Style.BorderRightWidth = 1
        Me.Grupo_Resumen.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Resumen.Style.BorderTopWidth = 1
        Me.Grupo_Resumen.Style.CornerDiameter = 4
        Me.Grupo_Resumen.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Resumen.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Resumen.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Resumen.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Grupo_Resumen.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Grupo_Resumen.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Grupo_Resumen.TabIndex = 186
        Me.Grupo_Resumen.Text = "Resumen, descripción de la programación"
        '
        'Btn_ConfProgramacion
        '
        Me.Btn_ConfProgramacion.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_ConfProgramacion.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_ConfProgramacion.Enabled = False
        Me.Btn_ConfProgramacion.FocusCuesEnabled = False
        Me.Btn_ConfProgramacion.Image = CType(resources.GetObject("Btn_ConfProgramacion.Image"), System.Drawing.Image)
        Me.Btn_ConfProgramacion.Location = New System.Drawing.Point(386, 3)
        Me.Btn_ConfProgramacion.Name = "Btn_ConfProgramacion"
        Me.Btn_ConfProgramacion.Size = New System.Drawing.Size(40, 55)
        Me.Btn_ConfProgramacion.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_ConfProgramacion.TabIndex = 35
        Me.Btn_ConfProgramacion.Tooltip = "Programación"
        '
        'Txt_Resumen
        '
        Me.Txt_Resumen.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Txt_Resumen.Border.Class = "TextBoxBorder"
        Me.Txt_Resumen.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Txt_Resumen.DisabledBackColor = System.Drawing.Color.White
        Me.Txt_Resumen.ForeColor = System.Drawing.Color.Black
        Me.Txt_Resumen.Location = New System.Drawing.Point(2, 3)
        Me.Txt_Resumen.Multiline = True
        Me.Txt_Resumen.Name = "Txt_Resumen"
        Me.Txt_Resumen.PreventEnterBeep = True
        Me.Txt_Resumen.ReadOnly = True
        Me.Txt_Resumen.Size = New System.Drawing.Size(382, 55)
        Me.Txt_Resumen.TabIndex = 1
        '
        'Chk_Ejecutar_Automaticamente
        '
        Me.Chk_Ejecutar_Automaticamente.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Chk_Ejecutar_Automaticamente.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_Ejecutar_Automaticamente.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_Ejecutar_Automaticamente.CheckBoxImageChecked = CType(resources.GetObject("Chk_Ejecutar_Automaticamente.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_Ejecutar_Automaticamente.FocusCuesEnabled = False
        Me.Chk_Ejecutar_Automaticamente.ForeColor = System.Drawing.Color.Black
        Me.Chk_Ejecutar_Automaticamente.Location = New System.Drawing.Point(15, 527)
        Me.Chk_Ejecutar_Automaticamente.Name = "Chk_Ejecutar_Automaticamente"
        Me.Chk_Ejecutar_Automaticamente.Size = New System.Drawing.Size(149, 37)
        Me.Chk_Ejecutar_Automaticamente.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_Ejecutar_Automaticamente.TabIndex = 187
        Me.Chk_Ejecutar_Automaticamente.Text = "Ejecutar automáticamente<br/>al abrir el sistema" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Chk_MovDiaAnterior
        '
        Me.Chk_MovDiaAnterior.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_MovDiaAnterior.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_MovDiaAnterior.CheckBoxImageChecked = CType(resources.GetObject("Chk_MovDiaAnterior.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_MovDiaAnterior.FocusCuesEnabled = False
        Me.Chk_MovDiaAnterior.ForeColor = System.Drawing.Color.Black
        Me.Chk_MovDiaAnterior.Location = New System.Drawing.Point(3, 77)
        Me.Chk_MovDiaAnterior.Name = "Chk_MovDiaAnterior"
        Me.Chk_MovDiaAnterior.Size = New System.Drawing.Size(394, 23)
        Me.Chk_MovDiaAnterior.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_MovDiaAnterior.TabIndex = 179
        Me.Chk_MovDiaAnterior.Text = "Solo procesar documentos del día anterior"
        '
        'Frm_Demonio_Configuraciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(642, 624)
        Me.Controls.Add(Me.Chk_Ejecutar_Automaticamente)
        Me.Controls.Add(Me.Grupo_Resumen)
        Me.Controls.Add(Me.Bar1)
        Me.Controls.Add(Me.SuperTab)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Demonio_Configuraciones"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CONFIGURACION DIABLITO DE PROGRAMACION ES AUTOMATICAS"
        CType(Me.SuperTab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTab.ResumeLayout(False)
        Me.SuperTabControlPanel1.ResumeLayout(False)
        Me.TableLayoutPanel9.ResumeLayout(False)
        Me.TableLayoutPanel8.ResumeLayout(False)
        Me.TableLayoutPanel6.ResumeLayout(False)
        Me.TableLayoutPanel5.ResumeLayout(False)
        CType(Me.Input_DiasOCI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_DiasOCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_DiasNVI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_DiasCOV, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_DiasNVV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel4.ResumeLayout(False)
        CType(Me.PictureBox12, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel4.ResumeLayout(False)
        CType(Me.Input_EnvDocSinRecep_DiasGDI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_EnvDocSinRecep_DiasGTI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_EnvDocSinRecep_DiasOCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_EnvDocSinRecep_DiasOCI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_EnvDocSinRecep_DiasNVV, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_EnvDocSinRecep_DiasNVI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_EnvDocSinRecep_DiasCOV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel3.ResumeLayout(False)
        Me.GroupPanel1.ResumeLayout(False)
        CType(Me.Grilla_AsistenteCompras, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel17.ResumeLayout(False)
        Me.SuperTabControlPanel18.ResumeLayout(False)
        Me.SuperTabControlPanel2.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        CType(Me.Input_CantDocFacturanXProceso, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.SuperTabControlPanel14.ResumeLayout(False)
        Me.SuperTabControlPanel13.ResumeLayout(False)
        Me.Panel_01.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel16.ResumeLayout(False)
        Me.SuperTabControlPanel12.ResumeLayout(False)
        Me.SuperTabControlPanel11.ResumeLayout(False)
        Me.Panel_02.ResumeLayout(False)
        Me.SuperTabControlPanel10.ResumeLayout(False)
        Me.SuperTabControlPanel8.ResumeLayout(False)
        Me.SuperTabControlPanel7.ResumeLayout(False)
        Me.SuperTabControlPanel9.ResumeLayout(False)
        Me.SuperTabControlPanel15.ResumeLayout(False)
        Me.SuperTabControlPanel5.ResumeLayout(False)
        CType(Me.Input_CantCorreo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SuperTabControlPanel6.ResumeLayout(False)
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_Resumen.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SuperTab As DevComponents.DotNetBar.SuperTabControl
    Friend WithEvents SuperTabControlPanel5 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Chk_EnvioCorreo As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Sp_EnvioCorreo As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Panel_01 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Rdb_Cons_Stock_Mov_Hoy As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_Cons_Stock_Todos As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX7 As DevComponents.DotNetBar.LabelX
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents Sp_ConsStock As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel4 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Txt_ParaEnvDocSinRecep As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX27 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Txt_CtaCorreoEnvDocSinRecep As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX26 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_EnvDocSinRecep_GDI As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_EnvDocSinRecep_DiasGDI As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_EnvDocSinRecep_GTI As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_EnvDocSinRecep_DiasGTI As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_EnvDocSinRecep_OCC As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_EnvDocSinRecep_DiasOCC As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_EnvDocSinRecep_OCI As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_EnvDocSinRecep_DiasOCI As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_EnvDocSinRecep_NVV As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_EnvDocSinRecep_DiasNVV As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_EnvDocSinRecep_NVI As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_EnvDocSinRecep_DiasNVI As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_EnvDocSinRecep_COV As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX24 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_EnvDocSinRecep_DiasCOV As DevComponents.Editors.IntegerInput
    Friend WithEvents Sp_EnvDocSinRecep As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Panel_02 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_Prestashop_Total As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel1 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents PictureBox12 As PictureBox
    Friend WithEvents Sp_CierreDoc As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel2 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_FacAuto As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel3 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Btn_AgregarConfAsisCompra As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Sp_AsistenteCompras As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Btn_Filtro_Doc_Correo As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Input_CantCorreo As DevComponents.Editors.IntegerInput
    Friend WithEvents LabelX15 As DevComponents.DotNetBar.LabelX
    Friend WithEvents SuperTabControlPanel6 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_ImpDocumentos As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents CheckBoxX1 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Line1 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Line2 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX9 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents SuperTabControlPanel7 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_SolProdBod As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line3 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Sp_SolProdBod As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel8 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents LabelX29 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_Prestashop_Prod As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line4 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Sp_Prestashop_Prod As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel9 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents LabelX30 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX31 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX32 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Filtro_Doc_Picking_X_Usuario As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Filtro_Doc_Picking As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Chk_ColaImpPick As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line5 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Sp_ColaImpPick As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel10 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_Prestashop_Order As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Line6 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX34 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_Prestashop_Order As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents SuperTabControlPanel11 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Line7 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX33 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_ImporDTESII As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Sp_ImporDTESII As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents SuperTabControlPanel12 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_ArchivarDoc As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Line8 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX35 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_ArchivarDoc As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX36 As DevComponents.DotNetBar.LabelX
    Friend WithEvents SuperTabControlPanel13 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_Wordpress_Prod As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Line9 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX38 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_Wordpress_Prod As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line11 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_ConsStock As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line10 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX10 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_Prestashop_Total As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents SuperTabControlPanel14 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Line12 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX8 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_Wordpress_Stock As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Sp_Wordpress_Stock As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents LabelX11 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_CierreDoc As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX42 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_FacAuto As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents GroupPanel1 As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Grilla_AsistenteCompras As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents LabelX17 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_AsistenteCompras As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents Btn_Grabar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents SuperTabControlPanel15 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_ColaImpDoc As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents LabelX13 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX14 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX16 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Filtro_Doc_Impresion_X_Usuario As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Filtro_Doc_Impresion As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Chk_ColaImpDoc As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line13 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX18 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Filtro_Doc_Prestashop As DevComponents.DotNetBar.ButtonX
    Friend WithEvents LabelX12 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Txt_ImpSolProdBod As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Txt_DirArchivarDoc As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Imagenes_16X16 As ImageList
    Friend WithEvents Grupo_Resumen As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Txt_Resumen As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents Btn_ConfProgramacion As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Line14 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Chk_OCCCerrar As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_DiasOCC As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_OCICerrar As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_DiasOCI As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_NVVCerrar As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_DiasNVV As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_NVICerrar As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Input_DiasNVI As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_COVCerrar As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX19 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_DiasCOV As DevComponents.Editors.IntegerInput
    Friend WithEvents Line15 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Txt_FacAuto_Modalidad As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX20 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents Rdb_FacAuto_Todas As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_FacAuto_Mes As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_FacAuto_Sem As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_FacAuto_Dia As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX22 As DevComponents.DotNetBar.LabelX
    Friend WithEvents BtnCambiarDeUsuario As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Carpeta_Imagenes As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents SuperTabControlPanel16 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_ListasProgramadas As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents LabelX37 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_ListasProgramadas As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line16 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Chk_Ejecutar_Automaticamente As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line17 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents LabelX21 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_EnvDocSinRecep As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents SuperTabControlPanel17 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Txt_NvvAuto_Modalidad As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX25 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX28 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_NVVAuto As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line18 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Sp_NVVAuto As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents Chk_EnviarSiempreLosCorreosDTE As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents LabelX23 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Rdb_FacAuto_SoloDeSucModalidad As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_FacAuto_CualquierNVV As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Chk_ActualizarListaMayoristaMinorista As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Txt_CorreoMayoristaMinorista As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX39 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_CantDocFacturanXProceso As DevComponents.Editors.IntegerInput
    Friend WithEvents LabelX40 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX41 As DevComponents.DotNetBar.LabelX
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Rdb_FcOrden_ItemMenosMas As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_FcOrden_Llegada As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Txt_FacAuto_CodFunFactura As DevComponents.DotNetBar.Controls.TextBoxX
    Friend WithEvents LabelX43 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_ColaImpImprmirTodoNodejarCola As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Btn_Rutas_PDF As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Rutas_PDF_Facturas As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Rutas_PDF_Boletas As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Rutas_PDF_Guias As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Rdb_NVV_FDespacho As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_NVV_FEmision As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Btn_ConfCorreo_CierreNVV As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_ConfCorreo_CierreOCC As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents Rdb_OCC_FDespacho As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_OCC_FEmision As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Btn_ConfCorreo_CierreOCI As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents Rdb_OCI_FDespacho As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_OCI_FEmision As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Btn_ConfCorreo_CierreNVI As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents Rdb_NVI_FDespacho As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_NVI_FEmision As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Btn_ConfCorreo_CierreCOV As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents Rdb_COV_FDespacho As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Rdb_COV_FEmision As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents SuperTabControlPanel18 As DevComponents.DotNetBar.SuperTabControlPanel
    Friend WithEvents Sp_RecalculoPPP As DevComponents.DotNetBar.SuperTabItem
    Friend WithEvents LabelX44 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_RecalculoPPP As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Line19 As DevComponents.DotNetBar.Controls.Line
    Friend WithEvents Chk_CerrarDocEmpresas As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Chk_MovDiaAnterior As DevComponents.DotNetBar.Controls.CheckBoxX
End Class
