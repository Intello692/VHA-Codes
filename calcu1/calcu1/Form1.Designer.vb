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
        Command1 = New Button()
        text1 = New TextBox()
        text2 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Command1
        ' 
        Command1.Location = New Point(328, 221)
        Command1.Name = "Command1"
        Command1.Size = New Size(209, 41)
        Command1.TabIndex = 2
        Command1.Text = "Convert"
        Command1.UseVisualStyleBackColor = True
        ' 
        ' text1
        ' 
        text1.Location = New Point(328, 178)
        text1.Name = "text1"
        text1.Size = New Size(209, 23)
        text1.TabIndex = 3
        ' 
        ' text2
        ' 
        text2.Location = New Point(328, 278)
        text2.Name = "text2"
        text2.Size = New Size(209, 23)
        text2.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(155, 181)
        Label1.Name = "Label1"
        Label1.Size = New Size(103, 15)
        Label1.TabIndex = 5
        Label1.Text = "Enter the dollar(s):"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(155, 234)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 15)
        Label2.TabIndex = 6
        Label2.Text = "$ 1 dollar = P56.47"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(155, 281)
        Label3.Name = "Label3"
        Label3.Size = New Size(152, 15)
        Label3.TabIndex = 7
        Label3.Text = "The Peso rate conversion is:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(610, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(text2)
        Controls.Add(text1)
        Controls.Add(Command1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Command1 As Button
    Friend WithEvents text1 As TextBox
    Friend WithEvents text2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label

End Class
