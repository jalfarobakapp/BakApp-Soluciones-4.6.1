<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Dem2_Panel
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Dem2_Panel))
        Me.Grilla_Tareas = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Grupo_Tareas = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Chk_SoloProblemas = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Grilla_Sucesos = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Grupo_Sucesos = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_Activar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Pausar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Detener = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Ver = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Configurar = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Retenidos = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Registro = New DevComponents.DotNetBar.ButtonItem()
        Me.Btn_Salir = New DevComponents.DotNetBar.ButtonItem()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Tiempo = New System.Windows.Forms.Timer(Me.components)
        CType(Me.Grilla_Tareas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_Tareas.SuspendLayout()
        CType(Me.Grilla_Sucesos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_Sucesos.SuspendLayout()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Grilla_Tareas
        '
        Me.Grilla_Tareas.AllowUserToAddRows = False
        Me.Grilla_Tareas.AllowUserToDeleteRows = False
        Me.Grilla_Tareas.AllowUserToResizeRows = False
        Me.Grilla_Tareas.BackgroundColor = System.Drawing.Color.White
        Me.Grilla_Tareas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Grilla_Tareas.DefaultCellStyle = DataGridViewCellStyle1
        Me.Grilla_Tareas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grilla_Tareas.EnableHeadersVisualStyles = False
        Me.Grilla_Tareas.GridColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Grilla_Tareas.Location = New System.Drawing.Point(0, 0)
        Me.Grilla_Tareas.MultiSelect = False
        Me.Grilla_Tareas.Name = "Grilla_Tareas"
        Me.Grilla_Tareas.ReadOnly = True
        Me.Grilla_Tareas.RowHeadersVisible = False
        Me.Grilla_Tareas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Grilla_Tareas.Size = New System.Drawing.Size(870, 127)
        Me.Grilla_Tareas.TabIndex = 29
        '
        'Grupo_Tareas
        '
        Me.Grupo_Tareas.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Grupo_Tareas.BackColor = System.Drawing.Color.White
        Me.Grupo_Tareas.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Tareas.Controls.Add(Me.Grilla_Tareas)
        Me.Grupo_Tareas.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Tareas.Location = New System.Drawing.Point(12, 8)
        Me.Grupo_Tareas.Name = "Grupo_Tareas"
        Me.Grupo_Tareas.Size = New System.Drawing.Size(876, 150)
        '
        '
        '
        Me.Grupo_Tareas.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Tareas.Style.BackColorGradientAngle = 90
        Me.Grupo_Tareas.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Tareas.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Tareas.Style.BorderBottomWidth = 1
        Me.Grupo_Tareas.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Tareas.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Tareas.Style.BorderLeftWidth = 1
        Me.Grupo_Tareas.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Tareas.Style.BorderRightWidth = 1
        Me.Grupo_Tareas.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Tareas.Style.BorderTopWidth = 1
        Me.Grupo_Tareas.Style.CornerDiameter = 4
        Me.Grupo_Tareas.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Tareas.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Tareas.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Tareas.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Grupo_Tareas.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Grupo_Tareas.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Grupo_Tareas.TabIndex = 30
        Me.Grupo_Tareas.Text = "Tareas de este equipo"
        '
        'Chk_SoloProblemas
        '
        Me.Chk_SoloProblemas.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_SoloProblemas.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_SoloProblemas.FocusCuesEnabled = False
        Me.Chk_SoloProblemas.ForeColor = System.Drawing.Color.Black
        Me.Chk_SoloProblemas.Location = New System.Drawing.Point(14, 164)
        Me.Chk_SoloProblemas.Name = "Chk_SoloProblemas"
        Me.Chk_SoloProblemas.Size = New System.Drawing.Size(260, 20)
        Me.Chk_SoloProblemas.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_SoloProblemas.TabIndex = 31
        Me.Chk_SoloProblemas.Text = "Mostrar solo avisos y errores"
        '
        'Grilla_Sucesos
        '
        Me.Grilla_Sucesos.AllowUserToAddRows = False
        Me.Grilla_Sucesos.AllowUserToDeleteRows = False
        Me.Grilla_Sucesos.AllowUserToResizeRows = False
        Me.Grilla_Sucesos.BackgroundColor = System.Drawing.Color.White
        Me.Grilla_Sucesos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Grilla_Sucesos.DefaultCellStyle = DataGridViewCellStyle2
        Me.Grilla_Sucesos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grilla_Sucesos.EnableHeadersVisualStyles = False
        Me.Grilla_Sucesos.GridColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Grilla_Sucesos.Location = New System.Drawing.Point(0, 0)
        Me.Grilla_Sucesos.MultiSelect = False
        Me.Grilla_Sucesos.Name = "Grilla_Sucesos"
        Me.Grilla_Sucesos.ReadOnly = True
        Me.Grilla_Sucesos.RowHeadersVisible = False
        Me.Grilla_Sucesos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Grilla_Sucesos.Size = New System.Drawing.Size(870, 277)
        Me.Grilla_Sucesos.TabIndex = 32
        '
        'Grupo_Sucesos
        '
        Me.Grupo_Sucesos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Grupo_Sucesos.BackColor = System.Drawing.Color.White
        Me.Grupo_Sucesos.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Sucesos.Controls.Add(Me.Grilla_Sucesos)
        Me.Grupo_Sucesos.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Sucesos.Location = New System.Drawing.Point(12, 188)
        Me.Grupo_Sucesos.Name = "Grupo_Sucesos"
        Me.Grupo_Sucesos.Size = New System.Drawing.Size(876, 300)
        '
        '
        '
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
        '
        '
        '
        Me.Grupo_Sucesos.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Grupo_Sucesos.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Grupo_Sucesos.TabIndex = 33
        Me.Grupo_Sucesos.Text = "Monitor de sucesos"
        '
        'Btn_Activar
        '
        Me.Btn_Activar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Activar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Activar.Image = CType(resources.GetObject("Btn_Activar.Image"), System.Drawing.Image)
        Me.Btn_Activar.ImageAlt = CType(resources.GetObject("Btn_Activar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Activar.Name = "Btn_Activar"
        Me.Btn_Activar.Text = "Activar"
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
        'Btn_Detener
        '
        Me.Btn_Detener.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Detener.ForeColor = System.Drawing.Color.Black
        Me.Btn_Detener.Image = CType(resources.GetObject("Btn_Detener.Image"), System.Drawing.Image)
        Me.Btn_Detener.ImageAlt = CType(resources.GetObject("Btn_Detener.ImageAlt"), System.Drawing.Image)
        Me.Btn_Detener.Name = "Btn_Detener"
        Me.Btn_Detener.Text = "Detener"
        '
        'Btn_Ver
        '
        Me.Btn_Ver.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Ver.ForeColor = System.Drawing.Color.Black
        Me.Btn_Ver.Image = CType(resources.GetObject("Btn_Ver.Image"), System.Drawing.Image)
        Me.Btn_Ver.ImageAlt = CType(resources.GetObject("Btn_Ver.ImageAlt"), System.Drawing.Image)
        Me.Btn_Ver.Name = "Btn_Ver"
        Me.Btn_Ver.Text = "Ver programa"
        Me.Btn_Ver.Tooltip = "Abre la ventana del programa. También con doble clic en la tarea"
        '
        'Btn_Configurar
        '
        Me.Btn_Configurar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Configurar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Configurar.Image = CType(resources.GetObject("Btn_Configurar.Image"), System.Drawing.Image)
        Me.Btn_Configurar.ImageAlt = CType(resources.GetObject("Btn_Configurar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Configurar.Name = "Btn_Configurar"
        Me.Btn_Configurar.Text = "Configurar"
        '
        'Btn_Retenidos
        '
        Me.Btn_Retenidos.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Retenidos.ForeColor = System.Drawing.Color.Black
        Me.Btn_Retenidos.Image = CType(resources.GetObject("Btn_Retenidos.Image"), System.Drawing.Image)
        Me.Btn_Retenidos.ImageAlt = CType(resources.GetObject("Btn_Retenidos.ImageAlt"), System.Drawing.Image)
        Me.Btn_Retenidos.Name = "Btn_Retenidos"
        Me.Btn_Retenidos.Text = "Retenidos"
        '
        'Btn_Registro
        '
        Me.Btn_Registro.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Registro.ForeColor = System.Drawing.Color.Black
        Me.Btn_Registro.Image = CType(resources.GetObject("Btn_Registro.Image"), System.Drawing.Image)
        Me.Btn_Registro.ImageAlt = CType(resources.GetObject("Btn_Registro.ImageAlt"), System.Drawing.Image)
        Me.Btn_Registro.Name = "Btn_Registro"
        Me.Btn_Registro.Text = "Archivos de registro"
        Me.Btn_Registro.Tooltip = "Abre la carpeta con el registro local"
        '
        'Btn_Salir
        '
        Me.Btn_Salir.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Salir.ForeColor = System.Drawing.Color.Black
        Me.Btn_Salir.Image = CType(resources.GetObject("Btn_Salir.Image"), System.Drawing.Image)
        Me.Btn_Salir.ImageAlt = CType(resources.GetObject("Btn_Salir.ImageAlt"), System.Drawing.Image)
        Me.Btn_Salir.Name = "Btn_Salir"
        Me.Btn_Salir.Text = "Salir"
        Me.Btn_Salir.Tooltip = "Cierra el panel y todos sus programas. Pide clave"
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Activar, Me.Btn_Pausar, Me.Btn_Detener, Me.Btn_Ver, Me.Btn_Configurar, Me.Btn_Retenidos, Me.Btn_Registro, Me.Btn_Salir})
        Me.Bar1.Location = New System.Drawing.Point(0, 507)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.Size = New System.Drawing.Size(900, 33)
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabIndex = 34
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        '
        'Tiempo
        '
        Me.Tiempo.Interval = 3000
        '
        'Frm_Dem2_Panel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 540)
        Me.Controls.Add(Me.Grupo_Tareas)
        Me.Controls.Add(Me.Grupo_Sucesos)
        Me.Controls.Add(Me.Chk_SoloProblemas)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Black
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(720, 420)
        Me.Name = "Frm_Dem2_Panel"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BakApp Demonio 2"
        CType(Me.Grilla_Tareas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_Tareas.ResumeLayout(False)
        CType(Me.Grilla_Sucesos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_Sucesos.ResumeLayout(False)
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Grilla_Tareas As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Grupo_Tareas As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Chk_SoloProblemas As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Grilla_Sucesos As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Grupo_Sucesos As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_Activar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Pausar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Detener As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Ver As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Configurar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Retenidos As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Registro As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Btn_Salir As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar
    Friend WithEvents Tiempo As System.Windows.Forms.Timer

End Class
