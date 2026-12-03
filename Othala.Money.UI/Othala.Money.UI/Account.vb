Imports Othala.Money.Interfaces
Imports Othala.Common
Imports Othala.Money.Server
Imports Othala.Core.Interfaces
Imports System.ComponentModel

Public Class Account
	Public AccountId As Integer
	Public AccountType As AccountTypes
	Private CurrentAccount As IReadOnlyAccount
	Private EditedAccount As IAccount
	Private EditedEntity As IEntity
	Private CurrentEntity As IReadOnlyEntity
	Private TransactionsList As IReadOnlyAccountDetails
	Private EditedTransaction As IAccountDetail
	Private NextCheckNumber As Integer

	Private Sub BackImage_Click(sender As Object, e As EventArgs) Handles BackImage.Click
		Me.Hide()
		OthalaMoneyMain.ShowCurrentForm()
	End Sub

	Private Sub BackImage_MouseHover(sender As Object, e As EventArgs) Handles BackImage.MouseHover
		BackImage.Image = My.Resources.Back_Hover
	End Sub

	Private Sub BackImage_MouseLeave(sender As Object, e As EventArgs) Handles BackImage.MouseLeave
		BackImage.Image = My.Resources.back_Normal
	End Sub

	Private Sub Account_Activated(sender As Object, e As EventArgs) Handles Me.Activated
		Try
			If AccountId > 0 Then
				TransactionPanel.Visible = False
				EditAccountPanel.Visible = False
				AccountTransactionsGrid.BringToFront()
				btnEditAccount.Enabled = True
				NewTransactionButton.Enabled = True
				AccountPanel.Visible = True

				RefreshData()


			Else 'new account
				ReconciledLabel.Visible = False
				lblReconciledBalance.Visible = False
				OutstandingLabel.Visible = False
				lblOutstandingBalance.Visible = False
				lblAccountBalance.Text = "$0.00"
				TransactionPanel.Visible = False

				CurrentAccount = Nothing
				AccountPanel.Visible = False

				EditAccountPanel.Dock = DockStyle.Fill
				EditAccountPanel.Visible = True
				EditAccountPanel.BringToFront()

				btnEditAccount.Enabled = False
				NewTransactionButton.Enabled = False
				AccountHeaderLabel.Text = "New " & AccountType.ToString & " Account"
				BackImage.Visible = False

				EditedAccount = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.Account,
					AuthUser.UserToken)
				EditedAccount.AccountTypeID = AccountType

				LoadDDLs()
				EditAccount()
			End If

		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub RefreshData()
		Try
			CurrentAccount = ObjectFactory.GetLoadedReadOnlyBusinessObject(
					ObjectFactory.BusinessObjectType.Account,
					AccountId,
					AuthUser.UserToken)


			CurrentEntity = ObjectFactory.GetLoadedReadOnlyBusinessObject(
					ObjectFactory.BusinessObjectType.Entity,
					CurrentAccount.EntityID,
					AuthUser.UserToken)

			TransactionsList = ObjectFactory.CreateNewReadOnlyBusinessListObject(
					ObjectFactory.BusinessListObjectType.AccountDetails,
					AuthUser.UserToken)

			TransactionsList.SetAccountID(AccountId)

			TransactionsList = ObjectFactory.LoadReadOnlyBusinessListObject(
					TransactionsList,
					AuthUser.UserToken)

			AccountHeaderLabel.Text = CurrentAccount.AccountName

			LoadAccountData()

			LoadTransactions()
			LoadDDLs()
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub LoadAccountData()
		Dim LabelHeight As Integer = lblAccountNumberLabel.Height
		Dim foreColor As Color = lblAccountNumberLabel.ForeColor

		Column1Panel.Controls.Clear()
		Column2Panel.Controls.Clear()
		Column3Panel.Controls.Clear()
		Column4Panel.Controls.Clear()

		Me.lblAccountNumber.Text = CurrentAccount.AccountNumber
		Me.lnkInstitution.Text = CurrentEntity.EntityName
		If CurrentEntity.EntityURL = "" Then
			Me.lnkInstitution.LinkBehavior = LinkBehavior.NeverUnderline
		Else
			Me.lnkInstitution.LinkBehavior = LinkBehavior.AlwaysUnderline
		End If


		Column1Panel.Controls.Add(lblAccountNumberLabel)
		lblAccountNumberLabel.Dock = DockStyle.Top

		Column2Panel.Controls.Add(lblAccountNumber)
		lblAccountNumber.Dock = DockStyle.Top


		Column3Panel.Controls.Add(lblInstitutionLabel)
		lblInstitutionLabel.Dock = DockStyle.Top

		Column4Panel.Controls.Add(lnkInstitution)
		lnkInstitution.Dock = DockStyle.Top

		Me.AccountPanel.Height = LabelHeight

		Dim lblAccountTypeLabel As New Label With {
			.Text = "Account Type:",
			.TextAlign = ContentAlignment.MiddleRight,
			.BackColor = Color.Transparent,
			.AutoSize = False,
			.Height = LabelHeight,
			.ForeColor = foreColor
			}
		Dim lblAccountType As New Label With {
			.Text = CurrentAccount.AccountTypeID.ToString,
			.TextAlign = ContentAlignment.MiddleLeft,
			.BackColor = Color.Transparent,
			.AutoSize = False,
			.Height = LabelHeight,
			.ForeColor = foreColor
			}
		Column1Panel.Controls.Add(lblAccountTypeLabel)
		lblAccountTypeLabel.Dock = DockStyle.Top

		Me.AccountPanel.Height += LabelHeight
		Column2Panel.Controls.Add(lblAccountType)
		lblAccountType.Dock = DockStyle.Top


		Dim lblAccountStatusLabel As New Label With {
			.Text = "Account Status:",
			.TextAlign = ContentAlignment.MiddleRight,
			.BackColor = Color.Transparent,
			.AutoSize = False,
			.Height = LabelHeight,
			.ForeColor = foreColor
			}
		Dim lblAccountStatus As New Label With {
			.Text = CurrentAccount.AccountStatus.ToString,
			.TextAlign = ContentAlignment.MiddleLeft,
			.BackColor = Color.Transparent,
			.AutoSize = False,
			.Height = LabelHeight,
			.ForeColor = foreColor
			}
		Column1Panel.Controls.Add(lblAccountStatusLabel)
		lblAccountStatusLabel.Dock = DockStyle.Top
		Me.AccountPanel.Height += LabelHeight

		Column2Panel.Controls.Add(lblAccountStatus)
		lblAccountStatus.Dock = DockStyle.Top

		'footer fields
		lblAccountBalance.Text = CurrentAccount.AccountBalance.ToString(CURRENCYFORMAT_SIGN)
		If CurrentAccount.AccountBalance < 0 Then
			lblAccountBalance.ForeColor = Color.Red
		Else
			lblAccountBalance.ForeColor = Color.Black
		End If
		If CurrentAccount.AccountTypeID = AccountTypes.Checking OrElse
			CurrentAccount.AccountTypeID = AccountTypes.Savings Then

			ReconciledLabel.Visible = True
			ReconciledLabel.BringToFront()

			lblReconciledBalance.Visible = True
			lblReconciledBalance.BringToFront()

			OutstandingLabel.Visible = True
			OutstandingLabel.BringToFront()

			lblOutstandingBalance.Visible = True
			lblOutstandingBalance.BringToFront()


			lblReconciledBalance.Text = CurrentAccount.ReconciledBalance.ToString(CURRENCYFORMAT_SIGN)
			If CurrentAccount.ReconciledBalance < 0 Then
				lblReconciledBalance.ForeColor = Color.Red
			Else
				lblReconciledBalance.ForeColor = Color.Black
			End If

			lblOutstandingBalance.Text = CurrentAccount.OutstandingBalance.ToString(CURRENCYFORMAT_SIGN)
			If CurrentAccount.OutstandingBalance < 0 Then
				lblOutstandingBalance.ForeColor = Color.Red
			Else
				lblOutstandingBalance.ForeColor = Color.Black
			End If
		Else
			ReconciledLabel.Visible = False
			lblReconciledBalance.Visible = False
			OutstandingLabel.Visible = False
			lblOutstandingBalance.Visible = False
		End If

	End Sub


	Private Sub LoadTransactions()
		Dim template As DataGridViewCell = AccountTransactionsGrid.Columns.Item(0).CellTemplate
		Dim columnIndex As Integer = 0
		Dim Balance As Double = 0
		Dim rowIndex As Integer = 0
		Dim amountColIndex As Integer = 0
		Dim balanceColIndex As Integer = 0
		Dim checkBoxColumnIndex As Integer = 0

		With AccountTransactionsGrid
			.Rows.Clear()
			.Columns.Clear()

			'AccountDetailId column
			.Columns.Add(New DataGridViewColumn(template))
			.Columns(columnIndex).Visible = False
			columnIndex += 1

			'Date Column
			.Columns.Add(New DataGridViewColumn(template))
			.Columns(columnIndex).DefaultCellStyle.Format = DateFormat.ShortDate
			.Columns(columnIndex).HeaderText = "Date"
			columnIndex += 1

			If CurrentAccount.AccountTypeID = AccountTypes.Checking Then
				'Check Number Column
				.Columns.Add(New DataGridViewColumn(template))
				.Columns(columnIndex).HeaderText = "Check Number"
				columnIndex += 1
			End If

			If CurrentAccount.AccountTypeID = AccountTypes.Checking OrElse
				CurrentAccount.AccountTypeID = AccountTypes.Savings Then
				'Transaction Type Column
				.Columns.Add(New DataGridViewColumn(template))
				.Columns(columnIndex).HeaderText = "Type"
				columnIndex += 1
			End If

			'Transaction Description
			.Columns.Add(New DataGridViewColumn(template))
			.Columns(columnIndex).HeaderText = "Description"
			columnIndex += 1

			If CurrentAccount.AccountTypeID = AccountTypes.Checking Then
				'Category Column
				.Columns.Add(New DataGridViewColumn(template))
				.Columns(columnIndex).HeaderText = "Category"
				columnIndex += 1
			End If

			If CurrentAccount.AccountTypeID = AccountTypes.Checking OrElse
				CurrentAccount.AccountTypeID = AccountTypes.Savings Then
				'Reconcile checkbox Column
				.Columns.Add(New DataGridViewCheckBoxColumn)
				.Columns(columnIndex).HeaderText = "Rec"
				checkBoxColumnIndex = columnIndex
				columnIndex += 1
			End If


			'Amount
			.Columns.Add(New DataGridViewColumn(template))
			.Columns(columnIndex).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
			.Columns(columnIndex).HeaderText = "Amount"
			amountColIndex = columnIndex
			columnIndex += 1

			'Balance
			.Columns.Add(New DataGridViewColumn(template))
			.Columns(columnIndex).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
			.Columns(columnIndex).HeaderText = "Balance"
			balanceColIndex = columnIndex
			columnIndex += 1


			Dim Values() As String

			For Each accountDetailItem As IReadOnlyAccountDetail In TransactionsList

				Balance += accountDetailItem.Amount


				Select Case CurrentAccount.AccountTypeID
					Case AccountTypes.Checking
						Values = {
							accountDetailItem.AccountDetailID,
							accountDetailItem.TransactionDate,
							accountDetailItem.CheckNumber,
							accountDetailItem.TransactionType.ToString,
							accountDetailItem.Description,
							accountDetailItem.BudgetCategory.BudgetCategoryDesc,
							(accountDetailItem.ReconcileCode = ReconcileCode.Reconciled),
							accountDetailItem.Amount.ToString(CURRENCYFORMAT_NOSIGN),
							Balance.ToString(CURRENCYFORMAT_NOSIGN)
						}

					Case AccountTypes.Savings
						Values = {
							accountDetailItem.AccountDetailID,
							accountDetailItem.TransactionDate,
							accountDetailItem.TransactionType.ToString,
							accountDetailItem.Description,
							(accountDetailItem.ReconcileCode = ReconcileCode.Reconciled),
							accountDetailItem.Amount.ToString(CURRENCYFORMAT_NOSIGN),
							Balance.ToString(CURRENCYFORMAT_NOSIGN)
						}
					Case AccountTypes.Mortgage
						Values = {
							accountDetailItem.AccountDetailID,
							accountDetailItem.TransactionDate,
							accountDetailItem.Description,
							accountDetailItem.Amount.ToString(CURRENCYFORMAT_NOSIGN),
							Balance.ToString(CURRENCYFORMAT_NOSIGN)
						}
					Case AccountTypes.Loan
						Values = {
							accountDetailItem.AccountDetailID,
							accountDetailItem.TransactionDate,
							accountDetailItem.Description,
							accountDetailItem.Amount.ToString(CURRENCYFORMAT_NOSIGN),
							Balance.ToString(CURRENCYFORMAT_NOSIGN)
						}
					Case Else
						Values = {
							accountDetailItem.AccountDetailID,
							accountDetailItem.TransactionDate,
							accountDetailItem.Description,
							accountDetailItem.Amount.ToString(CURRENCYFORMAT_NOSIGN),
							Balance.ToString(CURRENCYFORMAT_NOSIGN)
						}

				End Select

				.Rows.Add(Values)
				If checkBoxColumnIndex > 0 Then
					If accountDetailItem.ReconcileCode = ReconcileCode.Outstanding Then
						.Rows(rowIndex).Cells(checkBoxColumnIndex).ToolTipText = "Reconcile. Check this box to indicate that the transaction has been reconciled with the bank. This cannot be undone."
					Else
						.Rows(rowIndex).Cells(checkBoxColumnIndex).ToolTipText = "Reconciled. Once a transaction has been marked as reconciled it cannot be changed."
					End If

				End If

				If accountDetailItem.Amount < 0 Then
					.Rows(rowIndex).Cells(amountColIndex).Style.ForeColor = Color.Red
				End If

				If Balance < 0 Then
					.Rows(rowIndex).Cells(balanceColIndex).Style.ForeColor = Color.Red
				End If

				.Rows(rowIndex).Selected = False
				rowIndex += 1
			Next

			If rowIndex > 1 Then
				'Make sure last row visible
				.FirstDisplayedScrollingRowIndex = .RowCount - 1
			End If

		End With


		NextCheckNumber = GetNextCheckNumber(CurrentAccount.AccountID)


	End Sub
	Private Sub lnkInstitution_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkInstitution.LinkClicked
		If CurrentEntity.EntityURL <> "" Then

			Dim sInfo As New ProcessStartInfo(CurrentEntity.EntityURL)

			Try
				Process.Start(sInfo)
			Catch ex As Exception
				Process.Start("iexplore.exe", sInfo.FileName)
			End Try
		End If
	End Sub

	Private Sub AccountTransactionsGrid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles AccountTransactionsGrid.CellContentClick

		If e.RowIndex >= 0 Then
			Dim AccountDetailId As Integer = AccountTransactionsGrid.Rows(e.RowIndex).Cells(0).Value
			If e.ColumnIndex >= 0 Then
				If TypeOf (AccountTransactionsGrid.Columns(e.ColumnIndex)) Is DataGridViewCheckBoxColumn Then
					'reconcile Checkbox Clicked
					Dim Cell As DataGridViewCell = AccountTransactionsGrid.Rows(e.RowIndex).Cells(e.ColumnIndex)
					'Can only change if value is false
					If Cell.Value = False Then
						Cell.Value = True
						TransactionReconciled(AccountDetailId)
					End If

				End If
			Else
				'Row Header clicked

			End If
		End If
	End Sub

	Private Sub TransactionReconciled(accountDetailId As Integer)
		Try
			Dim acctDetail As IAccountDetail
			acctDetail = ObjectFactory.GetLoadedBusinessObject(
				ObjectFactory.BusinessObjectType.AccountDetail,
				accountDetailId,
				AuthUser.UserToken)
			acctDetail.ReconcileCode = ReconcileCode.Reconciled
			ObjectFactory.SaveBusinessObject(
				acctDetail,
				AuthUser.UserToken)
			acctDetail = Nothing
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub btnEditAccount_Click(sender As Object, e As EventArgs) Handles btnEditAccount.Click


		Try


			AccountPanel.Visible = False

			EditAccountPanel.Dock = DockStyle.Fill
			EditAccountPanel.Visible = True
			EditAccountPanel.BringToFront()

			btnEditAccount.Enabled = False
			NewTransactionButton.Enabled = False
			AccountHeaderLabel.Text = CurrentAccount.AccountName & " - Edit"
			BackImage.Visible = False

			EditedAccount = ObjectFactory.GetLoadedBusinessObject(
			ObjectFactory.BusinessObjectType.Account,
			AccountId,
			AuthUser.UserToken)

			EditAccount()
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub EditAccount()
		Dim IsClosed As Boolean = (EditedAccount.AccountStatus = AccountStatuses.Closed)

		SelectDDLItem(ddlAccountStatus, EditedAccount.AccountStatus)
		SelectDDLItem(ddlAccountType, EditedAccount.AccountTypeID)
		SelectDDLItem(ddlAllocationAccounts, EditedAccount.AllocationAccountID)
		SelectDDLItem(ddlInstitutions, EditedAccount.EntityID)



		txtAccountName.Text = EditedAccount.AccountName

		txtAccountNumber.Text = EditedAccount.AccountNumber
		txtPaymentAmount.Text = EditedAccount.PaymentAmount.ToString(CURRENCYFORMAT_SIGN)
		txtCreditLimit.Text = EditedAccount.CreditLimit.ToString(CURRENCYFORMAT_SIGN)
		txtAPR.Text = EditedAccount.AccountAPR.ToString("#0.00%")

		If EditedAccount.IsNew Then
			dtpAccountOpenDate.Value = Date.Today
		Else
			dtpAccountOpenDate.Value = EditedAccount.AccountOpenDate
		End If


		CloseDateLabel.Visible = IsClosed
		lblCloseDate.Visible = IsClosed

		If IsClosed Then
			lblCloseDate.Text = EditedAccount.AccountCloseDate.ToShortDateString
		Else
			lblCloseDate.Text = ""
		End If

		'Only allow AccountType to be changed for NEW accounts
		ddlAccountType.Enabled = EditedAccount.IsNew
		dtpAccountOpenDate.Enabled = EditedAccount.IsNew
		ddlInstitutions.Enabled = EditedAccount.IsNew

		'Closed accounts cannot be edited or saved
		ddlAllocationAccounts.Enabled = Not IsClosed
		txtAccountName.Enabled = Not IsClosed
		txtAccountNumber.Enabled = Not IsClosed

		'Show/Hide fields based on AccountType
		ddlAllocationAccounts.Visible = (
			EditedAccount.AccountTypeID = AccountTypes.Debt Or
			EditedAccount.AccountTypeID = AccountTypes.Insurance Or
			EditedAccount.AccountTypeID = AccountTypes.Loan Or
			EditedAccount.AccountTypeID = AccountTypes.Mortgage Or
			EditedAccount.AccountTypeID = AccountTypes.Rent Or
			EditedAccount.AccountTypeID = AccountTypes.Utility)
		AllocationAccountLabel.Visible = ddlAllocationAccounts.Visible

		txtPaymentAmount.Visible = (EditedAccount.AccountTypeID = AccountTypes.Debt Or
			EditedAccount.AccountTypeID = AccountTypes.Insurance Or
			EditedAccount.AccountTypeID = AccountTypes.Loan Or
			EditedAccount.AccountTypeID = AccountTypes.Mortgage Or
			EditedAccount.AccountTypeID = AccountTypes.Rent Or
			EditedAccount.AccountTypeID = AccountTypes.Personal)
		PaymentAmountLabel.Visible = txtPaymentAmount.Visible

		txtAPR.Visible = (EditedAccount.AccountTypeID = AccountTypes.CreditCard Or
			EditedAccount.AccountTypeID = AccountTypes.Loan Or
			EditedAccount.AccountTypeID = AccountTypes.Mortgage)
		APRLabel.Visible = txtAPR.Visible

		txtCreditLimit.Visible = (EditedAccount.AccountTypeID = AccountTypes.CreditCard Or
			EditedAccount.AccountTypeID = AccountTypes.Loan Or
			EditedAccount.AccountTypeID = AccountTypes.Mortgage)
		CreditLimitLabel.Visible = txtPaymentAmount.Visible

	End Sub

	Private Sub SelectDDLItem(ByRef DDL As ComboBox, Value As Integer)

		For Each item As OthalaLookupRow In DDL.Items
			If item.LookupValue = Value Then
				DDL.SelectedItem = item
			End If
		Next

	End Sub
	Private Sub btnCancelEdit_Click(sender As Object, e As EventArgs) Handles btnCancelEdit.Click

		If CurrentAccount IsNot Nothing Then
			AccountPanel.Visible = True

			EditAccountPanel.Visible = False
			AccountTransactionsGrid.BringToFront()
			ClearTransaction()

			btnEditAccount.Enabled = True
			NewTransactionButton.Enabled = True
			AccountHeaderLabel.Text = CurrentAccount.AccountName
			BackImage.Visible = True
		Else
			Me.Hide()
			OthalaMoneyMain.ShowCurrentForm()
		End If

	End Sub

	Private Sub NewTransactionButton_Click(sender As Object, e As EventArgs) Handles NewTransactionButton.Click
		AccountPanel.Visible = False

		TransactionPanel.Dock = DockStyle.Fill
		TransactionPanel.Visible = True
		TransactionPanel.BringToFront()

		btnEditAccount.Enabled = False
		NewTransactionButton.Enabled = False
		AccountHeaderLabel.Text = CurrentAccount.AccountName & " - New Transaction"
		BackImage.Visible = False

		ClearTransaction()
		dtpTransactionDate.Select()


	End Sub

	Private Sub btnCancelTransaction_Click(sender As Object, e As EventArgs) Handles btnCancelTransaction.Click

		ClearTransaction()

		AccountPanel.Visible = True

		TransactionPanel.Visible = False
		AccountTransactionsGrid.BringToFront()

		btnEditAccount.Enabled = True
		NewTransactionButton.Enabled = True
		AccountHeaderLabel.Text = CurrentAccount.AccountName
		BackImage.Visible = True
	End Sub

	Private Sub LoadDDLs()
		Dim lookupList As OthalaLookupList
		Try

			lookupList = ObjectFactory.GetLoadedLookup("AccountTypes", AuthUser.UserToken)

			If lookupList IsNot Nothing Then
				lookupList.SortOnDescription(SortType.Ascending)
				LoadDDL(Me.ddlAccountType, lookupList)
			End If

			lookupList = ObjectFactory.GetLoadedLookup("AccountStatus", AuthUser.UserToken)

			If lookupList IsNot Nothing Then
				lookupList.SortOnDescription(SortType.Ascending)
				LoadDDL(Me.ddlAccountStatus, lookupList)
			End If


			Dim ArrParams As New List(Of OthalaDataParameter)
			ArrParams.Add(New OthalaDataParameter("UserId", AuthUser.UserAccountID))


			lookupList = ObjectFactory.GetCustomLookup("AllocationAccounts_Get",
													   "AllocationAccountId",
													   "AllocationAccountName",
													   "AllocationAccountName",
													   "AllocationAccountId",
													   AuthUser.UserToken,
													   ArrParams)
			If lookupList IsNot Nothing Then
				lookupList.SortOnDescription(SortType.Ascending)
				LoadDDL(Me.ddlAllocationAccounts, lookupList)
			End If



			lookupList = ObjectFactory.GetCustomLookup("BudgetCategories_Get",
													   "BudgetCategoryId",
													   "BudgetCategory",
													   "BudgetCategory",
													   "BudgetCategoryId",
													   AuthUser.UserToken,
													   ArrParams)
			If lookupList IsNot Nothing Then
				lookupList.SortOnDescription(SortType.Ascending)
				LoadDDL(Me.ddlBudgetCategory1, lookupList)
				LoadDDL(Me.ddlBudgetCategory2, lookupList)
				LoadDDL(Me.ddlBudgetCategory3, lookupList)
				LoadDDL(Me.ddlBudgetCategory, lookupList)

			End If


			ArrParams.Clear()
			If CurrentAccount IsNot Nothing Then
				ArrParams.Add(New OthalaDataParameter("AccountTypeId", CurrentAccount.AccountTypeID))

				lookupList = ObjectFactory.GetCustomLookup("TransactionTypes_GetByAccountType",
														   "TransactionTypeId",
														   "TransactionTypeDesc",
														   "TransactionTypeDesc",
														   "TransactionTypeId",
														   AuthUser.UserToken,
														   ArrParams)
				If lookupList IsNot Nothing Then
					lookupList.SortOnDescription(SortType.Ascending)
					LoadDDL(Me.ddlTransactionType, lookupList)
				End If

				ArrParams.Clear()


				LoadPayeesDDL()
				LoadInstitutionsDDL(CurrentAccount.AccountTypeID)
			Else
				LoadInstitutionsDDL(AccountType)

			End If
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Finally
			lookupList = Nothing
		End Try
	End Sub

	Private Sub LoadDDL(ByRef DDL As ComboBox, ByRef Lookup As OthalaLookupList)

		DDL.Items.Clear()
		DDL.DisplayMember = "LookupText"
		DDL.ValueMember = "LookupValue"

		For Each r As OthalaLookupRow In Lookup
			DDL.Items.Add(r)
		Next

	End Sub

	Private Sub LoadDoubleEntryTransactions(TransType As TransactionTypes, acctType As AccountTypes)
		Try

			Dim ArrParams As New List(Of OthalaDataParameter)

			ArrParams.Add(New OthalaDataParameter("TransactionTypeId", TransType))
			ArrParams.Add(New OthalaDataParameter("AccountTypeId", acctType))

			Dim lookupList As OthalaLookupList = ObjectFactory.GetCustomLookup("TransactionTypes_GetOpposites",
																			   "TransactionTypeId",
																			   "TransactionTypeDesc",
																			   "TransactionTypeDesc",
																			   "TransactionTypeId",
																			   AuthUser.UserToken,
																			   ArrParams)
			If lookupList IsNot Nothing Then
				lookupList.SortOnDescription(SortType.Ascending)
				LoadDDL(Me.ddlSecondTransaction, lookupList)
			End If
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try

	End Sub
	Private Sub btnSaveAccount_Click(sender As Object, e As EventArgs) Handles btnSaveAccount.Click
		Try

			If EditedAccount.IsValid Then
				If EditedAccount.IsDirty Then
					ObjectFactory.SaveBusinessObject(
					EditedAccount,
					AuthUser.UserToken)
					btnSaveAccount.Enabled = EditedAccount.IsDirty

					AccountId = EditedAccount.AccountID
					RefreshData()
				End If

				AccountPanel.Visible = True

				EditAccountPanel.Visible = False
				AccountTransactionsGrid.BringToFront()

				btnEditAccount.Enabled = True
				NewTransactionButton.Enabled = True
				AccountHeaderLabel.Text = CurrentAccount.AccountName
				BackImage.Visible = True


			Else
				MessageBox.Show(
				"Unable to save account. Please fix the following validation issues: " & vbCrLf & EditedAccount.ValidationErrors,
				"Invalid Data",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information)
			End If
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub Account_Closed(sender As Object, e As EventArgs) Handles Me.Closed
		CurrentAccount = Nothing
		EditedAccount = Nothing
		EditedEntity = Nothing
		CurrentEntity = Nothing
		TransactionsList = Nothing
		EditedTransaction = Nothing
	End Sub

	Private Sub ddlAccountType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccountType.SelectedIndexChanged
		If sender.SelectedIndex > -1 Then
			Dim Item As OthalaLookupRow = sender.SelectedItem
			EditedAccount.AccountTypeID = Item.LookupValue
		Else
			EditedAccount.AccountTypeID = AccountType
			SelectDDLItem(sender, AccountType)
		End If
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	End Sub

	Private Sub txtAccountName_Validated(sender As Object, e As EventArgs) Handles txtAccountName.Validated
		EditedAccount.AccountName = txtAccountName.Text
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	End Sub

	Private Sub txtAccountNumber_Validated(sender As Object, e As EventArgs) Handles txtAccountNumber.Validated
		EditedAccount.AccountNumber = txtAccountNumber.Text
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	End Sub

	Private Sub ddlAccountStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccountStatus.SelectedIndexChanged
		If sender.SelectedIndex > -1 Then

			Dim Item As OthalaLookupRow = ddlAccountStatus.SelectedItem
			If Item.LookupValue = AccountStatuses.Closed AndAlso
				EditedAccount.AccountStatus <> AccountStatuses.Closed Then
				If MessageBox.Show(Me,
								   "Are you sure you want to close this account?",
								   "Confirm Close",
								   MessageBoxButtons.YesNo,
								   MessageBoxIcon.Question) = DialogResult.Yes Then
					EditedAccount.AccountCloseDate = DateTime.Today
					EditedAccount.AccountStatus = Item.LookupValue
				Else
					SelectDDLItem(ddlAccountStatus, EditedAccount.AccountStatus)
				End If
			Else
				EditedAccount.AccountStatus = Item.LookupValue
			End If
		End If
		btnSaveAccount.Enabled = EditedAccount.IsDirty And EditedAccount.IsValid
	End Sub

	Private Sub ddlAllocationAccounts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAllocationAccounts.SelectedIndexChanged
		If sender.SelectedIndex > -1 Then
			Dim Item As OthalaLookupRow = sender.SelectedItem
			EditedAccount.AllocationAccountID = Item.LookupValue
		End If
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	End Sub




	Private Sub dtpAccountOpenDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAccountOpenDate.ValueChanged
		EditedAccount.AccountOpenDate = dtpAccountOpenDate.Value
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	End Sub

	Private Sub ddlInstitutions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlInstitutions.SelectedIndexChanged
		If sender.SelectedIndex > 0 Then
			Dim Item As OthalaLookupRow = sender.SelectedItem
			EditedAccount.EntityID = Item.LookupValue
			btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
		ElseIf sender.SelectedIndex = 0 Then
			'New Institution
			MessageBox.Show("TODO: Add new Institution")
		End If
	End Sub

	Private Sub txtPaymentAmount_Validated(sender As Object, e As EventArgs) Handles txtPaymentAmount.Validated
		If IsNumeric(txtPaymentAmount.Text) AndAlso
			EditedAccount.PaymentAmount <> CType(txtPaymentAmount.Text, Double) Then

			EditedAccount.PaymentAmount = CType(txtPaymentAmount.Text, Double)
		End If
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
		txtPaymentAmount.Text = EditedAccount.PaymentAmount.ToString(CURRENCYFORMAT_SIGN)
	End Sub


	Private Sub txtAPR_Validated(sender As Object, e As EventArgs) Handles txtAPR.Validated
		If IsNumeric(txtAPR.Text) AndAlso
				txtAPR.Text > 0 AndAlso
				EditedAccount.AccountAPR <> (CType(txtAPR.Text, Double) / 100) Then

			EditedAccount.AccountAPR = CType(txtAPR.Text, Double) / 100
		End If
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
		txtAPR.Text = EditedAccount.AccountAPR.ToString("#0.00%")
	End Sub

	Private Sub txtCreditLimit_Validated(sender As Object, e As EventArgs) Handles txtCreditLimit.Validated
		If IsNumeric(txtCreditLimit.Text) AndAlso
			txtCreditLimit.Text > 0 AndAlso
			EditedAccount.CreditLimit <> CType(txtCreditLimit.Text, Double) Then

			EditedAccount.CreditLimit = CType(txtCreditLimit.Text, Double)
		End If
		btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
		txtCreditLimit.Text = EditedAccount.CreditLimit.ToString(CURRENCYFORMAT_SIGN)

	End Sub
	Private Sub ddlTransactionType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlTransactionType.SelectedIndexChanged

		If sender.SelectedIndex > -1 Then
			Dim Item As OthalaLookupRow = sender.SelectedItem

			CheckNumberLabel.Visible = False
			txtCheckNumber.Visible = False
			Dim r As Integer = DescriptionLabel.Left + DescriptionLabel.Width
			Select Case CType(Item.LookupValue, TransactionTypes)
				Case = TransactionTypes.Check
					CheckNumberLabel.Visible = True
					txtCheckNumber.Visible = True
					DescriptionLabel.Text = "Payee:"
				Case TransactionTypes.TransferFrom
					grpBudgetCategory.Enabled = False
					DescriptionLabel.Text = "Transfer From:"
				Case TransactionTypes.TransferTo
					grpBudgetCategory.Enabled = False
					DescriptionLabel.Text = "Transfer To:"
				Case TransactionTypes.Payment
					DescriptionLabel.Text = "Payment From:"
				Case Else
					If IsDebit(Item.LookupValue) Then
						DescriptionLabel.Text = "Payee:"
					Else
						DescriptionLabel.Text = "Description:"
					End If
			End Select
			DescriptionLabel.Left = r - DescriptionLabel.Width
			LoadPayeesDDL()
			ddlPayee.Enabled = True
		Else
			ddlPayee.Enabled = False
		End If
	End Sub

	Private Sub lnkAddSplit_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkAddSplit.LinkClicked
		If ddlBudgetCategory2.Visible Then
			ddlBudgetCategory3.Visible = True
			txtSplitAmount3.Visible = True
			imgDeleteSplit3.Visible = True
			lnkAddSplit.Visible = False
			txtSplitAmount3.Text = "0.00"
			grpBudgetCategory.Height = ddlBudgetCategory3.Top + ddlBudgetCategory3.Height + 10
			txtMemo.Top = grpBudgetCategory.Top + grpBudgetCategory.Height + 10
			memoLabel.Top = txtMemo.Top
		Else
			ddlBudgetCategory2.Visible = True
			txtSplitAmount1.Visible = True
			txtSplitAmount1.Text = txtAmount.Text
			txtSplitAmount2.Visible = True
			txtSplitAmount2.Text = "0.00"
			imgDeleteSplit2.Visible = True
			lnkAddSplit.Top = txtSplitAmount2.Top + txtSplitAmount2.Height + 2
			grpBudgetCategory.Height = lnkAddSplit.Top + lnkAddSplit.Height + 10
			txtMemo.Top = grpBudgetCategory.Top + grpBudgetCategory.Height + 10
			memoLabel.Top = txtMemo.Top
		End If
	End Sub

	Private Sub imgDeleteSplit2_Click(sender As Object, e As EventArgs) Handles imgDeleteSplit2.Click
		If ddlBudgetCategory3.Visible Then
			'transfer contents of 3 up to 2
			ddlBudgetCategory2.SelectedIndex = ddlBudgetCategory3.SelectedIndex
			ddlBudgetCategory3.SelectedIndex = -1
			txtSplitAmount2.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount1.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)
			txtSplitAmount3.Text = "0.00"
			imgDeleteSplit3.Visible = False
			ddlBudgetCategory3.Visible = False
			txtSplitAmount3.Visible = False
			lnkAddSplit.Visible = True
			lnkAddSplit.Top = txtSplitAmount2.Top + txtSplitAmount2.Height + 2

			grpBudgetCategory.Height = lnkAddSplit.Top + lnkAddSplit.Height + 10
			txtMemo.Top = grpBudgetCategory.Top + grpBudgetCategory.Height + 10
			memoLabel.Top = txtMemo.Top
		Else
			ddlBudgetCategory2.SelectedIndex = -1
			txtSplitAmount1.Text = "0.00"
			txtSplitAmount2.Text = "0.00"
			imgDeleteSplit2.Visible = False
			ddlBudgetCategory2.Visible = False
			txtSplitAmount1.Visible = False
			txtSplitAmount2.Visible = False
			lnkAddSplit.Visible = True
			lnkAddSplit.Top = txtSplitAmount1.Top + txtSplitAmount1.Height + 2

			grpBudgetCategory.Height = lnkAddSplit.Top + lnkAddSplit.Height + 10
			txtMemo.Top = grpBudgetCategory.Top + grpBudgetCategory.Height + 10
			memoLabel.Top = txtMemo.Top
		End If
	End Sub

	Private Sub imgDeleteSplit3_Click(sender As Object, e As EventArgs) Handles imgDeleteSplit3.Click
		ddlBudgetCategory3.SelectedIndex = -1
		txtSplitAmount2.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount1.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)
		txtSplitAmount3.Text = "0.00"
		imgDeleteSplit3.Visible = False
		ddlBudgetCategory3.Visible = False
		txtSplitAmount3.Visible = False
		lnkAddSplit.Visible = True
		lnkAddSplit.Top = txtSplitAmount2.Top + txtSplitAmount2.Height + 2
	End Sub


	Private Sub txtSplitAmount1_Validated(sender As Object, e As EventArgs) Handles txtSplitAmount1.Validated
		If txtAmount.Text <> "" Then
			If txtSplitAmount3.Visible Then
				txtSplitAmount3.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount1.Text, Double) - CType(txtSplitAmount2.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)

			Else
				txtSplitAmount2.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount1.Text, Double) - CType(txtSplitAmount3.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)

			End If
			txtSplitAmount1.Text = CType(txtSplitAmount1.Text, Double).ToString(CURRENCYFORMAT_NOSIGN)
		End If
	End Sub

	Private Sub txtSplitAmount2_Validated(sender As Object, e As EventArgs) Handles txtSplitAmount2.Validated
		If txtAmount.Text <> "" Then
			txtSplitAmount1.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount2.Text, Double) - CType(txtSplitAmount3.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)
			txtSplitAmount2.Text = CType(txtSplitAmount2.Text, Double).ToString(CURRENCYFORMAT_NOSIGN)
		End If
	End Sub

	Private Sub txtSplitAmount3_Validated(sender As Object, e As EventArgs) Handles txtSplitAmount3.Validated
		If txtAmount.Text <> "" Then
			txtSplitAmount1.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount2.Text, Double) - CType(txtSplitAmount3.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)
			txtSplitAmount3.Text = CType(txtSplitAmount3.Text, Double).ToString(CURRENCYFORMAT_NOSIGN)
		End If
	End Sub


	Private Sub txtAmount_Validated(sender As Object, e As EventArgs) Handles txtAmount.Validated
		txtAmount.Text = CType(txtAmount.Text, Double).ToString(CURRENCYFORMAT_NOSIGN)
		If txtSplitAmount1.Visible Then
			txtSplitAmount1.Text = (CType(txtAmount.Text, Double) - CType(txtSplitAmount2.Text, Double) - CType(txtSplitAmount3.Text, Double)).ToString(CURRENCYFORMAT_NOSIGN)
		End If
	End Sub

	Private Sub txtAmount_GotFocus(sender As Object, e As EventArgs) Handles txtAmount.GotFocus
		txtAmount.SelectAll()
	End Sub

	Private Sub txtSplitAmount3_GotFocus(sender As Object, e As EventArgs) Handles txtSplitAmount3.GotFocus
		txtSplitAmount3.SelectAll()

	End Sub


	Private Sub txtSplitAmount2_GotFocus(sender As Object, e As EventArgs) Handles txtSplitAmount2.GotFocus
		txtSplitAmount2.SelectAll()
	End Sub

	Private Sub txtSplitAmount1_GotFocus(sender As Object, e As EventArgs) Handles txtSplitAmount1.GotFocus
		txtSplitAmount1.SelectAll()
	End Sub

	Private Sub txtAmount_Click(sender As Object, e As EventArgs) Handles txtAmount.Click
		txtAmount.SelectAll()
	End Sub

	Private Sub txtSplitAmount3_Click(sender As Object, e As EventArgs) Handles txtSplitAmount3.Click
		sender.SelectAll()
	End Sub

	Private Sub txtSplitAmount2_Click(sender As Object, e As EventArgs) Handles txtSplitAmount2.Click
		sender.SelectAll()

	End Sub

	Private Sub txtSplitAmount1_Click(sender As Object, e As EventArgs) Handles txtSplitAmount1.Click
		sender.SelectAll()

	End Sub

	Private Sub ClearTransaction()
		txtSplitAmount1.Text = "0.00"
		txtSplitAmount2.Text = "0.00"
		txtSplitAmount3.Text = "0.00"
		txtAmount.Text = "0.00"
		txtMemo.Text = ""
		txtDescription.Text = ""
		ddlTransactionType.SelectedIndex = -1
		ddlBudgetCategory1.SelectedIndex = -1
		ddlBudgetCategory2.SelectedIndex = -1
		ddlBudgetCategory3.SelectedIndex = -1
		ddlTransactionType.SelectedIndex = -1
		dtpTransactionDate.Value = Date.Today
		txtCheckNumber.Text = NextCheckNumber
		grpBudgetCategory.Visible = (CurrentAccount.AccountTypeID = AccountTypes.Checking Or
			CurrentAccount.AccountTypeID = AccountTypes.CreditCard Or
			CurrentAccount.AccountTypeID = AccountTypes.Savings)
		If grpBudgetCategory.Visible Then
			memoLabel.Top = grpBudgetCategory.Top + grpBudgetCategory.Height + 10
			txtMemo.Top = memoLabel.Top
		Else

			memoLabel.Top = txtAmount.Top + (txtAmount.Top - txtDescription.Top)
			txtMemo.Top = memoLabel.Top
		End If
	End Sub

	Private Sub btnSaveTransaction_Click(sender As Object, e As EventArgs) Handles btnSaveTransaction.Click
		Try
			Dim allocationAmounts As New List(Of Double)
			Dim TransType As TransactionTypes
			If ddlTransactionType.SelectedIndex > -1 Then
				TransType = ddlTransactionType.SelectedItem.LookupValue
			End If
			Dim budgetCategories As IBudgetCategories = ObjectFactory.CreateNewBusinessListObject(
				ObjectFactory.BusinessListObjectType.BudgetCategories,
				AuthUser.UserToken)

			If ddlBudgetCategory1.SelectedIndex > -1 Then
				budgetCategories.AddItem(
					ObjectFactory.GetLoadedBusinessObject(
						ObjectFactory.BusinessObjectType.BudgetCategory,
						ddlBudgetCategory1.SelectedItem.LookupValue,
						AuthUser.UserToken)
					)
			End If
			If ddlBudgetCategory2.SelectedIndex > -1 Then
				budgetCategories.AddItem(
					ObjectFactory.GetLoadedBusinessObject(
						ObjectFactory.BusinessObjectType.BudgetCategory,
						ddlBudgetCategory2.SelectedItem.LookupValue,
						AuthUser.UserToken)
					)
			End If

			If ddlBudgetCategory3.SelectedIndex > -1 Then
				budgetCategories.AddItem(
					ObjectFactory.GetLoadedBusinessObject(
						ObjectFactory.BusinessObjectType.BudgetCategory,
						ddlBudgetCategory3.SelectedItem.LookupValue,
						AuthUser.UserToken)
					)
			End If

			Dim Transactions As IAccountDetails = ObjectFactory.CreateNewBusinessListObject(
				ObjectFactory.BusinessListObjectType.AccountDetails,
				AuthUser.UserToken)

			Dim trans As IAccountDetail = ObjectFactory.CreateNewBusinessObject(
				ObjectFactory.BusinessObjectType.AccountDetail,
				AuthUser.UserToken)

			trans.AccountID = CurrentAccount.AccountID
			trans.TransactionType = TransType
			If txtCheckNumber.Visible Then
				trans.CheckNumber = txtCheckNumber.Text
			End If
			trans.Description = txtDescription.Text

			If txtMemo.TextLength > 0 Then
				trans.Note = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.Note,
					AuthUser.UserToken)
				trans.Note.NoteText = txtMemo.Text
			End If

			If txtAmount.TextLength > 0 Then
				If Not txtSplitAmount1.Visible Then
					If IsDebit(trans.TransactionType) Then
						trans.Amount = 0 - CType(txtAmount.Text, Double)
					Else
						trans.Amount = CType(txtAmount.Text, Double)
					End If
				Else
					If IsDebit(trans.TransactionType) Then
						trans.Amount = 0 - CType(txtSplitAmount1.Text, Double)
					Else
						trans.Amount = CType(txtSplitAmount1.Text, Double)
					End If
				End If

				If budgetCategories.Count > 0 Then
					trans.BudgetCategory = budgetCategories(0)
				End If
			Else
				trans.Amount = 0
			End If
			allocationAmounts.Add(trans.Amount)
			Transactions.AddItem(trans)

			trans = Nothing


			If budgetCategories.Count > 1 Then
				trans = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.AccountDetail,
					AuthUser.UserToken)
				trans.AccountID = CurrentAccount.AccountID
				trans.TransactionType = TransType
				If txtCheckNumber.Visible Then
					trans.CheckNumber = txtCheckNumber.Text
				End If
				trans.Description = txtDescription.Text

				If txtMemo.TextLength > 0 Then
					trans.Note = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.Note,
					AuthUser.UserToken)
					trans.Note.NoteText = txtMemo.Text
				End If

				If IsDebit(trans.TransactionType) Then
					trans.Amount = 0 - CType(txtSplitAmount2.Text, Double)
				Else
					trans.Amount = CType(txtSplitAmount2.Text, Double)
				End If
				trans.BudgetCategory = budgetCategories(1)

				allocationAmounts.Add(trans.Amount)
				Transactions.AddItem(trans)
				trans = Nothing
			End If

			If budgetCategories.Count = 3 Then
				trans = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.AccountDetail,
					AuthUser.UserToken)
				trans.AccountID = CurrentAccount.AccountID
				trans.TransactionType = TransType
				If txtCheckNumber.Visible Then
					trans.CheckNumber = txtCheckNumber.Text
				End If
				trans.Description = txtDescription.Text

				If txtMemo.TextLength > 0 Then
					trans.Note = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.Note,
					AuthUser.UserToken)
					trans.Note.NoteText = txtMemo.Text
				End If

				If IsDebit(trans.TransactionType) Then
					trans.Amount = 0 - CType(txtSplitAmount3.Text, Double)
				Else
					trans.Amount = CType(txtSplitAmount3.Text, Double)
				End If
				trans.BudgetCategory = budgetCategories(2)

				allocationAmounts.Add(trans.Amount)
				Transactions.AddItem(trans)
				trans = Nothing
			End If

			Dim PayeeAccount As IReadOnlyAccount = Nothing

			If ddlPayee.SelectedIndex > 0 Then
				trans = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.AccountDetail,
					AuthUser.UserToken)

				PayeeAccount = ddlPayee.SelectedItem
				trans.AccountID = PayeeAccount.AccountID


				Dim item As OthalaLookupRow = ddlSecondTransaction.SelectedItem
				trans.TransactionType = item.LookupValue



				If IsDebit(trans.TransactionType) Then
					trans.Amount = 0 - CType(txtAmount.Text, Double)
					trans.Description = CurrentAccount.AccountName
				Else
					trans.Amount = CType(txtAmount.Text, Double)
					trans.Description = item.LookupDescription & " from " & CurrentAccount.AccountName
				End If

				If txtMemo.TextLength > 0 Then
					trans.Note = ObjectFactory.CreateNewBusinessObject(
					ObjectFactory.BusinessObjectType.Note,
					AuthUser.UserToken)
					trans.Note.NoteText = txtMemo.Text
				End If

				If ddlBudgetCategory.Visible AndAlso ddlBudgetCategory.SelectedIndex > -1 Then
					item = ddlBudgetCategory.SelectedItem
					trans.BudgetCategory = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory,
																			 item.LookupValue,
																			 AuthUser.UserToken)
				End If
				If txtCheckNumber2.Visible Then
					trans.CheckNumber = CType(txtCheckNumber2.Text, Integer)
				End If
				Transactions.AddItem(trans)
				trans = Nothing
			End If

			'set up allocation account transaction
			Dim atrans As IAllocationAccountDetail = Nothing
			Dim AllocationTransactions As IAllocationAccountDetails = ObjectFactory.CreateNewBusinessListObject(
				ObjectFactory.BusinessListObjectType.AllocationAccountDetails,
				AuthUser.UserToken)

			If IsDebit(TransType) Then
				If PayeeAccount IsNot Nothing Then
					'Allocation account is the account that stores the budgeted funds for the selected category. It is where the funds come FROM. 
					If PayeeAccount.AllocationAccountID > 0 Then

						atrans = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail,
																	   AuthUser.UserToken)
						atrans.AllocationAccountID = PayeeAccount.AllocationAccountID
						atrans.AllocationAmount = 0 - CType(txtAmount.Text, Double)
						atrans.AllocationDate = dtpTransactionDate.Value
						AllocationTransactions.AddItem(atrans)

					End If

				End If
			Else
				'Use the second side of the transaction
				If CurrentAccount.AllocationAccountID > 0 Then
					atrans = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail,
																	   AuthUser.UserToken)
					atrans.AllocationAccountID = CurrentAccount.AllocationAccountID
					atrans.AllocationAmount = 0 - CType(txtAmount.Text, Double)
					atrans.AllocationDate = dtpTransactionDate.Value
					AllocationTransactions.AddItem(atrans)
				End If
			End If

			If AllocationTransactions.Count = 0 Then
				Dim AllocAccts As IReadOnlyAllocationAccounts = ObjectFactory.CreateNewReadOnlyBusinessListObject(
					ObjectFactory.BusinessListObjectType.AllocationAccounts,
					AuthUser.UserToken)
				AllocAccts = ObjectFactory.LoadReadOnlyBusinessListObject(
					AllocAccts,
					AuthUser.UserToken)

				If IsDebit(TransType) Then
					If budgetCategories.Count > 0 Then
						Dim amount As Double = 0
						For Each bc As IBudgetCategory In budgetCategories
							Dim a As IReadOnlyAllocationAccount = (From aa As IReadOnlyAllocationAccount In AllocAccts
																   Where aa.BudgetCategoryID = bc.BudgetCategoryID
																   Order By aa.AllocationAccountID Descending
																   Select aa).First


							Select Case True
								Case ddlBudgetCategory3.SelectedIndex > -1 AndAlso ddlBudgetCategory3.SelectedItem.LookupValue = bc.BudgetCategoryID
									amount = 0 - CType(txtSplitAmount3.Text, Double)
								Case ddlBudgetCategory2.SelectedIndex > -1 AndAlso ddlBudgetCategory2.SelectedItem.LookupValue = bc.BudgetCategoryID
									amount = 0 - CType(txtSplitAmount2.Text, Double)
								Case ddlBudgetCategory1.SelectedIndex > -1 AndAlso ddlBudgetCategory1.SelectedItem.LookupValue = bc.BudgetCategoryID
									amount = 0 - CType(txtSplitAmount1.Text, Double)
							End Select

							atrans = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail,
																	   AuthUser.UserToken)
							atrans.AllocationAccountID = a.AllocationAccountID
							atrans.AllocationAmount = amount
							atrans.AllocationDate = dtpTransactionDate.Value
							AllocationTransactions.AddItem(atrans)
						Next
					End If
				Else
					If grpDoubleEntry.Visible AndAlso ddlBudgetCategory.SelectedIndex > -1 Then
						Dim lr As OthalaLookupRow = ddlBudgetCategory.SelectedItem
						Dim bc As IReadOnlyBudgetCategory = ObjectFactory.GetLoadedReadOnlyBusinessObject(
																	ObjectFactory.BusinessObjectType.BudgetCategory,
																	lr.LookupValue,
																	AuthUser.UserToken)
						Dim a As IReadOnlyAllocationAccount = (From aa As IReadOnlyAllocationAccount In AllocAccts
															   Where aa.BudgetCategoryID = bc.BudgetCategoryID
															   Order By aa.AllocationAccountID Descending
															   Select aa).First

						atrans = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail,
																	   AuthUser.UserToken)
						atrans.AllocationAccountID = a.AllocationAccountID
						atrans.AllocationAmount = 0 - CType(txtAmount.Text, Double)
						atrans.AllocationDate = dtpTransactionDate.Value
						AllocationTransactions.AddItem(atrans)
					End If
				End If
			End If


			If Transactions.IsValid Then
				ObjectFactory.SaveBusinessListObject(Transactions,
													 AuthUser.UserToken)

				If AllocationTransactions.Count > 0 AndAlso AllocationTransactions.IsValid Then
					ObjectFactory.SaveBusinessListObject(AllocationTransactions,
														 AuthUser.UserToken)
				End If

				AccountPanel.Visible = True

				TransactionPanel.Visible = False
				AccountTransactionsGrid.BringToFront()

				btnEditAccount.Enabled = True
				NewTransactionButton.Enabled = True
				BackImage.Visible = True
				RefreshData()

			Else
				Dim strErrorMessages As String = String.Empty
				Dim i As Integer = 1
				For Each a As IAccountDetail In Transactions
					strErrorMessages += "Transaction " & i.ToString & ": " & vbCrLf & a.ValidationErrors
					i += 1

				Next
				MessageBox.Show(Me,
						"Invalid transactions. Please correct the following issues: " & strErrorMessages,
						"Invalid Transactions",
						MessageBoxButtons.OK,
						MessageBoxIcon.Asterisk)
			End If


		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Function IsDebit(TransType As TransactionTypes) As Boolean
		Return (
			TransType = TransactionTypes.ACH Or
			TransType = TransactionTypes.ATMWithdrawal Or
			TransType = TransactionTypes.Bill Or
			TransType = TransactionTypes.CashWithdrawal Or
			TransType = TransactionTypes.Check Or
			TransType = TransactionTypes.Debit Or
			TransType = TransactionTypes.ElectronicDebit Or
			TransType = TransactionTypes.Fee Or
			TransType = TransactionTypes.InterestExpense Or
			TransType = TransactionTypes.TransferFrom
			)

	End Function

	Private Sub LoadInstitutionsDDL(AcctType As AccountTypes)
		Dim lookupList As OthalaLookupList
		Try

			Dim ArrParams As New List(Of OthalaDataParameter)
			ArrParams.Add(New OthalaDataParameter("UserId", AuthUser.UserAccountID))

			lookupList = ObjectFactory.GetCustomLookup("Entities_Get",
													   "EntityId",
													   "EntityName",
													   "EntityName",
													   "EntityId",
													   AuthUser.UserToken,
													   ArrParams)
			If lookupList Is Nothing Then
				lookupList = New OthalaLookupList("Institutions")
			End If

			'lookupList.AddItem()
			lookupList.SortOnDescription(SortType.Ascending)
			LoadDDL(Me.ddlInstitutions, lookupList)
			ddlInstitutions.Items.Add(New OthalaLookupRow(1, 1, "--New--", "--New--", 1, 1))
			ddlInstitutions.Sorted = True
			ddlInstitutions.SelectedIndex = -1

		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Finally
			lookupList = Nothing
		End Try
	End Sub
	Private Sub LoadPayeesDDL()
		Try
			Dim accountsList As IReadOnlyAccounts = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Accounts,
																				  AuthUser.UserToken)
			accountsList = ObjectFactory.LoadReadOnlyBusinessListObject(accountsList,
															AuthUser.UserToken)

			Dim Query = From Acct As IReadOnlyAccount In accountsList
						Where Acct.AccountStatus = AccountStatuses.Active
						Select Acct
						Order By Acct.AccountName

			If ddlTransactionType.SelectedIndex > -1 Then
				Dim item As OthalaLookupRow = ddlTransactionType.SelectedItem

				If item.LookupValue = TransactionTypes.TransferFrom Then
					Query = From Acct As IReadOnlyAccount In accountsList
							Where Acct.AccountStatus = AccountStatuses.Active _
								And (Acct.AccountTypeID = AccountTypes.Checking _
									Or Acct.AccountTypeID = AccountTypes.Savings _
									Or Acct.AccountTypeID = AccountTypes.CreditCard _
									Or Acct.AccountTypeID = AccountTypes.CD _
									Or Acct.AccountTypeID = AccountTypes.Investment)
							Select Acct
							Order By Acct.AccountName
				ElseIf item.LookupValue = TransactionTypes.TransferTo Then
					Query = From Acct As IReadOnlyAccount In accountsList
							Where Acct.AccountStatus = AccountStatuses.Active _
								And (Acct.AccountTypeID = AccountTypes.Checking _
									Or Acct.AccountTypeID = AccountTypes.Savings _
									Or Acct.AccountTypeID = AccountTypes.CreditCard _
									Or Acct.AccountTypeID = AccountTypes.CD _
									Or Acct.AccountTypeID = AccountTypes.Investment)
							Select Acct
							Order By Acct.AccountName
				ElseIf item.LookupValue = TransactionTypes.Payment Then
					Query = From Acct As IReadOnlyAccount In accountsList
							Where Acct.AccountStatus = AccountStatuses.Active _
							And (Acct.AccountTypeID = AccountTypes.Checking _
								Or Acct.AccountTypeID = AccountTypes.Savings _
								Or Acct.AccountTypeID = AccountTypes.CreditCard)
							Select Acct
							Order By Acct.AccountName
				ElseIf item.LookupValue = TransactionTypes.ATMWithdrawal Or
					item.LookupValue = TransactionTypes.Bill Or
					item.LookupValue = TransactionTypes.CashWithdrawal Or
					item.LookupValue = TransactionTypes.Fee Or
					item.LookupValue = TransactionTypes.InterestExpense Or
					item.LookupValue = TransactionTypes.InterestIncome Then
					'No Payee
					Query = From Acct As IReadOnlyAccount In accountsList
							Where Acct.AccountStatus = AccountStatuses.Active _
							And (Acct.AccountTypeID = 0)
							Select Acct
							Order By Acct.AccountName

				End If
			End If

			ddlPayee.Items.Clear()

			ddlPayee.Items.Add("Other")

			ddlPayee.ValueMember = "AccountId"
			ddlPayee.DisplayMember = "AccountName"
			ddlPayee.Sorted = False

			For Each a As IReadOnlyAccount In Query
				If a.AccountID <> CurrentAccount.AccountID Then
					ddlPayee.Items.Add(a)
				End If
			Next

			ddlPayee.SelectedIndex = 0

			Query = Nothing

			accountsList = Nothing

		Catch sqlEx As DBConnectionException
			MessageBox.Show(
			"Error connecting to database. Please check your Internet connection.",
			"Unable to Connect",
			MessageBoxButtons.OK,
			MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
			"Session is expired. Please Log In.",
			"Session Expired",
			MessageBoxButtons.OK,
			MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
			ex.Message,
			ex.Source,
			MessageBoxButtons.OK,
			MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub ddlPayee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPayee.SelectedIndexChanged
		If ddlPayee.SelectedIndex = 0 Then
			'Other selected
			txtDescription.Visible = True
			txtDescription.Text = ""
			txtDescription.Select()
			grpDoubleEntry.Visible = False
		ElseIf ddlPayee.SelectedIndex > 0 Then
			Dim Acct As IReadOnlyAccount = sender.SelectedItem
			lblDoubleEntryText.Text = "Please enter the transaction details for " & Acct.AccountName & "."
			grpDoubleEntry.Visible = True

			Dim Item As OthalaLookupRow = ddlTransactionType.SelectedItem
			LoadDoubleEntryTransactions(Item.LookupValue, Acct.AccountTypeID)

			If Item.LookupValue = TransactionTypes.TransferFrom Then
				txtDescription.Text = "Transfer To:"
				SelectDDLItem(ddlSecondTransaction, TransactionTypes.TransferFrom)
			ElseIf Item.LookupValue = TransactionTypes.TransferTo Then
				txtDescription.Text = "Transfer From:"
				SelectDDLItem(ddlSecondTransaction, TransactionTypes.TransferTo)
			ElseIf IsDebit(Item.LookupValue) Then
				txtDescription.Text = "Payee:"
			Else
				txtDescription.Text = "Source:"

			End If

			ddlBudgetCategory.Visible = (Acct.AccountTypeID = AccountTypes.Checking Or
				Acct.AccountTypeID = AccountTypes.Savings Or
				Acct.AccountTypeID = AccountTypes.CreditCard) And
				Item.LookupValue <> TransactionTypes.TransferFrom And
				Item.LookupValue <> TransactionTypes.TransferTo

			BudgetCategoryLabel2.Visible = ddlBudgetCategory.Visible

			txtDescription.Visible = False

			If IsDebit(Item.LookupValue) Then
				txtDescription.Text = Acct.AccountName
			Else
				txtDescription.Text = Item.LookupDescription & " from " & Acct.AccountName
			End If
		End If

	End Sub

	Private Sub ddlSecondTransaction_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSecondTransaction.SelectedIndexChanged
		If ddlSecondTransaction.SelectedIndex > -1 Then
			Dim item As OthalaLookupRow = ddlSecondTransaction.SelectedItem
			txtCheckNumber2.Visible = (item.LookupValue = TransactionTypes.Check)
			CheckNumberLabel2.Visible = txtCheckNumber2.Visible
			If txtCheckNumber2.Visible Then
				item = ddlPayee.SelectedItem
				txtCheckNumber2.Text = GetNextCheckNumber(item.LookupValue)
			End If
		End If
	End Sub

	Private Function GetNextCheckNumber(accountId As Integer) As Integer
		Dim intReturn As Integer = 0
		Try

			Dim TransactionsList As IReadOnlyAccountDetails = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.AccountDetails,
																								AuthUser.UserToken)
			TransactionsList.SetAccountID(accountId)
			TransactionsList = ObjectFactory.LoadReadOnlyBusinessListObject(TransactionsList,
																			AuthUser.UserToken)

			Dim Query = From t As IReadOnlyAccountDetail In TransactionsList
						Where t.TransactionType = TransactionTypes.Check
						Select t
						Order By t.CheckNumber Descending

			If Query.Count > 0 Then
				intReturn = Query.First.CheckNumber + 1
			End If

		Catch sqlEx As DBConnectionException
			MessageBox.Show(
			"Error connecting to database. Please check your Internet connection.",
			"Unable to Connect",
			MessageBoxButtons.OK,
			MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
			"Session is expired. Please Log In.",
			"Session Expired",
			MessageBoxButtons.OK,
			MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin()
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try

		Return intReturn
	End Function



	Private Sub txtAmount_Validating(sender As Object, e As CancelEventArgs) Handles txtAmount.Validating
		Dim transType As TransactionTypes

		If ddlTransactionType.SelectedIndex > -1 AndAlso txtAmount.Text > 0 Then
			transType = ddlTransactionType.SelectedItem.LookupValue
			Dim acct As IReadOnlyAccount = Nothing
			If IsDebit(transType) Then
				acct = CurrentAccount

			ElseIf ddlPayee.SelectedIndex > 0 Then
				acct = ddlPayee.SelectedItem

			End If
			If acct IsNot Nothing Then
				lblWarning.Text = GetTransactionWarnings(acct,
													 CType(txtAmount.Text, Double))
			End If
		End If
	End Sub

	Private Function GetTransactionWarnings(Acct As IReadOnlyAccount, TransactionAmount As Double) As String
		Dim message As String = ""

		If (Acct.AccountTypeID = AccountTypes.Checking Or
								Acct.AccountTypeID = AccountTypes.Savings) AndAlso
								Acct.AccountBalance - TransactionAmount < 0 Then

			message = "WARNING!!! Overdraft alert!"
		ElseIf Acct.AccountTypeID = AccountTypes.CreditCard AndAlso
			Acct.CreditLimit > 0 AndAlso
			(Acct.AccountBalance - TransactionAmount < (0 - Acct.CreditLimit)) Then

			message = "WARNING!!! Over limit alert!"
		End If

		Return message

	End Function


End Class