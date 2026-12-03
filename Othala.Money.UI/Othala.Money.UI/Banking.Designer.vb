<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Banking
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
		Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Banking))
		Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
		Me.BankAccountsGrid = New System.Windows.Forms.DataGridView()
		Me.AccountName = New System.Windows.Forms.DataGridViewLinkColumn()
		Me.AccountType = New System.Windows.Forms.DataGridViewTextBoxColumn()
		Me.AccountNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
		Me.BankName = New System.Windows.Forms.DataGridViewTextBoxColumn()
		Me.AccountBalance = New System.Windows.Forms.DataGridViewTextBoxColumn()
		Me.AccountId = New System.Windows.Forms.DataGridViewTextBoxColumn()
		Me.BankingHeaderPanel = New MetroFramework.Controls.MetroPanel()
		Me.ExpandCollapseBank = New System.Windows.Forms.PictureBox()
		Me.rdoShowActive = New System.Windows.Forms.RadioButton()
		Me.rdoShowAll = New System.Windows.Forms.RadioButton()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.BankAccountsPanel = New MetroFramework.Controls.MetroPanel()
		Me.CreditCardsHeaderPanel = New MetroFramework.Controls.MetroPanel()
		Me.ExpandCollapseCreditCards = New System.Windows.Forms.PictureBox()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.CreditCardsPanel = New MetroFramework.Controls.MetroPanel()
		Me.CreditCardGrid = New System.Windows.Forms.DataGridView()
		Me.LoansHeaderPanel = New MetroFramework.Controls.MetroPanel()
		Me.ExpandCollapseLoans = New System.Windows.Forms.PictureBox()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.LoansPanel = New MetroFramework.Controls.MetroPanel()
		Me.LoansGrid = New System.Windows.Forms.DataGridView()
		CType(Me.BankAccountsGrid,System.ComponentModel.ISupportInitialize).BeginInit
		Me.BankingHeaderPanel.SuspendLayout
		CType(Me.ExpandCollapseBank,System.ComponentModel.ISupportInitialize).BeginInit
		Me.BankAccountsPanel.SuspendLayout
		Me.CreditCardsHeaderPanel.SuspendLayout
		CType(Me.ExpandCollapseCreditCards,System.ComponentModel.ISupportInitialize).BeginInit
		Me.CreditCardsPanel.SuspendLayout
		CType(Me.CreditCardGrid,System.ComponentModel.ISupportInitialize).BeginInit
		Me.LoansHeaderPanel.SuspendLayout
		CType(Me.ExpandCollapseLoans,System.ComponentModel.ISupportInitialize).BeginInit
		Me.LoansPanel.SuspendLayout
		CType(Me.LoansGrid,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'BankAccountsGrid
		'
		Me.BankAccountsGrid.AllowUserToAddRows = false
		Me.BankAccountsGrid.AllowUserToDeleteRows = false
		DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Gray
		DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
		Me.BankAccountsGrid.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
		Me.BankAccountsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
		Me.BankAccountsGrid.BackgroundColor = System.Drawing.Color.LightGray
		Me.BankAccountsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.BankAccountsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
		Me.BankAccountsGrid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable
		Me.BankAccountsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
		DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle2.BackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.BankAccountsGrid.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
		Me.BankAccountsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
		Me.BankAccountsGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.AccountName, Me.AccountType, Me.AccountNumber, Me.BankName, Me.AccountBalance, Me.AccountId})
		DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle4.BackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.ControlDark
		DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
		Me.BankAccountsGrid.DefaultCellStyle = DataGridViewCellStyle4
		Me.BankAccountsGrid.Dock = System.Windows.Forms.DockStyle.Top
		Me.BankAccountsGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
		Me.BankAccountsGrid.EnableHeadersVisualStyles = false
		Me.BankAccountsGrid.GridColor = System.Drawing.Color.Silver
		Me.BankAccountsGrid.Location = New System.Drawing.Point(0, 0)
		Me.BankAccountsGrid.Margin = New System.Windows.Forms.Padding(0)
		Me.BankAccountsGrid.MultiSelect = false
		Me.BankAccountsGrid.Name = "BankAccountsGrid"
		Me.BankAccountsGrid.ReadOnly = true
		Me.BankAccountsGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
		DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle5.BackColor = System.Drawing.Color.DarkGray
		DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle5.ForeColor = System.Drawing.Color.White
		DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.GrayText
		DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.BankAccountsGrid.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
		Me.BankAccountsGrid.RowHeadersVisible = false
		Me.BankAccountsGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
		DataGridViewCellStyle6.BackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.Gray
		Me.BankAccountsGrid.RowsDefaultCellStyle = DataGridViewCellStyle6
		Me.BankAccountsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
		Me.BankAccountsGrid.ShowCellErrors = false
		Me.BankAccountsGrid.ShowCellToolTips = false
		Me.BankAccountsGrid.ShowEditingIcon = false
		Me.BankAccountsGrid.ShowRowErrors = false
		Me.BankAccountsGrid.Size = New System.Drawing.Size(716, 92)
		Me.BankAccountsGrid.TabIndex = 0
		Me.BankAccountsGrid.TabStop = false
		'
		'AccountName
		'
		Me.AccountName.HeaderText = "Account Name"
		Me.AccountName.Name = "AccountName"
		Me.AccountName.ReadOnly = true
		Me.AccountName.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
		Me.AccountName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
		Me.AccountName.Width = 93
		'
		'AccountType
		'
		Me.AccountType.HeaderText = "Account Type"
		Me.AccountType.Name = "AccountType"
		Me.AccountType.ReadOnly = true
		Me.AccountType.Width = 89
		'
		'AccountNumber
		'
		Me.AccountNumber.HeaderText = "Account Number"
		Me.AccountNumber.Name = "AccountNumber"
		Me.AccountNumber.ReadOnly = true
		Me.AccountNumber.Width = 101
		'
		'BankName
		'
		Me.BankName.HeaderText = "BankName"
		Me.BankName.Name = "BankName"
		Me.BankName.ReadOnly = true
		Me.BankName.Width = 83
		'
		'AccountBalance
		'
		DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
		Me.AccountBalance.DefaultCellStyle = DataGridViewCellStyle3
		Me.AccountBalance.HeaderText = "Current Balance"
		Me.AccountBalance.Name = "AccountBalance"
		Me.AccountBalance.ReadOnly = true
		Me.AccountBalance.Width = 97
		'
		'AccountId
		'
		Me.AccountId.HeaderText = ""
		Me.AccountId.Name = "AccountId"
		Me.AccountId.ReadOnly = true
		Me.AccountId.Visible = false
		'
		'BankingHeaderPanel
		'
		Me.BankingHeaderPanel.BackColor = System.Drawing.Color.Transparent
		Me.BankingHeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.BankingHeaderPanel.Controls.Add(Me.ExpandCollapseBank)
		Me.BankingHeaderPanel.Controls.Add(Me.rdoShowActive)
		Me.BankingHeaderPanel.Controls.Add(Me.rdoShowAll)
		Me.BankingHeaderPanel.Controls.Add(Me.Label1)
		Me.BankingHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.BankingHeaderPanel.HorizontalScrollbarBarColor = true
		Me.BankingHeaderPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.BankingHeaderPanel.HorizontalScrollbarSize = 10
		Me.BankingHeaderPanel.Location = New System.Drawing.Point(0, 0)
		Me.BankingHeaderPanel.Name = "BankingHeaderPanel"
		Me.BankingHeaderPanel.Size = New System.Drawing.Size(718, 28)
		Me.BankingHeaderPanel.TabIndex = 1
		Me.BankingHeaderPanel.UseCustomBackColor = true
		Me.BankingHeaderPanel.VerticalScrollbarBarColor = true
		Me.BankingHeaderPanel.VerticalScrollbarHighlightOnWheel = false
		Me.BankingHeaderPanel.VerticalScrollbarSize = 10
		'
		'ExpandCollapseBank
		'
		Me.ExpandCollapseBank.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.ExpandCollapseBank.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ExpandCollapseBank.Image = CType(resources.GetObject("ExpandCollapseBank.Image"),System.Drawing.Image)
		Me.ExpandCollapseBank.Location = New System.Drawing.Point(696, 8)
		Me.ExpandCollapseBank.Name = "ExpandCollapseBank"
		Me.ExpandCollapseBank.Size = New System.Drawing.Size(19, 17)
		Me.ExpandCollapseBank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.ExpandCollapseBank.TabIndex = 5
		Me.ExpandCollapseBank.TabStop = false
		'
		'rdoShowActive
		'
		Me.rdoShowActive.AutoSize = true
		Me.rdoShowActive.Checked = true
		Me.rdoShowActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.rdoShowActive.Location = New System.Drawing.Point(220, 8)
		Me.rdoShowActive.Name = "rdoShowActive"
		Me.rdoShowActive.Size = New System.Drawing.Size(84, 17)
		Me.rdoShowActive.TabIndex = 4
		Me.rdoShowActive.TabStop = true
		Me.rdoShowActive.Text = "Show Active"
		Me.rdoShowActive.UseVisualStyleBackColor = true
		'
		'rdoShowAll
		'
		Me.rdoShowAll.AutoSize = true
		Me.rdoShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.rdoShowAll.Location = New System.Drawing.Point(310, 8)
		Me.rdoShowAll.Name = "rdoShowAll"
		Me.rdoShowAll.Size = New System.Drawing.Size(65, 17)
		Me.rdoShowAll.TabIndex = 3
		Me.rdoShowAll.Text = "Show All"
		Me.rdoShowAll.UseVisualStyleBackColor = true
		'
		'Label1
		'
		Me.Label1.Dock = System.Windows.Forms.DockStyle.Left
		Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label1.ForeColor = System.Drawing.Color.DimGray
		Me.Label1.Location = New System.Drawing.Point(0, 0)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(110, 28)
		Me.Label1.TabIndex = 2
		Me.Label1.Text = "Bank Accounts"
		Me.Label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'BankAccountsPanel
		'
		Me.BankAccountsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.BankAccountsPanel.Controls.Add(Me.BankAccountsGrid)
		Me.BankAccountsPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.BankAccountsPanel.HorizontalScrollbarBarColor = true
		Me.BankAccountsPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.BankAccountsPanel.HorizontalScrollbarSize = 10
		Me.BankAccountsPanel.Location = New System.Drawing.Point(0, 28)
		Me.BankAccountsPanel.Name = "BankAccountsPanel"
		Me.BankAccountsPanel.Size = New System.Drawing.Size(718, 102)
		Me.BankAccountsPanel.TabIndex = 7
		Me.BankAccountsPanel.VerticalScrollbarBarColor = true
		Me.BankAccountsPanel.VerticalScrollbarHighlightOnWheel = false
		Me.BankAccountsPanel.VerticalScrollbarSize = 10
		'
		'CreditCardsHeaderPanel
		'
		Me.CreditCardsHeaderPanel.BackColor = System.Drawing.Color.Transparent
		Me.CreditCardsHeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.CreditCardsHeaderPanel.Controls.Add(Me.ExpandCollapseCreditCards)
		Me.CreditCardsHeaderPanel.Controls.Add(Me.Label2)
		Me.CreditCardsHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.CreditCardsHeaderPanel.HorizontalScrollbarBarColor = true
		Me.CreditCardsHeaderPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.CreditCardsHeaderPanel.HorizontalScrollbarSize = 10
		Me.CreditCardsHeaderPanel.Location = New System.Drawing.Point(0, 130)
		Me.CreditCardsHeaderPanel.Name = "CreditCardsHeaderPanel"
		Me.CreditCardsHeaderPanel.Size = New System.Drawing.Size(718, 28)
		Me.CreditCardsHeaderPanel.TabIndex = 8
		Me.CreditCardsHeaderPanel.UseCustomBackColor = true
		Me.CreditCardsHeaderPanel.VerticalScrollbarBarColor = true
		Me.CreditCardsHeaderPanel.VerticalScrollbarHighlightOnWheel = false
		Me.CreditCardsHeaderPanel.VerticalScrollbarSize = 10
		'
		'ExpandCollapseCreditCards
		'
		Me.ExpandCollapseCreditCards.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.ExpandCollapseCreditCards.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ExpandCollapseCreditCards.Image = CType(resources.GetObject("ExpandCollapseCreditCards.Image"),System.Drawing.Image)
		Me.ExpandCollapseCreditCards.Location = New System.Drawing.Point(696, 8)
		Me.ExpandCollapseCreditCards.Name = "ExpandCollapseCreditCards"
		Me.ExpandCollapseCreditCards.Size = New System.Drawing.Size(19, 17)
		Me.ExpandCollapseCreditCards.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.ExpandCollapseCreditCards.TabIndex = 5
		Me.ExpandCollapseCreditCards.TabStop = false
		'
		'Label2
		'
		Me.Label2.Dock = System.Windows.Forms.DockStyle.Left
		Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label2.ForeColor = System.Drawing.Color.DimGray
		Me.Label2.Location = New System.Drawing.Point(0, 0)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(110, 28)
		Me.Label2.TabIndex = 2
		Me.Label2.Text = "Credit Cards"
		Me.Label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CreditCardsPanel
		'
		Me.CreditCardsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.CreditCardsPanel.Controls.Add(Me.CreditCardGrid)
		Me.CreditCardsPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.CreditCardsPanel.HorizontalScrollbarBarColor = true
		Me.CreditCardsPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.CreditCardsPanel.HorizontalScrollbarSize = 10
		Me.CreditCardsPanel.Location = New System.Drawing.Point(0, 158)
		Me.CreditCardsPanel.Name = "CreditCardsPanel"
		Me.CreditCardsPanel.Size = New System.Drawing.Size(718, 102)
		Me.CreditCardsPanel.TabIndex = 9
		Me.CreditCardsPanel.VerticalScrollbarBarColor = true
		Me.CreditCardsPanel.VerticalScrollbarHighlightOnWheel = false
		Me.CreditCardsPanel.VerticalScrollbarSize = 10
		'
		'CreditCardGrid
		'
		Me.CreditCardGrid.AllowUserToAddRows = false
		Me.CreditCardGrid.AllowUserToDeleteRows = false
		DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.Gray
		DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
		Me.CreditCardGrid.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
		Me.CreditCardGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
		Me.CreditCardGrid.BackgroundColor = System.Drawing.Color.LightGray
		Me.CreditCardGrid.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.CreditCardGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
		Me.CreditCardGrid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable
		Me.CreditCardGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
		DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle8.BackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.CreditCardGrid.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
		Me.CreditCardGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle9.BackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.ControlDark
		DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
		Me.CreditCardGrid.DefaultCellStyle = DataGridViewCellStyle9
		Me.CreditCardGrid.Dock = System.Windows.Forms.DockStyle.Top
		Me.CreditCardGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
		Me.CreditCardGrid.EnableHeadersVisualStyles = false
		Me.CreditCardGrid.GridColor = System.Drawing.Color.Silver
		Me.CreditCardGrid.Location = New System.Drawing.Point(0, 0)
		Me.CreditCardGrid.Margin = New System.Windows.Forms.Padding(0)
		Me.CreditCardGrid.MultiSelect = false
		Me.CreditCardGrid.Name = "CreditCardGrid"
		Me.CreditCardGrid.ReadOnly = true
		Me.CreditCardGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
		DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle10.BackColor = System.Drawing.Color.DarkGray
		DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle10.ForeColor = System.Drawing.Color.White
		DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.GrayText
		DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.CreditCardGrid.RowHeadersDefaultCellStyle = DataGridViewCellStyle10
		Me.CreditCardGrid.RowHeadersVisible = false
		Me.CreditCardGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
		DataGridViewCellStyle11.BackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.Gray
		Me.CreditCardGrid.RowsDefaultCellStyle = DataGridViewCellStyle11
		Me.CreditCardGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
		Me.CreditCardGrid.ShowCellErrors = false
		Me.CreditCardGrid.ShowCellToolTips = false
		Me.CreditCardGrid.ShowEditingIcon = false
		Me.CreditCardGrid.ShowRowErrors = false
		Me.CreditCardGrid.Size = New System.Drawing.Size(716, 92)
		Me.CreditCardGrid.TabIndex = 0
		Me.CreditCardGrid.TabStop = false
		'
		'LoansHeaderPanel
		'
		Me.LoansHeaderPanel.BackColor = System.Drawing.Color.Transparent
		Me.LoansHeaderPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
		Me.LoansHeaderPanel.Controls.Add(Me.ExpandCollapseLoans)
		Me.LoansHeaderPanel.Controls.Add(Me.Label3)
		Me.LoansHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.LoansHeaderPanel.HorizontalScrollbarBarColor = true
		Me.LoansHeaderPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.LoansHeaderPanel.HorizontalScrollbarSize = 10
		Me.LoansHeaderPanel.Location = New System.Drawing.Point(0, 260)
		Me.LoansHeaderPanel.Name = "LoansHeaderPanel"
		Me.LoansHeaderPanel.Size = New System.Drawing.Size(718, 28)
		Me.LoansHeaderPanel.TabIndex = 10
		Me.LoansHeaderPanel.UseCustomBackColor = true
		Me.LoansHeaderPanel.VerticalScrollbarBarColor = true
		Me.LoansHeaderPanel.VerticalScrollbarHighlightOnWheel = false
		Me.LoansHeaderPanel.VerticalScrollbarSize = 10
		'
		'ExpandCollapseLoans
		'
		Me.ExpandCollapseLoans.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.ExpandCollapseLoans.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ExpandCollapseLoans.Image = CType(resources.GetObject("ExpandCollapseLoans.Image"),System.Drawing.Image)
		Me.ExpandCollapseLoans.Location = New System.Drawing.Point(696, 8)
		Me.ExpandCollapseLoans.Name = "ExpandCollapseLoans"
		Me.ExpandCollapseLoans.Size = New System.Drawing.Size(19, 17)
		Me.ExpandCollapseLoans.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.ExpandCollapseLoans.TabIndex = 5
		Me.ExpandCollapseLoans.TabStop = false
		'
		'Label3
		'
		Me.Label3.Dock = System.Windows.Forms.DockStyle.Left
		Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label3.ForeColor = System.Drawing.Color.DimGray
		Me.Label3.Location = New System.Drawing.Point(0, 0)
		Me.Label3.Name = "Label3"
		Me.Label3.Size = New System.Drawing.Size(110, 28)
		Me.Label3.TabIndex = 2
		Me.Label3.Text = "Loans"
		Me.Label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LoansPanel
		'
		Me.LoansPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.LoansPanel.Controls.Add(Me.LoansGrid)
		Me.LoansPanel.Dock = System.Windows.Forms.DockStyle.Top
		Me.LoansPanel.HorizontalScrollbarBarColor = true
		Me.LoansPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.LoansPanel.HorizontalScrollbarSize = 10
		Me.LoansPanel.Location = New System.Drawing.Point(0, 288)
		Me.LoansPanel.Name = "LoansPanel"
		Me.LoansPanel.Size = New System.Drawing.Size(718, 102)
		Me.LoansPanel.TabIndex = 11
		Me.LoansPanel.VerticalScrollbarBarColor = true
		Me.LoansPanel.VerticalScrollbarHighlightOnWheel = false
		Me.LoansPanel.VerticalScrollbarSize = 10
		'
		'LoansGrid
		'
		Me.LoansGrid.AllowUserToAddRows = false
		Me.LoansGrid.AllowUserToDeleteRows = false
		DataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.Gray
		DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White
		Me.LoansGrid.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle12
		Me.LoansGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
		Me.LoansGrid.BackgroundColor = System.Drawing.Color.LightGray
		Me.LoansGrid.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.LoansGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
		Me.LoansGrid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable
		Me.LoansGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
		DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle13.BackColor = System.Drawing.Color.DimGray
		DataGridViewCellStyle13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.LoansGrid.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle13
		Me.LoansGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle14.BackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.ControlDark
		DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
		DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
		Me.LoansGrid.DefaultCellStyle = DataGridViewCellStyle14
		Me.LoansGrid.Dock = System.Windows.Forms.DockStyle.Top
		Me.LoansGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
		Me.LoansGrid.EnableHeadersVisualStyles = false
		Me.LoansGrid.GridColor = System.Drawing.Color.Silver
		Me.LoansGrid.Location = New System.Drawing.Point(0, 0)
		Me.LoansGrid.Margin = New System.Windows.Forms.Padding(0)
		Me.LoansGrid.MultiSelect = false
		Me.LoansGrid.Name = "LoansGrid"
		Me.LoansGrid.ReadOnly = true
		Me.LoansGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
		DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle15.BackColor = System.Drawing.Color.DarkGray
		DataGridViewCellStyle15.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		DataGridViewCellStyle15.ForeColor = System.Drawing.Color.White
		DataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.GrayText
		DataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer), CType(CType(224,Byte),Integer))
		DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
		Me.LoansGrid.RowHeadersDefaultCellStyle = DataGridViewCellStyle15
		Me.LoansGrid.RowHeadersVisible = false
		Me.LoansGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
		DataGridViewCellStyle16.BackColor = System.Drawing.Color.Silver
		DataGridViewCellStyle16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
		DataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.Gray
		Me.LoansGrid.RowsDefaultCellStyle = DataGridViewCellStyle16
		Me.LoansGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
		Me.LoansGrid.ShowCellErrors = false
		Me.LoansGrid.ShowCellToolTips = false
		Me.LoansGrid.ShowEditingIcon = false
		Me.LoansGrid.ShowRowErrors = false
		Me.LoansGrid.Size = New System.Drawing.Size(716, 92)
		Me.LoansGrid.TabIndex = 0
		Me.LoansGrid.TabStop = false
		'
		'Banking
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.AutoScroll = true
		Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"),System.Drawing.Image)
		Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ClientSize = New System.Drawing.Size(718, 685)
		Me.ControlBox = false
		Me.Controls.Add(Me.LoansPanel)
		Me.Controls.Add(Me.LoansHeaderPanel)
		Me.Controls.Add(Me.CreditCardsPanel)
		Me.Controls.Add(Me.CreditCardsHeaderPanel)
		Me.Controls.Add(Me.BankAccountsPanel)
		Me.Controls.Add(Me.BankingHeaderPanel)
		Me.DoubleBuffered = true
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "Banking"
		CType(Me.BankAccountsGrid,System.ComponentModel.ISupportInitialize).EndInit
		Me.BankingHeaderPanel.ResumeLayout(false)
		Me.BankingHeaderPanel.PerformLayout
		CType(Me.ExpandCollapseBank,System.ComponentModel.ISupportInitialize).EndInit
		Me.BankAccountsPanel.ResumeLayout(false)
		Me.CreditCardsHeaderPanel.ResumeLayout(false)
		CType(Me.ExpandCollapseCreditCards,System.ComponentModel.ISupportInitialize).EndInit
		Me.CreditCardsPanel.ResumeLayout(false)
		CType(Me.CreditCardGrid,System.ComponentModel.ISupportInitialize).EndInit
		Me.LoansHeaderPanel.ResumeLayout(false)
		CType(Me.ExpandCollapseLoans,System.ComponentModel.ISupportInitialize).EndInit
		Me.LoansPanel.ResumeLayout(false)
		CType(Me.LoansGrid,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub

	Friend WithEvents BankAccountsGrid As DataGridView
	Friend WithEvents BankingHeaderPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents rdoShowActive As RadioButton
	Friend WithEvents rdoShowAll As RadioButton
	Friend WithEvents Label1 As Label
	Friend WithEvents AccountName As DataGridViewLinkColumn
	Friend WithEvents AccountType As DataGridViewTextBoxColumn
	Friend WithEvents AccountNumber As DataGridViewTextBoxColumn
	Friend WithEvents BankName As DataGridViewTextBoxColumn
	Friend WithEvents AccountBalance As DataGridViewTextBoxColumn
	Friend WithEvents AccountId As DataGridViewTextBoxColumn
	Friend WithEvents ExpandCollapseBank As PictureBox
	Friend WithEvents BankAccountsPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents CreditCardsHeaderPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents ExpandCollapseCreditCards As PictureBox
	Friend WithEvents Label2 As Label
	Friend WithEvents CreditCardsPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents CreditCardGrid As DataGridView
	Friend WithEvents LoansHeaderPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents ExpandCollapseLoans As PictureBox
	Friend WithEvents Label3 As Label
	Friend WithEvents LoansPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents LoansGrid As DataGridView
End Class
