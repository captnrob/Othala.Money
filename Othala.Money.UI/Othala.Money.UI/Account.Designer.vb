<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Account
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
		Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Me.BackImage = New System.Windows.Forms.PictureBox()
		Me.AccountHeaderPanel = New MetroFramework.Controls.MetroPanel()
		Me.btnEditAccount = New System.Windows.Forms.Button()
		Me.AccountHeaderLabel = New System.Windows.Forms.Label()
		Me.AccountPanel = New MetroFramework.Controls.MetroPanel()
		Me.Column4Panel = New MetroFramework.Controls.MetroPanel()
		Me.lnkInstitution = New System.Windows.Forms.LinkLabel()
		Me.Column3Panel = New MetroFramework.Controls.MetroPanel()
		Me.lblInstitutionLabel = New System.Windows.Forms.Label()
		Me.Column2Panel = New MetroFramework.Controls.MetroPanel()
		Me.lblAccountNumber = New System.Windows.Forms.Label()
		Me.Column1Panel = New MetroFramework.Controls.MetroPanel()
		Me.lblAccountNumberLabel = New System.Windows.Forms.Label()
		Me.AccountTransactionsGrid = New System.Windows.Forms.DataGridView()
		Me.DateColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
		Me.AccountFooterPanel = New MetroFramework.Controls.MetroPanel()
		Me.lblOutstandingBalance = New System.Windows.Forms.Label()
		Me.OutstandingLabel = New System.Windows.Forms.Label()
		Me.lblReconciledBalance = New System.Windows.Forms.Label()
		Me.ReconciledLabel = New System.Windows.Forms.Label()
		Me.lblAccountBalance = New System.Windows.Forms.Label()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.NewTransactionButton = New System.Windows.Forms.Button()
		Me.EditAccountPanel = New MetroFramework.Controls.MetroPanel()
		Me.EditAccountPanel2 = New System.Windows.Forms.Panel()
		Me.txtCreditLimit = New System.Windows.Forms.TextBox()
		Me.txtAPR = New System.Windows.Forms.TextBox()
		Me.txtPaymentAmount = New System.Windows.Forms.TextBox()
		Me.dtpAccountOpenDate = New System.Windows.Forms.DateTimePicker()
		Me.txtAccountNumber = New System.Windows.Forms.TextBox()
		Me.txtAccountName = New System.Windows.Forms.TextBox()
		Me.lblCloseDate = New System.Windows.Forms.Label()
		Me.ddlInstitutions = New System.Windows.Forms.ComboBox()
		Me.ddlAllocationAccounts = New System.Windows.Forms.ComboBox()
		Me.ddlAccountStatus = New System.Windows.Forms.ComboBox()
		Me.ddlAccountType = New System.Windows.Forms.ComboBox()
		Me.CreditLimitLabel = New System.Windows.Forms.Label()
		Me.APRLabel = New System.Windows.Forms.Label()
		Me.PaymentAmountLabel = New System.Windows.Forms.Label()
		Me.AllocationAccountLabel = New System.Windows.Forms.Label()
		Me.CloseDateLabel = New System.Windows.Forms.Label()
		Me.InstitutionLabel = New System.Windows.Forms.Label()
		Me.Label6 = New System.Windows.Forms.Label()
		Me.Label5 = New System.Windows.Forms.Label()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.btnCancelEdit = New System.Windows.Forms.Button()
		Me.btnSaveAccount = New System.Windows.Forms.Button()
		Me.TransactionPanel = New MetroFramework.Controls.MetroPanel()
		Me.Panel2 = New System.Windows.Forms.Panel()
		Me.lblWarning = New System.Windows.Forms.Label()
		Me.grpDoubleEntry = New System.Windows.Forms.GroupBox()
		Me.lblDoubleEntryText = New System.Windows.Forms.Label()
		Me.txtCheckNumber2 = New System.Windows.Forms.TextBox()
		Me.CheckNumberLabel2 = New System.Windows.Forms.Label()
		Me.BudgetCategoryLabel2 = New System.Windows.Forms.Label()
		Me.ddlBudgetCategory = New System.Windows.Forms.ComboBox()
		Me.Label8 = New System.Windows.Forms.Label()
		Me.ddlSecondTransaction = New System.Windows.Forms.ComboBox()
		Me.ddlPayee = New System.Windows.Forms.ComboBox()
		Me.grpBudgetCategory = New System.Windows.Forms.GroupBox()
		Me.imgDeleteSplit3 = New System.Windows.Forms.PictureBox()
		Me.imgDeleteSplit2 = New System.Windows.Forms.PictureBox()
		Me.ddlBudgetCategory3 = New System.Windows.Forms.ComboBox()
		Me.txtSplitAmount1 = New System.Windows.Forms.TextBox()
		Me.lnkAddSplit = New System.Windows.Forms.LinkLabel()
		Me.ddlBudgetCategory1 = New System.Windows.Forms.ComboBox()
		Me.txtSplitAmount2 = New System.Windows.Forms.TextBox()
		Me.ddlBudgetCategory2 = New System.Windows.Forms.ComboBox()
		Me.txtSplitAmount3 = New System.Windows.Forms.TextBox()
		Me.txtMemo = New System.Windows.Forms.TextBox()
		Me.memoLabel = New System.Windows.Forms.Label()
		Me.txtAmount = New System.Windows.Forms.TextBox()
		Me.Label10 = New System.Windows.Forms.Label()
		Me.Label9 = New System.Windows.Forms.Label()
		Me.ddlTransactionType = New System.Windows.Forms.ComboBox()
		Me.txtDescription = New System.Windows.Forms.TextBox()
		Me.DescriptionLabel = New System.Windows.Forms.Label()
		Me.txtCheckNumber = New System.Windows.Forms.TextBox()
		Me.CheckNumberLabel = New System.Windows.Forms.Label()
		Me.Label7 = New System.Windows.Forms.Label()
		Me.dtpTransactionDate = New System.Windows.Forms.DateTimePicker()
		Me.btnCancelTransaction = New System.Windows.Forms.Button()
		Me.btnSaveTransaction = New System.Windows.Forms.Button()
		CType(Me.BackImage, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.AccountHeaderPanel.SuspendLayout()
		Me.AccountPanel.SuspendLayout()
		Me.Column4Panel.SuspendLayout()
		Me.Column3Panel.SuspendLayout()
		Me.Column2Panel.SuspendLayout()
		Me.Column1Panel.SuspendLayout()
		CType(Me.AccountTransactionsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.AccountFooterPanel.SuspendLayout()
		Me.EditAccountPanel.SuspendLayout()
		Me.EditAccountPanel2.SuspendLayout()
		Me.TransactionPanel.SuspendLayout()
		Me.Panel2.SuspendLayout()
		Me.grpDoubleEntry.SuspendLayout()
		Me.grpBudgetCategory.SuspendLayout()
		CType(Me.imgDeleteSplit3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgDeleteSplit2, System.ComponentModel.ISupportInitialize).BeginInit()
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
		'AccountHeaderPanel
		'
		Me.AccountHeaderPanel.BackColor = System.Drawing.Color.Transparent
		Me.AccountHeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.AccountHeaderPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.AccountHeaderPanel.Controls.Add(Me.btnEditAccount)
		Me.AccountHeaderPanel.Controls.Add(Me.AccountHeaderLabel)
		Me.AccountHeaderPanel.Controls.Add(Me.BackImage)
		Me.AccountHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.AccountHeaderPanel.HorizontalScrollbarBarColor = True
		Me.AccountHeaderPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.AccountHeaderPanel.HorizontalScrollbarSize = 10
		Me.AccountHeaderPanel.Location = New System.Drawing.Point(0, 0)
		Me.AccountHeaderPanel.Name = "AccountHeaderPanel"
		Me.AccountHeaderPanel.Size = New System.Drawing.Size(815, 28)
		Me.AccountHeaderPanel.TabIndex = 11
		Me.AccountHeaderPanel.UseCustomBackColor = True
		Me.AccountHeaderPanel.VerticalScrollbarBarColor = True
		Me.AccountHeaderPanel.VerticalScrollbarHighlightOnWheel = False
		Me.AccountHeaderPanel.VerticalScrollbarSize = 10
		'
		'btnEditAccount
		'
		Me.btnEditAccount.Dock = System.Windows.Forms.DockStyle.Right
		Me.btnEditAccount.Location = New System.Drawing.Point(685, 0)
		Me.btnEditAccount.Name = "btnEditAccount"
		Me.btnEditAccount.Size = New System.Drawing.Size(128, 26)
		Me.btnEditAccount.TabIndex = 4
		Me.btnEditAccount.Text = "Edit Account"
		Me.btnEditAccount.UseVisualStyleBackColor = True
		'
		'AccountHeaderLabel
		'
		Me.AccountHeaderLabel.Dock = System.Windows.Forms.DockStyle.Left
		Me.AccountHeaderLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.AccountHeaderLabel.ForeColor = System.Drawing.Color.DimGray
		Me.AccountHeaderLabel.Location = New System.Drawing.Point(28, 0)
		Me.AccountHeaderLabel.Name = "AccountHeaderLabel"
		Me.AccountHeaderLabel.Size = New System.Drawing.Size(268, 26)
		Me.AccountHeaderLabel.TabIndex = 3
		Me.AccountHeaderLabel.Text = "New Account"
		Me.AccountHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		'
		'AccountPanel
		'
		Me.AccountPanel.BackColor = System.Drawing.Color.Transparent
		Me.AccountPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.AccountPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.AccountPanel.Controls.Add(Me.Column4Panel)
		Me.AccountPanel.Controls.Add(Me.Column3Panel)
		Me.AccountPanel.Controls.Add(Me.Column2Panel)
		Me.AccountPanel.Controls.Add(Me.Column1Panel)
		Me.AccountPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.AccountPanel.HorizontalScrollbarBarColor = True
		Me.AccountPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.AccountPanel.HorizontalScrollbarSize = 10
		Me.AccountPanel.Location = New System.Drawing.Point(0, 28)
		Me.AccountPanel.Name = "AccountPanel"
		Me.AccountPanel.Size = New System.Drawing.Size(815, 38)
		Me.AccountPanel.TabIndex = 19
		Me.AccountPanel.UseCustomBackColor = True
		Me.AccountPanel.VerticalScrollbarBarColor = True
		Me.AccountPanel.VerticalScrollbarHighlightOnWheel = False
		Me.AccountPanel.VerticalScrollbarSize = 10
		'
		'Column4Panel
		'
		Me.Column4Panel.BackColor = System.Drawing.Color.Transparent
		Me.Column4Panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.Column4Panel.Controls.Add(Me.lnkInstitution)
		Me.Column4Panel.Dock = System.Windows.Forms.DockStyle.Left
		Me.Column4Panel.HorizontalScrollbarBarColor = True
		Me.Column4Panel.HorizontalScrollbarHighlightOnWheel = False
		Me.Column4Panel.HorizontalScrollbarSize = 10
		Me.Column4Panel.Location = New System.Drawing.Point(371, 0)
		Me.Column4Panel.Name = "Column4Panel"
		Me.Column4Panel.Size = New System.Drawing.Size(282, 36)
		Me.Column4Panel.TabIndex = 40
		Me.Column4Panel.UseCustomBackColor = True
		Me.Column4Panel.VerticalScrollbarBarColor = True
		Me.Column4Panel.VerticalScrollbarHighlightOnWheel = False
		Me.Column4Panel.VerticalScrollbarSize = 10
		'
		'lnkInstitution
		'
		Me.lnkInstitution.ActiveLinkColor = System.Drawing.Color.Gray
		Me.lnkInstitution.BackColor = System.Drawing.Color.Transparent
		Me.lnkInstitution.Dock = System.Windows.Forms.DockStyle.Top
		Me.lnkInstitution.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
		Me.lnkInstitution.LinkColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
		Me.lnkInstitution.Location = New System.Drawing.Point(0, 0)
		Me.lnkInstitution.Name = "lnkInstitution"
		Me.lnkInstitution.Size = New System.Drawing.Size(282, 19)
		Me.lnkInstitution.TabIndex = 36
		Me.lnkInstitution.TabStop = True
		Me.lnkInstitution.Text = "BankName"
		Me.lnkInstitution.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		'
		'Column3Panel
		'
		Me.Column3Panel.BackColor = System.Drawing.Color.Transparent
		Me.Column3Panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.Column3Panel.Controls.Add(Me.lblInstitutionLabel)
		Me.Column3Panel.Dock = System.Windows.Forms.DockStyle.Left
		Me.Column3Panel.HorizontalScrollbarBarColor = True
		Me.Column3Panel.HorizontalScrollbarHighlightOnWheel = False
		Me.Column3Panel.HorizontalScrollbarSize = 10
		Me.Column3Panel.Location = New System.Drawing.Point(260, 0)
		Me.Column3Panel.Name = "Column3Panel"
		Me.Column3Panel.Size = New System.Drawing.Size(111, 36)
		Me.Column3Panel.TabIndex = 39
		Me.Column3Panel.UseCustomBackColor = True
		Me.Column3Panel.VerticalScrollbarBarColor = True
		Me.Column3Panel.VerticalScrollbarHighlightOnWheel = False
		Me.Column3Panel.VerticalScrollbarSize = 10
		'
		'lblInstitutionLabel
		'
		Me.lblInstitutionLabel.Dock = System.Windows.Forms.DockStyle.Top
		Me.lblInstitutionLabel.Location = New System.Drawing.Point(0, 0)
		Me.lblInstitutionLabel.Name = "lblInstitutionLabel"
		Me.lblInstitutionLabel.Size = New System.Drawing.Size(111, 19)
		Me.lblInstitutionLabel.TabIndex = 38
		Me.lblInstitutionLabel.Text = "Institution:"
		Me.lblInstitutionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		'
		'Column2Panel
		'
		Me.Column2Panel.BackColor = System.Drawing.Color.Transparent
		Me.Column2Panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.Column2Panel.Controls.Add(Me.lblAccountNumber)
		Me.Column2Panel.Dock = System.Windows.Forms.DockStyle.Left
		Me.Column2Panel.HorizontalScrollbarBarColor = True
		Me.Column2Panel.HorizontalScrollbarHighlightOnWheel = False
		Me.Column2Panel.HorizontalScrollbarSize = 10
		Me.Column2Panel.Location = New System.Drawing.Point(107, 0)
		Me.Column2Panel.Name = "Column2Panel"
		Me.Column2Panel.Size = New System.Drawing.Size(153, 36)
		Me.Column2Panel.TabIndex = 38
		Me.Column2Panel.UseCustomBackColor = True
		Me.Column2Panel.VerticalScrollbarBarColor = True
		Me.Column2Panel.VerticalScrollbarHighlightOnWheel = False
		Me.Column2Panel.VerticalScrollbarSize = 10
		'
		'lblAccountNumber
		'
		Me.lblAccountNumber.Dock = System.Windows.Forms.DockStyle.Top
		Me.lblAccountNumber.Location = New System.Drawing.Point(0, 0)
		Me.lblAccountNumber.Name = "lblAccountNumber"
		Me.lblAccountNumber.Size = New System.Drawing.Size(153, 19)
		Me.lblAccountNumber.TabIndex = 37
		Me.lblAccountNumber.Text = "Account Number"
		Me.lblAccountNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		'
		'Column1Panel
		'
		Me.Column1Panel.BackColor = System.Drawing.Color.Transparent
		Me.Column1Panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.Column1Panel.Controls.Add(Me.lblAccountNumberLabel)
		Me.Column1Panel.Dock = System.Windows.Forms.DockStyle.Left
		Me.Column1Panel.HorizontalScrollbarBarColor = True
		Me.Column1Panel.HorizontalScrollbarHighlightOnWheel = False
		Me.Column1Panel.HorizontalScrollbarSize = 10
		Me.Column1Panel.Location = New System.Drawing.Point(0, 0)
		Me.Column1Panel.Name = "Column1Panel"
		Me.Column1Panel.Size = New System.Drawing.Size(107, 36)
		Me.Column1Panel.TabIndex = 37
		Me.Column1Panel.UseCustomBackColor = True
		Me.Column1Panel.VerticalScrollbarBarColor = True
		Me.Column1Panel.VerticalScrollbarHighlightOnWheel = False
		Me.Column1Panel.VerticalScrollbarSize = 10
		'
		'lblAccountNumberLabel
		'
		Me.lblAccountNumberLabel.Dock = System.Windows.Forms.DockStyle.Top
		Me.lblAccountNumberLabel.Location = New System.Drawing.Point(0, 0)
		Me.lblAccountNumberLabel.Name = "lblAccountNumberLabel"
		Me.lblAccountNumberLabel.Size = New System.Drawing.Size(107, 19)
		Me.lblAccountNumberLabel.TabIndex = 37
		Me.lblAccountNumberLabel.Text = "Account Number:"
		Me.lblAccountNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		'
		'AccountTransactionsGrid
		'
		Me.AccountTransactionsGrid.AllowUserToAddRows = False
		Me.AccountTransactionsGrid.AllowUserToDeleteRows = False
		Me.AccountTransactionsGrid.AllowUserToResizeColumns = False
		Me.AccountTransactionsGrid.AllowUserToResizeRows = False
		DataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkGray
		DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
		DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DimGray
		Me.AccountTransactionsGrid.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
		Me.AccountTransactionsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
		Me.AccountTransactionsGrid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable
		DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
		DataGridViewCellStyle2.BackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		DataGridViewCellStyle2.ForeColor = System.Drawing.Color.WhiteSmoke
		DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.AccountTransactionsGrid.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
		Me.AccountTransactionsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
		Me.AccountTransactionsGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DateColumn})
		DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle4.BackColor = System.Drawing.Color.Gainsboro
		DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
		DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
		Me.AccountTransactionsGrid.DefaultCellStyle = DataGridViewCellStyle4
		Me.AccountTransactionsGrid.Dock = System.Windows.Forms.DockStyle.Fill
		Me.AccountTransactionsGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
		Me.AccountTransactionsGrid.Location = New System.Drawing.Point(0, 0)
		Me.AccountTransactionsGrid.MultiSelect = False
		Me.AccountTransactionsGrid.Name = "AccountTransactionsGrid"
		Me.AccountTransactionsGrid.ReadOnly = True
		DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle5.BackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		DataGridViewCellStyle5.ForeColor = System.Drawing.Color.LightGray
		DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.LightGray
		DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.AccountTransactionsGrid.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
		Me.AccountTransactionsGrid.RowHeadersWidth = 20
		Me.AccountTransactionsGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
		Me.AccountTransactionsGrid.ShowEditingIcon = False
		Me.AccountTransactionsGrid.Size = New System.Drawing.Size(815, 483)
		Me.AccountTransactionsGrid.TabIndex = 20
		'
		'DateColumn
		'
		DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft
		DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
		DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
		DataGridViewCellStyle3.NullValue = Nothing
		DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Gray
		DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.WhiteSmoke
		DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
		Me.DateColumn.DefaultCellStyle = DataGridViewCellStyle3
		Me.DateColumn.HeaderText = "Date"
		Me.DateColumn.Name = "DateColumn"
		Me.DateColumn.ReadOnly = True
		Me.DateColumn.Width = 58
		'
		'AccountFooterPanel
		'
		Me.AccountFooterPanel.BackColor = System.Drawing.Color.Transparent
		Me.AccountFooterPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.AccountFooterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.AccountFooterPanel.Controls.Add(Me.lblOutstandingBalance)
		Me.AccountFooterPanel.Controls.Add(Me.OutstandingLabel)
		Me.AccountFooterPanel.Controls.Add(Me.lblReconciledBalance)
		Me.AccountFooterPanel.Controls.Add(Me.ReconciledLabel)
		Me.AccountFooterPanel.Controls.Add(Me.lblAccountBalance)
		Me.AccountFooterPanel.Controls.Add(Me.Label1)
		Me.AccountFooterPanel.Controls.Add(Me.NewTransactionButton)
		Me.AccountFooterPanel.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.AccountFooterPanel.HorizontalScrollbarBarColor = True
		Me.AccountFooterPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.AccountFooterPanel.HorizontalScrollbarSize = 10
		Me.AccountFooterPanel.Location = New System.Drawing.Point(0, 455)
		Me.AccountFooterPanel.Name = "AccountFooterPanel"
		Me.AccountFooterPanel.Size = New System.Drawing.Size(815, 28)
		Me.AccountFooterPanel.TabIndex = 21
		Me.AccountFooterPanel.UseCustomBackColor = True
		Me.AccountFooterPanel.VerticalScrollbarBarColor = True
		Me.AccountFooterPanel.VerticalScrollbarHighlightOnWheel = False
		Me.AccountFooterPanel.VerticalScrollbarSize = 10
		'
		'lblOutstandingBalance
		'
		Me.lblOutstandingBalance.Dock = System.Windows.Forms.DockStyle.Left
		Me.lblOutstandingBalance.Location = New System.Drawing.Point(510, 0)
		Me.lblOutstandingBalance.Name = "lblOutstandingBalance"
		Me.lblOutstandingBalance.Size = New System.Drawing.Size(91, 26)
		Me.lblOutstandingBalance.TabIndex = 43
		Me.lblOutstandingBalance.Text = "$ 000,000,000.00"
		Me.lblOutstandingBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.lblOutstandingBalance.Visible = False
		'
		'OutstandingLabel
		'
		Me.OutstandingLabel.Dock = System.Windows.Forms.DockStyle.Left
		Me.OutstandingLabel.Location = New System.Drawing.Point(437, 0)
		Me.OutstandingLabel.Name = "OutstandingLabel"
		Me.OutstandingLabel.Size = New System.Drawing.Size(73, 26)
		Me.OutstandingLabel.TabIndex = 42
		Me.OutstandingLabel.Text = "Outstanding:"
		Me.OutstandingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		Me.OutstandingLabel.Visible = False
		'
		'lblReconciledBalance
		'
		Me.lblReconciledBalance.Dock = System.Windows.Forms.DockStyle.Left
		Me.lblReconciledBalance.Location = New System.Drawing.Point(346, 0)
		Me.lblReconciledBalance.Name = "lblReconciledBalance"
		Me.lblReconciledBalance.Size = New System.Drawing.Size(91, 26)
		Me.lblReconciledBalance.TabIndex = 41
		Me.lblReconciledBalance.Text = "$ 000,000,000.00"
		Me.lblReconciledBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.lblReconciledBalance.Visible = False
		'
		'ReconciledLabel
		'
		Me.ReconciledLabel.Dock = System.Windows.Forms.DockStyle.Left
		Me.ReconciledLabel.Location = New System.Drawing.Point(276, 0)
		Me.ReconciledLabel.Name = "ReconciledLabel"
		Me.ReconciledLabel.Size = New System.Drawing.Size(70, 26)
		Me.ReconciledLabel.TabIndex = 40
		Me.ReconciledLabel.Text = "Reconciled:"
		Me.ReconciledLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		Me.ReconciledLabel.Visible = False
		'
		'lblAccountBalance
		'
		Me.lblAccountBalance.Dock = System.Windows.Forms.DockStyle.Left
		Me.lblAccountBalance.Location = New System.Drawing.Point(185, 0)
		Me.lblAccountBalance.Name = "lblAccountBalance"
		Me.lblAccountBalance.Size = New System.Drawing.Size(91, 26)
		Me.lblAccountBalance.TabIndex = 39
		Me.lblAccountBalance.Text = "$ 000,000,000.00"
		Me.lblAccountBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		'
		'Label1
		'
		Me.Label1.Dock = System.Windows.Forms.DockStyle.Left
		Me.Label1.Location = New System.Drawing.Point(128, 0)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(57, 26)
		Me.Label1.TabIndex = 38
		Me.Label1.Text = "Balance:"
		Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
		'
		'NewTransactionButton
		'
		Me.NewTransactionButton.Dock = System.Windows.Forms.DockStyle.Left
		Me.NewTransactionButton.Location = New System.Drawing.Point(0, 0)
		Me.NewTransactionButton.Name = "NewTransactionButton"
		Me.NewTransactionButton.Size = New System.Drawing.Size(128, 26)
		Me.NewTransactionButton.TabIndex = 2
		Me.NewTransactionButton.Text = "New Transaction"
		Me.NewTransactionButton.UseVisualStyleBackColor = True
		'
		'EditAccountPanel
		'
		Me.EditAccountPanel.BackColor = System.Drawing.Color.Transparent
		Me.EditAccountPanel.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.FormBackGround
		Me.EditAccountPanel.Controls.Add(Me.EditAccountPanel2)
		Me.EditAccountPanel.Controls.Add(Me.btnCancelEdit)
		Me.EditAccountPanel.Controls.Add(Me.btnSaveAccount)
		Me.EditAccountPanel.HorizontalScrollbarBarColor = True
		Me.EditAccountPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.EditAccountPanel.HorizontalScrollbarSize = 10
		Me.EditAccountPanel.Location = New System.Drawing.Point(12, 71)
		Me.EditAccountPanel.Name = "EditAccountPanel"
		Me.EditAccountPanel.Size = New System.Drawing.Size(747, 305)
		Me.EditAccountPanel.TabIndex = 22
		Me.EditAccountPanel.VerticalScrollbarBarColor = True
		Me.EditAccountPanel.VerticalScrollbarHighlightOnWheel = False
		Me.EditAccountPanel.VerticalScrollbarSize = 10
		Me.EditAccountPanel.Visible = False
		'
		'EditAccountPanel2
		'
		Me.EditAccountPanel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.EditAccountPanel2.AutoScroll = True
		Me.EditAccountPanel2.BackColor = System.Drawing.Color.Transparent
		Me.EditAccountPanel2.Controls.Add(Me.txtCreditLimit)
		Me.EditAccountPanel2.Controls.Add(Me.txtAPR)
		Me.EditAccountPanel2.Controls.Add(Me.txtPaymentAmount)
		Me.EditAccountPanel2.Controls.Add(Me.dtpAccountOpenDate)
		Me.EditAccountPanel2.Controls.Add(Me.txtAccountNumber)
		Me.EditAccountPanel2.Controls.Add(Me.txtAccountName)
		Me.EditAccountPanel2.Controls.Add(Me.lblCloseDate)
		Me.EditAccountPanel2.Controls.Add(Me.ddlInstitutions)
		Me.EditAccountPanel2.Controls.Add(Me.ddlAllocationAccounts)
		Me.EditAccountPanel2.Controls.Add(Me.ddlAccountStatus)
		Me.EditAccountPanel2.Controls.Add(Me.ddlAccountType)
		Me.EditAccountPanel2.Controls.Add(Me.CreditLimitLabel)
		Me.EditAccountPanel2.Controls.Add(Me.APRLabel)
		Me.EditAccountPanel2.Controls.Add(Me.PaymentAmountLabel)
		Me.EditAccountPanel2.Controls.Add(Me.AllocationAccountLabel)
		Me.EditAccountPanel2.Controls.Add(Me.CloseDateLabel)
		Me.EditAccountPanel2.Controls.Add(Me.InstitutionLabel)
		Me.EditAccountPanel2.Controls.Add(Me.Label6)
		Me.EditAccountPanel2.Controls.Add(Me.Label5)
		Me.EditAccountPanel2.Controls.Add(Me.Label4)
		Me.EditAccountPanel2.Controls.Add(Me.Label3)
		Me.EditAccountPanel2.Controls.Add(Me.Label2)
		Me.EditAccountPanel2.Location = New System.Drawing.Point(0, 0)
		Me.EditAccountPanel2.Name = "EditAccountPanel2"
		Me.EditAccountPanel2.Size = New System.Drawing.Size(747, 270)
		Me.EditAccountPanel2.TabIndex = 4
		'
		'txtCreditLimit
		'
		Me.txtCreditLimit.Location = New System.Drawing.Point(378, 93)
		Me.txtCreditLimit.Name = "txtCreditLimit"
		Me.txtCreditLimit.Size = New System.Drawing.Size(70, 20)
		Me.txtCreditLimit.TabIndex = 24
		Me.txtCreditLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		'
		'txtAPR
		'
		Me.txtAPR.Location = New System.Drawing.Point(378, 64)
		Me.txtAPR.Name = "txtAPR"
		Me.txtAPR.Size = New System.Drawing.Size(70, 20)
		Me.txtAPR.TabIndex = 21
		Me.txtAPR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		'
		'txtPaymentAmount
		'
		Me.txtPaymentAmount.Location = New System.Drawing.Point(378, 35)
		Me.txtPaymentAmount.Name = "txtPaymentAmount"
		Me.txtPaymentAmount.Size = New System.Drawing.Size(70, 20)
		Me.txtPaymentAmount.TabIndex = 20
		Me.txtPaymentAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		'
		'dtpAccountOpenDate
		'
		Me.dtpAccountOpenDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
		Me.dtpAccountOpenDate.Location = New System.Drawing.Point(102, 152)
		Me.dtpAccountOpenDate.Name = "dtpAccountOpenDate"
		Me.dtpAccountOpenDate.Size = New System.Drawing.Size(121, 20)
		Me.dtpAccountOpenDate.TabIndex = 19
		'
		'txtAccountNumber
		'
		Me.txtAccountNumber.Location = New System.Drawing.Point(102, 64)
		Me.txtAccountNumber.Name = "txtAccountNumber"
		Me.txtAccountNumber.Size = New System.Drawing.Size(121, 20)
		Me.txtAccountNumber.TabIndex = 18
		'
		'txtAccountName
		'
		Me.txtAccountName.Location = New System.Drawing.Point(102, 35)
		Me.txtAccountName.Name = "txtAccountName"
		Me.txtAccountName.Size = New System.Drawing.Size(121, 20)
		Me.txtAccountName.TabIndex = 17
		'
		'lblCloseDate
		'
		Me.lblCloseDate.AutoSize = True
		Me.lblCloseDate.Location = New System.Drawing.Point(99, 187)
		Me.lblCloseDate.Name = "lblCloseDate"
		Me.lblCloseDate.Size = New System.Drawing.Size(56, 13)
		Me.lblCloseDate.TabIndex = 15
		Me.lblCloseDate.Text = "CloseDate"
		Me.lblCloseDate.Visible = False
		'
		'ddlInstitutions
		'
		Me.ddlInstitutions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlInstitutions.FormattingEnabled = True
		Me.ddlInstitutions.Location = New System.Drawing.Point(102, 122)
		Me.ddlInstitutions.Name = "ddlInstitutions"
		Me.ddlInstitutions.Size = New System.Drawing.Size(196, 21)
		Me.ddlInstitutions.TabIndex = 14
		'
		'ddlAllocationAccounts
		'
		Me.ddlAllocationAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlAllocationAccounts.FormattingEnabled = True
		Me.ddlAllocationAccounts.Location = New System.Drawing.Point(378, 6)
		Me.ddlAllocationAccounts.Name = "ddlAllocationAccounts"
		Me.ddlAllocationAccounts.Size = New System.Drawing.Size(121, 21)
		Me.ddlAllocationAccounts.TabIndex = 13
		'
		'ddlAccountStatus
		'
		Me.ddlAccountStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlAccountStatus.FormattingEnabled = True
		Me.ddlAccountStatus.Location = New System.Drawing.Point(102, 93)
		Me.ddlAccountStatus.Name = "ddlAccountStatus"
		Me.ddlAccountStatus.Size = New System.Drawing.Size(121, 21)
		Me.ddlAccountStatus.TabIndex = 12
		'
		'ddlAccountType
		'
		Me.ddlAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlAccountType.FormattingEnabled = True
		Me.ddlAccountType.Location = New System.Drawing.Point(102, 6)
		Me.ddlAccountType.Name = "ddlAccountType"
		Me.ddlAccountType.Size = New System.Drawing.Size(121, 21)
		Me.ddlAccountType.TabIndex = 11
		'
		'CreditLimitLabel
		'
		Me.CreditLimitLabel.AutoSize = True
		Me.CreditLimitLabel.Location = New System.Drawing.Point(311, 96)
		Me.CreditLimitLabel.Name = "CreditLimitLabel"
		Me.CreditLimitLabel.Size = New System.Drawing.Size(61, 13)
		Me.CreditLimitLabel.TabIndex = 10
		Me.CreditLimitLabel.Text = "Credit Limit:"
		'
		'APRLabel
		'
		Me.APRLabel.AutoSize = True
		Me.APRLabel.Location = New System.Drawing.Point(340, 67)
		Me.APRLabel.Name = "APRLabel"
		Me.APRLabel.Size = New System.Drawing.Size(32, 13)
		Me.APRLabel.TabIndex = 9
		Me.APRLabel.Text = "APR:"
		'
		'PaymentAmountLabel
		'
		Me.PaymentAmountLabel.AutoSize = True
		Me.PaymentAmountLabel.Location = New System.Drawing.Point(282, 38)
		Me.PaymentAmountLabel.Name = "PaymentAmountLabel"
		Me.PaymentAmountLabel.Size = New System.Drawing.Size(90, 13)
		Me.PaymentAmountLabel.TabIndex = 8
		Me.PaymentAmountLabel.Text = "Payment Amount:"
		'
		'AllocationAccountLabel
		'
		Me.AllocationAccountLabel.AutoSize = True
		Me.AllocationAccountLabel.Location = New System.Drawing.Point(236, 9)
		Me.AllocationAccountLabel.Name = "AllocationAccountLabel"
		Me.AllocationAccountLabel.Size = New System.Drawing.Size(136, 13)
		Me.AllocationAccountLabel.TabIndex = 7
		Me.AllocationAccountLabel.Text = "Default Allocation Account:"
		'
		'CloseDateLabel
		'
		Me.CloseDateLabel.AutoSize = True
		Me.CloseDateLabel.Location = New System.Drawing.Point(34, 187)
		Me.CloseDateLabel.Name = "CloseDateLabel"
		Me.CloseDateLabel.Size = New System.Drawing.Size(62, 13)
		Me.CloseDateLabel.TabIndex = 6
		Me.CloseDateLabel.Text = "Close Date:"
		Me.CloseDateLabel.Visible = False
		'
		'InstitutionLabel
		'
		Me.InstitutionLabel.AutoSize = True
		Me.InstitutionLabel.Location = New System.Drawing.Point(38, 125)
		Me.InstitutionLabel.Name = "InstitutionLabel"
		Me.InstitutionLabel.Size = New System.Drawing.Size(58, 13)
		Me.InstitutionLabel.TabIndex = 5
		Me.InstitutionLabel.Text = "Institution: "
		'
		'Label6
		'
		Me.Label6.AutoSize = True
		Me.Label6.Location = New System.Drawing.Point(13, 96)
		Me.Label6.Name = "Label6"
		Me.Label6.Size = New System.Drawing.Size(83, 13)
		Me.Label6.TabIndex = 4
		Me.Label6.Text = "Account Status:"
		'
		'Label5
		'
		Me.Label5.AutoSize = True
		Me.Label5.Location = New System.Drawing.Point(34, 158)
		Me.Label5.Name = "Label5"
		Me.Label5.Size = New System.Drawing.Size(62, 13)
		Me.Label5.TabIndex = 3
		Me.Label5.Text = "Open Date:"
		'
		'Label4
		'
		Me.Label4.AutoSize = True
		Me.Label4.Location = New System.Drawing.Point(19, 9)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(77, 13)
		Me.Label4.TabIndex = 2
		Me.Label4.Text = "Account Type:"
		'
		'Label3
		'
		Me.Label3.AutoSize = True
		Me.Label3.Location = New System.Drawing.Point(6, 67)
		Me.Label3.Name = "Label3"
		Me.Label3.Size = New System.Drawing.Size(90, 13)
		Me.Label3.TabIndex = 1
		Me.Label3.Text = "Account Number:"
		'
		'Label2
		'
		Me.Label2.AutoSize = True
		Me.Label2.Location = New System.Drawing.Point(15, 38)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(81, 13)
		Me.Label2.TabIndex = 0
		Me.Label2.Text = "Account Name:"
		'
		'btnCancelEdit
		'
		Me.btnCancelEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.btnCancelEdit.Location = New System.Drawing.Point(579, 276)
		Me.btnCancelEdit.Name = "btnCancelEdit"
		Me.btnCancelEdit.Size = New System.Drawing.Size(75, 23)
		Me.btnCancelEdit.TabIndex = 3
		Me.btnCancelEdit.Text = "Cancel"
		Me.btnCancelEdit.UseVisualStyleBackColor = True
		'
		'btnSaveAccount
		'
		Me.btnSaveAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.btnSaveAccount.Enabled = False
		Me.btnSaveAccount.Location = New System.Drawing.Point(660, 276)
		Me.btnSaveAccount.Name = "btnSaveAccount"
		Me.btnSaveAccount.Size = New System.Drawing.Size(75, 23)
		Me.btnSaveAccount.TabIndex = 2
		Me.btnSaveAccount.Text = "Save"
		Me.btnSaveAccount.UseVisualStyleBackColor = True
		'
		'TransactionPanel
		'
		Me.TransactionPanel.BackColor = System.Drawing.Color.Transparent
		Me.TransactionPanel.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.FormBackGround
		Me.TransactionPanel.Controls.Add(Me.Panel2)
		Me.TransactionPanel.Controls.Add(Me.btnCancelTransaction)
		Me.TransactionPanel.Controls.Add(Me.btnSaveTransaction)
		Me.TransactionPanel.HorizontalScrollbarBarColor = True
		Me.TransactionPanel.HorizontalScrollbarHighlightOnWheel = False
		Me.TransactionPanel.HorizontalScrollbarSize = 10
		Me.TransactionPanel.Location = New System.Drawing.Point(58, 120)
		Me.TransactionPanel.Name = "TransactionPanel"
		Me.TransactionPanel.Size = New System.Drawing.Size(719, 317)
		Me.TransactionPanel.TabIndex = 23
		Me.TransactionPanel.VerticalScrollbarBarColor = True
		Me.TransactionPanel.VerticalScrollbarHighlightOnWheel = False
		Me.TransactionPanel.VerticalScrollbarSize = 10
		Me.TransactionPanel.Visible = False
		'
		'Panel2
		'
		Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.Panel2.AutoScroll = True
		Me.Panel2.BackColor = System.Drawing.Color.Transparent
		Me.Panel2.Controls.Add(Me.lblWarning)
		Me.Panel2.Controls.Add(Me.grpDoubleEntry)
		Me.Panel2.Controls.Add(Me.ddlPayee)
		Me.Panel2.Controls.Add(Me.grpBudgetCategory)
		Me.Panel2.Controls.Add(Me.txtMemo)
		Me.Panel2.Controls.Add(Me.memoLabel)
		Me.Panel2.Controls.Add(Me.txtAmount)
		Me.Panel2.Controls.Add(Me.Label10)
		Me.Panel2.Controls.Add(Me.Label9)
		Me.Panel2.Controls.Add(Me.ddlTransactionType)
		Me.Panel2.Controls.Add(Me.txtDescription)
		Me.Panel2.Controls.Add(Me.DescriptionLabel)
		Me.Panel2.Controls.Add(Me.txtCheckNumber)
		Me.Panel2.Controls.Add(Me.CheckNumberLabel)
		Me.Panel2.Controls.Add(Me.Label7)
		Me.Panel2.Controls.Add(Me.dtpTransactionDate)
		Me.Panel2.Location = New System.Drawing.Point(0, 0)
		Me.Panel2.Name = "Panel2"
		Me.Panel2.Size = New System.Drawing.Size(719, 279)
		Me.Panel2.TabIndex = 5
		'
		'lblWarning
		'
		Me.lblWarning.AutoSize = True
		Me.lblWarning.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblWarning.ForeColor = System.Drawing.Color.Red
		Me.lblWarning.Location = New System.Drawing.Point(243, 22)
		Me.lblWarning.Name = "lblWarning"
		Me.lblWarning.Size = New System.Drawing.Size(0, 13)
		Me.lblWarning.TabIndex = 22
		'
		'grpDoubleEntry
		'
		Me.grpDoubleEntry.Controls.Add(Me.lblDoubleEntryText)
		Me.grpDoubleEntry.Controls.Add(Me.txtCheckNumber2)
		Me.grpDoubleEntry.Controls.Add(Me.CheckNumberLabel2)
		Me.grpDoubleEntry.Controls.Add(Me.BudgetCategoryLabel2)
		Me.grpDoubleEntry.Controls.Add(Me.ddlBudgetCategory)
		Me.grpDoubleEntry.Controls.Add(Me.Label8)
		Me.grpDoubleEntry.Controls.Add(Me.ddlSecondTransaction)
		Me.grpDoubleEntry.Location = New System.Drawing.Point(411, 36)
		Me.grpDoubleEntry.Name = "grpDoubleEntry"
		Me.grpDoubleEntry.Size = New System.Drawing.Size(253, 147)
		Me.grpDoubleEntry.TabIndex = 21
		Me.grpDoubleEntry.TabStop = False
		Me.grpDoubleEntry.Visible = False
		'
		'lblDoubleEntryText
		'
		Me.lblDoubleEntryText.Location = New System.Drawing.Point(10, 16)
		Me.lblDoubleEntryText.Name = "lblDoubleEntryText"
		Me.lblDoubleEntryText.Size = New System.Drawing.Size(240, 34)
		Me.lblDoubleEntryText.TabIndex = 21
		Me.lblDoubleEntryText.Text = "Label12"
		'
		'txtCheckNumber2
		'
		Me.txtCheckNumber2.Location = New System.Drawing.Point(105, 119)
		Me.txtCheckNumber2.Name = "txtCheckNumber2"
		Me.txtCheckNumber2.Size = New System.Drawing.Size(73, 20)
		Me.txtCheckNumber2.TabIndex = 20
		Me.txtCheckNumber2.Visible = False
		'
		'CheckNumberLabel2
		'
		Me.CheckNumberLabel2.AutoSize = True
		Me.CheckNumberLabel2.Location = New System.Drawing.Point(18, 122)
		Me.CheckNumberLabel2.Name = "CheckNumberLabel2"
		Me.CheckNumberLabel2.Size = New System.Drawing.Size(81, 13)
		Me.CheckNumberLabel2.TabIndex = 19
		Me.CheckNumberLabel2.Text = "Check Number:"
		Me.CheckNumberLabel2.Visible = False
		'
		'BudgetCategoryLabel2
		'
		Me.BudgetCategoryLabel2.AutoSize = True
		Me.BudgetCategoryLabel2.Location = New System.Drawing.Point(10, 94)
		Me.BudgetCategoryLabel2.Name = "BudgetCategoryLabel2"
		Me.BudgetCategoryLabel2.Size = New System.Drawing.Size(89, 13)
		Me.BudgetCategoryLabel2.TabIndex = 16
		Me.BudgetCategoryLabel2.Text = "Budget Category:"
		'
		'ddlBudgetCategory
		'
		Me.ddlBudgetCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlBudgetCategory.FormattingEnabled = True
		Me.ddlBudgetCategory.Location = New System.Drawing.Point(105, 91)
		Me.ddlBudgetCategory.Name = "ddlBudgetCategory"
		Me.ddlBudgetCategory.Size = New System.Drawing.Size(121, 21)
		Me.ddlBudgetCategory.TabIndex = 15
		'
		'Label8
		'
		Me.Label8.AutoSize = True
		Me.Label8.Location = New System.Drawing.Point(6, 67)
		Me.Label8.Name = "Label8"
		Me.Label8.Size = New System.Drawing.Size(93, 13)
		Me.Label8.TabIndex = 14
		Me.Label8.Text = "Transaction Type:"
		'
		'ddlSecondTransaction
		'
		Me.ddlSecondTransaction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlSecondTransaction.FormattingEnabled = True
		Me.ddlSecondTransaction.Location = New System.Drawing.Point(105, 64)
		Me.ddlSecondTransaction.Name = "ddlSecondTransaction"
		Me.ddlSecondTransaction.Size = New System.Drawing.Size(121, 21)
		Me.ddlSecondTransaction.TabIndex = 3
		'
		'ddlPayee
		'
		Me.ddlPayee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlPayee.Enabled = False
		Me.ddlPayee.FormattingEnabled = True
		Me.ddlPayee.Location = New System.Drawing.Point(105, 77)
		Me.ddlPayee.Name = "ddlPayee"
		Me.ddlPayee.Size = New System.Drawing.Size(121, 21)
		Me.ddlPayee.TabIndex = 20
		'
		'grpBudgetCategory
		'
		Me.grpBudgetCategory.Controls.Add(Me.imgDeleteSplit3)
		Me.grpBudgetCategory.Controls.Add(Me.imgDeleteSplit2)
		Me.grpBudgetCategory.Controls.Add(Me.ddlBudgetCategory3)
		Me.grpBudgetCategory.Controls.Add(Me.txtSplitAmount1)
		Me.grpBudgetCategory.Controls.Add(Me.lnkAddSplit)
		Me.grpBudgetCategory.Controls.Add(Me.ddlBudgetCategory1)
		Me.grpBudgetCategory.Controls.Add(Me.txtSplitAmount2)
		Me.grpBudgetCategory.Controls.Add(Me.ddlBudgetCategory2)
		Me.grpBudgetCategory.Controls.Add(Me.txtSplitAmount3)
		Me.grpBudgetCategory.Location = New System.Drawing.Point(183, 103)
		Me.grpBudgetCategory.Name = "grpBudgetCategory"
		Me.grpBudgetCategory.Size = New System.Drawing.Size(222, 59)
		Me.grpBudgetCategory.TabIndex = 19
		Me.grpBudgetCategory.TabStop = False
		Me.grpBudgetCategory.Text = "Budget Category:"
		'
		'imgDeleteSplit3
		'
		Me.imgDeleteSplit3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.imgDeleteSplit3.Image = Global.Othala.Money.UI.My.Resources.Resources.delete
		Me.imgDeleteSplit3.Location = New System.Drawing.Point(207, 60)
		Me.imgDeleteSplit3.Name = "imgDeleteSplit3"
		Me.imgDeleteSplit3.Size = New System.Drawing.Size(15, 16)
		Me.imgDeleteSplit3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.imgDeleteSplit3.TabIndex = 23
		Me.imgDeleteSplit3.TabStop = False
		Me.imgDeleteSplit3.Visible = False
		'
		'imgDeleteSplit2
		'
		Me.imgDeleteSplit2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.imgDeleteSplit2.Image = Global.Othala.Money.UI.My.Resources.Resources.delete
		Me.imgDeleteSplit2.Location = New System.Drawing.Point(207, 38)
		Me.imgDeleteSplit2.Name = "imgDeleteSplit2"
		Me.imgDeleteSplit2.Size = New System.Drawing.Size(15, 16)
		Me.imgDeleteSplit2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.imgDeleteSplit2.TabIndex = 22
		Me.imgDeleteSplit2.TabStop = False
		Me.imgDeleteSplit2.Visible = False
		'
		'ddlBudgetCategory3
		'
		Me.ddlBudgetCategory3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlBudgetCategory3.FormattingEnabled = True
		Me.ddlBudgetCategory3.Location = New System.Drawing.Point(85, 58)
		Me.ddlBudgetCategory3.Name = "ddlBudgetCategory3"
		Me.ddlBudgetCategory3.Size = New System.Drawing.Size(121, 21)
		Me.ddlBudgetCategory3.TabIndex = 11
		Me.ddlBudgetCategory3.Visible = False
		'
		'txtSplitAmount1
		'
		Me.txtSplitAmount1.Location = New System.Drawing.Point(12, 18)
		Me.txtSplitAmount1.Name = "txtSplitAmount1"
		Me.txtSplitAmount1.Size = New System.Drawing.Size(67, 20)
		Me.txtSplitAmount1.TabIndex = 6
		Me.txtSplitAmount1.Text = "0.00"
		Me.txtSplitAmount1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		Me.txtSplitAmount1.Visible = False
		'
		'lnkAddSplit
		'
		Me.lnkAddSplit.AutoSize = True
		Me.lnkAddSplit.Location = New System.Drawing.Point(9, 41)
		Me.lnkAddSplit.Name = "lnkAddSplit"
		Me.lnkAddSplit.Size = New System.Drawing.Size(49, 13)
		Me.lnkAddSplit.TabIndex = 12
		Me.lnkAddSplit.TabStop = True
		Me.lnkAddSplit.Text = "Add Split"
		'
		'ddlBudgetCategory1
		'
		Me.ddlBudgetCategory1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlBudgetCategory1.FormattingEnabled = True
		Me.ddlBudgetCategory1.Location = New System.Drawing.Point(85, 17)
		Me.ddlBudgetCategory1.Name = "ddlBudgetCategory1"
		Me.ddlBudgetCategory1.Size = New System.Drawing.Size(121, 21)
		Me.ddlBudgetCategory1.TabIndex = 7
		'
		'txtSplitAmount2
		'
		Me.txtSplitAmount2.Location = New System.Drawing.Point(12, 39)
		Me.txtSplitAmount2.Name = "txtSplitAmount2"
		Me.txtSplitAmount2.Size = New System.Drawing.Size(67, 20)
		Me.txtSplitAmount2.TabIndex = 8
		Me.txtSplitAmount2.Text = "0.00"
		Me.txtSplitAmount2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		Me.txtSplitAmount2.Visible = False
		'
		'ddlBudgetCategory2
		'
		Me.ddlBudgetCategory2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlBudgetCategory2.FormattingEnabled = True
		Me.ddlBudgetCategory2.Location = New System.Drawing.Point(85, 38)
		Me.ddlBudgetCategory2.Name = "ddlBudgetCategory2"
		Me.ddlBudgetCategory2.Size = New System.Drawing.Size(121, 21)
		Me.ddlBudgetCategory2.TabIndex = 9
		Me.ddlBudgetCategory2.Visible = False
		'
		'txtSplitAmount3
		'
		Me.txtSplitAmount3.Location = New System.Drawing.Point(12, 59)
		Me.txtSplitAmount3.Name = "txtSplitAmount3"
		Me.txtSplitAmount3.Size = New System.Drawing.Size(67, 20)
		Me.txtSplitAmount3.TabIndex = 10
		Me.txtSplitAmount3.Text = "0.00"
		Me.txtSplitAmount3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		Me.txtSplitAmount3.Visible = False
		'
		'txtMemo
		'
		Me.txtMemo.Location = New System.Drawing.Point(105, 170)
		Me.txtMemo.Multiline = True
		Me.txtMemo.Name = "txtMemo"
		Me.txtMemo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
		Me.txtMemo.Size = New System.Drawing.Size(300, 51)
		Me.txtMemo.TabIndex = 13
		'
		'memoLabel
		'
		Me.memoLabel.AutoSize = True
		Me.memoLabel.Location = New System.Drawing.Point(60, 170)
		Me.memoLabel.Name = "memoLabel"
		Me.memoLabel.Size = New System.Drawing.Size(39, 13)
		Me.memoLabel.TabIndex = 17
		Me.memoLabel.Text = "Memo:"
		'
		'txtAmount
		'
		Me.txtAmount.Location = New System.Drawing.Point(105, 103)
		Me.txtAmount.Name = "txtAmount"
		Me.txtAmount.Size = New System.Drawing.Size(72, 20)
		Me.txtAmount.TabIndex = 5
		Me.txtAmount.Text = "0.00"
		Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		'
		'Label10
		'
		Me.Label10.AutoSize = True
		Me.Label10.Location = New System.Drawing.Point(50, 106)
		Me.Label10.Name = "Label10"
		Me.Label10.Size = New System.Drawing.Size(46, 13)
		Me.Label10.TabIndex = 15
		Me.Label10.Text = "Amount:"
		'
		'Label9
		'
		Me.Label9.AutoSize = True
		Me.Label9.Location = New System.Drawing.Point(6, 51)
		Me.Label9.Name = "Label9"
		Me.Label9.Size = New System.Drawing.Size(93, 13)
		Me.Label9.TabIndex = 13
		Me.Label9.Text = "Transaction Type:"
		'
		'ddlTransactionType
		'
		Me.ddlTransactionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ddlTransactionType.FormattingEnabled = True
		Me.ddlTransactionType.Location = New System.Drawing.Point(105, 48)
		Me.ddlTransactionType.Name = "ddlTransactionType"
		Me.ddlTransactionType.Size = New System.Drawing.Size(121, 21)
		Me.ddlTransactionType.TabIndex = 2
		'
		'txtDescription
		'
		Me.txtDescription.Location = New System.Drawing.Point(239, 77)
		Me.txtDescription.Name = "txtDescription"
		Me.txtDescription.Size = New System.Drawing.Size(166, 20)
		Me.txtDescription.TabIndex = 4
		Me.txtDescription.Visible = False
		'
		'DescriptionLabel
		'
		Me.DescriptionLabel.AutoSize = True
		Me.DescriptionLabel.Location = New System.Drawing.Point(59, 80)
		Me.DescriptionLabel.Name = "DescriptionLabel"
		Me.DescriptionLabel.Size = New System.Drawing.Size(40, 13)
		Me.DescriptionLabel.TabIndex = 4
		Me.DescriptionLabel.Text = "Payee:"
		'
		'txtCheckNumber
		'
		Me.txtCheckNumber.Location = New System.Drawing.Point(332, 48)
		Me.txtCheckNumber.Name = "txtCheckNumber"
		Me.txtCheckNumber.Size = New System.Drawing.Size(73, 20)
		Me.txtCheckNumber.TabIndex = 3
		Me.txtCheckNumber.Visible = False
		'
		'CheckNumberLabel
		'
		Me.CheckNumberLabel.AutoSize = True
		Me.CheckNumberLabel.Location = New System.Drawing.Point(245, 51)
		Me.CheckNumberLabel.Name = "CheckNumberLabel"
		Me.CheckNumberLabel.Size = New System.Drawing.Size(81, 13)
		Me.CheckNumberLabel.TabIndex = 2
		Me.CheckNumberLabel.Text = "Check Number:"
		Me.CheckNumberLabel.Visible = False
		'
		'Label7
		'
		Me.Label7.AutoSize = True
		Me.Label7.Location = New System.Drawing.Point(66, 22)
		Me.Label7.Name = "Label7"
		Me.Label7.Size = New System.Drawing.Size(33, 13)
		Me.Label7.TabIndex = 1
		Me.Label7.Text = "Date:"
		'
		'dtpTransactionDate
		'
		Me.dtpTransactionDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
		Me.dtpTransactionDate.Location = New System.Drawing.Point(105, 18)
		Me.dtpTransactionDate.Name = "dtpTransactionDate"
		Me.dtpTransactionDate.Size = New System.Drawing.Size(114, 20)
		Me.dtpTransactionDate.TabIndex = 1
		'
		'btnCancelTransaction
		'
		Me.btnCancelTransaction.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.btnCancelTransaction.Location = New System.Drawing.Point(551, 288)
		Me.btnCancelTransaction.Name = "btnCancelTransaction"
		Me.btnCancelTransaction.Size = New System.Drawing.Size(75, 23)
		Me.btnCancelTransaction.TabIndex = 3
		Me.btnCancelTransaction.Text = "Cancel"
		Me.btnCancelTransaction.UseVisualStyleBackColor = True
		'
		'btnSaveTransaction
		'
		Me.btnSaveTransaction.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.btnSaveTransaction.Location = New System.Drawing.Point(632, 288)
		Me.btnSaveTransaction.Name = "btnSaveTransaction"
		Me.btnSaveTransaction.Size = New System.Drawing.Size(75, 23)
		Me.btnSaveTransaction.TabIndex = 2
		Me.btnSaveTransaction.Text = "Save"
		Me.btnSaveTransaction.UseVisualStyleBackColor = True
		'
		'Account
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackgroundImage = Global.Othala.Money.UI.My.Resources.Resources.FormBackGround
		Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ClientSize = New System.Drawing.Size(815, 483)
		Me.ControlBox = False
		Me.Controls.Add(Me.EditAccountPanel)
		Me.Controls.Add(Me.TransactionPanel)
		Me.Controls.Add(Me.AccountFooterPanel)
		Me.Controls.Add(Me.AccountPanel)
		Me.Controls.Add(Me.AccountHeaderPanel)
		Me.Controls.Add(Me.AccountTransactionsGrid)
		Me.DoubleBuffered = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "Account"
		CType(Me.BackImage, System.ComponentModel.ISupportInitialize).EndInit()
		Me.AccountHeaderPanel.ResumeLayout(False)
		Me.AccountPanel.ResumeLayout(False)
		Me.Column4Panel.ResumeLayout(False)
		Me.Column3Panel.ResumeLayout(False)
		Me.Column2Panel.ResumeLayout(False)
		Me.Column1Panel.ResumeLayout(False)
		CType(Me.AccountTransactionsGrid, System.ComponentModel.ISupportInitialize).EndInit()
		Me.AccountFooterPanel.ResumeLayout(False)
		Me.EditAccountPanel.ResumeLayout(False)
		Me.EditAccountPanel2.ResumeLayout(False)
		Me.EditAccountPanel2.PerformLayout()
		Me.TransactionPanel.ResumeLayout(False)
		Me.Panel2.ResumeLayout(False)
		Me.Panel2.PerformLayout()
		Me.grpDoubleEntry.ResumeLayout(False)
		Me.grpDoubleEntry.PerformLayout()
		Me.grpBudgetCategory.ResumeLayout(False)
		Me.grpBudgetCategory.PerformLayout()
		CType(Me.imgDeleteSplit3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgDeleteSplit2, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub

	Friend WithEvents BackImage As PictureBox
	Friend WithEvents AccountHeaderPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents AccountHeaderLabel As Label
	Friend WithEvents AccountPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents lnkInstitution As LinkLabel
	Friend WithEvents Column4Panel As MetroFramework.Controls.MetroPanel
	Friend WithEvents Column3Panel As MetroFramework.Controls.MetroPanel
	Friend WithEvents lblInstitutionLabel As Label
	Friend WithEvents Column2Panel As MetroFramework.Controls.MetroPanel
	Friend WithEvents lblAccountNumber As Label
	Friend WithEvents Column1Panel As MetroFramework.Controls.MetroPanel
	Friend WithEvents lblAccountNumberLabel As Label
	Friend WithEvents AccountTransactionsGrid As DataGridView
	Friend WithEvents DateColumn As DataGridViewTextBoxColumn
	Friend WithEvents AccountFooterPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents NewTransactionButton As Button
	Friend WithEvents lblOutstandingBalance As Label
	Friend WithEvents OutstandingLabel As Label
	Friend WithEvents lblReconciledBalance As Label
	Friend WithEvents ReconciledLabel As Label
	Friend WithEvents lblAccountBalance As Label
	Friend WithEvents Label1 As Label
	Friend WithEvents btnEditAccount As Button
	Friend WithEvents EditAccountPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents btnCancelEdit As Button
	Friend WithEvents btnSaveAccount As Button
	Friend WithEvents TransactionPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents btnCancelTransaction As Button
	Friend WithEvents btnSaveTransaction As Button
	Friend WithEvents Panel2 As Panel
	Friend WithEvents EditAccountPanel2 As Panel
	Friend WithEvents Label6 As Label
	Friend WithEvents Label5 As Label
	Friend WithEvents Label4 As Label
	Friend WithEvents Label3 As Label
	Friend WithEvents Label2 As Label
	Friend WithEvents AllocationAccountLabel As Label
	Friend WithEvents CloseDateLabel As Label
	Friend WithEvents InstitutionLabel As Label
	Friend WithEvents ddlAccountType As ComboBox
	Friend WithEvents CreditLimitLabel As Label
	Friend WithEvents APRLabel As Label
	Friend WithEvents PaymentAmountLabel As Label
	Friend WithEvents ddlAccountStatus As ComboBox
	Friend WithEvents ddlAllocationAccounts As ComboBox
	Friend WithEvents ddlInstitutions As ComboBox
	Friend WithEvents lblCloseDate As Label
	Friend WithEvents txtAccountNumber As TextBox
	Friend WithEvents txtAccountName As TextBox
	Friend WithEvents dtpAccountOpenDate As DateTimePicker
	Friend WithEvents txtAPR As TextBox
	Friend WithEvents txtPaymentAmount As TextBox
	Friend WithEvents txtCreditLimit As TextBox
	Friend WithEvents Label9 As Label
	Friend WithEvents ddlTransactionType As ComboBox
	Friend WithEvents txtDescription As TextBox
	Friend WithEvents DescriptionLabel As Label
	Friend WithEvents txtCheckNumber As TextBox
	Friend WithEvents CheckNumberLabel As Label
	Friend WithEvents Label7 As Label
	Friend WithEvents dtpTransactionDate As DateTimePicker
	Friend WithEvents txtMemo As TextBox
	Friend WithEvents memoLabel As Label
	Friend WithEvents txtAmount As TextBox
	Friend WithEvents Label10 As Label
	Friend WithEvents grpBudgetCategory As GroupBox
	Friend WithEvents ddlBudgetCategory1 As ComboBox
	Friend WithEvents lnkAddSplit As LinkLabel
	Friend WithEvents txtSplitAmount1 As TextBox
	Friend WithEvents ddlBudgetCategory3 As ComboBox
	Friend WithEvents txtSplitAmount2 As TextBox
	Friend WithEvents ddlBudgetCategory2 As ComboBox
	Friend WithEvents txtSplitAmount3 As TextBox
	Friend WithEvents imgDeleteSplit3 As PictureBox
	Friend WithEvents imgDeleteSplit2 As PictureBox
	Friend WithEvents ddlPayee As ComboBox
	Friend WithEvents grpDoubleEntry As GroupBox
	Friend WithEvents BudgetCategoryLabel2 As Label
	Friend WithEvents Label8 As Label
	Friend WithEvents ddlSecondTransaction As ComboBox
	Friend WithEvents ddlBudgetCategory As ComboBox
	Friend WithEvents txtCheckNumber2 As TextBox
	Friend WithEvents CheckNumberLabel2 As Label
	Friend WithEvents lblDoubleEntryText As Label
	Friend WithEvents lblWarning As Label
End Class
