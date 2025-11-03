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
        txt3 = New TextBox()
        txt4 = New TextBox()
        Button1 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        SuspendLayout()
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(123, 121)
        txt1.Name = "txt1"
        txt1.Size = New Size(140, 23)
        txt1.TabIndex = 0
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(297, 121)
        txt2.Name = "txt2"
        txt2.Size = New Size(140, 23)
        txt2.TabIndex = 1
        ' 
        ' txt3
        ' 
        txt3.Location = New Point(465, 121)
        txt3.Name = "txt3"
        txt3.Size = New Size(140, 23)
        txt3.TabIndex = 2
        ' 
        ' txt4
        ' 
        txt4.Location = New Point(297, 259)
        txt4.Name = "txt4"
        txt4.Size = New Size(140, 23)
        txt4.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(305, 178)
        Button1.Name = "Button1"
        Button1.Size = New Size(132, 42)
        Button1.TabIndex = 4
        Button1.Text = "Compute"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(123, 58)
        Label1.Name = "Label1"
        Label1.Size = New Size(136, 15)
        Label1.TabIndex = 5
        Label1.Text = "Enter the following data:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(155, 93)
        Label2.Name = "Label2"
        Label2.Size = New Size(75, 15)
        Label2.TabIndex = 6
        Label2.Text = "Requirement"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(333, 93)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 15)
        Label3.TabIndex = 7
        Label3.Text = "Set Up Cost"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(507, 93)
        Label4.Name = "Label4"
        Label4.Size = New Size(57, 15)
        Label4.TabIndex = 8
        Label4.Text = "Inventory"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(139, 262)
        Label5.Name = "Label5"
        Label5.Size = New Size(141, 15)
        Label5.TabIndex = 9
        Label5.Text = "Economic order quantity:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Controls.Add(txt4)
        Controls.Add(txt3)
        Controls.Add(txt2)
        Controls.Add(txt1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txt1 As TextBox
    Friend WithEvents txt2 As TextBox
    Friend WithEvents txt3 As TextBox
    Friend WithEvents txt4 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label

End Class
