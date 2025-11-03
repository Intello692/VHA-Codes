<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Button1 = New Button()
        txttotal = New TextBox()
        Label13 = New Label()
        amt4 = New TextBox()
        amt3 = New TextBox()
        Amt2 = New TextBox()
        Amt1 = New TextBox()
        Txtq4 = New TextBox()
        Txtq3 = New TextBox()
        Txtq2 = New TextBox()
        Txtq1 = New TextBox()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(28, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 15)
        Label1.TabIndex = 0
        Label1.Text = "Description"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(163, 18)
        Label2.Name = "Label2"
        Label2.Size = New Size(58, 15)
        Label2.TabIndex = 1
        Label2.Text = "Unit Price"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(283, 18)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 15)
        Label3.TabIndex = 2
        Label3.Text = "Quantity"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(396, 18)
        Label4.Name = "Label4"
        Label4.Size = New Size(51, 15)
        Label4.TabIndex = 3
        Label4.Text = "Amount"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(36, 81)
        Label5.Name = "Label5"
        Label5.Size = New Size(58, 15)
        Label5.TabIndex = 4
        Label5.Text = "Hard Disk"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(8, 9)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(484, 54)
        Panel1.TabIndex = 5
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(txttotal)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(Amt4)
        Panel2.Controls.Add(Amt3)
        Panel2.Controls.Add(Amt2)
        Panel2.Controls.Add(Amt1)
        Panel2.Controls.Add(Txtq4)
        Panel2.Controls.Add(Txtq3)
        Panel2.Controls.Add(Txtq2)
        Panel2.Controls.Add(Txtq1)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(Label10)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(Label8)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(Panel1)
        Panel2.Controls.Add(Label5)
        Panel2.Location = New Point(66, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(505, 298)
        Panel2.TabIndex = 6
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(21, 237)
        Button1.Name = "Button1"
        Button1.Size = New Size(208, 47)
        Button1.TabIndex = 23
        Button1.Text = "Compute Total"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' txttotal
        ' 
        txttotal.Location = New Point(384, 250)
        txttotal.Name = "txttotal"
        txttotal.Size = New Size(91, 23)
        txttotal.TabIndex = 22
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(291, 253)
        Label13.Name = "Label13"
        Label13.Size = New Size(39, 15)
        Label13.TabIndex = 21
        Label13.Text = "TOTAL"
        ' 
        ' Amt4
        ' 
        Amt4.Location = New Point(384, 211)
        Amt4.Name = "Amt4"
        Amt4.Size = New Size(91, 23)
        Amt4.TabIndex = 20
        ' 
        ' Amt3
        ' 
        Amt3.Location = New Point(384, 167)
        Amt3.Name = "Amt3"
        Amt3.Size = New Size(91, 23)
        Amt3.TabIndex = 19
        ' 
        ' Amt2
        ' 
        Amt2.Location = New Point(384, 119)
        Amt2.Name = "Amt2"
        Amt2.Size = New Size(91, 23)
        Amt2.TabIndex = 18
        ' 
        ' Amt1
        ' 
        Amt1.Location = New Point(384, 78)
        Amt1.Name = "Amt1"
        Amt1.Size = New Size(91, 23)
        Amt1.TabIndex = 17
        ' 
        ' Txtq4
        ' 
        Txtq4.Location = New Point(270, 211)
        Txtq4.Name = "Txtq4"
        Txtq4.Size = New Size(90, 23)
        Txtq4.TabIndex = 16
        ' 
        ' Txtq3
        ' 
        Txtq3.Location = New Point(270, 167)
        Txtq3.Name = "Txtq3"
        Txtq3.Size = New Size(90, 23)
        Txtq3.TabIndex = 15
        ' 
        ' Txtq2
        ' 
        Txtq2.Location = New Point(270, 120)
        Txtq2.Name = "Txtq2"
        Txtq2.Size = New Size(90, 23)
        Txtq2.TabIndex = 14
        ' 
        ' Txtq1
        ' 
        Txtq1.Location = New Point(270, 78)
        Txtq1.Name = "Txtq1"
        Txtq1.Size = New Size(90, 23)
        Txtq1.TabIndex = 13
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(172, 214)
        Label12.Name = "Label12"
        Label12.Size = New Size(40, 15)
        Label12.TabIndex = 12
        Label12.Text = "122.50"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(172, 175)
        Label11.Name = "Label11"
        Label11.Size = New Size(40, 15)
        Label11.TabIndex = 11
        Label11.Text = "101.29"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(172, 127)
        Label10.Name = "Label10"
        Label10.Size = New Size(40, 15)
        Label10.TabIndex = 10
        Label10.Text = "597.33"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(171, 81)
        Label9.Name = "Label9"
        Label9.Size = New Size(40, 15)
        Label9.TabIndex = 9
        Label9.Text = "239.00"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(33, 214)
        Label8.Name = "Label8"
        Label8.Size = New Size(53, 15)
        Label8.TabIndex = 8
        Label8.Text = "CD Drive"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(36, 172)
        Label7.Name = "Label7"
        Label7.Size = New Size(49, 15)
        Label7.TabIndex = 7
        Label7.Text = "Modem"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(36, 128)
        Label6.Name = "Label6"
        Label6.Size = New Size(50, 15)
        Label6.TabIndex = 6
        Label6.Text = "Monitor"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel2)
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Txtq4 As TextBox
    Friend WithEvents Txtq3 As TextBox
    Friend WithEvents Txtq2 As TextBox
    Friend WithEvents Txtq1 As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Amt1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents txttotal As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Amt4 As TextBox
    Friend WithEvents Amt3 As TextBox
    Friend WithEvents Amt2 As TextBox

End Class
