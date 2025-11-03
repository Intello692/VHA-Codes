Public Class Form1
    Private r, suc, i, eoq As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        r = Val(txt1.Text)
        suc = Val(txt2.Text)
        i = Val(txt3.Text)
        eoq = Math.Sqrt(2 * r * suc / i)
        txt4.Text = eoq
    End Sub
End Class
