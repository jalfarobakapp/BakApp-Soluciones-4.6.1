Imports DevComponents.DotNetBar

''' <summary>Documentos retenidos: una persona decide si se imprimen o se descartan.</summary>
Public Class Frm_Dem2_Retenidos
    Implements I_Dem2_Tema

    Private ReadOnly _Datos As Cl_Dem2_Impresion_Datos

    Public Sub New(_Datos As Cl_Dem2_Impresion_Datos)

        InitializeComponent()

        Me._Datos = _Datos

        Sb_Aplicar_Tema()

        Grilla.Columns.Add(New DataGridViewCheckBoxColumn With {.Name = "Marcar", .DataPropertyName = "Marcar", .HeaderText = "", .Width = 30})
        Grilla.Columns.Add(Fx_Dem2_Columna("Tido", "Tipo", 45))
        Grilla.Columns.Add(Fx_Dem2_Columna("Nudo", "Número", 85))
        Grilla.Columns.Add(Fx_Dem2_Columna("FechaRetencion", "Retenido", 115))
        Grilla.Columns.Add(Fx_Dem2_Columna("Motivo", "Motivo", 300, True))
        Grilla.Columns("FechaRetencion").DefaultCellStyle.Format = "dd-MM-yyyy HH:mm"

    End Sub

    Public Sub Sb_Aplicar_Tema() Implements I_Dem2_Tema.Sb_Aplicar_Tema
        Sb_Dem2_Formato_Grilla(Grilla, 22, 8.25!, ScrollBars.Both)
        Sb_Color_Botones_Barra(Bar1)
    End Sub

    Private Sub Frm_Dem2_Retenidos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Sb_Actualizar()
    End Sub

    Public Sub Sb_Actualizar()

        Try

            Dim _Marcados As New HashSet(Of Integer)(Fx_Marcados())
            Dim _Tbl As DataTable = _Datos.Fx_Retenidos()

            _Tbl.Columns("Marcar").ReadOnly = False

            For Each _Fila As DataRow In _Tbl.Rows
                _Fila.Item("Marcar") = _Marcados.Contains(CInt(_Fila.Item("Id_Cola")))
            Next

            Grilla.DataSource = _Tbl
            Grupo_Retenidos.Text = "Retenidos: " & _Tbl.Rows.Count

            Btn_Imprimir.Enabled = _Tbl.Rows.Count > 0
            Btn_Descartar.Enabled = _Tbl.Rows.Count > 0
            Btn_Marcar.Enabled = _Tbl.Rows.Count > 0

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

    End Sub

    Private Function Fx_Marcados() As List(Of Integer)

        Grilla.EndEdit()

        Dim _Lista As New List(Of Integer)
        Dim _Tbl As DataTable = TryCast(Grilla.DataSource, DataTable)

        If _Tbl Is Nothing Then Return _Lista

        BindingContext(_Tbl).EndCurrentEdit()

        For Each _Fila As DataRow In _Tbl.Rows
            If CBool(_Fila.Item("Marcar")) Then _Lista.Add(CInt(_Fila.Item("Id_Cola")))
        Next

        Return _Lista

    End Function

    Private Sub Btn_Marcar_Click(sender As Object, e As EventArgs) Handles Btn_Marcar.Click

        Dim _Tbl As DataTable = TryCast(Grilla.DataSource, DataTable)
        If _Tbl Is Nothing Then Return

        ' Si ya están todos marcados, los desmarca
        Dim _Marcar As Boolean = Fx_Marcados().Count < _Tbl.Rows.Count

        For Each _Fila As DataRow In _Tbl.Rows
            _Fila.Item("Marcar") = _Marcar
        Next

    End Sub

    Private Sub Btn_Imprimir_Click(sender As Object, e As EventArgs) Handles Btn_Imprimir.Click
        Sb_Decidir(True)
    End Sub

    Private Sub Btn_Descartar_Click(sender As Object, e As EventArgs) Handles Btn_Descartar.Click
        Sb_Decidir(False)
    End Sub

    Private Sub Sb_Decidir(_Imprimir As Boolean)

        Dim _Lista As List(Of Integer) = Fx_Marcados()

        If _Lista.Count = 0 Then
            MessageBoxEx.Show(Me, "Marque por lo menos un documento", "Documentos retenidos", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If Not _Imprimir AndAlso
           MessageBoxEx.Show(Me, "¿Descartar " & _Lista.Count & " documento(s)? No se imprimirán automáticamente.", "Descartar",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try

            Dim _Cantidad As Integer = 0

            For Each _Id As Integer In _Lista
                If _Datos.Fx_Decidir(_Id, _Imprimir) Then _Cantidad += 1
            Next

            If _Cantidad > 0 Then
                Cl_Dem2_Registro.Sb_Info(Cl_Dem2_Impresion_Datos.Tarea,
                                         _Cantidad & " documento(s) retenido(s) " & If(_Imprimir, "autorizado(s) para imprimir", "descartado(s)") & " por " & Cl_Dem2_Arranque.Usuario)
            End If

        Catch ex As Exception
            Sb_Dem2_Mostrar_Error(Me, ex)
        End Try

        Sb_Actualizar()

    End Sub

    Private Sub Btn_Actualizar_Click(sender As Object, e As EventArgs) Handles Btn_Actualizar.Click
        Sb_Actualizar()
    End Sub

    Private Sub Grilla_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles Grilla.DataError
        e.ThrowException = False
    End Sub

End Class
