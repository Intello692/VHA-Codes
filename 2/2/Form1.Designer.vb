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
        Button1 = New Button()
        Text2 = New TextBox()
        Button2 = New Button()
        SuspendLayout()
        ' 
        ' Text1
        ' 
        Text1.Location = New Point(174, 78)
        Text1.Name = "Text1"
        Text1.Size = New Size(328, 23)
        Text1.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(251, 119)
        Button1.Name = "Button1"
        Button1.Size = New Size(177, 69)
        Button1.TabIndex = 1
        Button1.Text = "Command1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Text2
        ' 
        Text2.Location = New Point(174, 245)
        Text2.Name = "Text2"
        Text2.Size = New Size(328, 23)
        Text2.TabIndex = 2
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(251, 287)
        Button2.Name = "Button2"
        Button2.Size = New Size(177, 69)
        Button2.TabIndex = 3
        Button2.Text = "Command2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button2)
        Controls.Add(Text2)
        Controls.Add(Button1)
        Controls.Add(Text1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Text1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Text2 As TextBox
    Friend WithEvents Button2 As Button

End Class
