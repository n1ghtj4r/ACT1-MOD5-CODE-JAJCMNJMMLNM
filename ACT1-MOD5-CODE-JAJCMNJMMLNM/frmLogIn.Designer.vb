<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogIn
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblUserID = New Label()
        Me.lblPassword = New Label()
        Me.txtUserID = New TextBox()
        Me.txtPass = New TextBox()
        Me.cmdLogIn = New Button()
        Me.cmdCancel = New Button()
        Me.SuspendLayout()

        Me.lblUserID.AutoSize = True
        Me.lblUserID.Location = New Point(39, 39)
        Me.lblUserID.Name = "lblUserID"
        Me.lblUserID.Size = New Size(52, 15)
        Me.lblUserID.Text = "User ID:"

        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New Point(39, 79)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New Size(60, 15)
        Me.lblPassword.Text = "Password:"

        Me.txtUserID.Location = New Point(112, 36)
        Me.txtUserID.Name = "txtUserID"
        Me.txtUserID.Size = New Size(180, 23)
        Me.txtUserID.TabIndex = 0

        Me.txtPass.Location = New Point(112, 76)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = "*"c
        Me.txtPass.Size = New Size(180, 23)
        Me.txtPass.TabIndex = 1

        Me.cmdLogIn.Location = New Point(112, 117)
        Me.cmdLogIn.Name = "cmdLogIn"
        Me.cmdLogIn.Size = New Size(86, 29)
        Me.cmdLogIn.TabIndex = 2
        Me.cmdLogIn.Text = "Log-In"
        Me.cmdLogIn.UseVisualStyleBackColor = True

        Me.cmdCancel.Location = New Point(206, 117)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New Size(86, 29)
        Me.cmdCancel.TabIndex = 3
        Me.cmdCancel.Text = "Cancel"
        Me.cmdCancel.UseVisualStyleBackColor = True

        Me.AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(330, 175)
        Me.ControlBox = False
        Me.Controls.Add(Me.lblUserID)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtUserID)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.cmdLogIn)
        Me.Controls.Add(Me.cmdCancel)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogIn"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "User Log-In"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblUserID As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtUserID As TextBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents cmdLogIn As Button
    Friend WithEvents cmdCancel As Button
End Class
