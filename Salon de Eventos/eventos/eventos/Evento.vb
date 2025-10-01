Option Strict On
Option Explicit On
Public Class Evento
    Private _Nombre As String
    Private _Invitados As Integer
    Private _Horas As Integer
    Private _Dia As Char
    ' "V", "S", "D"
    Private _Mozos As Boolean

    Private _ValorHora As Decimal
    Private _ValorMozo As Decimal

    Public Property Cliente As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property Invitados As Integer
        Get
            Return _Invitados
        End Get
        Set(value As Integer)
            _Invitados = value
        End Set
    End Property

    Public Property Horas As Integer
        Get
            Return _Horas
        End Get
        Set(value As Integer)
            _Horas = value
        End Set
    End Property

    Public Property Dia As Char
        Get
            Return _Dia
        End Get
        Set(value As Char)
            _Dia = Char.ToUpper(value)
        End Set
    End Property

    Public Property MozosIncluidos As Boolean
        Get
            Return _Mozos
        End Get
        Set(value As Boolean)
            _Mozos = value
        End Set
    End Property

    Public Property Valor_Hora As Decimal
        Get
            Return _ValorHora
        End Get
        Set(value As Decimal)
            _ValorHora = value
        End Set
    End Property

    Public Property Valor_Mozo As Decimal
        Get
            Return _ValorMozo
        End Get
        Set(value As Decimal)
            _valorMozo = value
        End Set
    End Property

    Public Sub New(nombre As String, invitados As Integer, horas As Integer, dia As Char, mozos As Boolean, valorHora As Decimal, valorMozo As Decimal)
        _Nombre = nombre
        _Invitados = Math.Max(0, invitados)
        _Horas = Math.Max(1, horas)
        _Dia = Char.ToUpper(dia)
        _Mozos = mozos
        _valorHora = valorHora
        _valorMozo = valorMozo
    End Sub

    Protected Function CalcularMozosNecesarios() As Integer
        If Not _Mozos Then
            Return 0
        End If
        Dim mozosNeeded As Integer = CInt(Math.Ceiling(_Invitados / 15.0))
        Return mozosNeeded
    End Function

    Protected Function FactorDia() As Decimal
        Select Case Char.ToUpper(_Dia)
            Case "S"c
                Return 1.8D
            Case "D"c
                Return 1.5D
            Case Else
                Return 1D
        End Select
    End Function

    Public Overridable Function Valor() As Integer
        Dim costoSalon As Decimal = _valorHora * _Horas
        Dim mozosCount As Integer = CalcularMozosNecesarios()
        Dim costoMozos As Decimal = mozosCount * _valorMozo

        Dim factor As Decimal = FactorDia()
        Dim total As Decimal = (costoSalon + costoMozos) * factor

        Return CInt(Math.Round(total))
    End Function

    Public Overridable Function Datos() As String
        Dim diaDesc As String = If(_Dia = "V"c, "Viernes", If(_Dia = "S"c, "Sábado", If(_Dia = "D"c, "Domingo", "Otro")))
        Dim mozosText As String = If(_Mozos, CalcularMozosNecesarios().ToString() & " mozos", "Sin mozos")
        Return $"[{Me.GetType().Name}] Cliente: {_Nombre} - Invitados: {_Invitados} - Horas: {_Horas} - Día: {diaDesc} - {mozosText}"
    End Function
End Class
