Imports System.IO

''' <summary>
''' Registro de sucesos del Demonio 2.
''' Siempre escribe en un archivo local y, si hay conexión, también en Zw_Demonio2_Sucesos.
''' Nunca lanza errores: registrar un problema no puede causar otro.
''' </summary>
Public Class Cl_Dem2_Registro

    Public Enum Enum_Nivel
        INFO
        AVISO
        [ERROR]
    End Enum

    Public Class Suceso
        Public Property Fecha As DateTime
        Public Property Nivel As String
        Public Property Texto As String
    End Class

    Private Const DiasArchivos As Integer = 30
    Private Const MaxEnMemoria As Integer = 200

    Private Shared ReadOnly _Candado As New Object
    Private Shared ReadOnly _Ultimos As New List(Of Suceso)
    Private Shared _UltimoTexto As String = String.Empty
    Private Shared _UltimaFecha As DateTime = DateTime.MinValue

    ''' <summary>Carpeta propia del Demonio 2, dentro de Data.</summary>
    Public Shared ReadOnly Property Carpeta As String
        Get
            Return Path.Combine(Application.StartupPath, "Data", "Demonio2")
        End Get
    End Property

    Public Shared Sub Sb_Info(_Tarea As String, _Texto As String)
        Sb_Registrar(_Tarea, Enum_Nivel.INFO, _Texto)
    End Sub

    Public Shared Sub Sb_Aviso(_Tarea As String, _Texto As String)
        Sb_Registrar(_Tarea, Enum_Nivel.AVISO, _Texto)
    End Sub

    Public Shared Sub Sb_Error(_Tarea As String, _Texto As String, Optional _Ex As Exception = Nothing)

        ' El detalle técnico va solo al archivo; al monitor va el mensaje legible
        If _Ex IsNot Nothing Then
            Sb_Archivo(_Tarea, "DETALLE", _Ex.ToString())
            _Texto &= ": " & _Ex.Message
        End If

        Sb_Registrar(_Tarea, Enum_Nivel.ERROR, _Texto)

    End Sub

    Private Shared Sub Sb_Registrar(_Tarea As String, _Nivel As Enum_Nivel, _Texto As String)

        SyncLock _Candado

            ' Un mismo problema que se repite en cada vuelta se registra cada 5 minutos, no cada 3 segundos
            If _Nivel <> Enum_Nivel.INFO Then

                If _Texto = _UltimoTexto AndAlso (DateTime.UtcNow - _UltimaFecha).TotalMinutes < 5 Then Return
                _UltimoTexto = _Texto
                _UltimaFecha = DateTime.UtcNow

            End If

            _Ultimos.Add(New Suceso With {.Fecha = Now, .Nivel = _Nivel.ToString(), .Texto = _Texto})
            If _Ultimos.Count > MaxEnMemoria Then _Ultimos.RemoveAt(0)

        End SyncLock

        Sb_Archivo(_Tarea, _Nivel.ToString(), _Texto)

        Try

            If String.IsNullOrEmpty(_Global_BaseBk) OrElse _Global_Row_EstacionBk Is Nothing Then Return

            Cl_Dem2_Sql.Fx_Ejecutar_Espera(10,
                "Insert Into {BK}Zw_Demonio2_Sucesos (NombreEquipo,Tarea,Nivel,Suceso,Usuario) Values (@Equipo,@Tarea,@Nivel,@Suceso,@Usuario)",
                "@Equipo", Cl_Dem2_Arranque.NombreEquipo,
                "@Tarea", _Tarea,
                "@Nivel", _Nivel.ToString(),
                "@Suceso", Cl_Dem2_Sql.Fx_Recortar(_Texto, 1000),
                "@Usuario", Cl_Dem2_Arranque.Usuario)

        Catch ex As Exception
            Sb_Archivo(_Tarea, "SQL", "No se pudo guardar el suceso en la base de datos: " & ex.Message)
        End Try

    End Sub

    ''' <summary>Copia de los últimos sucesos de este programa, del más nuevo al más antiguo.</summary>
    Public Shared Function Fx_Ultimos() As List(Of Suceso)

        SyncLock _Candado
            Dim _Copia As New List(Of Suceso)(_Ultimos)
            _Copia.Reverse()
            Return _Copia
        End SyncLock

    End Function

    ''' <summary>Escribe solo en el archivo local. Un archivo por tarea y por día.</summary>
    Public Shared Sub Sb_Archivo(_Tarea As String, _Nivel As String, _Texto As String)

        Try

            SyncLock _Candado

                Dim _Dir As String = Path.Combine(Carpeta, "Log")
                Directory.CreateDirectory(_Dir)

                Dim _Archivo As String = Path.Combine(_Dir, _Tarea & "_" & Now.ToString("yyyyMMdd") & ".log")

                File.AppendAllText(_Archivo, Now.ToString("yyyy-MM-dd HH:mm:ss") & " [" & _Nivel & "] " & _Texto & vbCrLf, System.Text.Encoding.UTF8)

            End SyncLock

        Catch ex As Exception
            ' Sin disco o sin permisos no hay dónde dejar constancia
        End Try

    End Sub

    ''' <summary>Borra los archivos y sucesos de esta tarea con más de 30 días.</summary>
    Public Shared Sub Sb_Limpiar(_Tarea As String)

        Try

            Dim _Dir As String = Path.Combine(Carpeta, "Log")

            If Directory.Exists(_Dir) Then
                For Each _Archivo As String In Directory.GetFiles(_Dir, _Tarea & "_*.log")
                    If File.GetLastWriteTime(_Archivo) < Now.AddDays(-DiasArchivos) Then File.Delete(_Archivo)
                Next
            End If

        Catch ex As Exception
            Sb_Archivo(_Tarea, "AVISO", "No se pudieron borrar los registros antiguos: " & ex.Message)
        End Try

        Cl_Dem2_Sql.Fx_Ejecutar("Delete From {BK}Zw_Demonio2_Sucesos Where NombreEquipo = @Equipo And Tarea = @Tarea And Fecha < DATEADD(DAY,-" & DiasArchivos & ",GETDATE())",
                                "@Equipo", Cl_Dem2_Arranque.NombreEquipo, "@Tarea", _Tarea)

    End Sub

End Class
