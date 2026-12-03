<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UserAccount
	Inherits System.Windows.Forms.Form

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()>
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
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		Me.BackImage = New System.Windows.Forms.PictureBox()
		Me.UserHeaderPanel = New MetroFramework.Controls.MetroPanel()
		Me.btnEditUser = New System.Windows.Forms.Button()
		Me.UserHeaderLabel = New System.Windows.Forms.Label()
		Me.EditUserPanel = New MetroFramework.Controls.MetroPanel()
		Me.btnCancelEdit = New System.Windows.Forms.Button()
		Me.btnSaveUser = New System.Windows.Forms.Button()
		CType(Me.BackImage, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.UserHeaderPanel.SuspendLayout()
		Me.EditUserPanel.SuspendLayout()
		Me.SuspendLayout()
		'
		'BackImage
		'
		Me.BackImage.BackColor = System.Drawing.Color.Transparent
		Me.BackImage.Dock = System.Windows.Forms.DockStyle.Left
		Me.BackImage.Image = Global.Othala.Money.UI.My.Resources.Resources.back_Normal
		Me.BackImage.Location = New System.Drawing.Point(0, 0)
		Me.BackImage.Name = "BackImage"
		Me.BackImage.Size = New System.Drawing.Size(28, 26)
		Me.BackImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
		Me.BackImage.TabIndex = 0
		Me.BackImage.TabStop = False
		'
		'UserHeaderPanel
		'
		Me.UserHeaderPanel.BackColor = System.Drawing.Color.Transparent
		Me.UserHeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.UserHeaderPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.UserHeaderPanel.Controls.Add(Me.btnEditUser)
		Me.UserHeaderPanel.Controls.Add(Me.UserHeaderLabel)
		Me.UserHeaderPanel.Controls.Add(Me.BackImage)
		Me.UserHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.UserHeaderPanel.HorizontalScrollbarBarColor = True
		Me.UserHeaderPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.UserHeaderPanel.HorizontalScrollbarSize = 10
		Me.UserHeaderPanel.Location = New System.Drawing.Point(0, 0)
		Me.UserHeaderPanel.Name = "UserHeaderPanel"
		Me.UserHeaderPanel.Size = New System.Drawing.Size(815, 28)
		Me.UserHeaderPanel.TabIndex = 11
		Me.UserHeaderPanel.UseCustomBackColor = True
		Me.UserHeaderPanel.VerticalScrollbarBarColor = True
		Me.UserHeaderPanel.VerticalScrollbarHighlightOnWheel = False
		Me.UserHeaderPanel.VerticalScrollbarSize = 10
		'
		'btnEditUser
		'
		Me.btnEditUser.Dock = System.Windows.Forms.DockStyle.Right
		Me.btnEditUser.Location = New System.Drawing.Point(685, 0)
		Me.btnEditUser.Name = "btnEditUser"
		Me.btnEditUser.Size = New System.Drawing.Size(128, 26)
		Me.btnEditUser.TabIndex = 4
		Me.btnEditUser.Text = "Edit User"
		Me.btnEditUser.UseVisualStyleBackColor = True
		'
		'UserHeaderLabel
		'
		Me.UserHeaderLabel.Dock = System.Windows.Forms.DockStyle.Left
		Me.UserHeaderLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.UserHeaderLabel.ForeColor = System.Drawing.Color.DimGray
		Me.UserHeaderLabel.Location = New System.Drawing.Point(28, 0)
		Me.UserHeaderLabel.Name = "UserHeaderLabel"
		Me.UserHeaderLabel.Size = New System.Drawing.Size(268, 26)
		Me.UserHeaderLabel.TabIndex = 3
		Me.UserHeaderLabel.Text = "New User"
		Me.UserHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		'
		'EditUserPanel
		'
		Me.EditUserPanel.BackColor = System.Drawing.Color.Transparent
		Me.EditUserPanel.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.FormBackGround
		Me.EditUserPanel.Controls.Add(Me.btnCancelEdit)
		Me.EditUserPanel.Controls.Add(Me.btnSaveUser)
		Me.EditUserPanel.HorizontalScrollbarBarColor = True
		Me.EditUserPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.EditUserPanel.HorizontalScrollbarSize = 10
		Me.EditUserPanel.Location = New System.Drawing.Point(12, 71)
		Me.EditUserPanel.Name = "EditUserPanel"
		Me.EditUserPanel.Size = New System.Drawing.Size(791, 381)
		Me.EditUserPanel.TabIndex = 22
		Me.EditUserPanel.VerticalScrollbarBarColor = True
		Me.EditUserPanel.VerticalScrollbarHighlightOnWheel = False
		Me.EditUserPanel.VerticalScrollbarSize = 10
		Me.EditUserPanel.Visible = False
		'
		'btnCancelEdit
		'
		Me.btnCancelEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.btnCancelEdit.Location = New System.Drawing.Point(623, 352)
		Me.btnCancelEdit.Name = "btnCancelEdit"
		Me.btnCancelEdit.Size = New System.Drawing.Size(75, 23)
		Me.btnCancelEdit.TabIndex = 3
		Me.btnCancelEdit.Text = "Cancel"
		Me.btnCancelEdit.UseVisualStyleBackColor = True
		'
		'btnSaveUser
		'
		Me.btnSaveUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.btnSaveUser.Enabled = False
		Me.btnSaveUser.Location = New System.Drawing.Point(704, 352)
		Me.btnSaveUser.Name = "btnSaveUser"
		Me.btnSaveUser.Size = New System.Drawing.Size(75, 23)
		Me.btnSaveUser.TabIndex = 2
		Me.btnSaveUser.Text = "Save"
		Me.btnSaveUser.UseVisualStyleBackColor = True
		'
		'UserAccount
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.FormBackGround
		Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ClientSize = New System.Drawing.Size(815, 483)
		Me.ControlBox = False
		Me.Controls.Add(Me.UserHeaderPanel)
		Me.Controls.Add(Me.EditUserPanel)
		Me.DoubleBuffered = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "UserAccount"
		CType(Me.BackImage, System.ComponentModel.ISupportInitialize).EndInit()
		Me.UserHeaderPanel.ResumeLayout(False)
		Me.EditUserPanel.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub

	Friend WithEvents BackImage As PictureBox
	Friend WithEvents UserHeaderPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents UserHeaderLabel As Label
	Friend WithEvents btnEditUser As Button
	Friend WithEvents EditUserPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents btnCancelEdit As Button
	Friend WithEvents btnSaveUser As Button
End Class
