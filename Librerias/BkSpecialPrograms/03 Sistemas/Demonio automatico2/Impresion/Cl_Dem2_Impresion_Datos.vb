Imports System.Data.SqlClient

''' <summary>
''' Consultas de la tarea Impresión: cola, avance de cada documento y retenidos.
''' La cola es la misma del Demonio actual (Zw_Demonio_Doc_Emitidos_Cola_Impresion).
''' </summary>
Public Class Cl_Dem2_Impresion_Datos

    Public Const Tarea As String = "Impresion"

    ' Nombres con los que BakApp_Demonio guarda sus opciones de impresión
    Public Const DemonioActual_Activo As String = "Chk_ColaImpDoc"
    Public Const DemonioActual_ImprimirTodo As String = "Chk_ColaImpImprmirTodoNodejarCola"
    Public Const DemonioActual_Programacion As String = "ColaImpDoc"

    Private Const Cola As String = "{BK}Zw_Demonio_Doc_Emitidos_Cola_Impresion"

    Private ReadOnly _Equipo As String

    Public Sub New(_NombreEquipo As String)
        _Equipo = _NombreEquipo
    End Sub

#Region "LLENAR LA COLA"

    ''' <summary>Elimina de la cola los documentos ya impresos de días anteriores.</summary>
    Public Sub Sb_Limpiar_Impresos()

        Cl_Dem2_Sql.Fx_Ejecutar("Delete From " & Cola & " Where NombreEquipo = @Equipo And Impreso = 1 And Fecha < CONVERT(date,GETDATE())",
                                "@Equipo", _Equipo)

    End Sub

    ''' <summary>Elimina el historial propio con más de 30 días.</summary>
    Public Sub Sb_Limpiar_Historial()

        Cl_Dem2_Sql.Fx_Ejecutar(
            "Delete From {BK}Zw_Demonio2_Impresion Where NombreEquipo = @Equipo And Estado = 'IMPRESO' And Fecha < DATEADD(DAY,-30,GETDATE());" & vbCrLf &
            "Delete From {BK}Zw_Demonio2_Retenidos Where NombreEquipo = @Equipo And Estado In ('I','D') And FechaRetencion < DATEADD(DAY,-30,GETDATE());",
            "@Equipo", _Equipo)

    End Sub

    ''' <summary>Agrega a la cola los documentos de hoy que corresponde imprimir en este equipo.</summary>
    Public Function Fx_Agregar_Documentos_De_Hoy() As Integer

        Dim _Agregados As Integer = 0

        Dim _Tbl As DataTable = Cl_Dem2_Sql.Fx_Tabla(
            "Select * From {BK}Zw_Demonio_Cof_Estacion With (Nolock) Where NombreEquipo = @Equipo And Traer_Doc_Auto_Imprimir = 1", "@Equipo", _Equipo)

        For Each _Fila As DataRow In _Tbl.Rows

            Dim _Funcionarios As DataTable = Cl_Dem2_Sql.Fx_Tabla(
                "Select Distinct Codigo From {BK}Zw_Demonio_Filtros_X_Estacion With (Nolock) Where IdPadre = @Id And Impresora <> '' And Picking = 0",
                "@Id", CInt(_Fila.Item("Id")))

            If _Funcionarios.Rows.Count = 0 Then Continue For

            Dim _Tido As String = _Fila.Item("TipoDoc").ToString().Trim()
            Dim _Tipo As String = "D"

            ' Solo boletas y facturas pueden ser vales (V), definitivos (D) o ambos (A)
            If _Tido = "BLV" OrElse _Tido = "FCV" Then _Tipo = _Fila.Item("Tipo_Definitivo_Vale").ToString().Trim()

            If _Tipo = "D" OrElse _Tipo = "A" Then _Agregados += Fx_Agregar(_Fila, _Tido, _Funcionarios, 0)
            If _Tipo = "V" OrElse _Tipo = "A" Then _Agregados += Fx_Agregar(_Fila, _Tido, _Funcionarios, 1)

        Next

        Return _Agregados

    End Function

    Private Function Fx_Agregar(_Fila As DataRow, _Tido As String, _Funcionarios As DataTable, _Nudonodefi As Integer) As Integer

        Dim _Prm As New List(Of Object) From {
            "@Equipo", _Equipo,
            "@Tido", _Tido,
            "@Formato", _Fila.Item("NombreFormato").ToString().Trim(),
            "@Nudonodefi", _Nudonodefi
        }

        Dim _Codigos As New List(Of String)

        For Each _Fun As DataRow In _Funcionarios.Rows
            Dim _Nombre As String = "@F" & _Codigos.Count
            _Codigos.Add(_Nombre)
            _Prm.Add(_Nombre)
            _Prm.Add(_Fun.Item("Codigo").ToString().Trim())
        Next

        Dim _Filtro_Sucursal As String = String.Empty

        If CBool(_Fila.Item("Imp_Suc_Modal")) Then
            _Filtro_Sucursal = " And E.SUDO = @Sucursal"
            _Prm.Add("@Sucursal")
            _Prm.Add(Mod_Sucursal)
        End If

        ' READPAST: un documento que Random todavía está grabando se salta y se toma en la vuelta siguiente
        Dim _Consulta As String =
            "Declare @Hoy datetime = CONVERT(date,GETDATE());" & vbCrLf &
            "Insert Into " & Cola & " (NombreEquipo,Idmaeedo,Tido,Nudo,Funcionario,Fecha,NombreFormato,Nudonodefi,Picking,Insertado_Desde_Diablito)" & vbCrLf &
            "Select @Equipo,E.IDMAEEDO,E.TIDO,E.NUDO,E.KOFUDO,@Hoy,@Formato,@Nudonodefi,0,1" & vbCrLf &
            "From MAEEDO E With (Readpast)" & vbCrLf &
            "Where E.TIDO = @Tido And E.FEEMDO >= @Hoy And E.FEEMDO < DATEADD(DAY,1,@Hoy) And E.NUDONODEFI = @Nudonodefi" & vbCrLf &
            "And E.KOFUDO In (" & String.Join(",", _Codigos) & ")" & _Filtro_Sucursal & vbCrLf &
            "And Not Exists (Select 1 From " & Cola & " C Where C.NombreEquipo = @Equipo And C.Idmaeedo = CONVERT(nchar(10),E.IDMAEEDO)" & vbCrLf &
            "And C.Nudonodefi = @Nudonodefi And C.Picking = 0)"

        Try

            Return Math.Max(0, Cl_Dem2_Sql.Fx_Ejecutar(_Consulta, _Prm.ToArray()))

        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601

            ' BakApp agregó el mismo documento en este instante: en la próxima vuelta ya no se repite
            Return 0

        End Try

    End Function

#End Region

#Region "DOCUMENTOS POR IMPRIMIR"

    ''' <summary>Documentos de hoy sin revisar, que no están retenidos ni en espera de reintento.</summary>
    Public Function Fx_Nuevos() As DataTable

        Return Cl_Dem2_Sql.Fx_Tabla(
            "Select C.* From " & Cola & " C" & vbCrLf &
            "Where C.NombreEquipo = @Equipo And C.Revizado_Demonio = 0 And C.Picking = 0" & vbCrLf &
            "And C.Fecha >= CONVERT(date,GETDATE()) And C.Fecha < DATEADD(DAY,1,CONVERT(date,GETDATE()))" & vbCrLf &
            "And Not Exists (Select 1 From {BK}Zw_Demonio2_Impresion I Where I.Id_Cola = C.Id)" & vbCrLf &
            "And Not Exists (Select 1 From {BK}Zw_Demonio2_Retenidos R Where R.Id_Cola = C.Id)" & vbCrLf &
            "Order By C.Id", "@Equipo", _Equipo)

    End Function

    ''' <summary>Documentos a los que ya les toca un nuevo intento.</summary>
    Public Function Fx_Para_Reintentar() As DataTable

        Return Cl_Dem2_Sql.Fx_Tabla(
            "Select C.* From " & Cola & " C Inner Join {BK}Zw_Demonio2_Impresion I On I.Id_Cola = C.Id" & vbCrLf &
            "Where I.NombreEquipo = @Equipo And I.Estado = 'REINTENTO' And I.ProximoIntento <= GETDATE() Order By C.Id", "@Equipo", _Equipo)

    End Function

    ''' <summary>Retenidos que una persona autorizó a imprimir.</summary>
    Public Function Fx_Autorizados() As DataTable

        ' Si el documento ya no está en la cola no hay nada que imprimir
        Cl_Dem2_Sql.Fx_Ejecutar(
            "Update R Set Estado = 'D',Motivo = 'El documento ya no está en la cola de impresión'" & vbCrLf &
            "From {BK}Zw_Demonio2_Retenidos R Where R.NombreEquipo = @Equipo And R.Estado = 'A'" & vbCrLf &
            "And Not Exists (Select 1 From " & Cola & " C Where C.Id = R.Id_Cola)", "@Equipo", _Equipo)

        Return Cl_Dem2_Sql.Fx_Tabla(
            "Select C.* From " & Cola & " C Inner Join {BK}Zw_Demonio2_Retenidos R On R.Id_Cola = C.Id" & vbCrLf &
            "Where R.NombreEquipo = @Equipo And R.Estado = 'A' Order By C.Id", "@Equipo", _Equipo)

    End Function

    ''' <summary>
    ''' Impresora, formato, copias y voucher de un documento. Lo que no trae la cola se toma de la configuración del funcionario.
    ''' </summary>
    Public Sub Sb_Completar(_Doc As Cl_Dem2_Documento)

        Dim _Estacion As DataRow = Cl_Dem2_Sql.Fx_Fila(
            "Select Top 1 * From {BK}Zw_Demonio_Cof_Estacion With (Nolock) Where NombreEquipo = @Equipo And TipoDoc = @Tido", "@Equipo", _Equipo, "@Tido", _Doc.Tido)

        If _Estacion Is Nothing Then Return

        Dim _Tbl As DataTable = Cl_Dem2_Sql.Fx_Tabla(
            "Select * From {BK}Zw_Demonio_Filtros_X_Estacion With (Nolock)" & vbCrLf &
            "Where IdPadre = @Id And TipoDoc = @Tido And Codigo = @Funcionario And Picking = 0 And Impresora <> '' Order By Id",
            "@Id", CInt(_Estacion.Item("Id")), "@Tido", _Doc.Tido, "@Funcionario", _Doc.Funcionario)

        For Each _Filtro As DataRow In _Tbl.Rows

            If _Doc.Vale_Transitorio.HasValue AndAlso
               Cl_Dem2_Sql.Fx_Campo(_Filtro, "Vale_Transitorio", False) <> _Doc.Vale_Transitorio.Value Then Continue For

            If _Doc.Impresora = "" Then _Doc.Impresora = _Filtro.Item("Impresora").ToString().Trim()

            If _Doc.NombreFormato = "" Then
                _Doc.NombreFormato = _Filtro.Item("NombreFormato").ToString().Trim()
                _Doc.Copias = CInt(_Filtro.Item("Nro_Copias_Impresion"))
                _Doc.Voucher = Cl_Dem2_Sql.Fx_Campo(_Estacion, "Imprimir_Voucher_TJV", False)
                _Doc.VoucherOriginal = Cl_Dem2_Documento.Fx_Voucher_Original(_Estacion)
            End If

            Return

        Next

    End Sub

#End Region

#Region "AVANCE DE CADA DOCUMENTO"

    ''' <summary>Se marca ANTES de imprimir: si el programa se corta, se sabe qué documento quedó en duda.</summary>
    Public Sub Sb_Marcar_Imprimiendo(_Id As Integer)

        Cl_Dem2_Sql.Sb_Ejecutar_Transaccion(
            "Update {BK}Zw_Demonio2_Impresion Set Estado = 'IMPRIMIENDO',Intentos = Intentos + 1,ProximoIntento = Null,Fecha = GETDATE() Where Id_Cola = @Id;" & vbCrLf &
            "If @@ROWCOUNT = 0 Insert Into {BK}Zw_Demonio2_Impresion (Id_Cola,NombreEquipo,Estado,Intentos) Values (@Id,@Equipo,'IMPRIMIENDO',1);",
            "@Id", _Id, "@Equipo", _Equipo)

    End Sub

    Public Sub Sb_Marcar_Impreso(_Id As Integer, _Observacion As String)

        Cl_Dem2_Sql.Sb_Ejecutar_Transaccion(
            "Update " & Cola & " Set Revizado_Demonio = 1,Impreso = 1,Error_Al_Imprimir = 0,Log_Error = @Log Where Id = @Id;" & vbCrLf &
            "Update {BK}Zw_Demonio2_Impresion Set Estado = 'IMPRESO',Fecha = GETDATE() Where Id_Cola = @Id;" & vbCrLf &
            "Update {BK}Zw_Demonio2_Retenidos Set Estado = 'I' Where Id_Cola = @Id;",
            "@Id", _Id, "@Log", Cl_Dem2_Sql.Fx_Recortar(_Observacion, 500))

    End Sub

    Public Function Fx_Intentos(_Id As Integer) As Integer
        Return Cl_Dem2_Sql.Fx_Campo(Cl_Dem2_Sql.Fx_Fila("Select Intentos From {BK}Zw_Demonio2_Impresion Where Id_Cola = @Id", "@Id", _Id), "Intentos", 0)
    End Function

    ''' <summary>Deja el documento para otro intento. Solo cuando es seguro que nada salió por la impresora.</summary>
    Public Sub Sb_Programar_Reintento(_Id As Integer, _Minutos As Integer, _Motivo As String)

        Cl_Dem2_Sql.Sb_Ejecutar_Transaccion(
            "Update {BK}Zw_Demonio2_Impresion Set Estado = 'REINTENTO',ProximoIntento = DATEADD(MINUTE,@Minutos,GETDATE()),Fecha = GETDATE() Where Id_Cola = @Id;" & vbCrLf &
            "Update {BK}Zw_Demonio2_Retenidos Set Estado = 'I' Where Id_Cola = @Id And Estado = 'A';" & vbCrLf &
            "Update " & Cola & " Set Log_Error = @Log Where Id = @Id;",
            "@Id", _Id, "@Minutos", Math.Max(1, _Minutos), "@Log", Cl_Dem2_Sql.Fx_Recortar(_Motivo, 500))

    End Sub

#End Region

#Region "RETENIDOS"

    ''' <summary>Retiene los documentos nuevos indicados. En la cola siguen como pendientes.</summary>
    Public Sub Sb_Retener_Cola(_Tbl As DataTable, _Motivo As String)

        Dim _Hasta As Integer = 0

        For Each _Fila As DataRow In _Tbl.Rows
            _Hasta = Math.Max(_Hasta, CInt(_Fila.Item("Id")))
        Next

        ' Una sola instrucción: se retiene el grupo completo o ninguno
        Cl_Dem2_Sql.Fx_Ejecutar(
            "Insert Into {BK}Zw_Demonio2_Retenidos (Id_Cola,NombreEquipo,Tido,Nudo,Idmaeedo,Tipo,Motivo,Estado)" & vbCrLf &
            "Select C.Id,C.NombreEquipo,C.Tido,C.Nudo,RTRIM(C.Idmaeedo),'COLA',@Motivo,'R' From " & Cola & " C" & vbCrLf &
            "Where C.NombreEquipo = @Equipo And C.Revizado_Demonio = 0 And C.Picking = 0 And C.Id <= @Hasta" & vbCrLf &
            "And C.Fecha >= CONVERT(date,GETDATE())" & vbCrLf &
            "And Not Exists (Select 1 From {BK}Zw_Demonio2_Impresion I Where I.Id_Cola = C.Id)" & vbCrLf &
            "And Not Exists (Select 1 From {BK}Zw_Demonio2_Retenidos R Where R.Id_Cola = C.Id)",
            "@Equipo", _Equipo, "@Hasta", _Hasta, "@Motivo", _Motivo)

    End Sub

    ''' <summary>Retiene un documento con error. En la cola queda igual que en el Demonio actual: revisado y con error.</summary>
    Public Sub Sb_Retener(_Id As Integer, _Tipo As String, _Motivo As String)

        Cl_Dem2_Sql.Sb_Ejecutar_Transaccion(
            "Update {BK}Zw_Demonio2_Retenidos Set Estado = 'R',Tipo = @Tipo,Motivo = @Motivo,FechaRetencion = GETDATE(),FechaDecision = Null Where Id_Cola = @Id;" & vbCrLf &
            "If @@ROWCOUNT = 0 Insert Into {BK}Zw_Demonio2_Retenidos (Id_Cola,NombreEquipo,Tido,Nudo,Idmaeedo,Tipo,Motivo,Estado)" & vbCrLf &
            "Select Id,NombreEquipo,Tido,Nudo,RTRIM(Idmaeedo),@Tipo,@Motivo,'R' From " & Cola & " Where Id = @Id;" & vbCrLf &
            "Update {BK}Zw_Demonio2_Impresion Set Estado = 'RETENIDO',Fecha = GETDATE() Where Id_Cola = @Id;" & vbCrLf &
            "Update " & Cola & " Set Revizado_Demonio = 1,Impreso = 0,Error_Al_Imprimir = 1,Log_Error = @Motivo Where Id = @Id;",
            "@Id", _Id, "@Tipo", _Tipo, "@Motivo", Cl_Dem2_Sql.Fx_Recortar(_Motivo, 500))

    End Sub

    ''' <summary>
    ''' Documentos que quedaron a medio imprimir porque el programa o la conexión se cortaron.
    ''' No se sabe si salieron, así que los decide una persona. Devuelve cuántos había.
    ''' </summary>
    Public Function Fx_Retener_Interrumpidos() As Integer

        Dim _Tbl As DataTable = Cl_Dem2_Sql.Fx_Tabla(
            "Select Id_Cola From {BK}Zw_Demonio2_Impresion Where NombreEquipo = @Equipo And Estado = 'IMPRIMIENDO'", "@Equipo", _Equipo)

        For Each _Fila As DataRow In _Tbl.Rows
            Sb_Retener(CInt(_Fila.Item("Id_Cola")), "DUDOSO", "La impresión se interrumpió. Revise si el documento salió antes de imprimirlo otra vez.")
        Next

        Return _Tbl.Rows.Count

    End Function

    Public Function Fx_Cantidad_Retenidos() As Integer
        Return CInt(Cl_Dem2_Sql.Fx_Fila("Select COUNT(*) As Cantidad From {BK}Zw_Demonio2_Retenidos Where NombreEquipo = @Equipo And Estado = 'R'", "@Equipo", _Equipo).Item("Cantidad"))
    End Function

    ''' <summary>Retenidos sin decisión, sin importar de qué día sean.</summary>
    Public Function Fx_Retenidos() As DataTable

        Return Cl_Dem2_Sql.Fx_Tabla(
            "Select CAST(0 As bit) As Marcar,Id_Cola,Tido,Nudo,Motivo,FechaRetencion From {BK}Zw_Demonio2_Retenidos" & vbCrLf &
            "Where NombreEquipo = @Equipo And Estado = 'R' Order By Id_Cola", "@Equipo", _Equipo)

    End Function

    ''' <summary>Registra lo que decidió la persona. Devuelve False si otra persona ya había decidido.</summary>
    Public Function Fx_Decidir(_Id As Integer, _Imprimir As Boolean) As Boolean

        If _Imprimir Then

            Return Cl_Dem2_Sql.Fx_Ejecutar(
                "Update {BK}Zw_Demonio2_Retenidos Set Estado = 'A',FechaDecision = GETDATE(),UsuarioDecision = @Usuario Where Id_Cola = @Id And Estado = 'R'",
                "@Id", _Id, "@Usuario", Cl_Dem2_Arranque.Usuario) = 1

        End If

        Dim _Row As DataRow = Cl_Dem2_Sql.Fx_Fila(
            "Set Xact_Abort On; Begin Tran;" & vbCrLf &
            "Update {BK}Zw_Demonio2_Retenidos Set Estado = 'D',FechaDecision = GETDATE(),UsuarioDecision = @Usuario Where Id_Cola = @Id And Estado = 'R';" & vbCrLf &
            "Declare @N int = @@ROWCOUNT;" & vbCrLf &
            "If @N = 1 Update " & Cola & " Set Revizado_Demonio = 1,Impreso = 0,Error_Al_Imprimir = 0,Log_Error = 'No se imprime, descartado por ' + @Usuario Where Id = @Id;" & vbCrLf &
            "Commit Tran; Select @N As N",
            "@Id", _Id, "@Usuario", Cl_Dem2_Arranque.Usuario)

        Return CInt(_Row.Item("N")) = 1

    End Function

#End Region

#Region "FIRMA ELECTRONICA"

    ''' <summary>Quita la marca de firma antes de firmar, para que un corte no provoque firmar dos veces.</summary>
    Public Sub Sb_Firma_Iniciar(_Id As Integer)
        Cl_Dem2_Sql.Fx_Ejecutar("Update " & Cola & " Set FirmarDTE = 0,Log_Firma = 'Firmando' Where Id = @Id", "@Id", _Id)
    End Sub

    Public Sub Sb_Firma_Terminar(_Id As Integer, _Id_Dte As Integer, _Texto As String)
        Cl_Dem2_Sql.Fx_Ejecutar("Update " & Cola & " Set Log_Firma = @Log,Id_Dte = @Dte Where Id = @Id",
                                "@Id", _Id, "@Dte", _Id_Dte, "@Log", Cl_Dem2_Sql.Fx_Recortar(_Texto, 500))
    End Sub

#End Region

End Class
