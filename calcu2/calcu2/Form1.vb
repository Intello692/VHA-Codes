Public Class Form1
    Private Fahrenheit As Double
    Private Celsius As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Fahrenheit = Val(txt1.Text)
        Celsius = 5 / 9 * (Fahrenheit - 32)
        txt2.Text = Celsius

    End Sub
End Class
