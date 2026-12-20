Imports System.Globalization
Imports System.IO
Imports DevComponents.DotNetBar

Public Class Frm_Recalculo_PPPxProd

    Dim _Sql As New Class_SQL(Cadena_ConexionSQL_Server)
    Dim Consulta_sql As String

    Dim _Row_Producto As DataRow
    Dim _FechaTope As DateTime
    Dim _Recalculado As Boolean
    Dim _NewPPP As Double

    Dim Cl_Pm As New Cl_PPPPr

    Dim _Dv As New DataView

    Private _ProductosTodos As Boolean
    Private _Tbl_Productos As DataTable
    Private _ProcesoCanceladoPorUsuario As Boolean

    Private _EsEjecucionAutomatica As Boolean = False
    Private _RutaLogAutomatico As String '= IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogsPPP")
    Private _NombreArchivoLog As String = String.Format("LogPPP_{0:yyyyMMdd_HHmmss}.txt", Now)
    Public Property EjecutarProcesoTodosLosProductos As Boolean
    Public Property ModoPruebas As Boolean = False
    Public Property MensajeFinal As String = String.Empty
    Public Property Empresa As String
    Public Property MovDiaAnterior As Boolean = False

    Private _CodigosProductosAProcesar As List(Of String)
    Private _SeIndicaronProductosAProcesar As Boolean

    Public Property ProductosAProcesar As DataTable
        Set(value As DataTable)
            _SeIndicaronProductosAProcesar = True
            _Tbl_Productos = Nothing

            If value Is Nothing OrElse value.Rows.Count = 0 Then
                Return
            End If

            If Not value.Columns.Contains("Codigo") Then
                Throw New ArgumentException("La tabla debe incluir una columna llamada Codigo.")
            End If

            Dim _TablaProductos As New DataTable()
            _TablaProductos.Columns.Add("Chk", GetType(Boolean))
            _TablaProductos.Columns.Add("Codigo", GetType(String))

            Dim _CodigosAgregados As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            For Each _Fila As DataRow In value.Rows
                Dim _Codigo As String = Convert.ToString(_Fila("Codigo")).Trim()

                If Not String.IsNullOrWhiteSpace(_Codigo) AndAlso _CodigosAgregados.Add(_Codigo) Then
                    _TablaProductos.Rows.Add(True, _Codigo)
                End If
            Next

            If _TablaProductos.Rows.Count > 0 Then
                _Tbl_Productos = _TablaProductos
            End If
        End Set
        Get
            Return _Tbl_Productos
        End Get
    End Property

    Public Sub New()

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        Empresa = Mod_Empresa
        _RutaLogAutomatico = AppPath() & "\Data\" & RutEmpresa & "\Tmp\LogsPPP"

        If Not Directory.Exists(_RutaLogAutomatico) Then
            System.IO.Directory.CreateDirectory(_RutaLogAutomatico)
        End If

        ' Eliminar archivos log con más de una semana de antigüedad
        Try
            Dim archivosLog = Directory.GetFiles(_RutaLogAutomatico, "LogPPP_*.txt")
            For Each archivo In archivosLog
                Dim fechaModificacion As DateTime = File.GetLastWriteTime(archivo).Date
                If fechaModificacion < DateTime.Now.Date.AddDays(-7) Then
                    File.Delete(archivo)
                End If
            Next
        Catch ex As Exception
            ' Si falla la eliminación, no hacer nada
        End Try

        Dim _Fecha = "31/12/2021"
        Dim _FechaTope As DateTime = DateTime.ParseExact(_Fecha, "dd/MM/yyyy", Globalization.CultureInfo.CurrentCulture, DateTimeStyles.None)

        _FechaTope = _Global_Row_Configp.Item("FECHINIPPP")

        'Consulta_sql = "Select * From MAEPR Where KOPR = '" & _Codigo & "'"
        '_Row_Producto = _Sql.Fx_Get_DataRow(Consulta_sql)

        'Txt_Producto.Text = _Row_Producto.Item("KOPR").ToString.Trim & " - " & _Row_Producto.Item("NOKOPR").ToString.Trim
        Dtp_FechaTope.Value = _FechaTope
        Btn_Cancelar.Visible = False

        Sb_Formato_Generico_Grilla(Grilla, 18, New Font("Tahoma", 8), Color.White, ScrollBars.Both, True, True, False)
        Sb_Color_Botones_Barra(Bar1)

    End Sub

    Private Sub Frm_Recalculo_PPPxProd_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If EjecutarProcesoTodosLosProductos Then
            _ProductosTodos = True
        End If

        _EsEjecucionAutomatica = EjecutarProcesoTodosLosProductos OrElse
                                 _SeIndicaronProductosAProcesar

        Chk_ModoPruebas.Checked = ModoPruebas

        AddHandler Grilla.RowPostPaint, AddressOf Sb_Grilla_Detalle_RowPostPaint

        If _EsEjecucionAutomatica Then

            If MovDiaAnterior Then

                Dim _Fecha_Movimientos As Date = FechaDelServidor.AddDays(-1)

                Consulta_sql = "Select KOPR AS 'Codigo', NOKOPR AS 'Descripcion',Cast(1 As Bit) As 'Chk'" &
                               "From MAEPR" & vbCrLf &
                               $"Where TIPR In ('FPN','FIN') And" & Space(1) &
                               "KOPR IN (Select Distinct KOPRCT From MAEDDO" & Space(1) &
                               $"Where EMPRESA = '{Empresa}' And FEEMLI BETWEEN '{Format(_Fecha_Movimientos, "yyyyMMdd")}' And " &
                               $"'{Format(_Fecha_Movimientos, "yyyyMMdd")}')"
                _Tbl_Productos = _Sql.Fx_Get_DataTable(Consulta_sql)

                If _Tbl_Productos.Rows.Count = 0 Then
                    Me.Close()
                    Return
                End If

                _ProductosTodos = False

                Sb_Actualizar_Grilla()

            End If

            Dim t As New Timer()
            t.Interval = 2000
            AddHandler t.Tick, Sub(s, ev)
                                   t.Stop()
                                   t.Dispose()
                                   If Btn_Procesar.Enabled Then
                                       Call Btn_Procesar_Click(Nothing, Nothing)
                                   End If
                               End Sub
            t.Start()
        Else
            Sb_Actualizar_Grilla()
        End If

    End Sub

    Private Sub GuardarLogAutomatico(ByVal lineas As List(Of String))
        Try
            If Not IO.Directory.Exists(_RutaLogAutomatico) Then
                IO.Directory.CreateDirectory(_RutaLogAutomatico)
            End If
            Dim rutaArchivo As String = IO.Path.Combine(_RutaLogAutomatico, _NombreArchivoLog)
            IO.File.WriteAllLines(rutaArchivo, lineas, System.Text.Encoding.UTF8)
        Catch ex As Exception
            ' Si falla el log, no hacer nada más
        End Try
    End Sub

    Public Sub Sb_Actualizar_Grilla()

        Dim _FechaTope = Dtp_FechaTope.Value.ToString("yyyyMMdd")
        Dim _Condicion As String = String.Empty

        If IsNothing(_Tbl_Productos) And False = _ProductosTodos Then
            _Condicion = "And 1<0"
        Else
            If Not IsNothing(_Tbl_Productos) Then
                Dim _Filtro As String = Generar_Filtro_IN(_Tbl_Productos, "Chk", "Codigo", False, True, "'")
                If Not String.IsNullOrEmpty(_Filtro) Then
                    _Condicion = "And MAEPR.KOPR In " & _Filtro
                End If
            End If
            If _ProductosTodos Then
                _Condicion = "And 1>0"
            End If
        End If

        Consulta_sql = "Select Cast(1 As Bit) As Chk,Cast('' As Varchar(10)) As Estado,MAEPREM.PMIN,MAEPREM.PM" &
                       ",MAEPREM.FEPM,Cast('" & _FechaTope & "' As Datetime) As 'FechaTope',Cast(0 As Float) As NewPM,MAEPR.KOPR,MAEPR.NOKOPR," &
                       "MAEPR.UD01PR,MAEPR.UD02PR,Cast(0 As Float) As Sum_Stock,Cast(0 As Float) As Stexistini,MAEPREM.PM As Pm2,MAEPREM.FEPM As Fepm2  " & vbCrLf &
                       "From MAEPR With ( Nolock )" & vbCrLf &
                       "Inner Join MAEPREM ON MAEPREM.KOPR=MAEPR.KOPR And MAEPREM.EMPRESA='" & Empresa & "'" & vbCrLf &
                       "Where MAEPR.TIPR In ('FPN','FIN')" & vbCrLf &
                       _Condicion

        Dim _Ds As DataSet = _Sql.Fx_Get_DataSet(Consulta_sql)

        _Dv.Table = _Ds.Tables("Table")

        With Grilla

            .DataSource = _Dv

            OcultarEncabezadoGrilla(Grilla)

            Dim _DisplayIndex = 0

            .Columns("Chk").HeaderText = "Sel"
            .Columns("Chk").Width = 25
            .Columns("Chk").Visible = True
            .Columns("Chk").ReadOnly = False
            .Columns("Chk").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("Estado").HeaderText = "Estado"
            .Columns("Estado").Width = 80
            .Columns("Estado").Visible = True
            .Columns("Estado").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("KOPR").HeaderText = "Código"
            .Columns("KOPR").Width = 100
            .Columns("KOPR").Visible = True
            .Columns("KOPR").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("FEPM").HeaderText = "F.Ult.PPP"
            .Columns("FEPM").Width = 70
            .Columns("FEPM").DefaultCellStyle.Format = "dd/MM/yyyy"
            .Columns("FEPM").Visible = True
            .Columns("FEPM").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("PM").Width = 80
            .Columns("PM").HeaderText = "PPP Actual"
            .Columns("PM").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("PM").DefaultCellStyle.Format = "$ ###,##0.##"
            .Columns("PM").Visible = True
            .Columns("PM").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("NewPM").Width = 80
            .Columns("NewPM").HeaderText = "Nuevo PPP"
            .Columns("NewPM").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("NewPM").DefaultCellStyle.Format = "$ ###,##0.##"
            .Columns("NewPM").Visible = True
            .Columns("NewPM").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("Stexistini").Width = 80
            .Columns("Stexistini").HeaderText = "Stock Ini."
            .Columns("Stexistini").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("Stexistini").DefaultCellStyle.Format = "###,##0.##"
            .Columns("Stexistini").Visible = True
            .Columns("Stexistini").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("Sum_Stock").Width = 80
            .Columns("Sum_Stock").HeaderText = "Stock Fin"
            .Columns("Sum_Stock").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("Sum_Stock").DefaultCellStyle.Format = "###,##0.##"
            .Columns("Sum_Stock").Visible = True
            .Columns("Sum_Stock").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("FechaTope").HeaderText = "FIR PPP"
            .Columns("FechaTope").Width = 70
            .Columns("FechaTope").DefaultCellStyle.Format = "dd/MM/yyyy"
            .Columns("FechaTope").Visible = True
            .Columns("FechaTope").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("NOKOPR").HeaderText = "Descripción"
            .Columns("NOKOPR").Width = 300
            .Columns("NOKOPR").Visible = True
            .Columns("NOKOPR").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("Fepm2").HeaderText = "F.Ult.PPP2"
            .Columns("Fepm2").Width = 70
            .Columns("Fepm2").DefaultCellStyle.Format = "dd/MM/yyyy"
            .Columns("Fepm2").Visible = True
            .Columns("Fepm2").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

            .Columns("Pm2").Width = 80
            .Columns("Pm2").HeaderText = "PPP2"
            .Columns("Pm2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("Pm2").DefaultCellStyle.Format = "$ ###,##0.##"
            .Columns("Pm2").Visible = True
            .Columns("Pm2").DisplayIndex = _DisplayIndex
            _DisplayIndex += 1

        End With

    End Sub

    Private Sub Tiempo_Tick(sender As Object, e As EventArgs)
        'Tiempo.Stop()
        'If MessageBoxEx.Show(Me, "¿confirma el racalculo?", "Recalcular", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
        '    Btn_Cancelar.Enabled = True
        '    Sb_Recalcupar_PPP()
        'Else
        '    Me.Close()
        'End If

    End Sub

    Private Sub Btn_Cancelar_Click(sender As Object, e As EventArgs) Handles Btn_Cancelar.Click

        If MessageBoxEx.Show(Me, "¿Desea cancelar el proceso de recalculo?", "Cancelar proceso", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Cl_Pm.Cancelar = True
            _ProcesoCanceladoPorUsuario = True
            MessageBoxEx.Show(Me, "Acción cancelada por el usuario", "Cancelar", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If

    End Sub

    Private Sub Btn_TraerProductos_Click(sender As Object, e As EventArgs) Handles Btn_TraerProductos.Click

        Dim _Tbl As New DataTable
        Dim _DialogResult As DialogResult

        Dim Fm As New Frm_Recalculo_PPP_Selec_Prod
        Fm.ShowDialog(Me)
        _Tbl = Fm.Tbl_Productos
        _DialogResult = Fm.DialogResult
        Fm.Dispose()

        If _DialogResult <> DialogResult.OK Then
            Return
        End If

        ProductosAProcesar = _Tbl
        Sb_Actualizar_Grilla()

    End Sub

    Private Sub Btn_Procesar_Click(sender As Object, e As EventArgs) Handles Btn_Procesar.Click

        If Grilla.Rows.Count = 0 Then
            If _EsEjecucionAutomatica Then
                GuardarLogAutomatico(New List(Of String) From {"No existen productos para recalcular."})
                Me.Close()
                Return
            Else
                MessageBoxEx.Show(Me, "No existen productos para recalcular", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Return
            End If
        End If

        Dim productosSeleccionados As New List(Of DataGridViewRow)

        For Each fila As DataGridViewRow In Grilla.Rows
            If Not fila.IsNewRow AndAlso Convert.ToBoolean(fila.Cells("Chk").Value) Then
                productosSeleccionados.Add(fila)
            End If
        Next

        If productosSeleccionados.Count = 0 Then
            If _EsEjecucionAutomatica Then
                GuardarLogAutomatico(New List(Of String) From {"Debe seleccionar al menos un producto para recalcular."})
                Me.Close()
                Return
            Else
                MessageBoxEx.Show(Me, "Debe seleccionar al menos un producto para recalcular.", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Return
            End If
        End If

        Dim _LsMensajes As New List(Of LsValiciones.Mensajes)
        Dim _LogLineas As New List(Of String)

        Progreso_XProducto.Minimum = 0
        Progreso_XProducto.Maximum = productosSeleccionados.Count
        Progreso_XProducto.Value = 0
        Progreso_XProducto.Visible = True

        Dim _UltTabla As DataTable

        Dim sw As New Stopwatch()
        sw.Start()

        Btn_Procesar.Enabled = False
        Btn_TraerProductos.Enabled = False
        Btn_Cancelar.Visible = True
        Chk_ModoPruebas.Enabled = False

        MetroStatusBar1.Refresh()
        Me.Refresh()

        Cl_Pm.Cancelar = False
        Cl_Pm.Empresa = Empresa
        _ProcesoCanceladoPorUsuario = False

        Dim _ActualizarPPP As Boolean = Not Chk_ModoPruebas.Checked

        For i As Integer = 0 To productosSeleccionados.Count - 1

            If _ProcesoCanceladoPorUsuario OrElse Cl_Pm.Cancelar Then
                Exit For
            End If

            Dim fila As DataGridViewRow = productosSeleccionados(i)

            Grilla.ClearSelection()
            fila.Selected = True
            Grilla.CurrentCell = fila.Cells("Chk")

            Dim _Codigo As String = fila.Cells("KOPR").Value.ToString()
            Dim _Descripcion As String = fila.Cells("NOKOPR").Value.ToString()

            Dim _Mensaje As LsValiciones.Mensajes

            Cl_Pm.Pm_Maeprem = fila.Cells("PM2").Value
            If IsDBNull(fila.Cells("FEPM2").Value) OrElse fila.Cells("FEPM2").Value Is Nothing Then
                Cl_Pm.Fepm_Maeprem = New DateTime(1900, 1, 1)
            Else
                Cl_Pm.Fepm_Maeprem = fila.Cells("FEPM2").Value
            End If

            _Mensaje = Cl_Pm.Fx_RecalcularPPPxPR2(_Codigo, _Descripcion, _FechaTope, Progreso_XDetalle, _ActualizarPPP)

            _UltTabla = _Mensaje.Tag ' Guardamos referencia solo si la necesitaremos luego

            If productosSeleccionados.Count > 1 Then
                _UltTabla = Nothing ' Liberamos la referencia si hay más de un producto, para no acumular memoria
            End If

            ' Liberar la referencia pesada del DataTable en el mensaje acumulado,
            ' ya que _LsMensajes solo se usa para estadísticas/errores, no para el detalle
            _Mensaje.Tag = Nothing

            _LsMensajes.Add(_Mensaje)

            fila.Cells("Estado").Value = If(_Mensaje.EsCorrecto, "Procesado", "Error")
            fila.Cells("NewPM").Value = If(_Mensaje.EsCorrecto, Cl_Pm.Pm, 0.0)
            fila.Cells("Stexistini").Value = Cl_Pm.Stexistini
            fila.Cells("Sum_Stock").Value = Cl_Pm.Saldo_Stock
            'fila.Cells("Pm").Value = Cl_Pm.Pm
            fila.Cells("Fepm").Value = Cl_Pm.Fepm

            Progreso_XProducto.Value = i + 1
            Dim porcentaje As Integer = CInt(((i + 1) / productosSeleccionados.Count) * 100)
            If i + 1 < productosSeleccionados.Count AndAlso porcentaje = 100 Then
                porcentaje = 99
            End If
            Progreso_XProducto.Text = "Procesando producto " & FormatNumber(i + 1, 0) & " de " & FormatNumber(productosSeleccionados.Count, 0) & "  (" & porcentaje & "%)"

            Dim tiempoTranscurrido As TimeSpan = sw.Elapsed
            Dim tiempoPorProducto As Double = 0
            Dim tiempoRestante As TimeSpan = TimeSpan.Zero

            If i + 1 > 0 Then
                tiempoPorProducto = tiempoTranscurrido.TotalSeconds / (i + 1)
                Dim productosRestantes As Integer = productosSeleccionados.Count - (i + 1)
                Dim segundosRestantes As Double = tiempoPorProducto * productosRestantes
                tiempoRestante = TimeSpan.FromSeconds(segundosRestantes)
            End If

            Lbl_StatusBar.Text = String.Format("Tiempo transcurrido: {0:hh\:mm\:ss} | Estimado restante: {1:hh\:mm\:ss}", tiempoTranscurrido, tiempoRestante)

            ' Agregar al log si es ejecución automática
            If _EsEjecucionAutomatica Then
                If Not _Mensaje.EsCorrecto Then
                    _LogLineas.Add(String.Format("ERROR: {0} - {1} | {2}", _Codigo, _Descripcion, _Mensaje.Mensaje))
                Else
                    _LogLineas.Add(String.Format("OK: {0} - {1}", _Codigo, _Descripcion))
                End If
            End If

            If (i + 1) Mod 50 = 0 Then
                GC.Collect()
                GC.WaitForPendingFinalizers()
            End If

            Application.DoEvents()

        Next

        Progreso_XProducto.Text = "100%"

        If productosSeleccionados.Count = 1 AndAlso Not IsNothing(_UltTabla) Then
            Dim fila As DataGridViewRow = productosSeleccionados(0)
            Dim _Codigo As String = fila.Cells("KOPR").Value.ToString()
            ExportarTabla_JetExcel_Tabla(_UltTabla, Me, _Codigo & " Revisar PPP producto detalle")
        End If

        MensajeFinal = String.Empty

        If _ProcesoCanceladoPorUsuario OrElse Cl_Pm.Cancelar Then
            MensajeFinal = String.Format("El proceso fue cancelado por el usuario. Total de productos procesados: {0}, Tiempo total: {1:hh\:mm\:ss}", Progreso_XProducto.Value, sw.Elapsed)
        Else
            MensajeFinal = String.Format("Proceso finalizado. Total de productos: {0}, Tiempo total: {1:hh\:mm\:ss}", productosSeleccionados.Count, sw.Elapsed)
        End If

        Lbl_StatusBar.Text = mensajeFinal

        If _EsEjecucionAutomatica Then
            _LogLineas.Add("")
            _LogLineas.Add(mensajeFinal)
            GuardarLogAutomatico(_LogLineas)
            Me.Close()
            Return
        Else
            MessageBoxEx.Show(Me, mensajeFinal, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        If Progreso_XProducto.Value > 0 Then
            Dim tablaProcesados As DataTable = _Dv.Table.Clone()
            For Each fila As DataGridViewRow In Grilla.Rows
                If Not fila.IsNewRow AndAlso Not String.IsNullOrEmpty(fila.Cells("Estado").Value?.ToString()) Then
                    If fila.Cells("Estado").Value.ToString() = "Procesado" OrElse fila.Cells("Estado").Value.ToString() = "Error" Then
                        Dim dr As DataRow = tablaProcesados.NewRow()
                        For Each col As DataGridViewColumn In Grilla.Columns
                            dr(col.Name) = fila.Cells(col.Name).Value
                        Next
                        tablaProcesados.Rows.Add(dr)
                    End If
                End If
            Next
            ExportarTabla_JetExcel_Tabla(tablaProcesados, Me, "Resultados Recalculo PPP")
        End If

        Btn_Procesar.Enabled = True
        Btn_TraerProductos.Enabled = True
        Btn_Cancelar.Visible = False
        Chk_ModoPruebas.Enabled = True

        Lbl_StatusBar.Text = "Bakapp Soluciones"
        Me.Refresh()

    End Sub

    Private Sub Grilla_CellMouseUp(sender As Object, e As DataGridViewCellMouseEventArgs) Handles Grilla.CellMouseUp
        Grilla.EndEdit()
    End Sub

    Private Sub Btn_Limpiar_Click(sender As Object, e As EventArgs) Handles Btn_Limpiar.Click
        ' Confirmar antes de limpiar
        If MessageBoxEx.Show(Me, "¿Está seguro que desea limpiar la selección y los datos mostrados?", "Confirmar limpieza",
                             MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        ' Limpiar variables relacionadas con los productos
        _Tbl_Productos = Nothing
        _ProductosTodos = False
        _ProcesoCanceladoPorUsuario = False

        ' Limpiar la fuente de datos de la grilla
        If Not IsNothing(Grilla.DataSource) Then
            Grilla.DataSource = Nothing
        End If
        _Dv.Table = Nothing

        ' Limpiar barra de progreso y estado
        Progreso_XProducto.Value = 0
        Progreso_XProducto.Text = String.Empty
        Progreso_XProducto.Visible = False
        Lbl_StatusBar.Text = "Bakapp Soluciones"

        Sb_Actualizar_Grilla()

        ' Refrescar controles
        Me.Refresh()
    End Sub

End Class
