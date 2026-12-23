Imports DevComponents.DotNetBar

Public Class Frm_Formulario_LibroCompra

    Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
    Dim Consulta_sql As String

    Dim _FechaEmision As Date
    Dim _Modalidad As String

    Public ReadOnly Property Correlativo As Integer
        Get
            Return Input_Correlativo.Value
        End Get
    End Property

    Public ReadOnly Property Year As Integer
        Get
            Return Input_Year.Value
        End Get
    End Property

    Public ReadOnly Property Mes As Integer
        Get
            Return Input_Mes.Value
        End Get
    End Property

    Public ReadOnly Property FechaTributaria As Date
        Get
            Return Dtp_Fecha_Tributaria.Value
        End Get
    End Property

    Public ReadOnly Property CreditoFiscal As Boolean
        Get
            Return Chk_CreditoFiscal.Checked
        End Get
    End Property

    Public ReadOnly Property IncluirLibroCompras As Boolean
        Get
            Return Chk_IncluirLibroCompras.Checked
        End Get
    End Property

    Public ReadOnly Property ActivoFijo As Boolean
        Get
            Return Chk_ActivoFijo.Checked
        End Get
    End Property

    Public ReadOnly Property Libro As String
        Get
            Dim periodo As String = Year & numero_(Mes, 2) & Mod_Sucursal
            Return periodo & numero_(Correlativo, 5)
        End Get
    End Property

    Public ReadOnly Property FechaVencimiento As Date
        Get
            Return Dtp_FechaVencimiento.Value
        End Get
    End Property

    Public Property MostraFechaVencimiento As Boolean

    Public Sub New(_FechaEmision As Date, _Modalidas As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        Me._FechaEmision = _FechaEmision
        Me._Modalidad = _Modalidas

        Sb_Color_Botones_Barra(Bar2)

    End Sub

    Private Sub Frm_Formulario_LibroCompra_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Lbl_Sucursal.Text = Mod_Sucursal
        Input_Year.Value = _FechaEmision.Year
        Input_Mes.Value = _FechaEmision.Month
        Input_Correlativo.Value = Fx_ObtenerSiguienteCorrelativo(Input_Year.Value, Input_Mes.Value)

        Chk_CreditoFiscal.Checked = True
        Chk_IncluirLibroCompras.Checked = True

        Lbl_FechaVencimiento.Visible = MostraFechaVencimiento
        Dtp_FechaVencimiento.Visible = MostraFechaVencimiento

    End Sub

    Private Sub Btn_Aceptar_Click(sender As Object, e As EventArgs) Handles Btn_Aceptar.Click

        If Not Chk_IncluirLibroCompras.Checked Then

            If MessageBoxEx.Show(Me, "Documento será excluido del libro de comprar." & vbCrLf &
                              "(Esta opción es válida y sugerida solo para documentos tipo pro-forma)" & vbCrLf & vbCrLf &
                              "¿Confirma su desición?", "No incluir en libro", MessageBoxButtons.YesNo, MessageBoxIcon.Information) <> DialogResult.Yes Then
                Return
            End If

            Me.DialogResult = DialogResult.No
            Me.Close()
            Return

        End If

        Dim _Periodo = Input_Year.Value & numero_(Input_Mes.Value, 2) & Mod_Sucursal

        Dim _Libro = _Periodo & numero_(Input_Correlativo.Value, 5)
        Dim _Reg As Integer = _Sql.Fx_Cuenta_Registros("MAEEDO", $"LIBRO = '{_Libro}'")

        If CBool(_Reg) Then
            MessageBoxEx.Show(Me, $"Esta numeración ya existe: {_Libro}", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If MessageBoxEx.Show(Me, $"¿Confirma el año ({Input_Year.Value}) y Mes ({Input_Mes.Value}) y correlativo ({Input_Correlativo.Value}) a grabar?",
                             "Aceptar",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub

    Private Sub Input_Correlativo_ButtonCustomClick(sender As Object, e As EventArgs) Handles Input_Correlativo.ButtonCustomClick

        Input_Correlativo.Value = Fx_ObtenerSiguienteCorrelativo(Input_Year.Value, Input_Mes.Value)

    End Sub

    Private Function Fx_ObtenerSiguienteCorrelativo(_Anio As Integer, _Mes As Integer) As Integer

        Dim _Periodo As String = _Anio & numero_(_Mes, 2) & Mod_Sucursal

        Dim _Maxlibro As String = _Sql.Fx_Trae_Dato("MAEEDO", "MAX(LIBRO)",
                                                    "EMPRESA = '" & Mod_Empresa & "' AND SUBSTRING(LIBRO,1,9)='" & _Periodo & "' AND TIDO<>'BLC'")

        If String.IsNullOrEmpty(_Maxlibro) Then
            _Maxlibro = "00000"
        Else
            _Maxlibro = Replace(_Maxlibro, _Periodo, "")
        End If

        Return CInt(Fx_Proximo_NroDocumento(_Maxlibro, 14))

    End Function

End Class
