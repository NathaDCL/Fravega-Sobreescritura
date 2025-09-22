Public Class Form1
    Dim heladera As HELADERA
    Dim lavarropas As LAVARROPAS


    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If rbHeladera.Checked = False And rbLavarropas.Checked = False Then
            MsgBox("Error, elija un tipo de electrodoméstico", vbOKOnly + vbExclamation)
            btnCompra.Enabled = False
        Else
            If (txtModelo.Text = "" Or txtDescripcion.Text = "" Or (comColor.Text = "" And rbHeladera.Checked = True) Or Val(txtCapacidad.Text) <= 0 Or Val(txtConsumo.Text) <= 0) Then
                MsgBox("Error, datos incorrectos o faltantes", vbOKOnly + vbExclamation)
                btnCompra.Enabled = False
            Else
                If rbHeladera.Checked = True Then
                    heladera = New HELADERA(Val(txtCapacidad.Text), Val(txtConsumo.Text), comColor.Text, txtModelo.Text, txtDescripcion.Text, Val(txtStock.Text), Val(txtCompra.Text))

                End If
                If rbLavarropas.Checked = True Then

                    lavarropas = New LAVARROPAS(Val(txtCapacidad.Text), Val(txtConsumo.Text), comColor.Text, txtModelo.Text, txtDescripcion.Text, Val(txtStock.Text), Val(txtCompra.Text))

                End If
                MsgBox("Electrodoméstico dado de alta")
                btnCompra.Enabled = True
            End If


        End If
    End Sub

    Private Sub rbHeladera_CheckedChanged(sender As Object, e As EventArgs) Handles rbHeladera.CheckedChanged
        If (Val(txtStock.Text) > 0) Then
            txtStock.Text = 0
            heladera.Stockk = 0
            btnCompra.Enabled = False
            btnVenta.Enabled = False
        End If
        If rbHeladera.Checked = True Then
            comColor.Enabled = True

        End If


    End Sub

    Private Sub rbLavarropas_CheckedChanged(sender As Object, e As EventArgs) Handles rbLavarropas.CheckedChanged
        If (Val(txtStock.Text) > 0) Then
            txtStock.Text = 0
            lavarropas.Stockk = 0
            btnCompra.Enabled = False
            btnVenta.Enabled = False
        End If
        If rbLavarropas.Checked = True Then
            comColor.Enabled = False
            comColor.Text = Nothing

        End If
    End Sub

    Private Sub btnCompra_Click(sender As Object, e As EventArgs) Handles btnCompra.Click
        If (txtCompra.Text = Nothing Or txtCantidadCompra.Text = Nothing) Then
            MsgBox("Error, datos insuficientes", vbOKOnly + vbExclamation)
        Else
            If rbHeladera.Checked = True Then
                heladera.Comprar(Val(txtCantidadCompra.Text), Val(txtCompra.Text))
                heladera.Sorteo(Val(txtCantidadCompra.Text))
                txtStock.Text = heladera.Stockk

            End If
            If rbLavarropas.Checked = True Then
                lavarropas.Comprar(Val(txtCantidadCompra.Text), Val(txtCompra.Text))
                lavarropas.Sorteo(Val(txtCantidadCompra.Text))
                txtStock.Text = lavarropas.Stockk

            End If
            MsgBox("Compra realizada con éxito", vbOKOnly + vbInformation)
            btnVenta.Enabled = True
        End If
    End Sub

    Private Sub btnVenta_Click(sender As Object, e As EventArgs) Handles btnVenta.Click

        If (txtCantidadVenta.Text = Nothing) Then
            MsgBox("Error, datos insuficientes", vbOKOnly + vbExclamation)
        Else
            If rbHeladera.Checked = True Then
                txtVenta.Text = heladera.PrecioDeVenta()
                If (heladera.Vender(Val(txtCantidadVenta.Text))) = True Then
                    txtStock.Text = heladera.Stockk
                    MsgBox("Venta realizada con éxito", vbOKOnly + vbInformation)
                Else
                    MsgBox("Venta imposible", vbOKOnly + vbExclamation)
                End If

            End If
            If rbLavarropas.Checked = True Then
                txtVenta.Text = lavarropas.PrecioDeVenta(Val(txtStock.Text))
                If (lavarropas.Vender(Val(txtCantidadVenta.Text))) = True Then
                    txtStock.Text = lavarropas.Stockk
                    MsgBox("Venta realizada con éxito", vbOKOnly + vbInformation)
                Else
                    MsgBox("Venta imposible", vbOKOnly + vbExclamation)
                End If

            End If

        End If
    End Sub
End Class
