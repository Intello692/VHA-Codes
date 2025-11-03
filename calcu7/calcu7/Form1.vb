Public Class Form1
    Private Sub check1_CheckedChanged(sender As Object, e As EventArgs) Handles check1.CheckedChanged
        Dim sMessage As String
        sMessage = "Check box 1 is clicked!"
        MsgBox(sMessage)
    End Sub

    Private Sub check2_CheckedChanged(sender As Object, e As EventArgs) Handles check2.CheckedChanged
        Dim sMessage As String
        sMessage = "Check box 2 is clicked!"
        MsgBox(sMessage)
    End Sub

    Private Sub check3_CheckedChanged(sender As Object, e As EventArgs) Handles check3.CheckedChanged
        Dim sMessage As String
        sMessage = "Check box 3 is clicked!"
        MsgBox(sMessage)
    End Sub
End Class
