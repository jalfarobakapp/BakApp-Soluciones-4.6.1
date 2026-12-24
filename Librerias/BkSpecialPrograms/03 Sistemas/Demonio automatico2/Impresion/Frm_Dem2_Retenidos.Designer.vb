<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Dem2_Retenidos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Dem2_Retenidos))
        Me.Lbl_Ayuda = New DevComponents.DotNetBar.LabelX()
        Me.Grilla = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Grupo_Retenidos = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_Imprimir = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Descartar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Marcar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Actualizar = New DevComponents.DotNetBar.ButtonItem()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        CType(Me.Grilla, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_Retenidos.SuspendLayout()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Lbl_Ayuda
        '
        Me.Lbl_Ayuda.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Ayuda.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Ayuda.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Ayuda.Text = "Estos documentos no se imprimirán hasta que usted decida. Los documentos nuevos se siguen imprimiendo."
        Me.Lbl_Ayuda.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lbl_Ayuda.Location = New System.Drawing.Point(12, 8)
        Me.Lbl_Ayuda.Size = New System.Drawing.Size(736, 24)
        Me.Lbl_Ayuda.Name = "Lbl_Ayuda"
        Me.Lbl_Ayuda.TabIndex = 7
        '
        'Grilla
        '
        Me.Grilla.AllowUserToAddRows = False
        Me.Grilla.AllowUserToDeleteRows = False
        Me.Grilla.AllowUserToResizeRows = False
        Me.Grilla.AutoGenerateColumns = False
        Me.Grilla.BackgroundColor = System.Drawing.Color.White
        Me.Grilla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grilla.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grilla.EnableHeadersVisualStyles = False
        Me.Grilla.GridColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Grilla.RowHeadersVisible = False
        Me.Grilla.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Grilla.MultiSelect = False
        Me.Grilla.Name = "Grilla"
        Me.Grilla.TabIndex = 8
        '
        'Grupo_Retenidos
        '
        Me.Grupo_Retenidos.BackColor = System.Drawing.Color.White
        Me.Grupo_Retenidos.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Retenidos.Controls.Add(Me.Grilla)
        Me.Grupo_Retenidos.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Retenidos.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Retenidos.Style.BackColorGradientAngle = 90
        Me.Grupo_Retenidos.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Retenidos.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Retenidos.Style.BorderBottomWidth = 1
        Me.Grupo_Retenidos.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Retenidos.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Retenidos.Style.BorderLeftWidth = 1
        Me.Grupo_Retenidos.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Retenidos.Style.BorderRightWidth = 1
        Me.Grupo_Retenidos.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Retenidos.Style.BorderTopWidth = 1
        Me.Grupo_Retenidos.Style.CornerDiameter = 4
        Me.Grupo_Retenidos.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Retenidos.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Retenidos.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Retenidos.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        Me.Grupo_Retenidos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Grupo_Retenidos.Location = New System.Drawing.Point(12, 38)
        Me.Grupo_Retenidos.Size = New System.Drawing.Size(736, 330)
        Me.Grupo_Retenidos.Name = "Grupo_Retenidos"
        Me.Grupo_Retenidos.TabIndex = 9
        Me.Grupo_Retenidos.Text = "Retenidos"
        '
        'Btn_Imprimir
        '
        Me.Btn_Imprimir.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Imprimir.ForeColor = System.Drawing.Color.Black
        Me.Btn_Imprimir.Image = CType(resources.GetObject("Btn_Imprimir.Image"), System.Drawing.Image)
        Me.Btn_Imprimir.ImageAlt = CType(resources.GetObject("Btn_Imprimir.ImageAlt"), System.Drawing.Image)
        Me.Btn_Imprimir.Name = "Btn_Imprimir"
        Me.Btn_Imprimir.Text = "Imprimir marcados"
        '
        'Btn_Descartar
        '
        Me.Btn_Descartar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Descartar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Descartar.Image = CType(resources.GetObject("Btn_Descartar.Image"), System.Drawing.Image)
        Me.Btn_Descartar.ImageAlt = CType(resources.GetObject("Btn_Descartar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Descartar.Name = "Btn_Descartar"
        Me.Btn_Descartar.Text = "Descartar marcados"
        Me.Btn_Descartar.Tooltip = "No se imprimirán"
        '
        'Btn_Marcar
        '
        Me.Btn_Marcar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Marcar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Marcar.Image = CType(resources.GetObject("Btn_Marcar.Image"), System.Drawing.Image)
        Me.Btn_Marcar.ImageAlt = CType(resources.GetObject("Btn_Marcar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Marcar.Name = "Btn_Marcar"
        Me.Btn_Marcar.Text = "Marcar todos"
        '
        'Btn_Actualizar
        '
        Me.Btn_Actualizar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Actualizar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Actualizar.Image = CType(resources.GetObject("Btn_Actualizar.Image"), System.Drawing.Image)
        Me.Btn_Actualizar.ImageAlt = CType(resources.GetObject("Btn_Actualizar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Actualizar.Name = "Btn_Actualizar"
        Me.Btn_Actualizar.Text = "Actualizar"
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Imprimir, Me.Btn_Descartar, Me.Btn_Marcar, Me.Btn_Actualizar})
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        Me.Bar1.Location = New System.Drawing.Point(0, 379)
        Me.Bar1.Size = New System.Drawing.Size(760, 41)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.TabIndex = 10
        '
        'Frm_Dem2_Retenidos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 420)
        Me.Controls.Add(Me.Grupo_Retenidos)
        Me.Controls.Add(Me.Lbl_Ayuda)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Dem2_Retenidos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Documentos retenidos"
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.MinimumSize = New System.Drawing.Size(600, 300)
        CType(Me.Grilla, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_Retenidos.ResumeLayout(False)
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Lbl_Ayuda As DevComponents.DotNetBar.LabelX
    Friend WithEvents Grilla As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Grupo_Retenidos As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_Imprimir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Descartar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Marcar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Actualizar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar

End Class
