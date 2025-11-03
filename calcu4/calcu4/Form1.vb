Public Class Form1
    Private radius As Double
    Private sphere As Double
    Private pi As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        radius = Val(txt1.Text)
        pi = 3.1416
        sphere = 4 / 3 * pi * (radius ^ 3)
        txt2.Text = sphere
    End Sub
End Class
