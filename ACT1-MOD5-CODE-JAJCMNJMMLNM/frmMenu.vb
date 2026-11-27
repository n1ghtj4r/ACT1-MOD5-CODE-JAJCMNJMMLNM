Public Class frmMenu

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        statusUser.Text = strUser
        statusDate.Text = DateTime.Now.ToString("M/d/yyyy")
        statusTime.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        OpenStudentInformation()
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        OpenUserInformation()
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        ExitProgram()
    End Sub

    Private Sub StudentInformationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StudentInformationToolStripMenuItem.Click
        OpenStudentInformation()
    End Sub

    Private Sub UserInformationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserInformationToolStripMenuItem.Click
        OpenUserInformation()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        ExitProgram()
    End Sub

    Private Sub OpenStudentInformation()
        MessageBox.Show("Student Information", "Main Menu", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub OpenUserInformation()
        MessageBox.Show("User Information", "Main Menu", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ExitProgram()
        Dim answer As DialogResult = MessageBox.Show("Do you really want to quit program?", "Exit Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If answer = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            ExitProgram()
        Else
            MyBase.OnFormClosing(e)
        End If
    End Sub

End Class
