Public Class Catering
    Inherits Evento

    Private _Menu As Char   ' "B" o "P"
    Private _ValorMenuBasico As Decimal
    Private _ValorMenuPremium As Decimal

    Public Property Menu As Char
        Get
            Return _menu
        End Get
        Set(value As Char)
            _Menu = Char.ToUpper(value)
        End Set
    End Property

    Public Property Valor_MenuBasico As Decimal
        Get
            Return _ValorMenuBasico
        End Get
        Set(value As Decimal)
            _ValorMenuBasico = value
        End Set
    End Property

    Public Property Valor_MenuPremium As Decimal
        Get
            Return _ValorMenuPremium
        End Get
        Set(value As Decimal)
            _ValorMenuPremium = value
        End Set
    End Property

    Public Sub New(cliente As String, invitados As Integer, horas As Integer, dia As Char, mozos As Boolean,
                   valorHora As Decimal, valorMozo As Decimal,
                   menu As Char, valorMenuBasico As Decimal, valorMenuPremium As Decimal)
        MyBase.New(cliente, invitados, horas, dia, mozos, valorHora, valorMozo)
        _Menu = Char.ToUpper(menu)
        _ValorMenuBasico = valorMenuBasico
        _ValorMenuPremium = valorMenuPremium
    End Sub

    Public Overrides Function Valor() As Integer
        Dim baseTotal As Integer = MyBase.Valor()
        Dim precioMenuPersona As Decimal = If(_Menu = "P"c, _ValorMenuPremium, _ValorMenuBasico)
        Dim costoMenuTotal As Decimal = precioMenuPersona * Me.Invitados
        Dim total As Decimal = baseTotal + costoMenuTotal
        Return CInt(Math.Round(total))
    End Function

    Public Overrides Function Datos() As String
        Dim menuDesc As String = If(_menu = "P"c, "Premium", "Básico")
        Return MyBase.Datos() & $" - Catering: {menuDesc}"
    End Function

End Class
