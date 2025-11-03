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
        txt1 = New TextBox()
        txt2 = New TextBox()
        Button1 = New Button()
        txt3 = New TextBox()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(17, 31)
        txt1.Name = "txt1"
        txt1.Size = New Size(149, 23)
        txt1.TabIndex = 0
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(229, 31)
        txt2.Name = "txt2"
        txt2.Size = New Size(149, 23)
        txt2.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(99, 80)
        Button1.Name = "Button1"
        Button1.Size = New Size(178, 35)
        Button1.TabIndex = 2
        Button1.Text = "Compute"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' txt3
        ' 
        txt3.Location = New Point(128, 140)
        txt3.Name = "txt3"
        txt3.Size = New Size(118, 23)
        txt3.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(194, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(12, 15)
        Label1.TabIndex = 4
        Label1.Text = "/"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(392, 185)
        Controls.Add(Label1)
        Controls.Add(txt3)
        Controls.Add(Button1)
        Controls.Add(txt2)
        Controls.Add(txt1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txt1 As TextBox
    Friend WithEvents txt2 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents txt3 As TextBox
    Friend WithEvents Label1 As Label

End Class
