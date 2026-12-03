Imports Othala.Common
Imports Othala.Money.Interfaces

Public Class OthalaMoneyMain

	Public fHome As OthalaMoneyHome
	Public WithEvents fLogin As Login
	Public fBanking As Banking 
	Public fBudgeting As Budgeting
	Public fAccount As Account

	Private Sub OthalaMoneyMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

		SaveFormSettings

	End Sub

	Private Sub OthalaMoneyMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

		Try
			LoadFormSettings
			
			ShowLogin

		Catch DBex As DBConnectionException
			MessageBox.Show(
				"Unable to connect to the database",
				"Database Connection Error",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch ex As Exception 
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try



	End Sub
	Private Sub EnableNavControls(blnEnable As Boolean)
		For each c As Control In Me.SidePanel.Controls
			c.Enabled = blnEnable
		Next
	End Sub
	Public Sub ShowLogin
		EnableNavControls(False)
		fLogin = New Login
		fLogin.MdiParent = Me
		fLogin.Dock = DockStyle.Fill
		fLogin.Show

	End Sub
	Public Sub ShowAccount(LoadAccountId As Integer, AcctType As AccountTypes)
		If IsNothing(fAccount) Then
			fAccount = New Account
			fAccount.Text = "Account"
			fAccount.MdiParent = Me
			fAccount.Dock = DockStyle.Fill
			fAccount.AccountId = LoadAccountId
			fAccount.AccountType = AcctType
			fAccount.Show()
		Else
			fAccount.AccountId = LoadAccountId
			fAccount.AccountType = AcctType
			fAccount.BringToFront()
			fAccount.Show()
		End If
		fAccount.Refresh()

	End Sub
	Private Sub Authenticated() Handles fLogin.Authenticated
		If Not IsNothing(AuthUser) AndAlso AuthUser.IsAuthenticated Then
			
			SessionActive = True
			UserNameLabel.Visible = True
			UserNameLabel.Text = AuthUser.UserFirstName
			WelcomeLabel.Text = "Welcome"
			WelcomeLabel.Left = UserNameLabel.Left - WelcomeLabel.Width
			fLogin.Close
			fLogin.Dispose
			EnableNavControls(True)

			ShowCurrentForm

		End If
	End Sub

	Public Sub ShowCurrentForm
		Select Case CurrentForm 
				Case = "Banking"
					ShowBanking
				Case = "Budgeting"
					ShowBudgeting
				Case = "Home"
					ShowHome
			End Select
	End Sub

	Public Sub ShowHome
		If fHome Is Nothing Then
			fHome = New OthalaMoneyHome
			fHome.Text = "Home"
			fHome.MdiParent = Me
			fHome.Dock = DockStyle.Fill
			fHome.Show
		Else
			fHome.BringToFront
			fHome.Activate
		End If
		fHome.Refresh
		CurrentForm = "Home"
		SetButtons(CurrentForm)
	End Sub
	Public Sub ShowBanking
		If IsNothing(fBanking) Then
			fBanking = New Banking
			fBanking.Text = "Banking"
			fBanking.MdiParent = Me
			fBanking.Dock = DockStyle.Fill
			fBanking.Show
		Else
			fBanking.BringToFront
			fBanking.Activate
		End If
		fBanking.Refresh
		CurrentForm = "Banking"
		SetButtons(CurrentForm)
	End Sub
	Public Sub ShowBudgeting
		If IsNothing(fBudgeting) Then
			fBudgeting = New Budgeting
			fBudgeting.Text = "Budgeting"
			fBudgeting.MdiParent = Me
			fBudgeting.Dock = DockStyle.Fill
			fBudgeting.Show
		Else
			fBudgeting.BringToFront
			fBudgeting.Activate
		End If
		fBudgeting.Refresh
		CurrentForm = "Budgeting"
		SetButtons(CurrentForm)
	End Sub
	Private Sub LoadFormSettings
		If My.Settings.WindowState <> "Maximized" Then
			Me.WindowState = FormWindowState.Normal
			MaximizeImage.Image = My.Resources.MaximizeButton_Normal
		Else
			Me.WindowState = FormWindowState.Maximized
			MaximizeImage.Image = My.Resources.NormalizeButton_Normal
		End If
		Me.Top = My.Settings.LocationX
		Me.Left = My.Settings.LocationY
		Me.Height = My.Settings.Height
		Me.Width = My.Settings.Width
	End Sub
	Private Sub SaveFormSettings
		If Me.WindowState = FormWindowState.Maximized Then
			My.Settings.WindowState = "Maximized"
		ElseIf Me.WindowState = FormWindowState.Minimized Then
			My.Settings.WindowState = "Normal"
		Else
			My.Settings.WindowState = "Normal"
			My.Settings.LocationX = Me.Top
			My.Settings.LocationY = Me.Left
			My.Settings.Height = Me.Height
			My.Settings.Width = Me.Width
		End If
	End Sub

#Region " Move Form "

	Public MoveForm As Boolean
	Public MoveForm_MousePosition As Point

	Public Sub HeaderPanel_MouseDown(sender As Object, e As MouseEventArgs) Handles HeaderPanel.MouseDown ' Add more handles here (Example: PictureBox1.MouseDown)

		If e.Button = MouseButtons.Left Then
			MoveForm = True
			Me.Cursor = Cursors.NoMove2D
			MoveForm_MousePosition = e.Location
		End If

	End Sub

	Public Sub HeaderPanel_MouseMove(sender As Object, e As MouseEventArgs) Handles HeaderPanel.MouseMove ' Add more handles here (Example: PictureBox1.MouseMove)

		If MoveForm Then
			Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
		End If

	End Sub

	Public Sub HeaderPanel_MouseUp(sender As Object, e As MouseEventArgs) Handles HeaderPanel.MouseUp ' Add more handles here (Example: PictureBox1.MouseUp)

		If e.Button = MouseButtons.Left Then
			MoveForm = False
			Me.Cursor = Cursors.Default
		End If

	End Sub

	Private Sub MinimizeImage_Click(sender As Object, e As EventArgs) Handles MinimizeImage.Click
		Me.WindowState = FormWindowState.Minimized

	End Sub

	Private Sub MinimizeImage_MouseHover(sender As Object, e As EventArgs) Handles MinimizeImage.MouseHover
		MinimizeImage.Image = My.Resources.MinimizeButton_Hover
	End Sub

	Private Sub MinimizeImage_MouseLeave(sender As Object, e As EventArgs) Handles MinimizeImage.MouseLeave
		MinimizeImage.Image = My.Resources.MinimizeButton_Normal
	End Sub






#End Region

#Region "ControlBox Events"

	Private Sub CloseImage_Click(sender As Object, e As EventArgs) Handles CloseImage.Click
		Me.close
	End Sub

	Private Sub CloseImage_MouseHover(sender As Object, e As EventArgs) Handles CloseImage.MouseHover
		CloseImage.Image = My.Resources.CloseButton_Hover
	End Sub

	Private Sub CloseImage_MouseLeave(sender As Object, e As EventArgs) Handles CloseImage.MouseLeave
		CloseImage.Image = My.Resources.CloseButton_Normal
	End Sub

	Private Sub MaximizeImage_Click(sender As Object, e As EventArgs) Handles MaximizeImage.Click
		If Me.WindowState = FormWindowState.Maximized Then
			Me.WindowState = FormWindowState.Normal
			Me.Top = My.Settings.LocationX
			Me.Left = My.Settings.LocationY
			Me.Height = My.Settings.Height
			Me.Width = My.Settings.Width
			MaximizeImage.Image = My.Resources.MaximizeButton_Normal
		Else
			My.Settings.LocationX = Me.Top
			My.Settings.LocationY = Me.Left
			My.Settings.Height = Me.Height
			My.Settings.Width = Me.Width
			Me.WindowState = FormWindowState.Maximized
			MaximizeImage.Image = My.Resources.NormalizeButton_Normal
		End If
	End Sub

	Private Sub MaximizeImage_MouseHover(sender As Object, e As EventArgs) Handles MaximizeImage.MouseHover
		If Me.WindowState = FormWindowState.Maximized Then
			MaximizeImage.Image = My.Resources.NormalizeButton_Hover
		Else
			MaximizeImage.Image = My.Resources.MaximizeButton_Hover
		End If
	End Sub

	Private Sub MaximizeImage_MouseLeave(sender As Object, e As EventArgs) Handles MaximizeImage.MouseLeave
		If Me.WindowState = FormWindowState.Maximized Then
			MaximizeImage.Image = My.Resources.NormalizeButton_Normal

		Else
			MaximizeImage.Image = My.Resources.MaximizeButton_Normal
		End If
	End Sub
#End Region

	Private Sub UserNameLabel_Click(sender As Object, e As EventArgs) Handles UserNameLabel.Click
		'TODO: Show User Account screen
		MessageBox.Show("TODO: Show User Account screen")
	End Sub

	Private Sub NavButtonHome_MouseHover(sender As Object, e As EventArgs) Handles NavButtonHome.MouseHover
		NavButtonHome.FlatStyle=FlatStyle.Popup
		NavButtonHome.BackgroundImage=My.Resources.NavButtonBackground2
	End Sub

	Private Sub NavButtonHome_MouseLeave(sender As Object, e As EventArgs) Handles NavButtonHome.MouseLeave
		NavButtonHome.FlatStyle=FlatStyle.Flat
		NavButtonHome.BackgroundImage=My.Resources.NavButtonBackground1
	End Sub

	Private Sub NavButtonBanking_MouseHover(sender As Object, e As EventArgs) Handles NavButtonBanking.MouseHover
		NavButtonBanking.FlatStyle=FlatStyle.Popup
		NavButtonBanking.BackgroundImage=My.Resources.NavButtonBackground2
	End Sub

	Private Sub NavButtonBanking_MouseLeave(sender As Object, e As EventArgs) Handles NavButtonBanking.MouseLeave
		NavButtonBanking.FlatStyle=FlatStyle.Flat
		NavButtonBanking.BackgroundImage=My.Resources.NavButtonBackground1
	End Sub

	Private Sub NavButtonHome_Click(sender As Object, e As EventArgs) Handles NavButtonHome.Click
		ShowHome
	End Sub

	Private Sub NavButtonBanking_Click(sender As Object, e As EventArgs) Handles NavButtonBanking.Click
		ShowBanking
	End Sub
	Private Sub SetButtons(ActiveScreen As String)
		For Each b As Button In SidePanel.Controls
			If b.Text = ActiveScreen Then
				b.Image = My.Resources.NavButtonActive
			Else
				b.Image = Nothing
			End If
		Next

	End Sub

	Private Sub NavButtonBudgeting_Click(sender As Object, e As EventArgs) Handles NavButtonBudgeting.Click
		ShowBudgeting
	End Sub

	Private Sub NavButtonBudgeting_MouseHover(sender As Object, e As EventArgs) Handles NavButtonBudgeting.MouseHover
		NavButtonBudgeting.FlatStyle=FlatStyle.Popup
		NavButtonBudgeting.BackgroundImage=My.Resources.NavButtonBackground2
	End Sub

	Private Sub NavButtonBudgeting_MouseLeave(sender As Object, e As EventArgs) Handles NavButtonBudgeting.MouseLeave
		NavButtonBudgeting.FlatStyle=FlatStyle.Flat
		NavButtonBudgeting.BackgroundImage=My.Resources.NavButtonBackground1
	End Sub

	Private Sub UserNameLabel_MouseHover(sender As Object, e As EventArgs) Handles UserNameLabel.MouseHover
		UserNameLabel.ForeColor=Color.LightBlue  
	End Sub

	Private Sub UserNameLabel_MouseLeave(sender As Object, e As EventArgs) Handles UserNameLabel.MouseLeave
		UserNameLabel.ForeColor=Color.AliceBlue 
	End Sub
End Class