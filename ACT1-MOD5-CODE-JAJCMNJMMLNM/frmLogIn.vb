Public Class frmLogIn

    Private Sub frmLogIn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUserID.Text = ""
        txtPass.Text = ""
        txtUserID.Focus()
    End Sub

    Private Sub cmdLogIn_Click(sender As Object, e As EventArgs) Handles cmdLogIn.Click
        If txtUserID.Text = "001" AndAlso txtPass.Text = "1234" Then
            strUser = "Administrator"
            Hide()
            frmMenu.Show()
        Else
            MessageBox.Show("Invalid User ID and Password!", "Log-In", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtUserID.Text = ""
            txtPass.Text = ""
            txtUserID.Focus()
        End If
    End Sub

    Private Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click
        Dim result As DialogResult = MessageBox.Show("Do you really want to quit program?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class
