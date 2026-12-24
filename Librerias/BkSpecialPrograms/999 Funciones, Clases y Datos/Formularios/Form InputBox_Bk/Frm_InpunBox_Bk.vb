Imports System.IO
Imports DevComponents.DotNetBar

Public Class Frm_InpunBox_Bk

    Dim _Nueva_Descripcion As String
    Dim _Imagen As String
    Dim _Aceptado As Boolean
    Dim _Permitir_En_Blanco As Boolean
    Dim _Permitir_Valor_Cero As Boolean
    Dim _Tipo_de_Caracter As _Tipo_Caracter

    Public Property Chk As Controls.CheckBoxX
    Public Property CerradoPorX As Boolean
    Public Property Cancelado As Boolean
    Private _TiempoInicial As DateTime
    Private _TiempoFinal As DateTime
    Private _Evaluando As Boolean = False

    Public Property Pro_Nueva_Descripcion As String
        Get
            Return _Nueva_Descripcion
        End Get
        Set(value As String)
            _Nueva_Descripcion = value
        End Set
    End Property

    Public Property Pro_Imagen As String
        Get
            Return _Imagen
        End Get
        Set(value As String)
            _Imagen = value
        End Set
    End Property

    Public Property Pro_Aceptado As Boolean
        Get
            Return _Aceptado
        End Get
        Set(value As Boolean)
            _Aceptado = value
        End Set
    End Property

    Public Property Pro_Permitir_En_Blanco As Boolean
        Get
            Return _Permitir_En_Blanco
        End Get
        Set(value As Boolean)
            _Permitir_En_Blanco = value
        End Set
    End Property

    Public Property Pro_Permitir_Valor_Cero As Boolean
        Get
            Return _Permitir_Valor_Cero
        End Get
        Set(value As Boolean)
            _Permitir_Valor_Cero = value
        End Set
    End Property

    Public Property Pro_Tipo_de_Caracter As _Tipo_Caracter
        Get
            Return _Tipo_de_Caracter
        End Get
        Set(value As _Tipo_Caracter)
            _Tipo_de_Caracter = value
        End Set
    End Property

    Public Property BuscarCarpeta As Boolean
    Public Property ConFechaMinima As Boolean
    Public Property FechaMinima As DateTime
    Public Property NoPermitirEntradaDeTeclado As Boolean
    Public Property MaxValor As Double


    Private Sub Frm_InpunBox_Bk_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If Global_Thema = Enum_Themas.Oscuro Then
            Rf_Imagen.Image = Imagenes_48x48_Dark.Images.Item(_Imagen)
        Else
            Rf_Imagen.Image = Imagenes_48x48_Ligth.Images.Item(_Imagen)
        End If

        Dim _x = Me.Location.X
        Dim _Y = Me.Location.Y
        Dim _H = Me.Height
        Dim _Ancho_Teclado = TouchKeyboard1.Size.Width
        Dim _Top = (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) / 2
        Dim _Left = (Screen.PrimaryScreen.WorkingArea.Width - _Ancho_Teclado) / 2

        Me.TouchKeyboard1.FloatingLocation = New System.Drawing.Point(_Left, _Y + _H)
        If _Global_Es_Touch Then
            TouchKeyboard1.SetShowTouchKeyboard(TxtDescripcion, DevComponents.DotNetBar.Keyboard.TouchKeyboardStyle.Floating)
        End If

        If _Tipo_de_Caracter = _Tipo_Caracter.Moneda Then
            AddHandler TxtDescripcion.KeyPress, AddressOf Sb_Monedas
        ElseIf _Tipo_de_Caracter = _Tipo_Caracter.Solo_Numeros_Enteros Then
            AddHandler TxtDescripcion.KeyPress, AddressOf Sb_Solo_Numeros_Enteros
        End If

        If Not IsNothing(Chk) Then
            Chk_1.Checked = Chk.Checked
            Chk_1.Text = Chk.Text
            Chk_1.Visible = Chk.Visible
            If Not TxtDescripcion.Multiline Then
                Chk_1.Top = 120
            End If
        End If

        Btn_BuscarCarpeta.Visible = BuscarCarpeta
        Btn_Calendario.Visible = (_Tipo_de_Caracter = _Tipo_Caracter.Fecha)

        Chk_Teclear.Visible = NoPermitirEntradaDeTeclado
        TxtDescripcion.ShortcutsEnabled = Not NoPermitirEntradaDeTeclado

        Me.ControlBox = BtnCancelar.Visible

    End Sub

    Private Sub BtnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles BtnAceptar.Click
        Sb_Aceptar()
    End Sub

    Private Sub TxtDescripcion_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles TxtDescripcion.KeyDown

        If TxtDescripcion.Multiline = False Then
            If e.KeyValue = Keys.Enter Then
                Sb_Aceptar()
            ElseIf e.KeyValue = Keys.Escape Then
                Me.Close()
            End If
        End If

    End Sub

    Sub Sb_Aceptar()

        _Nueva_Descripcion = TxtDescripcion.Text

        If (_Tipo_de_Caracter = _Tipo_Caracter.Moneda OrElse
            _Tipo_de_Caracter = _Tipo_Caracter.Solo_Numeros_Enteros) AndAlso
            Not String.IsNullOrWhiteSpace(_Nueva_Descripcion) Then

            Dim _ValorIngresado As String = _Nueva_Descripcion.Trim()

            If _ValorIngresado.Replace(".", "").Length = 0 Then
                _Nueva_Descripcion = "0"
            End If

            If MaxValor > 0 Then

                Dim _Valor_Ingresado As Double = De_Txt_a_Num_01(_Nueva_Descripcion, 5)

                If _Valor_Ingresado > MaxValor Then
                    MessageBoxEx.Show(Me, "El valor máximo a ingresar es de " & MaxValor, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    TxtDescripcion.Focus()
                    Return
                End If
            End If

        End If

        If _Tipo_de_Caracter = _Tipo_Caracter.Fecha Then

            Dim _IsValidDate As Boolean = IsDate(_Nueva_Descripcion)

            If Not _IsValidDate Then
                MessageBoxEx.Show(Me, "El valor ingresado no es una fecha valida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TxtDescripcion.Focus()
                Return
            End If

            Dim _Fecha As Date = Convert.ToDateTime(_Nueva_Descripcion)

            If ConFechaMinima Then
                If _Fecha.Date < FechaMinima.Date Then
                    MessageBoxEx.Show(Me, "La fecha no puede ser menor a " & FechaMinima.ToShortDateString,
                                      "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    TxtDescripcion.Focus()
                    Return
                End If
                'If FormatDateTime(_Fecha, DateFormat.ShortDate) < FormatDateTime(FechaMinima, DateFormat.ShortDate) Then
                '    MessageBoxEx.Show(Me, "La fecha no puede ser menor a " & FechaMinima.ToShortDateString, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                '    TxtDescripcion.Focus()
                '    Return
                'End If
            End If

        End If

        If BuscarCarpeta Then

            If Not Directory.Exists(TxtDescripcion.Text) Then
                MessageBoxEx.Show(Me, "No existe la carpeta de destino", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TxtDescripcion.Focus()
                Return
            End If

        End If

        If _Nueva_Descripcion.Contains("'") Then
            MessageBoxEx.Show(Me, "Carácter no autorizado -> '" & vbCrLf &
                              "No puede usar comillas simples", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If Not String.IsNullOrEmpty(_Nueva_Descripcion) Then

            If _Imagen = "Correo" Then

                _Nueva_Descripcion = Replace(_Nueva_Descripcion, ",", ";")

                For Each _Para As String In _Nueva_Descripcion.Split(New Char() {";"c})
                    If Not Fx_Validar_Email(_Para) Then
                        If String.IsNullOrWhiteSpace(_Para) Then
                            MessageBoxEx.Show(Me, "El nombre de uno de los correos no puede estar vacío", "Validación",
                                          MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Else
                            MessageBoxEx.Show(Me, _Para & vbCrLf & "No es una cuenta de correos valida", "Validación",
                                          MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        End If
                        TxtDescripcion.Focus()
                        Return
                    End If
                Next

            End If

        End If


        If String.IsNullOrEmpty(Trim(_Nueva_Descripcion)) Then

            If _Permitir_En_Blanco Then
                _Aceptado = True
            Else
                MessageBoxEx.Show(Me, "La descripción no puede estar vacía", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TxtDescripcion.Focus()
            End If

        ElseIf IsNumeric(_Nueva_Descripcion) AndAlso Val(_Nueva_Descripcion) = 0 Then

            If _Permitir_Valor_Cero Then
                _Aceptado = True
            Else
                MessageBoxEx.Show(Me, "No se permite valor cero", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Stop)
                TxtDescripcion.Focus()
            End If

        Else
            _Aceptado = True
        End If

        If _Aceptado Then

            If Not IsNothing(Chk) Then
                Chk.Checked = Chk_1.Checked
            End If

            Me.Close()

        End If

    End Sub



    Private Sub Frm_InpunBox_Bk_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyValue = Keys.Escape Then
            CerradoPorX = True
            Me.Close()
        End If
    End Sub

    Private Sub BtnCancelar_Click(sender As System.Object, e As System.EventArgs) Handles BtnCancelar.Click
        CerradoPorX = True
        Cancelado = True
        Me.Close()
    End Sub

    Private Sub Sb_Monedas(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs)
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If

        ' Si se pulsa la tecla Intro, pasar al siguiente
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            'If e.KeyChar = ChrW(Keys.Return) Then
            e.Handled = True
        ElseIf e.KeyChar = ","c Then
            ' si se pulsa la coma se convertirá en punto
            e.Handled = True
            SendKeys.Send(".")
        ElseIf e.KeyChar = "-"c Then
            e.Handled = True
            SendKeys.Send("")
        End If
    End Sub

    Private Sub Sb_Solo_Numeros_Enteros(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs)

        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumerosSinPuntosNiComas(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If

    End Sub

    Private Sub Btn_BuscarCarpeta_Click(sender As Object, e As EventArgs) Handles Btn_BuscarCarpeta.Click

        Dim _FolderBrowserDialog As New FolderBrowserDialog

        _FolderBrowserDialog.Reset()

        ' leyenda  
        _FolderBrowserDialog.Description = "Seleccionar una carpeta "
        ' Path " Mis documentos "  
        _FolderBrowserDialog.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

        'Habilita el botón " crear nueva carpeta "  
        _FolderBrowserDialog.ShowNewFolderButton = True

        Dim ret As DialogResult = _FolderBrowserDialog.ShowDialog

        If ret = Windows.Forms.DialogResult.OK Then

            Dim nFiles As ObjectModel.ReadOnlyCollection(Of String)
            Try
                nFiles = My.Computer.FileSystem.GetFiles(_FolderBrowserDialog.SelectedPath)
                TxtDescripcion.Text = _FolderBrowserDialog.SelectedPath
            Catch ex As Exception
                MessageBoxEx.Show(Me, ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try

        End If

    End Sub

    Private Sub Btn_Calendario_Click(sender As Object, e As EventArgs) Handles Btn_Calendario.Click

        Dim Fm As New Frm_Seleccionar_Fecha
        Fm.ExigeFechaMinima = ConFechaMinima
        Fm.FechaMinima = DateAdd(DateInterval.Day, -1, FechaDelServidor())
        Fm.FechaDisplay = FechaDelServidor()
        Fm.ShowDialog(Me)
        If Fm.Grabar Then
            TxtDescripcion.Text = Fm.FechaSeleccionada.ToShortDateString
        End If
        Fm.Dispose()

    End Sub

    Private Sub TxtDescripcion_TextChanged(sender As Object, e As EventArgs) Handles TxtDescripcion.TextChanged

        If NoPermitirEntradaDeTeclado AndAlso Not Chk_Teclear.Checked Then

            Dim largo As Long = TxtDescripcion.Text.Length

            If _Evaluando = False And largo >= 1 Then
                _TiempoInicial = Now
                _Evaluando = True
            Else
                If largo >= 1 Then 'evaluamos el tiempo
                    _TiempoFinal = Now
                    Dim segundos As Long = DateDiff(DateInterval.Second, _TiempoInicial, _TiempoFinal)
                    If segundos >= 1 Then
                        MessageBoxEx.Show(Me, "Entrada no permitida por teclado" & vbCrLf &
                                          "Si necesita digitar un código debe marcar la casilla <Ingresar código con el TECLADO> ",
                                          "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        TxtDescripcion.Text = ""
                        _Evaluando = False
                    End If
                End If
            End If

            If largo = 0 Then
                _Evaluando = False
            End If

        End If

    End Sub

    Private Sub Chk_Teclear_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Teclear.CheckedChanged

        If Chk_Teclear.Checked Then
            If Not Fx_Tiene_Permiso(Me, "Doc00051") Then
                Chk_Teclear.Checked = False
            End If
        End If

        TxtDescripcion.ShortcutsEnabled = Chk_Teclear.Checked

        TxtDescripcion.Text = ""
        TxtDescripcion.Focus()

    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            If Not Pro_Aceptado Then
                CerradoPorX = Not CerradoPorX
            End If
        End If
    End Sub

End Class
