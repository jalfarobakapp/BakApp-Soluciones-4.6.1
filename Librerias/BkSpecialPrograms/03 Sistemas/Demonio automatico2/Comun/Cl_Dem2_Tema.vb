Imports System.IO
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Metro.ColorTables

''' <summary>Ventana del Demonio 2 que tiene algo que repintar cuando cambia el tema.</summary>
Public Interface I_Dem2_Tema
    Sub Sb_Aplicar_Tema()
End Interface

''' <summary>
''' Usa en el Demonio 2 el mismo tema elegido en la pantalla principal de BakApp (Estilo.xml de la empresa).
''' Solo lee el archivo: quien lo escribe es BakApp.
''' </summary>
Public Class Cl_Dem2_Tema

    Private Shared _Archivo As String = String.Empty
    Private Shared _Fecha As DateTime

    Public Shared ReadOnly Property Oscuro As Boolean
        Get
            Return Global_Thema = Enum_Themas.Oscuro OrElse Global_Thema = Enum_Themas.Oscuro_Ligth
        End Get
    End Property

    ''' <summary>
    ''' Si el tema de BakApp cambió, lo aplica a las ventanas abiertas. Se llama a cada rato desde el hilo de la ventana:
    ''' cuando no hay cambios solo consulta la fecha del archivo.
    ''' </summary>
    Public Shared Sub Sb_Revisar(_Principal As Form)

        If Not Fx_Cambio() Then Return

        Dim _Ventanas As New List(Of Form)(Application.OpenForms.Cast(Of Form)())
        If Not _Ventanas.Contains(_Principal) Then _Ventanas.Add(_Principal)

        For Each _Ventana As I_Dem2_Tema In _Ventanas.OfType(Of I_Dem2_Tema)()
            _Ventana.Sb_Aplicar_Tema()
        Next

    End Sub

    Private Shared Function Fx_Cambio() As Boolean

        If String.IsNullOrWhiteSpace(RutEmpresaActiva) Then Return False

        Try

            Dim _Ruta As String = Path.Combine(Application.StartupPath, "Data", RutEmpresaActiva.Trim(), "Configuracion_Local", "Estilo.xml")

            ' Igual que BakApp: una empresa que todavía no tiene tema propio usa el general
            If Not File.Exists(_Ruta) Then _Ruta = Path.Combine(Application.StartupPath, "Data", "Configuracion_Local", "Estilo.xml")
            If Not File.Exists(_Ruta) Then Return False

            Dim _FechaArchivo As DateTime = File.GetLastWriteTimeUtc(_Ruta)
            If _Ruta = _Archivo AndAlso _FechaArchivo = _Fecha Then Return False

            Dim _Ds As New DatosBakApp

            ' Sin bloquear el archivo, para que BakApp lo pueda grabar en cualquier momento
            Using _Lectura As New FileStream(_Ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                _Ds.ReadXml(_Lectura)
            End Using

            Dim _Fila As DataRow = _Ds.Tables("Themas").Rows(0)
            Dim _Thema As Enum_Themas = CType(CInt(_Fila.Item("Global_Thema")), Enum_Themas)
            Dim _Fondo As Color = DiccionarioColoresThemas(_Thema)(0)
            Dim _Base As Color = Color.FromArgb(CInt(_Fila.Item("Color")))

            Global_Thema = _Thema
            Global_camvasColor = _Fondo.ToArgb()
            Global_baseColor = _Base.ToArgb()

            StyleManager.Style = eStyle.Metro
            StyleManager.MetroColorGeneratorParameters = New MetroColorGeneratorParameters(_Fondo, _Base)

            _Archivo = _Ruta
            _Fecha = _FechaArchivo

            Return True

        Catch ex As Exception
            ' BakApp lo estaba grabando justo ahora, o el archivo está dañado: se sigue con el tema actual y se reintenta en la próxima vuelta
            Return False
        End Try

    End Function

End Class