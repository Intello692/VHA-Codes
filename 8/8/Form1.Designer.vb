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
        Text1 = New TextBox()
        Text2 = New TextBox()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        SuspendLayout()
        ' 
        ' Text1
        ' 
        Text1.Location = New Point(203, 74)
        Text1.Name = "Text1"
        Text1.Size = New Size(351, 23)
        Text1.TabIndex = 0
        ' 
        ' Text2
        ' 
        Text2.Location = New Point(203, 243)
        Text2.Name = "Text2"
        Text2.Size = New Size(351, 23)
        Text2.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(145, 122)
        Button1.Name = "Button1"
        Button1.Size = New Size(153, 55)
        Button1.TabIndex = 2
        Button1.Text = "Command1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(463, 122)
        Button2.Name = "Button2"
        Button2.Size = New Size(154, 55)
        Button2.TabIndex = 3
        Button2.Text = "Command3"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(304, 122)
        Button3.Name = "Button3"
        Button3.Size = New Size(153, 55)
        Button3.TabIndex = 4
        Button3.Text = "Command2"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(232, 287)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(68, 19)
        CheckBox1.TabIndex = 5
        CheckBox1.Text = "Check 1"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(340, 287)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(68, 19)
        CheckBox2.TabIndex = 6
        CheckBox2.Text = "Check 2"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(448, 287)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(68, 19)
        CheckBox3.TabIndex = 7
        CheckBox3.Text = "Check 3"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Text2)
        Controls.Add(Text1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Text1 As TextBox
    Friend WithEvents Text2 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox

End Class
