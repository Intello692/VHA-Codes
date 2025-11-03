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
        txt3 = New TextBox()
        txt2 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Button1 = New Button()
        txt4 = New TextBox()
        Label5 = New Label()
        SuspendLayout()
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(46, 103)
        txt1.Name = "txt1"
        txt1.Size = New Size(125, 23)
        txt1.TabIndex = 0
        ' 
        ' txt3
        ' 
        txt3.Location = New Point(339, 103)
        txt3.Name = "txt3"
        txt3.Size = New Size(125, 23)
        txt3.TabIndex = 1
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(193, 103)
        txt2.Name = "txt2"
        txt2.Size = New Size(125, 23)
        txt2.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(35, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(136, 15)
        Label1.TabIndex = 3
        Label1.Text = "Enter the following data:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(89, 75)
        Label2.Name = "Label2"
        Label2.Size = New Size(33, 15)
        Label2.TabIndex = 4
        Label2.Text = "Price"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(231, 75)
        Label3.Name = "Label3"
        Label3.Size = New Size(44, 15)
        Label3.TabIndex = 5
        Label3.Text = "Service"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(339, 75)
        Label4.Name = "Label4"
        Label4.Size = New Size(108, 15)
        Label4.TabIndex = 6
        Label4.Text = "Yearly Depreciation"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(156, 194)
        Button1.Name = "Button1"
        Button1.Size = New Size(148, 35)
        Button1.TabIndex = 7
        Button1.Text = "Compute"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' txt4
        ' 
        txt4.Location = New Point(162, 264)
        txt4.Name = "txt4"
        txt4.Size = New Size(125, 23)
        txt4.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(46, 267)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 15)
        Label5.TabIndex = 9
        Label5.Text = "The Depreciation is:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(495, 450)
        Controls.Add(Label5)
        Controls.Add(txt4)
        Controls.Add(Button1)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txt2)
        Controls.Add(txt3)
        Controls.Add(txt1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txt1 As TextBox
    Friend WithEvents txt3 As TextBox
    Friend WithEvents txt2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents txt4 As TextBox
    Friend WithEvents Label5 As Label

End Class
