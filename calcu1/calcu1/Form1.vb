Public Class Form1
    Private Dollar As Double
    Private Price As Double

    Private Sub Command1_Click(sender As Object, e As EventArgs) Handles Command1.Click
        Dollar = Val(text1.Text)
        Price = Dollar * 56.47
        text2.Text = Price

    End Sub
End Class

