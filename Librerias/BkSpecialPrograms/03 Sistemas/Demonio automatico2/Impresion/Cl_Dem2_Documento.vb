''' <summary>Un documento de la cola de impresión.</summary>
Public Class Cl_Dem2_Documento

    Public Property Id As Integer
    Public Property Idmaeedo As Integer
    Public Property Tido As String
    Public Property Nudo As String
    Public Property Funcionario As String
    Public Property NombreFormato As String
    Public Property Impresora As String
    Public Property Copias As Integer
    Public Property Voucher As Boolean
    Public Property VoucherOriginal As Boolean
    Public Property Vale_Transitorio As Boolean?
    Public Property FirmarDTE As Boolean
    Public Property AmbienteCertificacion As Boolean

    Public Sub New(_Fila As DataRow)

        Id = CInt(_Fila.Item("Id"))
        Tido = _Fila.Item("Tido").ToString().Trim()
        Nudo = _Fila.Item("Nudo").ToString().Trim()
        Funcionario = _Fila.Item("Funcionario").ToString().Trim()
        NombreFormato = _Fila.Item("NombreFormato").ToString().Trim()

        Dim _Idmaeedo As Integer
        Integer.TryParse(_Fila.Item("Idmaeedo").ToString().Trim(), _Idmaeedo)
        Idmaeedo = _Idmaeedo

        ' Estos campos se agregaron con el tiempo y pueden faltar en bases antiguas
        Impresora = Cl_Dem2_Sql.Fx_Campo(_Fila, "Impresora", "").Trim()
        Copias = Cl_Dem2_Sql.Fx_Campo(_Fila, "Nro_Copias_Impresion", 0)
        Voucher = Cl_Dem2_Sql.Fx_Campo(_Fila, "Imprimir_Voucher_TJV", False)
        VoucherOriginal = Fx_Voucher_Original(_Fila)
        FirmarDTE = Cl_Dem2_Sql.Fx_Campo(_Fila, "FirmarDTE", False)
        AmbienteCertificacion = Cl_Dem2_Sql.Fx_Campo(_Fila, "AmbienteCertificacion", False)

        If _Fila.Table.Columns.Contains("Vale_Transitorio") Then Vale_Transitorio = Cl_Dem2_Sql.Fx_Campo(_Fila, "Vale_Transitorio", False)

    End Sub

    ' La columna tiene dos nombres según la versión de la base de datos
    Public Shared Function Fx_Voucher_Original(_Fila As DataRow) As Boolean
        Return Cl_Dem2_Sql.Fx_Campo(_Fila, "Imprimir_Voucher_TJV_Original_Transbak", False) OrElse
               Cl_Dem2_Sql.Fx_Campo(_Fila, "Imprimir_Voucher_TJV_Original", False)
    End Function

    Public Overrides Function ToString() As String
        Return Tido & "-" & Nudo
    End Function

End Class
