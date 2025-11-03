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
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        Text1 = New TextBox()
        Text2 = New TextBox()
        Text3 = New TextBox()
        SuspendLayout()
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(118, 107)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(68, 19)
        CheckBox1.TabIndex = 0
        CheckBox1.Text = "Check 1"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(118, 157)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(68, 19)
        CheckBox2.TabIndex = 1
        CheckBox2.Text = "Check 2"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(118, 202)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(71, 19)
        CheckBox3.TabIndex = 2
        CheckBox3.Text = "Check  3"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Text1
        ' 
        Text1.Location = New Point(241, 103)
        Text1.Name = "Text1"
        Text1.Size = New Size(205, 23)
        Text1.TabIndex = 3
        ' 
        ' Text2
        ' 
        Text2.Location = New Point(241, 153)
        Text2.Name = "Text2"
        Text2.Size = New Size(205, 23)
        Text2.TabIndex = 4
        ' 
        ' Text3
        ' 
        Text3.Location = New Point(241, 200)
        Text3.Name = "Text3"
        Text3.Size = New Size(205, 23)
        Text3.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1207, 665)
        Controls.Add(Text3)
        Controls.Add(Text2)
        Controls.Add(Text1)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Text1 As TextBox
    Friend WithEvents Text2 As TextBox
    Friend WithEvents Text3 As TextBox

End Class
