Public Class Form1
    Private num1, num2, result As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        num1 = Val(txt1.Text)
        num2 = Val(txt2.Text)
        result = num1 / num2
        txt3.Text = result
    End Sub
End Class
