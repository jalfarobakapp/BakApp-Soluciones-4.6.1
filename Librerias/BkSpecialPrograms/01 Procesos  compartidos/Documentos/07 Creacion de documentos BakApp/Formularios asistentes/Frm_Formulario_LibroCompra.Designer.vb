<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Formulario_LibroCompra
    Inherits DevComponents.DotNetBar.Metro.MetroForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Formulario_LibroCompra))
        Me.Bar2 = New DevComponents.DotNetBar.Bar()
        Me.Btn_Aceptar = New DevComponents.DotNetBar.ButtonItem()
        Me.Grupo_OtrasObservaciones = New DevComponents.DotNetBar.Controls.GroupPanel()
        Me.Dtp_Fecha_Tributaria = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Input_Correlativo = New DevComponents.Editors.IntegerInput()
        Me.LabelX6 = New DevComponents.DotNetBar.LabelX()
        Me.Input_Mes = New DevComponents.Editors.IntegerInput()
        Me.Input_Year = New DevComponents.Editors.IntegerInput()
        Me.Lbl_Sucursal = New DevComponents.DotNetBar.LabelX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.Chk_CreditoFiscal = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_IncluirLibroCompras = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Chk_ActivoFijo = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.Dtp_FechaVencimiento = New DevComponents.Editors.DateTimeAdv.DateTimeInput()
        Me.Lbl_FechaVencimiento = New DevComponents.DotNetBar.LabelX()
        CType(Me.Bar2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grupo_OtrasObservaciones.SuspendLayout()
        CType(Me.Dtp_Fecha_Tributaria, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_Correlativo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_Mes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Input_Year, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dtp_FechaVencimiento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Bar2
        '
        Me.Bar2.AntiAlias = True
        Me.Bar2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Bar2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Bar2.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {Me.Btn_Aceptar})
        Me.Bar2.Location = New System.Drawing.Point(0, 174)
        Me.Bar2.Name = "Bar2"
        Me.Bar2.Size = New System.Drawing.Size(469, 41)
        Me.Bar2.Stretch = True
        Me.Bar2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro
        Me.Bar2.TabIndex = 34
        Me.Bar2.TabStop = False
        Me.Bar2.Text = "Bar2"
        '
        'Btn_Aceptar
        '
        Me.Btn_Aceptar.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText
        Me.Btn_Aceptar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Btn_Aceptar.Image = CType(resources.GetObject("Btn_Aceptar.Image"), System.Drawing.Image)
        Me.Btn_Aceptar.ImageAlt = CType(resources.GetObject("Btn_Aceptar.ImageAlt"), System.Drawing.Image)
        Me.Btn_Aceptar.Name = "Btn_Aceptar"
        Me.Btn_Aceptar.Tooltip = "Aceptar"
        '
        'Grupo_OtrasObservaciones
        '
        Me.Grupo_OtrasObservaciones.BackColor = System.Drawing.Color.White
        Me.Grupo_OtrasObservaciones.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Dtp_FechaVencimiento)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Lbl_FechaVencimiento)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Dtp_Fecha_Tributaria)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.LabelX1)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Input_Correlativo)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.LabelX6)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Input_Mes)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Input_Year)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.Lbl_Sucursal)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.LabelX4)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.LabelX3)
        Me.Grupo_OtrasObservaciones.Controls.Add(Me.LabelX2)
        Me.Grupo_OtrasObservaciones.DisabledBackColor = System.Drawing.Color.Empty
        Me.Grupo_OtrasObservaciones.Location = New System.Drawing.Point(12, 12)
        Me.Grupo_OtrasObservaciones.Name = "Grupo_OtrasObservaciones"
        Me.Grupo_OtrasObservaciones.Size = New System.Drawing.Size(445, 82)
        '
        '
        '
        Me.Grupo_OtrasObservaciones.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Grupo_OtrasObservaciones.Style.BackColorGradientAngle = 90
        Me.Grupo_OtrasObservaciones.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Grupo_OtrasObservaciones.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_OtrasObservaciones.Style.BorderBottomWidth = 1
        Me.Grupo_OtrasObservaciones.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder
        Me.Grupo_OtrasObservaciones.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_OtrasObservaciones.Style.BorderLeftWidth = 1
        Me.Grupo_OtrasObservaciones.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_OtrasObservaciones.Style.BorderRightWidth = 1
        Me.Grupo_OtrasObservaciones.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Grupo_OtrasObservaciones.Style.BorderTopWidth = 1
        Me.Grupo_OtrasObservaciones.Style.CornerDiameter = 4
        Me.Grupo_OtrasObservaciones.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded
        Me.Grupo_OtrasObservaciones.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Grupo_OtrasObservaciones.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText
        Me.Grupo_OtrasObservaciones.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near
        '
        '
        '
        Me.Grupo_OtrasObservaciones.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square
        '
        '
        '
        Me.Grupo_OtrasObservaciones.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Grupo_OtrasObservaciones.TabIndex = 40
        '
        'Dtp_Fecha_Tributaria
        '
        Me.Dtp_Fecha_Tributaria.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Dtp_Fecha_Tributaria.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Dtp_Fecha_Tributaria.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_Fecha_Tributaria.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.Dtp_Fecha_Tributaria.ButtonDropDown.Visible = True
        Me.Dtp_Fecha_Tributaria.ForeColor = System.Drawing.Color.Black
        Me.Dtp_Fecha_Tributaria.IsPopupCalendarOpen = False
        Me.Dtp_Fecha_Tributaria.Location = New System.Drawing.Point(96, 42)
        '
        '
        '
        Me.Dtp_Fecha_Tributaria.MonthCalendar.AnnuallyMarkedDates = New Date(-1) {}
        '
        '
        '
        Me.Dtp_Fecha_Tributaria.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.Dtp_Fecha_Tributaria.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.Dtp_Fecha_Tributaria.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_Fecha_Tributaria.MonthCalendar.DisplayMonth = New Date(2026, 12, 1, 0, 0, 0, 0)
        Me.Dtp_Fecha_Tributaria.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        Me.Dtp_Fecha_Tributaria.MonthCalendar.MarkedDates = New Date(-1) {}
        Me.Dtp_Fecha_Tributaria.MonthCalendar.MonthlyMarkedDates = New Date(-1) {}
        '
        '
        '
        Me.Dtp_Fecha_Tributaria.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Dtp_Fecha_Tributaria.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.Dtp_Fecha_Tributaria.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Dtp_Fecha_Tributaria.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_Fecha_Tributaria.MonthCalendar.TodayButtonVisible = True
        Me.Dtp_Fecha_Tributaria.MonthCalendar.WeeklyMarkedDays = New System.DayOfWeek(-1) {}
        Me.Dtp_Fecha_Tributaria.Name = "Dtp_Fecha_Tributaria"
        Me.Dtp_Fecha_Tributaria.Size = New System.Drawing.Size(85, 22)
        Me.Dtp_Fecha_Tributaria.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Dtp_Fecha_Tributaria.TabIndex = 3
        Me.Dtp_Fecha_Tributaria.Value = New Date(2026, 12, 19, 11, 18, 14, 0)
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.ForeColor = System.Drawing.Color.Black
        Me.LabelX1.Location = New System.Drawing.Point(3, 41)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(90, 23)
        Me.LabelX1.TabIndex = 12
        Me.LabelX1.Text = "Fecha Tributaria:"
        '
        'Input_Correlativo
        '
        Me.Input_Correlativo.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_Correlativo.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_Correlativo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_Correlativo.ButtonCustom.Image = CType(resources.GetObject("Input_Correlativo.ButtonCustom.Image"), System.Drawing.Image)
        Me.Input_Correlativo.ButtonCustom.Visible = True
        Me.Input_Correlativo.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_Correlativo.ForeColor = System.Drawing.Color.Black
        Me.Input_Correlativo.Location = New System.Drawing.Point(362, 15)
        Me.Input_Correlativo.MaxValue = 2000
        Me.Input_Correlativo.MinValue = 1
        Me.Input_Correlativo.Name = "Input_Correlativo"
        Me.Input_Correlativo.ShowUpDown = True
        Me.Input_Correlativo.Size = New System.Drawing.Size(66, 22)
        Me.Input_Correlativo.TabIndex = 2
        Me.Input_Correlativo.Value = 2000
        '
        'LabelX6
        '
        Me.LabelX6.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX6.ForeColor = System.Drawing.Color.Black
        Me.LabelX6.Location = New System.Drawing.Point(299, 14)
        Me.LabelX6.Name = "LabelX6"
        Me.LabelX6.Size = New System.Drawing.Size(61, 23)
        Me.LabelX6.TabIndex = 10
        Me.LabelX6.Text = "Correlativo"
        '
        'Input_Mes
        '
        Me.Input_Mes.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_Mes.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_Mes.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_Mes.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_Mes.ForeColor = System.Drawing.Color.Black
        Me.Input_Mes.Location = New System.Drawing.Point(236, 15)
        Me.Input_Mes.MaxValue = 12
        Me.Input_Mes.MinValue = 1
        Me.Input_Mes.Name = "Input_Mes"
        Me.Input_Mes.ShowUpDown = True
        Me.Input_Mes.Size = New System.Drawing.Size(50, 22)
        Me.Input_Mes.TabIndex = 1
        Me.Input_Mes.Value = 12
        '
        'Input_Year
        '
        Me.Input_Year.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Input_Year.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Input_Year.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Input_Year.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.Input_Year.ForeColor = System.Drawing.Color.Black
        Me.Input_Year.Location = New System.Drawing.Point(131, 15)
        Me.Input_Year.Name = "Input_Year"
        Me.Input_Year.ShowUpDown = True
        Me.Input_Year.Size = New System.Drawing.Size(50, 22)
        Me.Input_Year.TabIndex = 0
        Me.Input_Year.Value = 2026
        '
        'Lbl_Sucursal
        '
        Me.Lbl_Sucursal.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Lbl_Sucursal.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_Sucursal.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Sucursal.ForeColor = System.Drawing.Color.Black
        Me.Lbl_Sucursal.Location = New System.Drawing.Point(52, 15)
        Me.Lbl_Sucursal.Name = "Lbl_Sucursal"
        Me.Lbl_Sucursal.Size = New System.Drawing.Size(30, 23)
        Me.Lbl_Sucursal.TabIndex = 7
        Me.Lbl_Sucursal.Text = "LIN"
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.ForeColor = System.Drawing.Color.Black
        Me.LabelX4.Location = New System.Drawing.Point(206, 15)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(24, 23)
        Me.LabelX4.TabIndex = 4
        Me.LabelX4.Text = "Mes"
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.ForeColor = System.Drawing.Color.Black
        Me.LabelX3.Location = New System.Drawing.Point(96, 15)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(31, 23)
        Me.LabelX3.TabIndex = 2
        Me.LabelX3.Text = "Año"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.ForeColor = System.Drawing.Color.Black
        Me.LabelX2.Location = New System.Drawing.Point(3, 14)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(43, 23)
        Me.LabelX2.TabIndex = 0
        Me.LabelX2.Text = "Sucursal"
        '
        'Chk_CreditoFiscal
        '
        Me.Chk_CreditoFiscal.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_CreditoFiscal.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_CreditoFiscal.CheckBoxImageChecked = CType(resources.GetObject("Chk_CreditoFiscal.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_CreditoFiscal.FocusCuesEnabled = False
        Me.Chk_CreditoFiscal.ForeColor = System.Drawing.Color.Black
        Me.Chk_CreditoFiscal.Location = New System.Drawing.Point(18, 100)
        Me.Chk_CreditoFiscal.Name = "Chk_CreditoFiscal"
        Me.Chk_CreditoFiscal.Size = New System.Drawing.Size(314, 17)
        Me.Chk_CreditoFiscal.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_CreditoFiscal.TabIndex = 4
        Me.Chk_CreditoFiscal.Text = "Documento con derecho a crédito fiscal"
        '
        'Chk_IncluirLibroCompras
        '
        Me.Chk_IncluirLibroCompras.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_IncluirLibroCompras.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_IncluirLibroCompras.CheckBoxImageChecked = CType(resources.GetObject("Chk_IncluirLibroCompras.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_IncluirLibroCompras.FocusCuesEnabled = False
        Me.Chk_IncluirLibroCompras.ForeColor = System.Drawing.Color.Black
        Me.Chk_IncluirLibroCompras.Location = New System.Drawing.Point(18, 123)
        Me.Chk_IncluirLibroCompras.Name = "Chk_IncluirLibroCompras"
        Me.Chk_IncluirLibroCompras.Size = New System.Drawing.Size(314, 17)
        Me.Chk_IncluirLibroCompras.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_IncluirLibroCompras.TabIndex = 5
        Me.Chk_IncluirLibroCompras.Text = "Incluir este documento en el libro de compras" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Chk_ActivoFijo
        '
        Me.Chk_ActivoFijo.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Chk_ActivoFijo.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Chk_ActivoFijo.CheckBoxImageChecked = CType(resources.GetObject("Chk_ActivoFijo.CheckBoxImageChecked"), System.Drawing.Image)
        Me.Chk_ActivoFijo.Enabled = False
        Me.Chk_ActivoFijo.FocusCuesEnabled = False
        Me.Chk_ActivoFijo.ForeColor = System.Drawing.Color.Black
        Me.Chk_ActivoFijo.Location = New System.Drawing.Point(18, 146)
        Me.Chk_ActivoFijo.Name = "Chk_ActivoFijo"
        Me.Chk_ActivoFijo.Size = New System.Drawing.Size(314, 17)
        Me.Chk_ActivoFijo.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Chk_ActivoFijo.TabIndex = 6
        Me.Chk_ActivoFijo.Text = "Documento contiene activo fijo" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Dtp_FechaVencimiento
        '
        Me.Dtp_FechaVencimiento.BackColor = System.Drawing.Color.White
        '
        '
        '
        Me.Dtp_FechaVencimiento.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.Dtp_FechaVencimiento.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_FechaVencimiento.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown
        Me.Dtp_FechaVencimiento.ButtonDropDown.Visible = True
        Me.Dtp_FechaVencimiento.ForeColor = System.Drawing.Color.Black
        Me.Dtp_FechaVencimiento.IsPopupCalendarOpen = False
        Me.Dtp_FechaVencimiento.Location = New System.Drawing.Point(343, 42)
        '
        '
        '
        Me.Dtp_FechaVencimiento.MonthCalendar.AnnuallyMarkedDates = New Date(-1) {}
        '
        '
        '
        Me.Dtp_FechaVencimiento.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_FechaVencimiento.MonthCalendar.CalendarDimensions = New System.Drawing.Size(1, 1)
        Me.Dtp_FechaVencimiento.MonthCalendar.ClearButtonVisible = True
        '
        '
        '
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1
        Me.Dtp_FechaVencimiento.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_FechaVencimiento.MonthCalendar.DisplayMonth = New Date(2026, 12, 1, 0, 0, 0, 0)
        Me.Dtp_FechaVencimiento.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday
        Me.Dtp_FechaVencimiento.MonthCalendar.MarkedDates = New Date(-1) {}
        Me.Dtp_FechaVencimiento.MonthCalendar.MonthlyMarkedDates = New Date(-1) {}
        '
        '
        '
        Me.Dtp_FechaVencimiento.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2
        Me.Dtp_FechaVencimiento.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90
        Me.Dtp_FechaVencimiento.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground
        Me.Dtp_FechaVencimiento.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Dtp_FechaVencimiento.MonthCalendar.TodayButtonVisible = True
        Me.Dtp_FechaVencimiento.MonthCalendar.WeeklyMarkedDays = New System.DayOfWeek(-1) {}
        Me.Dtp_FechaVencimiento.Name = "Dtp_FechaVencimiento"
        Me.Dtp_FechaVencimiento.Size = New System.Drawing.Size(85, 22)
        Me.Dtp_FechaVencimiento.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Dtp_FechaVencimiento.TabIndex = 13
        Me.Dtp_FechaVencimiento.Value = New Date(2026, 12, 19, 11, 18, 14, 0)
        '
        'Lbl_FechaVencimiento
        '
        Me.Lbl_FechaVencimiento.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Lbl_FechaVencimiento.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Lbl_FechaVencimiento.ForeColor = System.Drawing.Color.Black
        Me.Lbl_FechaVencimiento.Location = New System.Drawing.Point(236, 41)
        Me.Lbl_FechaVencimiento.Name = "Lbl_FechaVencimiento"
        Me.Lbl_FechaVencimiento.Size = New System.Drawing.Size(102, 23)
        Me.Lbl_FechaVencimiento.TabIndex = 14
        Me.Lbl_FechaVencimiento.Text = "Fecha Vencimiento:"
        '
        'Frm_Formulario_LibroCompra
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(469, 215)
        Me.Controls.Add(Me.Chk_ActivoFijo)
        Me.Controls.Add(Me.Chk_IncluirLibroCompras)
        Me.Controls.Add(Me.Chk_CreditoFiscal)
        Me.Controls.Add(Me.Grupo_OtrasObservaciones)
        Me.Controls.Add(Me.Bar2)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Formulario_LibroCompra"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Datos adicionales para libro de compras"
        CType(Me.Bar2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grupo_OtrasObservaciones.ResumeLayout(False)
        CType(Me.Dtp_Fecha_Tributaria, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_Correlativo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_Mes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Input_Year, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dtp_FechaVencimiento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Bar2 As DevComponents.DotNetBar.Bar
    Public WithEvents Btn_Aceptar As DevComponents.DotNetBar.ButtonItem
    Friend WithEvents Grupo_OtrasObservaciones As DevComponents.DotNetBar.Controls.GroupPanel
    Friend WithEvents Input_Year As DevComponents.Editors.IntegerInput
    Friend WithEvents Lbl_Sucursal As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_Correlativo As DevComponents.Editors.IntegerInput
    Friend WithEvents LabelX6 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Input_Mes As DevComponents.Editors.IntegerInput
    Friend WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Dtp_Fecha_Tributaria As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Chk_CreditoFiscal As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Chk_IncluirLibroCompras As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Chk_ActivoFijo As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents Dtp_FechaVencimiento As DevComponents.Editors.DateTimeAdv.DateTimeInput
    Friend WithEvents Lbl_FechaVencimiento As DevComponents.DotNetBar.LabelX
End Class
