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
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Text1 = New TextBox()
        Text2 = New TextBox()
        Text3 = New TextBox()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(39, 90)
        Button1.Name = "Button1"
        Button1.Size = New Size(224, 80)
        Button1.TabIndex = 0
        Button1.Text = "Command1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(41, 186)
        Button2.Name = "Button2"
        Button2.Size = New Size(222, 80)
        Button2.TabIndex = 1
        Button2.Text = "Command2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(41, 287)
        Button3.Name = "Button3"
        Button3.Size = New Size(222, 80)
        Button3.TabIndex = 2
        Button3.Text = "Command3"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Text1
        ' 
        Text1.Location = New Point(319, 120)
        Text1.Name = "Text1"
        Text1.Size = New Size(350, 23)
        Text1.TabIndex = 3
        ' 
        ' Text2
        ' 
        Text2.Location = New Point(319, 216)
        Text2.Name = "Text2"
        Text2.Size = New Size(350, 23)
        Text2.TabIndex = 4
        ' 
        ' Text3
        ' 
        Text3.Location = New Point(319, 317)
        Text3.Name = "Text3"
        Text3.Size = New Size(350, 23)
        Text3.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Text3)
        Controls.Add(Text2)
        Controls.Add(Text1)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Text1 As TextBox
    Friend WithEvents Text2 As TextBox
    Friend WithEvents Text3 As TextBox

End Class
