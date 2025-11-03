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
        txt1 = New TextBox()
        Label3 = New Label()
        txt2 = New TextBox()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(160, 180)
        Label1.Name = "Label1"
        Label1.Size = New Size(92, 15)
        Label1.TabIndex = 0
        Label1.Text = "Enter the radius:"
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(286, 177)
        txt1.Name = "txt1"
        txt1.Size = New Size(198, 23)
        txt1.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(173, 269)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 15)
        Label3.TabIndex = 4
        Label3.Text = "The Sphere is:"
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(286, 269)
        txt2.Name = "txt2"
        txt2.Size = New Size(198, 23)
        txt2.TabIndex = 5
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(331, 225)
        Button1.Name = "Button1"
        Button1.Size = New Size(89, 33)
        Button1.TabIndex = 6
        Button1.Text = "Convert"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(596, 457)
        Controls.Add(Button1)
        Controls.Add(txt2)
        Controls.Add(Label3)
        Controls.Add(txt1)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txt1 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt2 As TextBox
    Friend WithEvents Button1 As Button

End Class
