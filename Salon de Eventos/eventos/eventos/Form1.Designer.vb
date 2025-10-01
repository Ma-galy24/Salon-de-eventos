<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RbFull = New System.Windows.Forms.RadioButton()
        Me.RbCatering = New System.Windows.Forms.RadioButton()
        Me.RbEvento = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.RbPremium = New System.Windows.Forms.RadioButton()
        Me.RbBasico = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.TxtCantAnimaciones = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.RbDomingo = New System.Windows.Forms.RadioButton()
        Me.RbSabado = New System.Windows.Forms.RadioButton()
        Me.RbViernes = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.TxtCantHoras = New System.Windows.Forms.TextBox()
        Me.TxtCantInvitados = New System.Windows.Forms.TextBox()
        Me.TxtNombre = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BtnConfirmar = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.LstReservas = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.BurlyWood
        Me.GroupBox1.Controls.Add(Me.RbFull)
        Me.GroupBox1.Controls.Add(Me.RbCatering)
        Me.GroupBox1.Controls.Add(Me.RbEvento)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(425, 47)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(155, 89)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Tipo de Reserva"
        '
        'RbFull
        '
        Me.RbFull.AutoSize = True
        Me.RbFull.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RbFull.Location = New System.Drawing.Point(27, 65)
        Me.RbFull.Name = "RbFull"
        Me.RbFull.Size = New System.Drawing.Size(50, 20)
        Me.RbFull.TabIndex = 2
        Me.RbFull.TabStop = True
        Me.RbFull.Text = "Full"
        Me.RbFull.UseVisualStyleBackColor = True
        '
        'RbCatering
        '
        Me.RbCatering.AutoSize = True
        Me.RbCatering.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RbCatering.Location = New System.Drawing.Point(27, 42)
        Me.RbCatering.Name = "RbCatering"
        Me.RbCatering.Size = New System.Drawing.Size(83, 20)
        Me.RbCatering.TabIndex = 1
        Me.RbCatering.TabStop = True
        Me.RbCatering.Text = "Catering"
        Me.RbCatering.UseVisualStyleBackColor = True
        '
        'RbEvento
        '
        Me.RbEvento.AutoSize = True
        Me.RbEvento.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RbEvento.Location = New System.Drawing.Point(27, 19)
        Me.RbEvento.Name = "RbEvento"
        Me.RbEvento.Size = New System.Drawing.Size(73, 20)
        Me.RbEvento.TabIndex = 0
        Me.RbEvento.TabStop = True
        Me.RbEvento.Text = "Evento"
        Me.RbEvento.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.RbPremium)
        Me.GroupBox2.Controls.Add(Me.RbBasico)
        Me.GroupBox2.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(424, 148)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(156, 78)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Catering"
        '
        'RbPremium
        '
        Me.RbPremium.AutoSize = True
        Me.RbPremium.Location = New System.Drawing.Point(35, 45)
        Me.RbPremium.Name = "RbPremium"
        Me.RbPremium.Size = New System.Drawing.Size(78, 24)
        Me.RbPremium.TabIndex = 1
        Me.RbPremium.TabStop = True
        Me.RbPremium.Text = "Premium"
        Me.RbPremium.UseVisualStyleBackColor = True
        '
        'RbBasico
        '
        Me.RbBasico.AutoSize = True
        Me.RbBasico.Location = New System.Drawing.Point(35, 22)
        Me.RbBasico.Name = "RbBasico"
        Me.RbBasico.Size = New System.Drawing.Size(65, 24)
        Me.RbBasico.TabIndex = 0
        Me.RbBasico.TabStop = True
        Me.RbBasico.Text = "Básico"
        Me.RbBasico.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.TxtCantAnimaciones)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(423, 235)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(156, 88)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Full"
        '
        'TxtCantAnimaciones
        '
        Me.TxtCantAnimaciones.Location = New System.Drawing.Point(81, 51)
        Me.TxtCantAnimaciones.Name = "TxtCantAnimaciones"
        Me.TxtCantAnimaciones.Size = New System.Drawing.Size(44, 25)
        Me.TxtCantAnimaciones.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 27)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(133, 40)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Cant. de Animaciones " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "a contratar "
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.RbDomingo)
        Me.GroupBox4.Controls.Add(Me.RbSabado)
        Me.GroupBox4.Controls.Add(Me.RbViernes)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Controls.Add(Me.CheckBox1)
        Me.GroupBox4.Controls.Add(Me.TxtCantHoras)
        Me.GroupBox4.Controls.Add(Me.TxtCantInvitados)
        Me.GroupBox4.Controls.Add(Me.TxtNombre)
        Me.GroupBox4.Controls.Add(Me.Label4)
        Me.GroupBox4.Controls.Add(Me.Label3)
        Me.GroupBox4.Controls.Add(Me.Label2)
        Me.GroupBox4.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(12, 136)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(399, 241)
        Me.GroupBox4.TabIndex = 3
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Viaje"
        '
        'RbDomingo
        '
        Me.RbDomingo.AutoSize = True
        Me.RbDomingo.Font = New System.Drawing.Font("Tahoma", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RbDomingo.Location = New System.Drawing.Point(271, 201)
        Me.RbDomingo.Name = "RbDomingo"
        Me.RbDomingo.Size = New System.Drawing.Size(80, 20)
        Me.RbDomingo.TabIndex = 10
        Me.RbDomingo.TabStop = True
        Me.RbDomingo.Text = "Domingo"
        Me.RbDomingo.UseVisualStyleBackColor = True
        '
        'RbSabado
        '
        Me.RbSabado.AutoSize = True
        Me.RbSabado.Font = New System.Drawing.Font("Tahoma", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RbSabado.Location = New System.Drawing.Point(271, 175)
        Me.RbSabado.Name = "RbSabado"
        Me.RbSabado.Size = New System.Drawing.Size(77, 20)
        Me.RbSabado.TabIndex = 9
        Me.RbSabado.TabStop = True
        Me.RbSabado.Text = "Sábado "
        Me.RbSabado.UseVisualStyleBackColor = True
        '
        'RbViernes
        '
        Me.RbViernes.AutoSize = True
        Me.RbViernes.Font = New System.Drawing.Font("Tahoma", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RbViernes.Location = New System.Drawing.Point(271, 148)
        Me.RbViernes.Name = "RbViernes"
        Me.RbViernes.Size = New System.Drawing.Size(74, 20)
        Me.RbViernes.TabIndex = 8
        Me.RbViernes.TabStop = True
        Me.RbViernes.Text = "Viernes"
        Me.RbViernes.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(47, 175)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(189, 20)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Día en que se realizara el evento"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, CType(((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic) _
                Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox1.Location = New System.Drawing.Point(251, 99)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(111, 20)
        Me.CheckBox1.TabIndex = 6
        Me.CheckBox1.Text = "Incluir Mozos"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'TxtCantHoras
        '
        Me.TxtCantHoras.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCantHoras.Location = New System.Drawing.Point(138, 108)
        Me.TxtCantHoras.Name = "TxtCantHoras"
        Me.TxtCantHoras.Size = New System.Drawing.Size(53, 23)
        Me.TxtCantHoras.TabIndex = 5
        '
        'TxtCantInvitados
        '
        Me.TxtCantInvitados.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCantInvitados.Location = New System.Drawing.Point(153, 72)
        Me.TxtCantInvitados.Name = "TxtCantInvitados"
        Me.TxtCantInvitados.Size = New System.Drawing.Size(58, 23)
        Me.TxtCantInvitados.TabIndex = 4
        '
        'TxtNombre
        '
        Me.TxtNombre.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtNombre.Location = New System.Drawing.Point(95, 36)
        Me.TxtNombre.Multiline = True
        Me.TxtNombre.Name = "TxtNombre"
        Me.TxtNombre.Size = New System.Drawing.Size(167, 23)
        Me.TxtNombre.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(37, 111)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 20)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Cant. de Horas"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(37, 75)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(106, 20)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Cant. de Invitados"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(37, 39)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 20)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Nombre "
        '
        'BtnConfirmar
        '
        Me.BtnConfirmar.BackColor = System.Drawing.Color.Teal
        Me.BtnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnConfirmar.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnConfirmar.ForeColor = System.Drawing.Color.White
        Me.BtnConfirmar.Location = New System.Drawing.Point(12, 383)
        Me.BtnConfirmar.Name = "BtnConfirmar"
        Me.BtnConfirmar.Size = New System.Drawing.Size(399, 40)
        Me.BtnConfirmar.TabIndex = 4
        Me.BtnConfirmar.Text = "---------- CONFIMAR RESERVA -----------"
        Me.BtnConfirmar.UseVisualStyleBackColor = False
        '
        'BtnCancelar
        '
        Me.BtnCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCancelar.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCancelar.Location = New System.Drawing.Point(423, 337)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(155, 40)
        Me.BtnCancelar.TabIndex = 5
        Me.BtnCancelar.Text = "CANCELAR"
        Me.BtnCancelar.UseVisualStyleBackColor = False
        '
        'LstReservas
        '
        Me.LstReservas.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.LstReservas.Cursor = System.Windows.Forms.Cursors.Cross
        Me.LstReservas.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LstReservas.FormattingEnabled = True
        Me.LstReservas.ItemHeight = 15
        Me.LstReservas.Location = New System.Drawing.Point(597, 4)
        Me.LstReservas.Name = "LstReservas"
        Me.LstReservas.Size = New System.Drawing.Size(259, 424)
        Me.LstReservas.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(0, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(591, 23)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "~~~~~~~~~~SISTEMA DE RESERVAS ~~~~~~~~~~"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Georgia", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(8, 24)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(385, 45)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Seleccione el Tipo de Reserva que desea realizar y complete" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "los datos correspond" &
    "ientes" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Para finalizar, presione ""CONFIRMAS RESERVA""." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.Label7)
        Me.GroupBox5.Location = New System.Drawing.Point(12, 42)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(399, 94)
        Me.GroupBox5.TabIndex = 10
        Me.GroupBox5.TabStop = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(423, 383)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(155, 40)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "SALIR"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ClientSize = New System.Drawing.Size(868, 463)
        Me.ControlBox = False
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LstReservas)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.BtnConfirmar)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Name = "Form1"
        Me.Text = "SALÓN DE EVENTOS"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents BtnConfirmar As Button
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents LstReservas As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RbFull As RadioButton
    Friend WithEvents RbCatering As RadioButton
    Friend WithEvents RbEvento As RadioButton
    Friend WithEvents RbPremium As RadioButton
    Friend WithEvents RbBasico As RadioButton
    Friend WithEvents TxtCantAnimaciones As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents RbDomingo As RadioButton
    Friend WithEvents RbSabado As RadioButton
    Friend WithEvents RbViernes As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents TxtCantHoras As TextBox
    Friend WithEvents TxtCantInvitados As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents Button1 As Button
End Class
