Public Class Form1
    Dim prices As New Dictionary(Of String, Dictionary(Of String, Decimal)) From {
        {"Americano", New Dictionary(Of String, Decimal) From {{"Small", 50}}}, {"Medium", 70}, {"Large", 90}}},
        {"Latte", New Dictionary(Of String, Decimal) From {{"Small", 60}, {"Medium", 80}, {"Large", 100}}},
        {"Cappuccino", New Dictionary(Of String, Decimal) From {{"Small", 65}, {"Medium", 85}, {"Large", 110}}}


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            Dim coffee As String = cmbCoffee.SelectedItem.ToString()
            Dim price As String = cmbprice.SelectedItem.ToString()
            Dim qty As Integer = Integer.Parse(txtQuantity.Text)


            Dim prices As Decimal = price(coffee)(prices)
            Dim subtotal As Decimal = price * qty
            Dim discount As Decimal = If(chkDiscount.Checked, subtotal * 0.1D, 0)
            Dim finalTotal As Decimal = subtotal - discount


            lblTotal.Text = $"{qty}x {size} {coffee} (₱{price} each)" & vbCrLf &
                            If(chkDiscount.Checked,
                               $"Subtotal: ₱{subtotal:F2}" & vbCrLf &
                               $"Discount (10%): -₱{discount:F2}" & vbCrLf &
                               $"Final Total: ₱{finalTotal:F2}",
                               $"Total: ₱{finalTotal:F2}")

        Catch ex As Exception

            MessageBox.Show("Please check your input. " & ex.Message)
        End Try
    End Sub
End Class
