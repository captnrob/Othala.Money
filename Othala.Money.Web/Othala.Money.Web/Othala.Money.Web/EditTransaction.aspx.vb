Imports Othala.Money.Interfaces
Imports Othala.Money.Server
Imports Othala.Common
Imports System.Drawing


Public Class EditTransaction
	Inherits BasePage

	Private _AccountDetailId As Integer
	Private _AccountId As Integer
	Private _AccountDetail As IAccountDetail
	Private _Account As IAccount
	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load



		If Not IsPostBack Then
			If Request.QueryString("accountid") IsNot Nothing Then

				_AccountId = Convert.ToInt32(Request.QueryString("accountid"))
			Else
				_AccountId = 0
			End If

			If Request.QueryString("accountdetailid") IsNot Nothing Then

				_AccountDetailId = Convert.ToInt32(Request.QueryString("accountdetailid"))

				_AccountDetail = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, _AccountDetailId, AuthUser.UserToken)

				_AccountId = _AccountDetail.AccountID

			Else
				_AccountDetailId = 0
				_AccountDetail = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, AuthUser.UserToken)
				_AccountDetail.AccountID = _AccountId

			End If

			_Account = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Account, _AccountId, AuthUser.UserToken)
			ViewState("Account") = _Account
			ViewState("AccountDetail") = _AccountDetail

			hdnAccountDetailId.Value = _AccountDetailId.ToString()
			hdnAccountId.Value = _AccountId.ToString()

			BindTransactionTypes()
			BindReconcileCodes()
			BindBudgetCategories()

			BindAccountDetail()

		Else
			_AccountDetail = ViewState("AccountDetail")
			_Account = ViewState("Account")
			_AccountDetailId = _AccountDetail.AccountDetailID
			_AccountId = _Account.AccountID

		End If

	End Sub

	Private Sub BindAccountDetail()

		txtTransactionDate.Text = _AccountDetail.TransactionDate.ToString("yyyy-MM-dd")

		divCheckNumber.Visible = (_AccountDetail.TransactionType = TransactionTypes.Check)
		txtCheckNumber.Text = _AccountDetail.CheckNumber
		txtDescription.Text = _AccountDetail.Description
		txtAmount.Text = _AccountDetail.Amount.ToString("C")
		txtNote.Text = _AccountDetail.Note.NoteText
		ddlTransactionType.SelectedValue = _AccountDetail.TransactionType
		ddlReconciledCode.SelectedValue = _AccountDetail.ReconcileCode



		If _AccountDetail.BudgetCategory IsNot Nothing Then
			ddlBudgetCategory.SelectedValue = _AccountDetail.BudgetCategory.BudgetCategoryID
		Else
			ddlBudgetCategory.SelectedIndex = -1
		End If

	End Sub
	Private Sub BindTransactionTypes()
		Dim lookupProc = "TransactionTypes_GetByAccountType"


		Dim arrParms As List(Of OthalaDataParameter) = New List(Of OthalaDataParameter)
		arrParms.Add(New OthalaDataParameter("AccountTypeId", _Account.AccountTypeID))

		Dim lu As OthalaLookupList = ObjectFactory.GetCustomLookup(lookupProc, "TransactionTypeId", "TransactionTypeDesc", "TransactionTypeDesc", "TransactionTypeId", AuthUser.UserToken, arrParms)

		ddlTransactionType.DataSource = lu.ToList()
		ddlTransactionType.DataValueField = "LookupValue"
		ddlTransactionType.DataTextField = "LookupDescription"
		ddlTransactionType.DataBind()



	End Sub

	Private Sub BindReconcileCodes()
		Dim lu As OthalaLookupList = ObjectFactory.GetLoadedLookup("ReconcileCodes")
		ddlReconciledCode.DataSource = lu.ToList()
		ddlReconciledCode.DataValueField = "LookupValue"
		ddlReconciledCode.DataTextField = "LookupText"
		ddlReconciledCode.DataBind()
	End Sub

	Private Sub BindBudgetCategories()

		Dim arrParms As List(Of OthalaDataParameter) = New List(Of OthalaDataParameter)
		arrParms.Add(New OthalaDataParameter("UserId", AuthUser.Id))
		Dim lu As OthalaLookupList = ObjectFactory.GetCustomLookup("BudgetCategories_Get", "BudgetCategoryId", "BudgetCategory", "BudgetCategory", "BudgetCategoryId", AuthUser.UserToken, arrParms)
		ddlBudgetCategory.DataSource = lu.ToList()
		ddlBudgetCategory.DataValueField = "LookupValue"
		ddlBudgetCategory.DataTextField = "LookupDescription"
		ddlBudgetCategory.DataBind()

	End Sub
	Protected Sub btnSaveTransaction_Click(sender As Object, e As EventArgs)
		_AccountDetail.TransactionDate = Convert.ToDateTime(txtTransactionDate.Text)
		_AccountDetail.TransactionType = Convert.ToInt32(ddlTransactionType.SelectedValue)
		_AccountDetail.Amount = Convert.ToDouble(txtAmount.Text)

		If ddlBudgetCategory.SelectedIndex > -1 AndAlso
				(_AccountDetail.BudgetCategory Is Nothing OrElse
					_AccountDetail.BudgetCategory.BudgetCategoryID.ToString() <> ddlBudgetCategory.SelectedValue) Then
			_AccountDetail.BudgetCategory = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, Convert.ToInt32(ddlBudgetCategory.SelectedValue), AuthUser.UserToken)
		ElseIf ddlBudgetCategory.SelectedIndex = -1 AndAlso _AccountDetail.BudgetCategory IsNot Nothing Then
			_AccountDetail.BudgetCategory = Nothing

		End If
		_AccountDetail.CheckNumber = txtCheckNumber.Text
		_AccountDetail.Description = txtDescription.Text
		_AccountDetail.ReconcileCode = Convert.ToInt32(ddlReconciledCode.SelectedValue)
		If txtNote.Text <> String.Empty AndAlso _AccountDetail.Note IsNot Nothing Then
			_AccountDetail.Note.NoteText = txtNote.Text
		ElseIf txtNote.Text <> String.Empty Then
			_AccountDetail.Note = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Note, AuthUser.UserToken)
			_AccountDetail.Note.NoteText = txtNote.Text
		End If

		If _AccountDetail.IsValid Then
			_AccountDetail = ObjectFactory.SaveBusinessObject(_AccountDetail, AuthUser.UserToken)
		Else
			lblValidationErrors.Text = _AccountDetail.ValidationErrors

		End If
	End Sub

	Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
		Response.Redirect(String.Format("Account.aspx?accountid={0}", _AccountId.ToString()), True)
	End Sub

End Class