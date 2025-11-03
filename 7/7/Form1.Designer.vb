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
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton3 = New RadioButton()
        Text2 = New TextBox()
        Text3 = New TextBox()
        Text1 = New TextBox()
        SuspendLayout()
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(138, 118)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(71, 19)
        RadioButton1.TabIndex = 0
        RadioButton1.TabStop = True
        RadioButton1.Text = "Option 1"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(138, 157)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(71, 19)
        RadioButton2.TabIndex = 1
        RadioButton2.TabStop = True
        RadioButton2.Text = "Option 2"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Location = New Point(138, 196)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(71, 19)
        RadioButton3.TabIndex = 2
        RadioButton3.TabStop = True
        RadioButton3.Text = "Option 3"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' Text2
        ' 
        Text2.Location = New Point(287, 157)
        Text2.Name = "Text2"
        Text2.Size = New Size(217, 23)
        Text2.TabIndex = 3
        ' 
        ' Text3
        ' 
        Text3.Location = New Point(287, 196)
        Text3.Name = "Text3"
        Text3.Size = New Size(217, 23)
        Text3.TabIndex = 4
        ' 
        ' Text1
        ' 
        Text1.Location = New Point(287, 118)
        Text1.Name = "Text1"
        Text1.Size = New Size(217, 23)
        Text1.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Text1)
        Controls.Add(Text3)
        Controls.Add(Text2)
        Controls.Add(RadioButton3)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents Text2 As TextBox
    Friend WithEvents Text3 As TextBox
    Friend WithEvents Text1 As TextBox

End Class
