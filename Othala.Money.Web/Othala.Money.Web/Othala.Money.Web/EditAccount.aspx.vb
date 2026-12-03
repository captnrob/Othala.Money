Imports Othala.Money.Interfaces
Imports Othala.Money.Server
Imports Othala.Common
Imports System.Drawing


Public Class EditAccount
	Inherits BasePage

	Private _Account As IAccount
	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load



		If Not IsPostBack Then
			If Request.QueryString("accountid") IsNot Nothing Then

				_Account = ObjectFactory.GetLoadedBusinessObject(
					ObjectFactory.BusinessObjectType.Account,
					Convert.ToInt32(Request.QueryString("accountid")),
					AuthUser.UserToken)
			Else
				_Account = ObjectFactory.CreateNewBusinessObject(
									ObjectFactory.BusinessObjectType.Account,
									 AuthUser.UserToken)
			End If



			ViewState("Account") = _Account




			BindAccount()

		Else
			_Account = ViewState("Account")

		End If

	End Sub

	Private Sub BindAccount()

		txtAccountName.Text = _Account.AccountName




	End Sub





	Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
		Response.Redirect(String.Format("Account.aspx?accountid={0}", _Account.AccountID.ToString()), True)
	End Sub

	Protected Sub btnSaveAccount_Click(sender As Object, e As EventArgs)

	End Sub
End Class