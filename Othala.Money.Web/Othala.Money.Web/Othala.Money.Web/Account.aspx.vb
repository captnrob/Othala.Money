Imports Othala.Money.Interfaces
Imports Othala.Money.Server
Imports System.Drawing


Public Class Account
	Inherits BasePage

	Private _AccountId As Integer
	Private _Account As IAccount

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

		_Account = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Account, AuthUser.UserToken)


		If Not IsPostBack Then
			If Request.QueryString("accountid") IsNot Nothing Then
				Integer.TryParse(Request.QueryString("accountid").ToString(), _AccountId)

				_Account = ObjectFactory.LoadBusinessObject(_Account, _AccountId, AuthUser.UserToken)
				hdnAccountId.Value = _AccountId.ToString()
			End If

			BindAccount()

		Else
			_AccountId = Convert.ToInt32(hdnAccountId.Value)
		End If

	End Sub

	Private Sub BindAccount()
		Dim Bank As IEntity = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Entity, _Account.EntityID, AuthUser.UserToken)
		lblAccountEntity.Text = Bank.EntityName

		lblAccountTitle.Text = _Account.AccountName
		lblAccountBalance.Text = _Account.AccountBalance.ToString("$###,###,###,##0.00")
		lblAccountNumber.Text = _Account.AccountNumber
		lblAcountOpenDate.Text = _Account.AccountOpenDate.ToString("MM/dd/yyyy")
		If _Account.AccountCloseDate > DateTime.MinValue Then
			lblAcountCloseDate.Text = _Account.AccountCloseDate.ToString("MM/dd/yyyy")
			divAccountCloseDate.Visible = True
		End If
		lblAccountType.Text = _Account.AccountTypeID.ToString()

		Dim AccountDetails As IAccountDetails = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AccountDetails, AuthUser.UserToken)
		AccountDetails.SetAccountID(_Account.Id)
		AccountDetails = ObjectFactory.LoadBusinessListObject(AccountDetails, AuthUser.UserToken)

		AccountDetails.Sort("Id", Core.Interfaces.Enumerations.SortType.Descending)
		ViewState("AccountDetails") = AccountDetails
		gvAccountDetails.DataSource = AccountDetails.ToList()
		gvAccountDetails.DataBind()

	End Sub

	Protected Sub gridView_PageIndexChanging(sender As Object, e As GridViewPageEventArgs, ByRef gv As GridView, dt As IAccountDetails)
		Dim pageIndex As Integer = e.NewPageIndex
		gvAccountDetails.PageIndex = pageIndex

		If dt IsNot Nothing Then
			gv.DataSource = dt.ToList()
			gv.DataBind()

		End If
	End Sub

	Private Function GetSortDirection(column As String)
		Dim sortDir As SortDirection = SortDirection.Ascending
		Dim sortExpression As String = ViewState("SortExpression")
		If sortExpression IsNot Nothing Then
			If sortExpression = column Then
				Dim lastDir As String = ViewState("SortDirection").ToString()
				If lastDir Is Nothing OrElse lastDir = "Ascending" Then
					sortDir = SortDirection.Descending

				End If
			End If
		End If
		ViewState("SortDirection") = sortDir.ToString()
		ViewState("SortExpression") = column

		Return sortDir


	End Function

	Protected Sub gvAccountDetails_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
		ViewState("AccountDetailsPageIndex") = e.NewPageIndex
		Dim ad As IAccountDetails = ViewState("AccountDetails")
		gridView_PageIndexChanging(sender, e, gvAccountDetails, ad)


	End Sub

	Protected Sub gvAccountDetails_RowCommand(sender As Object, e As GridViewCommandEventArgs)
		If e.CommandName = "EditTransaction" Then

			Response.Redirect(String.Format("EditTransaction.aspx?accountdetailid={0}", e.CommandArgument.ToString()), False)


		End If
	End Sub

	Protected Sub gvAccountDetails_RowDataBound(sender As Object, e As GridViewRowEventArgs)
		If e.Row.RowType = DataControlRowType.DataRow Then
			Dim ad As IAccountDetail = e.Row.DataItem

			Dim lbl As Label = e.Row.FindControl("lblBudgetCategory")
			If ad.BudgetCategory IsNot Nothing Then
				lbl.Text = ad.BudgetCategory.BudgetCategoryDesc
			End If

			lbl = e.Row.FindControl("lblAmount")
			lbl.Text = ad.Amount.ToString("c2")
			If ad.Amount < 0 Then
				lbl.ForeColor = Color.Red
			End If


		End If
	End Sub

	Protected Sub gvAccountDetails_Sorting(sender As Object, e As GridViewSortEventArgs)
		Dim dt As IAccountDetails = ViewState("AccountDetails")
		GridView_Sorting(sender, e, gvAccountDetails, dt)

	End Sub

	Private Sub GridView_Sorting(sender As Object, e As GridViewSortEventArgs, ByRef gv As GridView, DT As IAccountDetails)
		If DT IsNot Nothing Then
			DT.Sort(e.SortExpression, GetSortDirection(e.SortExpression))
			gv.DataSource = DT.ToList()
			gv.DataBind()

		End If
	End Sub

	Protected Sub btnNewTransaction_Click(sender As Object, e As EventArgs)

		Response.Redirect(String.Format("EditTransaction.aspx?accountid={0}", _AccountId.ToString()), False)
	End Sub
End Class