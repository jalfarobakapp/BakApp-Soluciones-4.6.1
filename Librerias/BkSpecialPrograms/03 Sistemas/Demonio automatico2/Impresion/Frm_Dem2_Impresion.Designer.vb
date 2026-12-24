<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Dem2_Impresion
    Inherits DevComponents.DotNetBar.Metro.MetroForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Dem2_Impresion))
        Me.Pic_Estado = New System.Windows.Forms.PictureBox()
        Me.Lbl_Estado = New DevComponents.DotNetBar.LabelX()
        Me.Lbl_Detalle = New DevComponents.DotNetBar.LabelX()
        Me.Grilla_Sucesos = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Grupo_Sucesos = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_Pausar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Retenidos = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Salir = New DevComponents.DotNetBar.ButtonItem()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Tiempo = New System.Windows.Forms.Timer(Me.components)
        CType(Me.Pic_Estado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Grilla_Sucesos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_Sucesos.SuspendLayout()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Pic_Estado
        '
        Me.Pic_Estado.BackColor = System.Drawing.Color.Transparent
        Me.Pic_Estado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.Pic_Estado.TabStop = False
        Me.Pic_Estado.Location = New System.Drawing.Point(12, 12)
        Me.Pic_Estado.Size = New System.Drawing.Size(48, 48)
        Me.Pic_Estado.Name = "Pic_Estado"
        Me.Pic_Estado.TabIndex = 1
        '
        'Lbl_Estado
        '
        Me.Lbl_Estado.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Estado.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Estado.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Estado.Text = "Iniciando"
        Me.Lbl_Estado.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Lbl_Estado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lbl_Estado.Location = New System.Drawing.Point(70, 10)
        Me.Lbl_Estado.Size = New System.Drawing.Size(618, 26)
        Me.Lbl_Estado.Name = "Lbl_Estado"
        Me.Lbl_Estado.TabIndex = 2
        '
        'Lbl_Detalle
        '
        Me.Lbl_Detalle.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Detalle.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Detalle.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Detalle.Text = ""
        Me.Lbl_Detalle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lbl_Detalle.Location = New System.Drawing.Point(70, 36)
        Me.Lbl_Detalle.Size = New System.Drawing.Size(618, 24)
        Me.Lbl_Detalle.Name = "Lbl_Detalle"
        Me.Lbl_Detalle.TabIndex = 3
        '
        'Grilla_Sucesos
        '
        Me.Grilla_Sucesos.AllowUserToAddRows = False
        Me.Grilla_Sucesos.AllowUserToDeleteRows = False
        Me.Grilla_Sucesos.AllowUserToResizeRows = False
        Me.Grilla_Sucesos.AutoGenerateColumns = False
        Me.Grilla_Sucesos.BackgroundColor = System.Drawing.Color.White
        Me.Grilla_Sucesos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grilla_Sucesos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grilla_Sucesos.EnableHeadersVisualStyles = False
        Me.Grilla_Sucesos.GridColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Grilla_Sucesos.RowHeadersVisible = False
        Me.Grilla_Sucesos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Grilla_Sucesos.ReadOnly = True
        Me.Grilla_Sucesos.MultiSelect = False
        Me.Grilla_Sucesos.Name = "Grilla_Sucesos"
        Me.Grilla_Sucesos.TabIndex = 4
        '
        'Grupo_Sucesos
        '
        Me.Grupo_Sucesos.BackColor = System.Drawing.Color.White
        Me.Grupo_Sucesos.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Sucesos.Controls.Add(Me.Grilla_Sucesos)
        Me.Grupo_Sucesos.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Sucesos.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Sucesos.Style.BackColorGradientAngle = 90
        Me.Grupo_Sucesos.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Sucesos.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Sucesos.Style.BorderBottomWidth = 1
        Me.Grupo_Sucesos.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Sucesos.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Sucesos.Style.BorderLeftWidth = 1
        Me.Grupo_Sucesos.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Sucesos.Style.BorderRightWidth = 1
        Me.Grupo_Sucesos.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Sucesos.Style.BorderTopWidth = 1
        Me.Grupo_Sucesos.Style.CornerDiameter = 4
        Me.Grupo_Sucesos.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Sucesos.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Sucesos.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Sucesos.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        Me.Grupo_Sucesos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Grupo_Sucesos.Location = New System.Drawing.Point(12, 70)
        Me.Grupo_Sucesos.Size = New System.Drawing.Size(676, 308)
        Me.Grupo_Sucesos.Name = "Grupo_Sucesos"
        Me.Grupo_Sucesos.TabIndex = 5
        Me.Grupo_Sucesos.Text = "Últimos sucesos"
        '
        'Btn_Pausar
        '
        Me.Btn_Pausar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Pausar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Pausar.Image = CType(resources.GetObject("Btn_Pausar.Image"), System.Drawing.Image)
        Me.Btn_Pausar.ImageAlt = CType(resources.GetObject("Btn_Pausar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Pausar.Name = "Btn_Pausar"
        Me.Btn_Pausar.Text = "Pausar"
        '
        'Btn_Retenidos
        '
        Me.Btn_Retenidos.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Retenidos.ForeColor = System.Drawing.Color.Black
        Me.Btn_Retenidos.Image = CType(resources.GetObject("Btn_Retenidos.Image"), System.Drawing.Image)
        Me.Btn_Retenidos.ImageAlt = CType(resources.GetObject("Btn_Retenidos.ImageAlt"), System.Drawing.Image)
        Me.Btn_Retenidos.Name = "Btn_Retenidos"
        Me.Btn_Retenidos.Text = "Retenidos"
        Me.Btn_Retenidos.Tooltip = "Documentos que esperan una decisión"
        '
        'Btn_Salir
        '
        Me.Btn_Salir.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Salir.ForeColor = System.Drawing.Color.Black
        Me.Btn_Salir.Image = CType(resources.GetObject("Btn_Salir.Image"), System.Drawing.Image)
        Me.Btn_Salir.ImageAlt = CType(resources.GetObject("Btn_Salir.ImageAlt"), System.Drawing.Image)
        Me.Btn_Salir.Name = "Btn_Salir"
        Me.Btn_Salir.Text = "Cerrar programa"
        Me.Btn_Salir.Tooltip = "Detiene la impresión automática en este equipo"
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Pausar, Me.Btn_Retenidos, Me.Btn_Salir})
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        Me.Bar1.Location = New System.Drawing.Point(0, 389)
        Me.Bar1.Size = New System.Drawing.Size(700, 41)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.TabIndex = 6
        '
        'Tiempo
        '
        Me.Tiempo.Interval = 1000
        '
        'Frm_Dem2_Impresion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(700, 430)
        Me.Controls.Add(Me.Grupo_Sucesos)
        Me.Controls.Add(Me.Lbl_Detalle)
        Me.Controls.Add(Me.Lbl_Estado)
        Me.Controls.Add(Me.Pic_Estado)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Dem2_Impresion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Impresión automática"
        Me.MaximizeBox = False
        Me.MinimumSize = New System.Drawing.Size(560, 330)
        CType(Me.Pic_Estado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Grilla_Sucesos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_Sucesos.ResumeLayout(False)
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Pic_Estado As System.Windows.Forms.PictureBox
    Friend WithEvents Lbl_Estado As DevComponents.DotNetBar.LabelX
    Friend WithEvents Lbl_Detalle As DevComponents.DotNetBar.LabelX
    Friend WithEvents Grilla_Sucesos As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Grupo_Sucesos As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_Pausar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Retenidos As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Salir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents Tiempo As System.Windows.Forms.Timer

End Class
