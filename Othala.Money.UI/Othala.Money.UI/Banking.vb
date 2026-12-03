Imports Othala.Money.Interfaces
Imports Othala.Money.Server
Imports Othala.Common

Public Class Banking
	Private Sub LoadAccounts()
		Try
			Dim AllAccounts As IReadOnlyAccounts
			AllAccounts = ObjectFactory.CreateNewReadOnlyBusinessListObject(
				ObjectFactory.BusinessListObjectType.Accounts,
				AuthUser.UserToken)

			ObjectFactory.LoadReadOnlyBusinessListObject(AllAccounts, AuthUser.UserToken)

			AllAccounts.Sort(Core.Interfaces.Enumerations.SortType.Ascending)

			LoadBankAccounts(AllAccounts)

			LoadCreditCards(AllAccounts)

			LoadLoans(AllAccounts)

			AllAccounts = Nothing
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

	Private Sub LoadBankAccounts(ByRef AllAccounts As IReadOnlyAccounts)
		Dim Query As IEnumerable(Of IReadOnlyAccount)
		Dim template As DataGridViewCell = BankAccountsGrid.Columns.Item(1).CellTemplate
		Dim Total As Double = 0
		Try
			With BankAccountsGrid
				.RowHeadersVisible = False
				.Columns.Clear()
				.Rows.Clear()

				.Columns.Add(New DataGridViewLinkColumn)
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Item(0).HeaderText = "Account Name"
				.Columns.Item(1).HeaderText = "Account Type"
				.Columns.Item(2).HeaderText = "Account Number"
				.Columns.Item(3).HeaderText = "Bank Name"
				.Columns.Item(4).HeaderText = "Balance"
				.Columns.Item(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(5).Visible = False

			End With

			If rdoShowActive.Checked Then
				Query = From Acct As IReadOnlyAccount In AllAccounts
						Where (Acct.AccountTypeID = AccountTypes.Checking Or Acct.AccountTypeID = AccountTypes.Savings) And Acct.AccountStatus = AccountStatuses.Active
						Select Acct
			Else
				Query = From Acct As IReadOnlyAccount In AllAccounts
						Where (Acct.AccountTypeID = AccountTypes.Checking Or Acct.AccountTypeID = AccountTypes.Savings)
						Select Acct
			End If

			Dim Values() As String

			For Each a As IReadOnlyAccount In Query
				Dim bank As IReadOnlyEntity = ObjectFactory.GetLoadedReadOnlyBusinessObject(
					ObjectFactory.BusinessObjectType.Entity,
					a.EntityID,
					AuthUser.UserToken)

				Values = {
					a.AccountName,
					a.AccountTypeID.ToString,
					a.AccountNumber,
					bank.EntityName,
					a.AccountBalance.ToString(CURRENCYFORMAT_SIGN),
					a.AccountID.ToString
				}

				BankAccountsGrid.Rows.Add(Values)
				Total += a.AccountBalance
			Next a




			'Add Footer Row
			If AuthUser.UserRoleID = UserRoles.ReadOnlyUser OrElse 
				AuthUser.UserRoleID = UserRoles.Limited Then
				Values = {
					"",
					"",
					"",
					"Total:",
					Total.ToString(CURRENCYFORMAT_SIGN),
					"0"
				}

			Else
				Values = {
					"Add Bank Account",
					"",
					"",
					"Total:",
					Total.ToString(CURRENCYFORMAT_SIGN),
					"-1"
				}

			End If

			BankAccountsGrid.Rows.Add(Values)

			BankAccountsGrid.Rows.Item(BankAccountsGrid.RowCount - 1).DefaultCellStyle.BackColor = Color.DarkGray
			BankAccountsGrid.Rows.Item(BankAccountsGrid.RowCount - 1).DefaultCellStyle.ForeColor = Color.White
			BankAccountsGrid.Rows.Item(BankAccountsGrid.RowCount - 1).Visible = True


			BankAccountsGrid.ScrollBars = ScrollBars.Horizontal
			BankAccountsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
			BankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells

			BankAccountsGrid.AutoResizeRows()
			BankAccountsGrid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)

			Dim h As Integer = BankAccountsGrid.ColumnHeadersHeight + 10
			For Each r As DataGridViewRow In BankAccountsGrid.Rows
				h += r.Height
			Next
			BankAccountsGrid.Height = h

			ExpandCollapseSection(ExpandCollapseBank, BankAccountsPanel, BankAccountsGrid, True)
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

	Private Sub LoadCreditCards(ByRef AllAccounts As IReadOnlyAccounts)
		Dim TotalBalance As Double = 0
		Dim TotalLimit As Double = 0

		Dim template As DataGridViewCell = BankAccountsGrid.Columns.Item(1).CellTemplate
		Try
			With CreditCardGrid

				.RowHeadersVisible = False
				.Columns.Clear()
				.Rows.Clear()

				.Columns.Add(New DataGridViewLinkColumn)
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Item(0).HeaderText = "Card Name"
				.Columns.Item(1).HeaderText = "Card Number"
				.Columns.Item(2).HeaderText = "Bank Name"
				.Columns.Item(3).HeaderText = "Balance"
				.Columns.Item(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(4).HeaderText = "APR"
				.Columns.Item(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(5).HeaderText = "Credit Limit"
				.Columns.Item(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(6).HeaderText = "Available"
				.Columns.Item(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(7).Visible = False

			End With

			Dim Query As IEnumerable(Of IReadOnlyAccount)

			If rdoShowActive.Checked Then
				Query = From Acct As IReadOnlyAccount In AllAccounts
						Where Acct.AccountTypeID = AccountTypes.CreditCard And Acct.AccountStatus = AccountStatuses.Active
						Select Acct
			Else
				Query = From Acct As IReadOnlyAccount In AllAccounts
						Where Acct.AccountTypeID = AccountTypes.CreditCard
						Select Acct
			End If

			Dim Values() As String

			For Each c As IReadOnlyAccount In Query
				Dim bank As IReadOnlyEntity = ObjectFactory.GetLoadedReadOnlyBusinessObject(
					ObjectFactory.BusinessObjectType.Entity,
					c.EntityID,
					AuthUser.UserToken)

				Values = {
				   c.AccountName,
				   "xxxx xxxx xxxx " & c.AccountNumber.Substring(c.AccountNumber.Length - 4, 4),
				   bank.EntityName,
				   c.AccountBalance.ToString(CURRENCYFORMAT_SIGN),
				   c.AccountAPR.ToString("##.##%"),
				   c.CreditLimit.ToString(CURRENCYFORMAT_SIGN),
				   (c.CreditLimit + c.AccountBalance).ToString(CURRENCYFORMAT_SIGN),
				   c.AccountID.ToString
			   }

				CreditCardGrid.Rows.Add(Values)

				TotalBalance += c.AccountBalance
				TotalLimit += c.CreditLimit
			Next c

			'Add Footer Row
			If AuthUser.UserRoleID = UserRoles.ReadOnlyUser OrElse 
				AuthUser.UserRoleID = UserRoles.Limited Then
				Values = {
					"",
					"",
					"Totals:",
					TotalBalance.ToString(CURRENCYFORMAT_SIGN),
					"",
					TotalLimit.ToString(CURRENCYFORMAT_SIGN),
					(TotalLimit + TotalBalance).ToString(CURRENCYFORMAT_SIGN),
					"0"
				}
			Else
				Values = {
					"Add New Credit Card",
					"",
					"Totals:",
					TotalBalance.ToString(CURRENCYFORMAT_SIGN),
					"",
					TotalLimit.ToString(CURRENCYFORMAT_SIGN),
					(TotalLimit + TotalBalance).ToString(CURRENCYFORMAT_SIGN),
					"-1"
				}
			End If

			CreditCardGrid.Rows.Add(Values)

			CreditCardGrid.Rows.Item(CreditCardGrid.RowCount - 1).DefaultCellStyle.BackColor = Color.DarkGray
			CreditCardGrid.Rows.Item(CreditCardGrid.RowCount - 1).DefaultCellStyle.ForeColor = Color.White
			CreditCardGrid.Rows.Item(CreditCardGrid.RowCount - 1).Visible = True

			CreditCardGrid.ScrollBars = ScrollBars.Horizontal
			CreditCardGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
			CreditCardGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells

			CreditCardGrid.AutoResizeRows()
			CreditCardGrid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)

			Dim h As Integer = CreditCardGrid.ColumnHeadersHeight + 10
			For Each r As DataGridViewRow In CreditCardGrid.Rows
				h += r.Height
			Next
			CreditCardGrid.Height = h

			ExpandCollapseSection(ExpandCollapseCreditCards, CreditCardsPanel, CreditCardGrid, True)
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

	Private Sub LoadLoans(ByRef AllAccounts As IReadOnlyAccounts)
		Dim TotalBalance As Double = 0
		Dim TotalLimit As Double = 0

		Dim template As DataGridViewCell = BankAccountsGrid.Columns.Item(1).CellTemplate
		Try
			With LoansGrid

				.RowHeadersVisible = False
				.Columns.Clear()
				.Rows.Clear()

				.Columns.Add(New DataGridViewLinkColumn)
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Add(New DataGridViewColumn(template))
				.Columns.Item(0).HeaderText = "Loan Name"
				.Columns.Item(1).HeaderText = "Account Number"
				.Columns.Item(2).HeaderText = "Bank Name"
				.Columns.Item(3).HeaderText = "Balance"
				.Columns.Item(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
				.Columns.Item(4).HeaderText = "APR"
				.Columns.Item(5).Visible = False

			End With

			Dim Query As IEnumerable(Of IReadOnlyAccount)

			If rdoShowActive.Checked Then
				Query = From Acct As IReadOnlyAccount In AllAccounts
						Where (Acct.AccountTypeID = AccountTypes.Loan Or Acct.AccountTypeID = AccountTypes.Mortgage) And Acct.AccountStatus = AccountStatuses.Active
						Select Acct
			Else
				Query = From Acct As IReadOnlyAccount In AllAccounts
						Where (Acct.AccountTypeID = AccountTypes.Loan Or Acct.AccountTypeID = AccountTypes.Mortgage)
						Select Acct
			End If

			Dim Values() As String

			For Each c As IReadOnlyAccount In Query
				Dim bank As IReadOnlyEntity = ObjectFactory.GetLoadedReadOnlyBusinessObject(
					ObjectFactory.BusinessObjectType.Entity,
					c.EntityID,
					AuthUser.UserToken)

				Values = {
				   c.AccountName,
				   c.AccountNumber,
				   bank.EntityName,
				   c.AccountBalance.ToString(CURRENCYFORMAT_SIGN),
				   c.AccountAPR.ToString("##.##%"),
				   c.AccountID.ToString
			   }

				LoansGrid.Rows.Add(Values)

				TotalBalance += c.AccountBalance
			Next c

			
			'Add Footer Row
			If AuthUser.UserRoleID = UserRoles.ReadOnlyUser OrElse 
				AuthUser.UserRoleID = UserRoles.Limited Then
				Values = {
					"",
					"",
					"Totals:",
					TotalBalance.ToString(CURRENCYFORMAT_SIGN),
					"",
					"0"
				}
			Else
				Values = {
					"Add New Loan",
					"",
					"Totals:",
					TotalBalance.ToString(CURRENCYFORMAT_SIGN),
					"",
					"-1"
				}
			End If

			LoansGrid.Rows.Add(Values)

			LoansGrid.Rows.Item(LoansGrid.RowCount - 1).DefaultCellStyle.BackColor = Color.DarkGray
			LoansGrid.Rows.Item(LoansGrid.RowCount - 1).DefaultCellStyle.ForeColor = Color.White
			LoansGrid.Rows.Item(LoansGrid.RowCount - 1).Visible = True

			LoansGrid.ScrollBars = ScrollBars.Horizontal
			LoansGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
			LoansGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells

			LoansGrid.AutoResizeRows()
			LoansGrid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)

			Dim h As Integer = LoansGrid.ColumnHeadersHeight + 10
			For Each r As DataGridViewRow In LoansGrid.Rows
				h += r.Height
			Next
			LoansGrid.Height = h

			ExpandCollapseSection(ExpandCollapseLoans, LoansPanel, LoansGrid, True)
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

	Private Sub rdoShowActive_CheckedChanged(sender As Object, e As EventArgs) Handles rdoShowActive.CheckedChanged
		If rdoShowActive.Checked Then
			LoadAccounts()
		End If
	End Sub

	Private Sub rdoShowAll_CheckedChanged(sender As Object, e As EventArgs) Handles rdoShowAll.CheckedChanged
		If rdoShowAll.Checked Then

			LoadAccounts()
		End If
	End Sub

	Private Sub BankAccountsGrid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles BankAccountsGrid.CellContentClick
		DataGrid_CellContentsClick(sender, e, AccountTypes.Checking)
	End Sub

	Private Sub CreditCardGrid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles CreditCardGrid.CellContentClick
		DataGrid_CellContentsClick(sender, e, AccountTypes.CreditCard)
	End Sub

	Private Sub LoansGrid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles LoansGrid.CellContentClick
		DataGrid_CellContentsClick(sender, e, AccountTypes.Loan)
	End Sub

	Private Sub DataGrid_CellContentsClick(control As DataGridView, e As DataGridViewCellEventArgs, AccountType As AccountTypes)
		Dim Id As Integer = 0
		If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
			Integer.TryParse(control.Rows.Item(e.RowIndex).Cells(control.Rows.Item(e.RowIndex).Cells.Count - 1).Value, Id)
			OthalaMoneyMain.ShowAccount(Id, AccountType)
		End If
	End Sub

	Private Sub ExpandCollapseBank_Click(sender As Object, e As EventArgs) Handles ExpandCollapseBank.Click
		ExpandCollapseSection(sender, BankAccountsPanel, BankAccountsGrid, (BankAccountsPanel.Height <= 1))
	End Sub
	Private Sub ExpandCollapseCreditCards_Click(sender As Object, e As EventArgs) Handles ExpandCollapseCreditCards.Click
		ExpandCollapseSection(sender, CreditCardsPanel, CreditCardGrid, (CreditCardsPanel.Height <= 1))
	End Sub
	Private Sub ExpandCollapseLoans_Click(sender As Object, e As EventArgs) Handles ExpandCollapseLoans.Click
		ExpandCollapseSection(sender, LoansPanel, LoansGrid, (LoansPanel.Height <= 1))
	End Sub

	Private Sub ExpandCollapseBank_MouseHover(sender As Object, e As EventArgs) Handles ExpandCollapseBank.MouseHover
		ExpandCollapseImage_MouseEvent(sender, (BankAccountsPanel.Height > 1), "MouseHover")
	End Sub

	Private Sub ExpandCollapseBank_MouseLeave(sender As Object, e As EventArgs) Handles ExpandCollapseBank.MouseLeave
		ExpandCollapseImage_MouseEvent(sender, (BankAccountsPanel.Height > 1), "MouseLeave")
	End Sub

	Private Sub ExpandCollapseCreditCards_MouseHover(sender As Object, e As EventArgs) Handles ExpandCollapseCreditCards.MouseHover
		ExpandCollapseImage_MouseEvent(sender, (CreditCardsPanel.Height > 1), "MouseHover")
	End Sub

	Private Sub ExpandCollapseCreditCards_MouseLeave(sender As Object, e As EventArgs) Handles ExpandCollapseCreditCards.MouseLeave
		ExpandCollapseImage_MouseEvent(sender, (CreditCardsPanel.Height > 1), "MouseLeave")
	End Sub

	Private Sub ExpandCollapseLoans_MouseHover(sender As Object, e As EventArgs) Handles ExpandCollapseLoans.MouseHover
		ExpandCollapseImage_MouseEvent(sender, (LoansPanel.Height > 1), "MouseHover")
	End Sub

	Private Sub ExpandCollapseLoans_MouseLeave(sender As Object, e As EventArgs) Handles ExpandCollapseLoans.MouseLeave
		ExpandCollapseImage_MouseEvent(sender, (LoansPanel.Height > 1), "MouseLeave")

	End Sub
	Private Sub ExpandCollapseImage_MouseEvent(ByRef control As PictureBox, IsExpanded As Boolean, MouseEvent As String)
		If IsExpanded Then
			If MouseEvent = "MouseLeave" Then
				control.Image = My.Resources.Collapse_Normal
			Else
				control.Image = My.Resources.Collapse_Hover

			End If
		Else
			If MouseEvent = "MouseLeave" Then
				control.Image = My.Resources.Expand_Normal
			Else
				control.Image = My.Resources.Expand_Hover

			End If

		End If
	End Sub

	Private Sub ExpandCollapseSection(ImageControl As PictureBox, PanelControl As MetroFramework.Controls.MetroPanel, GridControl As DataGridView, Expand As Boolean)

		If Expand = True Then
			PanelControl.Height = GridControl.Height
			ImageControl.Image = My.Resources.Collapse_Normal
		Else
			PanelControl.Height = 1
			ImageControl.Image = My.Resources.Expand_Normal
		End If
	End Sub

	Private Sub Banking_Activated(sender As Object, e As EventArgs) Handles Me.Activated
		LoadAccounts 
	End Sub
End Class