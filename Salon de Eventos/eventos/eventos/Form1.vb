Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RbEvento.Checked = True
        RbViernes.Checked = True
    End Sub

    Private Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        If TxtNombre.Text.Trim() = "" Then
            MessageBox.Show("Debe ingresar el nombre del cliente.")
            Return
        End If

        Dim invitados As Integer
        Dim horas As Integer
        Dim animaciones As Integer = 0

        If Not Integer.TryParse(TxtCantInvitados.Text, invitados) Or invitados <= 0 Then
            MessageBox.Show("Ingrese una cantidad válida de invitados.")
            TxtCantInvitados.Focus()
            Return
        End If

        If Not Integer.TryParse(TxtCantHoras.Text, horas) Or horas <= 0 Then
            MessageBox.Show("Ingrese una cantidad válida de horas.")
            TxtCantHoras.Focus()
            Return
        End If

        If RbFull.Checked Then
            If Not Integer.TryParse(TxtCantAnimaciones.Text, animaciones) Or animaciones < 0 Then
                MessageBox.Show("Ingrese una cantidad válida de animaciones.")
                TxtCantAnimaciones.Focus()
                Return
            End If
        End If

        Dim nombre As String = TxtNombre.Text.Trim()
        Dim dia As Char = If(RbSabado.Checked, "S"c, If(RbDomingo.Checked, "D"c, "V"c))
        Dim mozos As Boolean = CheckBox1.Checked

        Dim valorHora As Decimal = 6000
        Dim valorMozo As Decimal = 3000
        Dim valorBasico As Decimal = 5000
        Dim valorPremium As Decimal = 11000
        Dim valorAnimacion As Decimal = 18000

        Dim texto As String = ""


        If RbEvento.Checked Then
            Dim ev As New Evento(nombre, invitados, horas, dia, mozos, valorHora, valorMozo)

            LstReservas.Items.Add("EVENTO")
            LstReservas.Items.Add("Nombre: " & nombre)
            LstReservas.Items.Add("Día: " & dia)
            LstReservas.Items.Add("Cantidad de Invitados: " & invitados)
            LstReservas.Items.Add("Cantidad de Horas: " & horas)
            LstReservas.Items.Add("Mozos: " & mozos)
            LstReservas.Items.Add("Precio: $" & ev.Valor())
            LstReservas.Items.Add("-----------------------------------------------------------------")

        ElseIf RbCatering.Checked Then
            Dim menuChar As Char = If(RbPremium.Checked, "P"c, "B"c)
            Dim cat As New Catering(nombre, invitados, horas, dia, mozos, valorHora, valorMozo, menuChar, valorBasico, valorPremium)

            LstReservas.Items.Add("CATERING")
            LstReservas.Items.Add("Nombre: " & nombre)
            LstReservas.Items.Add("Día: " & dia)
            LstReservas.Items.Add("Cantidad de Invitados: " & invitados)
            LstReservas.Items.Add("Cantidad de Horas: " & horas)
            LstReservas.Items.Add("Mozos: " & mozos)
            LstReservas.Items.Add("Menú: " & If(menuChar = "P"c, "Premium", "Básico"))
            LstReservas.Items.Add("Precio: $" & cat.Valor())
            LstReservas.Items.Add("-----------------------------------------------------------------")

        ElseIf RbFull.Checked Then
            Dim menuChar As Char = If(RbPremium.Checked, "P"c, "B"c)
            Dim full As New Full(nombre, invitados, horas, dia, mozos, valorHora, valorMozo, menuChar, valorBasico, valorPremium, animaciones, valorAnimacion)

            LstReservas.Items.Add("FULL")
            LstReservas.Items.Add("Nombre: " & nombre)
            LstReservas.Items.Add("Día: " & dia)
            LstReservas.Items.Add("Cantidad de Invitados: " & invitados)
            LstReservas.Items.Add("Cantidad de Horas: " & horas)
            LstReservas.Items.Add("Mozos: " & mozos)
            LstReservas.Items.Add("Animaciones: " & animaciones)
            LstReservas.Items.Add("Menú: " & If(menuChar = "P"c, "Premium", "Básico"))
            LstReservas.Items.Add("Precio: $" & full.Valor())
            LstReservas.Items.Add("-----------------------------------------------------------------")
        End If


        LstReservas.Items.Add(texto)
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        TxtNombre.Clear()
        TxtCantInvitados.Clear()
        TxtCantHoras.Clear()
        TxtCantAnimaciones.Clear()
        RbViernes.Checked = True
        CheckBox1.Checked = False
        RbEvento.Checked = True
        RbBasico.Checked = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        End
    End Sub
End Class
