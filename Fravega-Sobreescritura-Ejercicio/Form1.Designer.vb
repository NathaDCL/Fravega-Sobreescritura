<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        rbHeladera = New RadioButton()
        rbLavarropas = New RadioButton()
        txtDescripcion = New TextBox()
        txtModelo = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        Panel2 = New Panel()
        btnAlta = New Button()
        txtConsumo = New TextBox()
        txtCapacidad = New TextBox()
        comColor = New ComboBox()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Panel3 = New Panel()
        Panel4 = New Panel()
        Panel5 = New Panel()
        Label4 = New Label()
        txtStock = New TextBox()
        Label3 = New Label()
        Panel6 = New Panel()
        btnCompra = New Button()
        txtCompra = New TextBox()
        txtCantidadCompra = New TextBox()
        Label11 = New Label()
        Label10 = New Label()
        Panel7 = New Panel()
        btnVenta = New Button()
        txtVenta = New TextBox()
        txtCantidadVenta = New TextBox()
        Label13 = New Label()
        Label12 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        Panel6.SuspendLayout()
        Panel7.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.LightGreen
        Panel1.Controls.Add(rbHeladera)
        Panel1.Controls.Add(rbLavarropas)
        Panel1.Controls.Add(txtDescripcion)
        Panel1.Controls.Add(txtModelo)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(2, -1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(348, 176)
        Panel1.TabIndex = 0
        ' 
        ' rbHeladera
        ' 
        rbHeladera.AutoSize = True
        rbHeladera.Location = New Point(195, 115)
        rbHeladera.Name = "rbHeladera"
        rbHeladera.Size = New Size(72, 19)
        rbHeladera.TabIndex = 7
        rbHeladera.TabStop = True
        rbHeladera.Text = "Heladera"
        rbHeladera.UseVisualStyleBackColor = True
        ' 
        ' rbLavarropas
        ' 
        rbLavarropas.AutoSize = True
        rbLavarropas.Location = New Point(34, 115)
        rbLavarropas.Name = "rbLavarropas"
        rbLavarropas.Size = New Size(82, 19)
        rbLavarropas.TabIndex = 6
        rbLavarropas.TabStop = True
        rbLavarropas.Text = "Lavarropas"
        rbLavarropas.UseVisualStyleBackColor = True
        ' 
        ' txtDescripcion
        ' 
        txtDescripcion.Location = New Point(98, 65)
        txtDescripcion.Name = "txtDescripcion"
        txtDescripcion.Size = New Size(171, 23)
        txtDescripcion.TabIndex = 5
        ' 
        ' txtModelo
        ' 
        txtModelo.Location = New Point(98, 16)
        txtModelo.Name = "txtModelo"
        txtModelo.Size = New Size(118, 23)
        txtModelo.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 65)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 15)
        Label2.TabIndex = 1
        Label2.Text = "Descripción"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 19)
        Label1.Name = "Label1"
        Label1.Size = New Size(48, 15)
        Label1.TabIndex = 0
        Label1.Text = "Modelo"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.LightGreen
        Panel2.Controls.Add(btnAlta)
        Panel2.Controls.Add(txtConsumo)
        Panel2.Controls.Add(txtCapacidad)
        Panel2.Controls.Add(comColor)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(Label8)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(Label5)
        Panel2.Location = New Point(2, 182)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(348, 178)
        Panel2.TabIndex = 1
        ' 
        ' btnAlta
        ' 
        btnAlta.BackColor = Color.Fuchsia
        btnAlta.FlatStyle = FlatStyle.Popup
        btnAlta.Font = New Font("Sitka Text", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAlta.ForeColor = Color.White
        btnAlta.Location = New Point(233, 31)
        btnAlta.Name = "btnAlta"
        btnAlta.Size = New Size(101, 123)
        btnAlta.TabIndex = 8
        btnAlta.Text = "ALTA"
        btnAlta.UseVisualStyleBackColor = False
        ' 
        ' txtConsumo
        ' 
        txtConsumo.Location = New Point(90, 117)
        txtConsumo.Name = "txtConsumo"
        txtConsumo.Size = New Size(63, 23)
        txtConsumo.TabIndex = 7
        ' 
        ' txtCapacidad
        ' 
        txtCapacidad.Location = New Point(90, 72)
        txtCapacidad.Name = "txtCapacidad"
        txtCapacidad.Size = New Size(63, 23)
        txtCapacidad.TabIndex = 6
        ' 
        ' comColor
        ' 
        comColor.FormattingEnabled = True
        comColor.Items.AddRange(New Object() {"Blanco", "Negro", "Gris", "Rojo"})
        comColor.Location = New Point(86, 28)
        comColor.Name = "comColor"
        comColor.Size = New Size(88, 23)
        comColor.TabIndex = 5
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(161, 125)
        Label9.Name = "Label9"
        Label9.Size = New Size(32, 15)
        Label9.TabIndex = 4
        Label9.Text = "Watt"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(161, 75)
        Label8.Name = "Label8"
        Label8.Size = New Size(55, 15)
        Label8.TabIndex = 3
        Label8.Text = "Kg/Litros"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(21, 120)
        Label7.Name = "Label7"
        Label7.Size = New Size(59, 15)
        Label7.TabIndex = 2
        Label7.Text = "Consumo"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(21, 75)
        Label6.Name = "Label6"
        Label6.Size = New Size(63, 15)
        Label6.TabIndex = 1
        Label6.Text = "Capacidad"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(21, 31)
        Label5.Name = "Label5"
        Label5.Size = New Size(36, 15)
        Label5.TabIndex = 0
        Label5.Text = "Color"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Red
        Panel3.Controls.Add(Panel4)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(txtStock)
        Panel3.Controls.Add(Label3)
        Panel3.Location = New Point(351, 2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(258, 60)
        Panel3.TabIndex = 2
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(Panel5)
        Panel4.Location = New Point(1, 59)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(256, 143)
        Panel4.TabIndex = 3
        ' 
        ' Panel5
        ' 
        Panel5.Location = New Point(8, 8)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(256, 143)
        Panel5.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Perpetua Titling MT", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(163, 16)
        Label4.Name = "Label4"
        Label4.Size = New Size(70, 25)
        Label4.TabIndex = 2
        Label4.Text = "Unid."
        ' 
        ' txtStock
        ' 
        txtStock.BackColor = Color.Red
        txtStock.BorderStyle = BorderStyle.FixedSingle
        txtStock.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStock.ForeColor = Color.White
        txtStock.Location = New Point(103, 18)
        txtStock.Name = "txtStock"
        txtStock.ReadOnly = True
        txtStock.Size = New Size(45, 29)
        txtStock.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Perpetua Titling MT", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(5, 16)
        Label3.Name = "Label3"
        Label3.Size = New Size(83, 25)
        Label3.TabIndex = 0
        Label3.Text = "STOCK"
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.Yellow
        Panel6.Controls.Add(btnCompra)
        Panel6.Controls.Add(txtCompra)
        Panel6.Controls.Add(txtCantidadCompra)
        Panel6.Controls.Add(Label11)
        Panel6.Controls.Add(Label10)
        Panel6.Location = New Point(352, 64)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(256, 143)
        Panel6.TabIndex = 4
        ' 
        ' btnCompra
        ' 
        btnCompra.BackColor = Color.Black
        btnCompra.Enabled = False
        btnCompra.FlatStyle = FlatStyle.Flat
        btnCompra.Location = New Point(36, 103)
        btnCompra.Name = "btnCompra"
        btnCompra.Size = New Size(196, 23)
        btnCompra.TabIndex = 4
        btnCompra.UseVisualStyleBackColor = False
        ' 
        ' txtCompra
        ' 
        txtCompra.Location = New Point(124, 62)
        txtCompra.Name = "txtCompra"
        txtCompra.Size = New Size(91, 23)
        txtCompra.TabIndex = 3
        ' 
        ' txtCantidadCompra
        ' 
        txtCantidadCompra.Location = New Point(102, 22)
        txtCantidadCompra.Name = "txtCantidadCompra"
        txtCantidadCompra.Size = New Size(62, 23)
        txtCantidadCompra.TabIndex = 2
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(32, 65)
        Label11.Name = "Label11"
        Label11.Size = New Size(86, 15)
        Label11.TabIndex = 1
        Label11.Text = "Precio Compra"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(32, 25)
        Label10.Name = "Label10"
        Label10.Size = New Size(55, 15)
        Label10.TabIndex = 0
        Label10.Text = "Cantidad"
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.Yellow
        Panel7.Controls.Add(btnVenta)
        Panel7.Controls.Add(txtVenta)
        Panel7.Controls.Add(txtCantidadVenta)
        Panel7.Controls.Add(Label13)
        Panel7.Controls.Add(Label12)
        Panel7.Location = New Point(351, 210)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(256, 143)
        Panel7.TabIndex = 4
        ' 
        ' btnVenta
        ' 
        btnVenta.BackColor = Color.Black
        btnVenta.Enabled = False
        btnVenta.FlatStyle = FlatStyle.Flat
        btnVenta.Location = New Point(33, 103)
        btnVenta.Name = "btnVenta"
        btnVenta.Size = New Size(196, 23)
        btnVenta.TabIndex = 5
        btnVenta.UseVisualStyleBackColor = False
        ' 
        ' txtVenta
        ' 
        txtVenta.Location = New Point(111, 56)
        txtVenta.Name = "txtVenta"
        txtVenta.ReadOnly = True
        txtVenta.Size = New Size(89, 23)
        txtVenta.TabIndex = 4
        ' 
        ' txtCantidadVenta
        ' 
        txtCantidadVenta.Location = New Point(94, 25)
        txtCantidadVenta.Name = "txtCantidadVenta"
        txtCantidadVenta.Size = New Size(62, 23)
        txtCantidadVenta.TabIndex = 3
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(33, 59)
        Label13.Name = "Label13"
        Label13.Size = New Size(72, 15)
        Label13.TabIndex = 1
        Label13.Text = "Precio Venta"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(33, 28)
        Label12.Name = "Label12"
        Label12.Size = New Size(55, 15)
        Label12.TabIndex = 0
        Label12.Text = "Cantidad"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveBorder
        ClientSize = New Size(609, 357)
        Controls.Add(Panel7)
        Controls.Add(Panel6)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Form1"
        Text = "Frávega"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        Panel7.ResumeLayout(False)
        Panel7.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents rbHeladera As RadioButton
    Friend WithEvents rbLavarropas As RadioButton
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents txtModelo As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnAlta As Button
    Friend WithEvents txtConsumo As TextBox
    Friend WithEvents txtCapacidad As TextBox
    Friend WithEvents comColor As ComboBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtStock As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents btnCompra As Button
    Friend WithEvents txtCompra As TextBox
    Friend WithEvents txtCantidadCompra As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents btnVenta As Button
    Friend WithEvents txtVenta As TextBox
    Friend WithEvents txtCantidadVenta As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label

End Class
