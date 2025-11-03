Public Class Form1
    Private price, service, yd, d As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        price = Val(txt1.Text)
        service = Val(txt2.Text)
        yd = Val(txt3.Text)
        d = (price - service) / yd
        txt4.Text = d
    End Sub
End Class
