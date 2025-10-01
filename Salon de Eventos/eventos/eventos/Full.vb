Public Class Full
    Inherits Catering

    Private _Animaciones As Integer
    Private _ValorAnimacion As Decimal

    Public Property Animaciones As Integer
        Get
            Return _Animaciones
        End Get
        Set(value As Integer)
            _Animaciones = Math.Max(0, value)
        End Set
    End Property

    Public Property Valor_Animacion As Decimal
        Get
            Return _ValorAnimacion
        End Get
        Set(value As Decimal)
            _ValorAnimacion = value
        End Set
    End Property

    Public Sub New(cliente As String, invitados As Integer, horas As Integer, dia As Char, mozos As Boolean,
                   valorHora As Decimal, valorMozo As Decimal,
                   menu As Char, valorMenuBasico As Decimal, valorMenuPremium As Decimal,
                   animaciones As Integer, valorAnimacion As Decimal)
        MyBase.New(cliente, invitados, horas, dia, mozos, valorHora, valorMozo, menu, valorMenuBasico, valorMenuPremium)
        _Animaciones = Math.Max(0, animaciones)
        _ValorAnimacion = valorAnimacion
    End Sub

    Public Overrides Function Valor() As Integer
        Dim baseTotal As Integer = MyBase.Valor()
        Dim costoAnimaciones As Decimal = _Animaciones * _ValorAnimacion
        Dim total As Decimal = baseTotal + costoAnimaciones
        Return CInt(Math.Round(total))
    End Function

    Public Overrides Function Datos() As String
        Return MyBase.Datos() & $" - Animaciones: {_Animaciones}"
    End Function
End Class
