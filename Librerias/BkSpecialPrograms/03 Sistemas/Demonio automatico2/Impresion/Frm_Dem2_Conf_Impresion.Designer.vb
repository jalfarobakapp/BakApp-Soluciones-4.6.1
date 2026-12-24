<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Dem2_Conf_Impresion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Dem2_Conf_Impresion))
        Me.Btn_Documentos = New DevComponents.DotNetBar.ButtonX()
        Me.Btn_Usuarios = New DevComponents.DotNetBar.ButtonX()
        Me.Grupo_Documentos = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Lbl_Programacion = New DevComponents.DotNetBar.LabelX()
        Me.Btn_Programacion = New DevComponents.DotNetBar.ButtonX()
        Me.Grupo_Programacion = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Chk_ImprimirSiempre = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Lbl_Max = New DevComponents.DotNetBar.LabelX()
        Me.Input_MaxSinRetener = New DevComponents.Editors.IntegerInput()
        Me.Lbl_Rec = New DevComponents.DotNetBar.LabelX()
        Me.Input_MinutosRecordatorio = New DevComponents.Editors.IntegerInput()
        Me.Lbl_Rei = New DevComponents.DotNetBar.LabelX()
        Me.Input_MaxReintentos = New DevComponents.Editors.IntegerInput()
        Me.Lbl_MinRei = New DevComponents.DotNetBar.LabelX()
        Me.Input_MinutosReintento = New DevComponents.Editors.IntegerInput()
        Me.Chk_FirmarDTE = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Grupo_Reglas = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Btn_Grabar = New DevComponents.DotNetBar.ButtonItem()
        Me.Bar1 = New DevComponents.DotNetBar.Bar()
        Me.Grupo_Documentos.SuspendLayout()
        Me.Grupo_Programacion.SuspendLayout()
        CType(Me.Input_MaxSinRetener, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_MinutosRecordatorio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_MaxReintentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_MinutosReintento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_Reglas.SuspendLayout()
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Btn_Documentos
        '
        Me.Btn_Documentos.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Documentos.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Documentos.Image = CType(resources.GetObject("Btn_Documentos.Image"), System.Drawing.Image)
        Me.Btn_Documentos.ImageAlt = CType(resources.GetObject("Btn_Documentos.ImageAlt"), System.Drawing.Image)
        Me.Btn_Documentos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Documentos.Text = "Documentos, funcionarios e impresoras"
        Me.Btn_Documentos.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left
        Me.Btn_Documentos.Location = New System.Drawing.Point(12, 6)
        Me.Btn_Documentos.Size = New System.Drawing.Size(460, 28)
        Me.Btn_Documentos.Name = "Btn_Documentos"
        Me.Btn_Documentos.TabIndex = 11
        '
        'Btn_Usuarios
        '
        Me.Btn_Usuarios.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Usuarios.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Usuarios.Image = CType(resources.GetObject("Btn_Usuarios.Image"), System.Drawing.Image)
        Me.Btn_Usuarios.ImageAlt = CType(resources.GetObject("Btn_Usuarios.ImageAlt"), System.Drawing.Image)
        Me.Btn_Usuarios.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Usuarios.Text = "Configuración por usuario"
        Me.Btn_Usuarios.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left
        Me.Btn_Usuarios.Location = New System.Drawing.Point(12, 40)
        Me.Btn_Usuarios.Size = New System.Drawing.Size(460, 28)
        Me.Btn_Usuarios.Name = "Btn_Usuarios"
        Me.Btn_Usuarios.TabIndex = 12
        '
        'Grupo_Documentos
        '
        Me.Grupo_Documentos.BackColor = System.Drawing.Color.White
        Me.Grupo_Documentos.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Documentos.Controls.Add(Me.Btn_Documentos)
        Me.Grupo_Documentos.Controls.Add(Me.Btn_Usuarios)
        Me.Grupo_Documentos.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Documentos.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Documentos.Style.BackColorGradientAngle = 90
        Me.Grupo_Documentos.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Documentos.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Documentos.Style.BorderBottomWidth = 1
        Me.Grupo_Documentos.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Documentos.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Documentos.Style.BorderLeftWidth = 1
        Me.Grupo_Documentos.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Documentos.Style.BorderRightWidth = 1
        Me.Grupo_Documentos.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Documentos.Style.BorderTopWidth = 1
        Me.Grupo_Documentos.Style.CornerDiameter = 4
        Me.Grupo_Documentos.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Documentos.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Documentos.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Documentos.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        Me.Grupo_Documentos.Location = New System.Drawing.Point(12, 8)
        Me.Grupo_Documentos.Size = New System.Drawing.Size(496, 100)
        Me.Grupo_Documentos.Name = "Grupo_Documentos"
        Me.Grupo_Documentos.TabIndex = 13
        Me.Grupo_Documentos.Text = "Qué se imprime (la misma configuración que usa BakApp_Demonio)"
        '
        'Lbl_Programacion
        '
        Me.Lbl_Programacion.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Programacion.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Programacion.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Programacion.Text = ""
        Me.Lbl_Programacion.WordWrap = True
        Me.Lbl_Programacion.Location = New System.Drawing.Point(12, 4)
        Me.Lbl_Programacion.Size = New System.Drawing.Size(330, 32)
        Me.Lbl_Programacion.Name = "Lbl_Programacion"
        Me.Lbl_Programacion.TabIndex = 14
        '
        'Btn_Programacion
        '
        Me.Btn_Programacion.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Btn_Programacion.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Btn_Programacion.Image = CType(resources.GetObject("Btn_Programacion.Image"), System.Drawing.Image)
        Me.Btn_Programacion.ImageAlt = CType(resources.GetObject("Btn_Programacion.ImageAlt"), System.Drawing.Image)
        Me.Btn_Programacion.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Btn_Programacion.Text = "Cambiar..."
        Me.Btn_Programacion.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left
        Me.Btn_Programacion.Location = New System.Drawing.Point(352, 6)
        Me.Btn_Programacion.Size = New System.Drawing.Size(120, 28)
        Me.Btn_Programacion.Name = "Btn_Programacion"
        Me.Btn_Programacion.TabIndex = 15
        '
        'Grupo_Programacion
        '
        Me.Grupo_Programacion.BackColor = System.Drawing.Color.White
        Me.Grupo_Programacion.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Programacion.Controls.Add(Me.Lbl_Programacion)
        Me.Grupo_Programacion.Controls.Add(Me.Btn_Programacion)
        Me.Grupo_Programacion.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Programacion.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Programacion.Style.BackColorGradientAngle = 90
        Me.Grupo_Programacion.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Programacion.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Programacion.Style.BorderBottomWidth = 1
        Me.Grupo_Programacion.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Programacion.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Programacion.Style.BorderLeftWidth = 1
        Me.Grupo_Programacion.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Programacion.Style.BorderRightWidth = 1
        Me.Grupo_Programacion.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Programacion.Style.BorderTopWidth = 1
        Me.Grupo_Programacion.Style.CornerDiameter = 4
        Me.Grupo_Programacion.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Programacion.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Programacion.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Programacion.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        Me.Grupo_Programacion.Location = New System.Drawing.Point(12, 114)
        Me.Grupo_Programacion.Size = New System.Drawing.Size(496, 66)
        Me.Grupo_Programacion.Name = "Grupo_Programacion"
        Me.Grupo_Programacion.TabIndex = 16
        Me.Grupo_Programacion.Text = "Cuándo se revisa"
        '
        'Chk_ImprimirSiempre
        '
        Me.Chk_ImprimirSiempre.BackColor = System.Drawing.Color.Transparent
        Me.Chk_ImprimirSiempre.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ImprimirSiempre.FocusCuesEnabled = False
        Me.Chk_ImprimirSiempre.ForeColor = System.Drawing.Color.Black
        Me.Chk_ImprimirSiempre.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ImprimirSiempre.Text = "Imprimir siempre, sin retener aunque haya muchos en espera"
        Me.Chk_ImprimirSiempre.Location = New System.Drawing.Point(12, 4)
        Me.Chk_ImprimirSiempre.Size = New System.Drawing.Size(460, 22)
        Me.Chk_ImprimirSiempre.Name = "Chk_ImprimirSiempre"
        Me.Chk_ImprimirSiempre.TabIndex = 17
        '
        'Lbl_Max
        '
        Me.Lbl_Max.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Max.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Max.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Max.Text = "Retener cuando haya más de esta cantidad en espera:"
        Me.Lbl_Max.Location = New System.Drawing.Point(12, 32)
        Me.Lbl_Max.Size = New System.Drawing.Size(390, 22)
        Me.Lbl_Max.Name = "Lbl_Max"
        Me.Lbl_Max.TabIndex = 18
        '
        'Input_MaxSinRetener
        '
        Me.Input_MaxSinRetener.BackColor = System.Drawing.Color.White
        Me.Input_MaxSinRetener.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_MaxSinRetener.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_MaxSinRetener.ForeColor = System.Drawing.Color.Black
        Me.Input_MaxSinRetener.MaxValue = 500
        Me.Input_MaxSinRetener.MinValue = 1
        Me.Input_MaxSinRetener.ShowUpDown = True
        Me.Input_MaxSinRetener.Value = 1
        Me.Input_MaxSinRetener.Location = New System.Drawing.Point(410, 32)
        Me.Input_MaxSinRetener.Size = New System.Drawing.Size(62, 22)
        Me.Input_MaxSinRetener.Name = "Input_MaxSinRetener"
        Me.Input_MaxSinRetener.TabIndex = 19
        '
        'Lbl_Rec
        '
        Me.Lbl_Rec.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Rec.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Rec.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Rec.Text = "Minutos entre recordatorios de documentos retenidos:"
        Me.Lbl_Rec.Location = New System.Drawing.Point(12, 60)
        Me.Lbl_Rec.Size = New System.Drawing.Size(390, 22)
        Me.Lbl_Rec.Name = "Lbl_Rec"
        Me.Lbl_Rec.TabIndex = 20
        '
        'Input_MinutosRecordatorio
        '
        Me.Input_MinutosRecordatorio.BackColor = System.Drawing.Color.White
        Me.Input_MinutosRecordatorio.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_MinutosRecordatorio.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_MinutosRecordatorio.ForeColor = System.Drawing.Color.Black
        Me.Input_MinutosRecordatorio.MaxValue = 240
        Me.Input_MinutosRecordatorio.MinValue = 1
        Me.Input_MinutosRecordatorio.ShowUpDown = True
        Me.Input_MinutosRecordatorio.Value = 1
        Me.Input_MinutosRecordatorio.Location = New System.Drawing.Point(410, 60)
        Me.Input_MinutosRecordatorio.Size = New System.Drawing.Size(62, 22)
        Me.Input_MinutosRecordatorio.Name = "Input_MinutosRecordatorio"
        Me.Input_MinutosRecordatorio.TabIndex = 21
        '
        'Lbl_Rei
        '
        Me.Lbl_Rei.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Rei.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Rei.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Rei.Text = "Reintentos cuando la impresora no está disponible:"
        Me.Lbl_Rei.Location = New System.Drawing.Point(12, 88)
        Me.Lbl_Rei.Size = New System.Drawing.Size(390, 22)
        Me.Lbl_Rei.Name = "Lbl_Rei"
        Me.Lbl_Rei.TabIndex = 22
        '
        'Input_MaxReintentos
        '
        Me.Input_MaxReintentos.BackColor = System.Drawing.Color.White
        Me.Input_MaxReintentos.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_MaxReintentos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_MaxReintentos.ForeColor = System.Drawing.Color.Black
        Me.Input_MaxReintentos.MaxValue = 50
        Me.Input_MaxReintentos.MinValue = 0
        Me.Input_MaxReintentos.ShowUpDown = True
        Me.Input_MaxReintentos.Value = 0
        Me.Input_MaxReintentos.Location = New System.Drawing.Point(410, 88)
        Me.Input_MaxReintentos.Size = New System.Drawing.Size(62, 22)
        Me.Input_MaxReintentos.Name = "Input_MaxReintentos"
        Me.Input_MaxReintentos.TabIndex = 23
        '
        'Lbl_MinRei
        '
        Me.Lbl_MinRei.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_MinRei.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_MinRei.ForeColor = System.Drawing.Color.Black
        Me.Lbl_MinRei.Text = "Minutos entre reintentos:"
        Me.Lbl_MinRei.Location = New System.Drawing.Point(12, 116)
        Me.Lbl_MinRei.Size = New System.Drawing.Size(390, 22)
        Me.Lbl_MinRei.Name = "Lbl_MinRei"
        Me.Lbl_MinRei.TabIndex = 24
        '
        'Input_MinutosReintento
        '
        Me.Input_MinutosReintento.BackColor = System.Drawing.Color.White
        Me.Input_MinutosReintento.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_MinutosReintento.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_MinutosReintento.ForeColor = System.Drawing.Color.Black
        Me.Input_MinutosReintento.MaxValue = 60
        Me.Input_MinutosReintento.MinValue = 1
        Me.Input_MinutosReintento.ShowUpDown = True
        Me.Input_MinutosReintento.Value = 1
        Me.Input_MinutosReintento.Location = New System.Drawing.Point(410, 116)
        Me.Input_MinutosReintento.Size = New System.Drawing.Size(62, 22)
        Me.Input_MinutosReintento.Name = "Input_MinutosReintento"
        Me.Input_MinutosReintento.TabIndex = 25
        '
        'Chk_FirmarDTE
        '
        Me.Chk_FirmarDTE.BackColor = System.Drawing.Color.Transparent
        Me.Chk_FirmarDTE.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_FirmarDTE.FocusCuesEnabled = False
        Me.Chk_FirmarDTE.ForeColor = System.Drawing.Color.Black
        Me.Chk_FirmarDTE.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_FirmarDTE.Text = "Firmar los DTE pendientes de firma antes de imprimir"
        Me.Chk_FirmarDTE.Location = New System.Drawing.Point(12, 146)
        Me.Chk_FirmarDTE.Size = New System.Drawing.Size(460, 22)
        Me.Chk_FirmarDTE.Name = "Chk_FirmarDTE"
        Me.Chk_FirmarDTE.TabIndex = 26
        '
        'Grupo_Reglas
        '
        Me.Grupo_Reglas.BackColor = System.Drawing.Color.White
        Me.Grupo_Reglas.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_Reglas.Controls.Add(Me.Chk_ImprimirSiempre)
        Me.Grupo_Reglas.Controls.Add(Me.Lbl_Max)
        Me.Grupo_Reglas.Controls.Add(Me.Input_MaxSinRetener)
        Me.Grupo_Reglas.Controls.Add(Me.Lbl_Rec)
        Me.Grupo_Reglas.Controls.Add(Me.Input_MinutosRecordatorio)
        Me.Grupo_Reglas.Controls.Add(Me.Lbl_Rei)
        Me.Grupo_Reglas.Controls.Add(Me.Input_MaxReintentos)
        Me.Grupo_Reglas.Controls.Add(Me.Lbl_MinRei)
        Me.Grupo_Reglas.Controls.Add(Me.Input_MinutosReintento)
        Me.Grupo_Reglas.Controls.Add(Me.Chk_FirmarDTE)
        Me.Grupo_Reglas.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_Reglas.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_Reglas.Style.BackColorGradientAngle = 90
        Me.Grupo_Reglas.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_Reglas.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Reglas.Style.BorderBottomWidth = 1
        Me.Grupo_Reglas.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_Reglas.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Reglas.Style.BorderLeftWidth = 1
        Me.Grupo_Reglas.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Reglas.Style.BorderRightWidth = 1
        Me.Grupo_Reglas.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_Reglas.Style.BorderTopWidth = 1
        Me.Grupo_Reglas.Style.CornerDiameter = 4
        Me.Grupo_Reglas.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_Reglas.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_Reglas.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_Reglas.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        Me.Grupo_Reglas.Location = New System.Drawing.Point(12, 186)
        Me.Grupo_Reglas.Size = New System.Drawing.Size(496, 200)
        Me.Grupo_Reglas.Name = "Grupo_Reglas"
        Me.Grupo_Reglas.TabIndex = 27
        Me.Grupo_Reglas.Text = "Reglas"
        '
        'Btn_Grabar
        '
        Me.Btn_Grabar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Grabar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Grabar.Image = CType(resources.GetObject("Btn_Grabar.Image"), System.Drawing.Image)
        Me.Btn_Grabar.ImageAlt = CType(resources.GetObject("Btn_Grabar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Grabar.Name = "Btn_Grabar"
        Me.Btn_Grabar.Text = "Grabar"
        '
        'Bar1
        '
        Me.Bar1.AntiAlias = True
        Me.Bar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Grabar})
        Me.Bar1.Stretch = True
        Me.Bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Bar1.TabStop = False
        Me.Bar1.Text = "Bar1"
        Me.Bar1.Location = New System.Drawing.Point(0, 439)
        Me.Bar1.Size = New System.Drawing.Size(520, 41)
        Me.Bar1.Name = "Bar1"
        Me.Bar1.TabIndex = 28
        '
        'Frm_Dem2_Conf_Impresion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 480)
        Me.Controls.Add(Me.Grupo_Documentos)
        Me.Controls.Add(Me.Grupo_Programacion)
        Me.Controls.Add(Me.Grupo_Reglas)
        Me.Controls.Add(Me.Bar1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Dem2_Conf_Impresion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuración de la impresión automática"
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.ShowInTaskbar = False
        Me.Grupo_Documentos.ResumeLayout(False)
        Me.Grupo_Programacion.ResumeLayout(False)
        CType(Me.Input_MaxSinRetener, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_MinutosRecordatorio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_MaxReintentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_MinutosReintento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_Reglas.ResumeLayout(False)
        CType(Me.Bar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Btn_Documentos As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Btn_Usuarios As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Grupo_Documentos As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Lbl_Programacion As DevComponents.DotNetBar.LabelX
    Friend WithEvents Btn_Programacion As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Grupo_Programacion As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Chk_ImprimirSiempre As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Lbl_Max As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_MaxSinRetener As DevComponents.Editors.IntegerInput
    Friend WithEvents Lbl_Rec As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_MinutosRecordatorio As DevComponents.Editors.IntegerInput
    Friend WithEvents Lbl_Rei As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_MaxReintentos As DevComponents.Editors.IntegerInput
    Friend WithEvents Lbl_MinRei As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_MinutosReintento As DevComponents.Editors.IntegerInput
    Friend WithEvents Chk_FirmarDTE As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Grupo_Reglas As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Btn_Grabar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Bar1 As DevComponents.DotNetBar.Bar

End Class
