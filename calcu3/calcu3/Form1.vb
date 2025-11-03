Public Class Form1
    Private Inch As Double
    Private Centi As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Inch = Val(txt1.Text)
        Centi = Inch * 2.54
        txt2.Text = Centi
    End Sub
End Class
