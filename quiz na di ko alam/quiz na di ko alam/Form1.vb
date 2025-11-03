Public Class Form1
    Dim Pr1, Pr2, Pr3, Pr4 As String
    Dim Q1, Q2, Q3, Q4 As Integer
    Dim Amt1, Amt2, amt3, amt4 As Double
    Dim Total As Double

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Pr1 = 239.0
        Pr2 = 597.33
        Pr3 = 101.29
        Pr4 = 122.5

        Q1 = Val(Txtq1.Text)
        Q2 = Val(Txtq2.Text)
        Q3 = Val(Txtq3.Text)
        Q4 = Val(Txtq4.Text)

        Amt1 = Pr1 * Q1
        Amt2 = Pr2 * Q2
        amt3 = Pr3 * Q3

        Total = Amt1 + Amt2 + amt3 + amt4
        txttotal.Text = Total

    End Sub
End Class
