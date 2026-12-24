Imports System.Resources

''' <summary>Iconos de estado del Demonio 2, según el tema claro u oscuro.</summary>
Public Class Cl_Dem2_Iconos

    Private Shared ReadOnly _Recursos As New ResourceManager("BkSpecialPrograms.Recursos_Demonio2", GetType(Cl_Dem2_Iconos).Assembly)

    ''' <param name="_Pixeles">16 o 32</param>
    Public Shared Function Fx_Situacion(_Situacion As Cl_Dem2_Tarea.Enum_Situacion, _Pixeles As Integer) As Image

        Dim _Nombre As String

        Select Case _Situacion
            Case Cl_Dem2_Tarea.Enum_Situacion.Operativa : _Nombre = "button_ok"
            Case Cl_Dem2_Tarea.Enum_Situacion.Pausada : _Nombre = "action_play_pause"
            Case Cl_Dem2_Tarea.Enum_Situacion.ConAviso, Cl_Dem2_Tarea.Enum_Situacion.Pegada : _Nombre = "warning"
            Case Else : _Nombre = "button_cancel"
        End Select

        Dim _Oscuro As Boolean = Global_Thema = Enum_Themas.Oscuro OrElse Global_Thema = Enum_Themas.Oscuro_Ligth

        Return CType(_Recursos.GetObject(_Nombre & "_" & _Pixeles & If(_Oscuro, "_Dark", "")), Image)

    End Function

    Private Shared ReadOnly _Caritas As New Dictionary(Of Integer, Icon)

    ''' <summary>Ícono del panel en la barra de tareas: la carita con la cantidad de programas activos. Más de nueve muestra 9+.</summary>
    Public Shared Function Fx_Carita(_Activos As Integer) As Icon

        Dim _Numero As Integer = Math.Max(0, Math.Min(_Activos, 10))

        If Not _Caritas.ContainsKey(_Numero) Then _Caritas.Add(_Numero, CType(_Recursos.GetObject("smile_" & _Numero), Icon))

        Return _Caritas(_Numero)

    End Function
End Class
