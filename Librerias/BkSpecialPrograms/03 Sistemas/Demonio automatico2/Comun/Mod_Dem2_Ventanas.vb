Imports DevComponents.DotNetBar

''' <summary>Funciones comunes de las ventanas del Demonio 2.</summary>
Public Module Mod_Dem2_Ventanas

    ''' <summary>Pide el mismo permiso que BakApp_Demonio para configurar o cerrar. Devuelve el usuario, o vacío si no autorizó.</summary>
    Public Function Fx_Dem2_Pedir_Permiso(_Formulario As Form) As String

        Using Fm As New Frm_ValidarPermiso(Frm_ValidarPermiso.Tipo_Accion.Validar_Permiso, "Pick0011", True, False)

            Fm.Pro_Cerrar_Automaticamente = True
            Fm.ShowDialog(_Formulario)

            If Not Fm.Pro_Permiso_Aceptado OrElse Fm.Pro_RowUsuario Is Nothing Then Return String.Empty
            Return Fm.Pro_RowUsuario.Item("KOFU").ToString().Trim()

        End Using

    End Function

    Public Sub Sb_Dem2_Mostrar_Error(_Formulario As Form, _Ex As Exception)
        MessageBoxEx.Show(_Formulario, _Ex.Message, "Demonio 2", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    End Sub

    Public Function Fx_Dem2_Columna(_Nombre As String, _Titulo As String, _Ancho As Integer, Optional _Rellenar As Boolean = False) As DataGridViewTextBoxColumn

        Dim _Col As New DataGridViewTextBoxColumn With {
            .Name = _Nombre,
            .DataPropertyName = _Nombre,
            .HeaderText = _Titulo,
            .Width = _Ancho,
            .ReadOnly = True,
            .SortMode = DataGridViewColumnSortMode.NotSortable
        }

        If _Rellenar Then _Col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        Return _Col

    End Function

    ''' <summary>Formato de grillas de BakApp. Se puede repetir al cambiar de tema, también de oscuro a claro.</summary>
    Public Sub Sb_Dem2_Formato_Grilla(_Grilla As DataGridView, _Alto As Integer, _Tamano As Single, _Barras As ScrollBars)

        If Not Cl_Dem2_Tema.Oscuro Then

            _Grilla.DefaultCellStyle.BackColor = Color.White

            For Each _Estilo As DataGridViewCellStyle In {_Grilla.DefaultCellStyle, _Grilla.RowsDefaultCellStyle,
                                                         _Grilla.AlternatingRowsDefaultCellStyle, _Grilla.ColumnHeadersDefaultCellStyle}
                _Estilo.ForeColor = Color.Black
                _Estilo.SelectionForeColor = Color.Black
            Next

        End If

        Sb_Formato_Generico_Grilla(_Grilla, _Alto, New Font("Segoe UI", _Tamano), Color.White, _Barras, False, True, False)

    End Sub

    Public Sub Sb_Dem2_Formato_Sucesos(_Grilla As DataGridView)
        Sb_Dem2_Formato_Grilla(_Grilla, 20, 8.25!, ScrollBars.Both)
    End Sub

    ''' <summary>Columnas de la lista de sucesos, iguales en el panel y en cada programa.</summary>
    Public Sub Sb_Dem2_Preparar_Sucesos(_Grilla As DataGridView)

        Sb_Dem2_Formato_Sucesos(_Grilla)

        Dim _Fecha As DataGridViewTextBoxColumn = Fx_Dem2_Columna("Fecha", "Fecha", 125)
        _Fecha.DefaultCellStyle.Format = "dd-MM-yyyy HH:mm:ss"

        _Grilla.Columns.Add(_Fecha)
        _Grilla.Columns.Add(Fx_Dem2_Columna("Nivel", "Nivel", 60))
        _Grilla.Columns.Add(Fx_Dem2_Columna("Texto", "Suceso", 300, True))

        AddHandler _Grilla.CellFormatting,
            Sub(sender As Object, e As DataGridViewCellFormattingEventArgs)
                If e.RowIndex < 0 OrElse _Grilla.Columns(e.ColumnIndex).Name <> "Nivel" Then Return
                Select Case If(e.Value, "").ToString()
                    Case "ERROR" : e.CellStyle.ForeColor = Rojo
                    Case "AVISO" : e.CellStyle.ForeColor = Color.DarkOrange
                End Select
            End Sub

    End Sub

End Module
