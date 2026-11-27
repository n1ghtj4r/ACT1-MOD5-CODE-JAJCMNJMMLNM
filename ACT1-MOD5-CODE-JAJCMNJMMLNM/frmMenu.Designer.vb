<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMenu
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
        components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New MenuStrip()
        Me.FileToolStripMenuItem = New ToolStripMenuItem()
        Me.StudentInformationToolStripMenuItem = New ToolStripMenuItem()
        Me.separatorMenu = New ToolStripSeparator()
        Me.UserInformationToolStripMenuItem = New ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New ToolStripMenuItem()
        Me.ToolStrip1 = New ToolStrip()
        Me.ToolStripButton1 = New ToolStripButton()
        Me.ToolStripButton2 = New ToolStripButton()
        Me.ToolStripButton3 = New ToolStripButton()
        Me.StatusStrip1 = New StatusStrip()
        Me.statusUser = New ToolStripStatusLabel()
        Me.statusDate = New ToolStripStatusLabel()
        Me.statusTime = New ToolStripStatusLabel()
        Me.Timer1 = New Timer(components)

        Me.MenuStrip1.Items.AddRange(New ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New Size(800, 24)

        Me.FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {Me.StudentInformationToolStripMenuItem, Me.separatorMenu, Me.UserInformationToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"

        Me.StudentInformationToolStripMenuItem.Name = "StudentInformationToolStripMenuItem"
        Me.StudentInformationToolStripMenuItem.Size = New Size(180, 22)
        Me.StudentInformationToolStripMenuItem.Text = "Student Information"

        Me.separatorMenu.Name = "separatorMenu"
        Me.separatorMenu.Size = New Size(177, 6)

        Me.UserInformationToolStripMenuItem.Name = "UserInformationToolStripMenuItem"
        Me.UserInformationToolStripMenuItem.Size = New Size(180, 22)
        Me.UserInformationToolStripMenuItem.Text = "User Information"

        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New Size(180, 22)
        Me.ExitToolStripMenuItem.Text = "Exit Program"

        Me.ToolStrip1.Items.AddRange(New ToolStripItem() {Me.ToolStripButton1, Me.ToolStripButton2, Me.ToolStripButton3})
        Me.ToolStrip1.Location = New Point(0, 24)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New Size(800, 25)

        Me.ToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New Size(64, 22)
        Me.ToolStripButton1.Text = "Students"

        Me.ToolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Text
        Me.ToolStripButton2.Name = "ToolStripButton2"
        Me.ToolStripButton2.Size = New Size(48, 22)
        Me.ToolStripButton2.Text = "Users"

        Me.ToolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Text
        Me.ToolStripButton3.Name = "ToolStripButton3"
        Me.ToolStripButton3.Size = New Size(31, 22)
        Me.ToolStripButton3.Text = "Exit"

        Me.StatusStrip1.Items.AddRange(New ToolStripItem() {Me.statusUser, Me.statusDate, Me.statusTime})
        Me.StatusStrip1.Location = New Point(0, 428)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New Size(800, 22)

        Me.statusUser.Name = "statusUser"
        Me.statusUser.Size = New Size(267, 17)
        Me.statusUser.Spring = True

        Me.statusDate.Name = "statusDate"
        Me.statusDate.Size = New Size(267, 17)
        Me.statusDate.Spring = True

        Me.statusTime.Name = "statusTime"
        Me.statusTime.Size = New Size(267, 17)
        Me.statusTime.Spring = True

        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000

        Me.AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(800, 450)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "frmMenu"
        Me.Text = "Main Menu"
        Me.WindowState = FormWindowState.Maximized
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StudentInformationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents separatorMenu As ToolStripSeparator
    Friend WithEvents UserInformationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents ToolStripButton2 As ToolStripButton
    Friend WithEvents ToolStripButton3 As ToolStripButton
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents statusUser As ToolStripStatusLabel
    Friend WithEvents statusDate As ToolStripStatusLabel
    Friend WithEvents statusTime As ToolStripStatusLabel
    Friend WithEvents Timer1 As Timer
End Class
