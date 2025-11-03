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
        check1 = New CheckBox()
        check2 = New CheckBox()
        check3 = New CheckBox()
        SuspendLayout()
        ' 
        ' check1
        ' 
        check1.AutoSize = True
        check1.Location = New Point(51, 41)
        check1.Name = "check1"
        check1.Size = New Size(68, 19)
        check1.TabIndex = 1
        check1.Text = "Check 1"
        check1.UseVisualStyleBackColor = True
        ' 
        ' check2
        ' 
        check2.AutoSize = True
        check2.Location = New Point(51, 77)
        check2.Name = "check2"
        check2.Size = New Size(68, 19)
        check2.TabIndex = 2
        check2.Text = "Check 2"
        check2.UseVisualStyleBackColor = True
        ' 
        ' check3
        ' 
        check3.AutoSize = True
        check3.Location = New Point(51, 116)
        check3.Name = "check3"
        check3.Size = New Size(68, 19)
        check3.TabIndex = 3
        check3.Text = "Check 3"
        check3.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(209, 188)
        Controls.Add(check3)
        Controls.Add(check2)
        Controls.Add(check1)
        Name = "Form1"
        Text = "Checkbox1a"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents check1 As CheckBox
    Friend WithEvents check2 As CheckBox
    Friend WithEvents check3 As CheckBox

End Class
