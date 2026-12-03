Imports Othala.Money.Interfaces
Imports Othala.Money.Server

Public Class Summary
	Inherits BasePage

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
		If Not IsPostBack Then
			BindCheckingLink()
		End If
	End Sub

	''' <summary>
	''' Points the Checking link at the signed-in subscriber's active checking account.
	''' Accounts_Get returns active accounts first and primary accounts ahead of others.
	''' The link stays hidden when the subscriber has no active checking account.
	''' </summary>
	Private Sub BindCheckingLink()
		Dim accounts As IReadOnlyAccounts = ObjectFactory.CreateNewReadOnlyBusinessListObject(
			ObjectFactory.BusinessListObjectType.Accounts, AuthUser.UserToken)
		accounts = ObjectFactory.LoadReadOnlyBusinessListObject(accounts, AuthUser.UserToken)

		Dim checking As IReadOnlyAccount = accounts.Cast(Of IReadOnlyAccount)().FirstOrDefault(
			Function(a) a.AccountTypeID = AccountTypes.Checking AndAlso a.AccountStatus = AccountStatuses.Active)

		If checking IsNot Nothing Then
			lnkChecking.NavigateUrl = "~/Account?accountid=" & checking.AccountID.ToString()
			lnkChecking.Visible = True
		End If
	End Sub
End Class