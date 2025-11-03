Public Class Form1
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        Dim sOption As String
        sOption = "Option button 1 is clicked!"
        txt1.Text = sOption
    End Sub
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        Dim sOption As String
        sOption = "Option button 2 is clicked!"
        txt1.Text = sOption
    End Sub
    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        Dim sOption As String
        sOption = "Option button 3 is clicked!"
        txt1.Text = sOption
    End Sub
End Class
