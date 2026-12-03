<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OthalaMoneyMain
	Inherits System.Windows.Forms.Form

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()> _
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
	<System.Diagnostics.DebuggerStepThrough()> _
	Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OthalaMoneyMain))
		Me.SidePanel = New System.Windows.Forms.Panel()
		Me.NavButtonBudgeting = New System.Windows.Forms.Button()
		Me.NavButtonBanking = New System.Windows.Forms.Button()
		Me.NavButtonHome = New System.Windows.Forms.Button()
		Me.HeaderPanel = New System.Windows.Forms.Panel()
		Me.WelcomeLabel = New System.Windows.Forms.Label()
		Me.LogoImage = New System.Windows.Forms.PictureBox()
		Me.UserNameLabel = New System.Windows.Forms.Label()
		Me.MinimizeImage = New System.Windows.Forms.PictureBox()
		Me.MaximizeImage = New System.Windows.Forms.PictureBox()
		Me.CloseImage = New System.Windows.Forms.PictureBox()
		Me.SidePanel.SuspendLayout
		Me.HeaderPanel.SuspendLayout
		CType(Me.LogoImage,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.MinimizeImage,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.MaximizeImage,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.CloseImage,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'SidePanel
		'
		Me.SidePanel.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.NavButtonBackground1
		Me.SidePanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.SidePanel.Controls.Add(Me.NavButtonBudgeting)
		Me.SidePanel.Controls.Add(Me.NavButtonBanking)
		Me.SidePanel.Controls.Add(Me.NavButtonHome)
		Me.SidePanel.Dock = System.Windows.Forms.DockStyle.Left
		Me.SidePanel.Location = New System.Drawing.Point(0, 47)
		Me.SidePanel.Name = "SidePanel"
		Me.SidePanel.Size = New System.Drawing.Size(143, 497)
		Me.SidePanel.TabIndex = 2
		'
		'NavButtonBudgeting
		'
		Me.NavButtonBudgeting.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.NavButtonBackground1
		Me.NavButtonBudgeting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.NavButtonBudgeting.Dock = System.Windows.Forms.DockStyle.Top
		Me.NavButtonBudgeting.FlatAppearance.BorderSize = 0
		Me.NavButtonBudgeting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.NavButtonBudgeting.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.NavButtonBudgeting.ForeColor = System.Drawing.Color.DarkGray
		Me.NavButtonBudgeting.ImageAlign = System.Drawing.ContentAlignment.TopRight
		Me.NavButtonBudgeting.Location = New System.Drawing.Point(0, 54)
		Me.NavButtonBudgeting.Name = "NavButtonBudgeting"
		Me.NavButtonBudgeting.Size = New System.Drawing.Size(143, 27)
		Me.NavButtonBudgeting.TabIndex = 2
		Me.NavButtonBudgeting.Text = "Budgeting"
		Me.NavButtonBudgeting.UseVisualStyleBackColor = true
		'
		'NavButtonBanking
		'
		Me.NavButtonBanking.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.NavButtonBackground1
		Me.NavButtonBanking.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.NavButtonBanking.Dock = System.Windows.Forms.DockStyle.Top
		Me.NavButtonBanking.FlatAppearance.BorderSize = 0
		Me.NavButtonBanking.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.NavButtonBanking.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.NavButtonBanking.ForeColor = System.Drawing.Color.DarkGray
		Me.NavButtonBanking.ImageAlign = System.Drawing.ContentAlignment.TopRight
		Me.NavButtonBanking.Location = New System.Drawing.Point(0, 27)
		Me.NavButtonBanking.Name = "NavButtonBanking"
		Me.NavButtonBanking.Size = New System.Drawing.Size(143, 27)
		Me.NavButtonBanking.TabIndex = 1
		Me.NavButtonBanking.Text = "Banking"
		Me.NavButtonBanking.UseVisualStyleBackColor = true
		'
		'NavButtonHome
		'
		Me.NavButtonHome.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.NavButtonBackground1
		Me.NavButtonHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.NavButtonHome.Dock = System.Windows.Forms.DockStyle.Top
		Me.NavButtonHome.FlatAppearance.BorderSize = 0
		Me.NavButtonHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.NavButtonHome.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.NavButtonHome.ForeColor = System.Drawing.Color.DarkGray
		Me.NavButtonHome.ImageAlign = System.Drawing.ContentAlignment.TopRight
		Me.NavButtonHome.Location = New System.Drawing.Point(0, 0)
		Me.NavButtonHome.Name = "NavButtonHome"
		Me.NavButtonHome.Size = New System.Drawing.Size(143, 27)
		Me.NavButtonHome.TabIndex = 0
		Me.NavButtonHome.Text = "Home"
		Me.NavButtonHome.UseVisualStyleBackColor = true
		'
		'HeaderPanel
		'
		Me.HeaderPanel.BackgroundImage = CType(resources.GetObject("HeaderPanel.BackgroundImage"),System.Drawing.Image)
		Me.HeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.HeaderPanel.Controls.Add(Me.WelcomeLabel)
		Me.HeaderPanel.Controls.Add(Me.LogoImage)
		Me.HeaderPanel.Controls.Add(Me.UserNameLabel)
		Me.HeaderPanel.Controls.Add(Me.MinimizeImage)
		Me.HeaderPanel.Controls.Add(Me.MaximizeImage)
		Me.HeaderPanel.Controls.Add(Me.CloseImage)
		Me.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.HeaderPanel.ForeColor = System.Drawing.SystemColors.ControlText
		Me.HeaderPanel.Location = New System.Drawing.Point(0, 0)
		Me.HeaderPanel.Name = "HeaderPanel"
		Me.HeaderPanel.Size = New System.Drawing.Size(996, 47)
		Me.HeaderPanel.TabIndex = 1
		'
		'WelcomeLabel
		'
		Me.WelcomeLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.WelcomeLabel.AutoSize = true
		Me.WelcomeLabel.BackColor = System.Drawing.Color.Transparent
		Me.WelcomeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.WelcomeLabel.ForeColor = System.Drawing.Color.AliceBlue
		Me.WelcomeLabel.Location = New System.Drawing.Point(752, 16)
		Me.WelcomeLabel.Name = "WelcomeLabel"
		Me.WelcomeLabel.Size = New System.Drawing.Size(106, 16)
		Me.WelcomeLabel.TabIndex = 4
		Me.WelcomeLabel.Text = "Please sign in"
		Me.WelcomeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		'
		'LogoImage
		'
		Me.LogoImage.BackColor = System.Drawing.Color.Transparent
		Me.LogoImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.LogoImage.Dock = System.Windows.Forms.DockStyle.Left
		Me.LogoImage.Image = CType(resources.GetObject("LogoImage.Image"),System.Drawing.Image)
		Me.LogoImage.InitialImage = CType(resources.GetObject("LogoImage.InitialImage"),System.Drawing.Image)
		Me.LogoImage.Location = New System.Drawing.Point(0, 0)
		Me.LogoImage.Name = "LogoImage"
		Me.LogoImage.Size = New System.Drawing.Size(143, 47)
		Me.LogoImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.LogoImage.TabIndex = 6
		Me.LogoImage.TabStop = false
		'
		'UserNameLabel
		'
		Me.UserNameLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.UserNameLabel.AutoSize = true
		Me.UserNameLabel.BackColor = System.Drawing.Color.Transparent
		Me.UserNameLabel.Cursor = System.Windows.Forms.Cursors.Hand
		Me.UserNameLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline),System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.UserNameLabel.ForeColor = System.Drawing.Color.AliceBlue
		Me.UserNameLabel.Location = New System.Drawing.Point(864, 16)
		Me.UserNameLabel.Name = "UserNameLabel"
		Me.UserNameLabel.Size = New System.Drawing.Size(48, 16)
		Me.UserNameLabel.TabIndex = 5
		Me.UserNameLabel.Text = "--------"
		Me.UserNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		Me.UserNameLabel.Visible = false
		'
		'MinimizeImage
		'
		Me.MinimizeImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.MinimizeImage.BackColor = System.Drawing.Color.Transparent
		Me.MinimizeImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
		Me.MinimizeImage.Image = Global.Othala.Money.UI.My.Resources.Resources.MinimizeButton_Normal
		Me.MinimizeImage.Location = New System.Drawing.Point(918, 12)
		Me.MinimizeImage.Name = "MinimizeImage"
		Me.MinimizeImage.Size = New System.Drawing.Size(21, 22)
		Me.MinimizeImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.MinimizeImage.TabIndex = 2
		Me.MinimizeImage.TabStop = false
		'
		'MaximizeImage
		'
		Me.MaximizeImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.MaximizeImage.BackColor = System.Drawing.Color.Transparent
		Me.MaximizeImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
		Me.MaximizeImage.Image = Global.Othala.Money.UI.My.Resources.Resources.MaximizeButton_Normal
		Me.MaximizeImage.Location = New System.Drawing.Point(945, 12)
		Me.MaximizeImage.Name = "MaximizeImage"
		Me.MaximizeImage.Size = New System.Drawing.Size(21, 22)
		Me.MaximizeImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.MaximizeImage.TabIndex = 1
		Me.MaximizeImage.TabStop = false
		'
		'CloseImage
		'
		Me.CloseImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.CloseImage.BackColor = System.Drawing.Color.Transparent
		Me.CloseImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
		Me.CloseImage.Image = Global.Othala.Money.UI.My.Resources.Resources.CloseButton_Normal
		Me.CloseImage.Location = New System.Drawing.Point(972, 12)
		Me.CloseImage.Name = "CloseImage"
		Me.CloseImage.Size = New System.Drawing.Size(21, 22)
		Me.CloseImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.CloseImage.TabIndex = 0
		Me.CloseImage.TabStop = false
		'
		'OthalaMoneyMain
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(996, 544)
		Me.ControlBox = false
		Me.Controls.Add(Me.SidePanel)
		Me.Controls.Add(Me.HeaderPanel)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.IsMdiContainer = true
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "OthalaMoneyMain"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
		Me.SidePanel.ResumeLayout(false)
		Me.HeaderPanel.ResumeLayout(false)
		Me.HeaderPanel.PerformLayout
		CType(Me.LogoImage,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.MinimizeImage,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.MaximizeImage,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.CloseImage,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub

	Friend WithEvents HeaderPanel As Panel
	Friend WithEvents SidePanel As Panel
	Friend WithEvents CloseImage As PictureBox
	Friend WithEvents MinimizeImage As PictureBox
	Friend WithEvents MaximizeImage As PictureBox
	Friend WithEvents WelcomeLabel As Label
	Friend WithEvents UserNameLabel As Label
	Friend WithEvents LogoImage As PictureBox
	Friend WithEvents NavButtonHome As Button
	Friend WithEvents NavButtonBanking As Button
	Friend WithEvents NavButtonBudgeting As Button
End Class
