Imports Othala.Money.Interfaces
Imports Othala.Common
Imports Othala.Money.Server
Imports Othala.Core.Interfaces
Imports System.ComponentModel

Public Class UserAccount
	Public UserId As Integer
	Private CurrentUser As IReadOnlyUser
	Private EditedUser As IUser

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

	Private Sub UserAccount_Activated(sender As Object, e As EventArgs) Handles Me.Activated
		Try
			If UserId > 0 Then


				RefreshData()


			Else 'new user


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
			CurrentUser = ObjectFactory.GetLoadedReadOnlyBusinessObject(
					ObjectFactory.BusinessObjectType.User,
					UserId,
					AuthUser.UserToken)




			UserHeaderLabel.Text = CurrentUser.UserAccountName

			LoadUserData()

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

	Private Sub LoadUserData()

	End Sub




	Private Sub SelectDDLItem(ByRef DDL As ComboBox, Value As Integer)

		For Each item As OthalaLookupRow In DDL.Items
			If item.LookupValue = Value Then
				DDL.SelectedItem = item
			End If
		Next

	End Sub
	Private Sub btnCancelEdit_Click(sender As Object, e As EventArgs) Handles btnCancelEdit.Click

		If CurrentUser IsNot Nothing Then


			EditUserPanel.Visible = False


			btnEditUser.Enabled = True
			UserHeaderLabel.Text = CurrentUser.UserAccountName
			BackImage.Visible = True
		Else
			Me.Hide()
			OthalaMoneyMain.ShowCurrentForm()
		End If

	End Sub





	Private Sub LoadDDLs()
		Dim lookupList As OthalaLookupList
		Try

			'lookupList = ObjectFactory.GetLoadedLookup("AccountTypes", AuthUser.UserToken)

			'If lookupList IsNot Nothing Then
			'	lookupList.SortOnDescription(SortType.Ascending)
			'	LoadDDL(Me.ddlAccountType, lookupList)
			'End If

			'lookupList = ObjectFactory.GetLoadedLookup("AccountStatus", AuthUser.UserToken)

			'If lookupList IsNot Nothing Then
			'	lookupList.SortOnDescription(SortType.Ascending)
			'	LoadDDL(Me.ddlAccountStatus, lookupList)
			'End If


			'Dim ArrParams As New List(Of OthalaDataParameter)
			'ArrParams.Add(New OthalaDataParameter("UserId", AuthUser.UserAccountID))


			'lookupList = ObjectFactory.GetCustomLookup("AllocationAccounts_Get",
			'										   "AllocationAccountId",
			'										   "AllocationAccountName",
			'										   "AllocationAccountName",
			'										   "AllocationAccountId",
			'										   AuthUser.UserToken,
			'										   ArrParams)
			'If lookupList IsNot Nothing Then
			'	lookupList.SortOnDescription(SortType.Ascending)
			'	LoadDDL(Me.ddlAllocationAccounts, lookupList)
			'End If






			'LoadPayeesDDL()
			'	LoadInstitutionsDDL(CurrentAccount.AccountTypeID)
			'Else
			'	LoadInstitutionsDDL(AccountType)

			'End If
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

	Private Sub btnSaveAccount_Click(sender As Object, e As EventArgs) Handles btnSaveUser.Click
		Try

			If EditedUser.IsValid Then



			Else
				MessageBox.Show(
				"Unable to save account. Please fix the following validation issues: " & vbCrLf & EditedUser.ValidationErrors,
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

	Private Sub UserAccount_Closed(sender As Object, e As EventArgs) Handles Me.Closed
		CurrentUser = Nothing
		EditedUser = Nothing
	End Sub

	'Private Sub ddlAccountType_SelectedIndexChanged(sender As Object, e As EventArgs)
	'	If sender.SelectedIndex > -1 Then
	'		Dim Item As OthalaLookupRow = sender.SelectedItem
	'		EditedAccount.AccountTypeID = Item.LookupValue
	'	Else
	'		EditedAccount.AccountTypeID = AccountType
	'		SelectDDLItem(sender, AccountType)
	'	End If
	'	btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	'End Sub




	'Private Sub ddlAllocationAccounts_SelectedIndexChanged(sender As Object, e As EventArgs)
	'	If sender.SelectedIndex > -1 Then
	'		Dim Item As OthalaLookupRow = sender.SelectedItem
	'		EditedAccount.AllocationAccountID = Item.LookupValue
	'	End If
	'	btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	'End Sub




	'Private Sub dtpAccountOpenDate_ValueChanged(sender As Object, e As EventArgs)
	'	EditedAccount.AccountOpenDate = dtpAccountOpenDate.Value
	'	btnSaveAccount.Enabled = (EditedAccount.IsNew Or EditedAccount.IsDirty) And EditedAccount.IsValid
	'End Sub




End Class