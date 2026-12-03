

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class AccountDetails
	Inherits Core.Library.OthalaBusinessListBase
	Implements IAccountDetails



	Private _AccountID As Integer
	Private _UserID As Integer

	Public Sub New(iUserId As Integer)
		MyBase.New()
		_loadSpName = "AccountDetails_Get"
		_UserID = iUserId
	End Sub

	Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
		Get
			Return CType(MyBase.Item(index), IAccountDetail)
		End Get
	End Property

	Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each r As DataRow In ds.Tables(0).Rows
				AddItem(New AccountDetail(r, _UserID))
			Next
		End If
	End Sub


	Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
		Dim lr As AccountDetail
		Dim iRecordCount As Integer = 0
		While dr.Read
			If Me._id = 0 Then Me._id = dr.Item("AccountDetailID")
			lr = Me.FindById(dr.Item("AccountDetailID"))
			If lr IsNot Nothing Then
				lr.DataSaved(dr.Item("AccountDetailID"))
			End If
			iRecordCount += 1
		End While
		Me._isDirty = False
		Me._isNew = False
		If iRecordCount = 0 Then
			Throw New Exception("Error in AccountDetails_DataSaved: No data returned")
		End If
	End Sub

	Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
		Dim acct As AccountDetail
		If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

			For Each dr As DataRow In ds.Tables(0).Rows
				acct = New AccountDetail(_UserID)
				acct.LoadData(dr)
				Me.AddItem(acct)
			Next
			'Else
			'    Throw New Exception("Error in AccountDetails_LoadData: No data to load.")
		End If
	End Sub

	Public Sub SetAccountID(iAccountID As Integer) Implements Interfaces.IAccountDetails.SetAccountID
		_AccountID = iAccountID
	End Sub

	Public ReadOnly Property AccountID() As Integer Implements Interfaces.IAccountDetails.AccountID
		Get
			Return _AccountID
		End Get
	End Property
	Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
		Get
			Dim lstParams As New List(Of IOthalaDataParameter)

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountID", _AccountID))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))



			Return lstParams
		End Get
	End Property
	Public Overrides Sub Sort(sortExpression As String, sortType As SortType)

		Select Case sortExpression.ToLower()
			Case = "transactiondate"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.TransactionDate).ToList
			Case = "amount"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.Amount).ToList
			Case = "transactiontype"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.TransactionType.ToString()).ToList
			Case = "checknumber"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.CheckNumber).ToList
			Case = "description"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.Description).ToList
			Case = "budgetcategory"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.BudgetCategory.BudgetCategoryDesc).ToList
			Case = "reconcilecode"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.ReconcileCode.ToString()).ToList
			Case = "interestamount"
				_businessList = _businessList.OrderBy(Function(x As IAccountDetail) x.InterestAmount).ToList
			Case Else
				MyBase.Sort(sortExpression, SortType.Ascending)
		End Select

		If sortType = SortType.Descending Then
			_businessList.Reverse()

		End If

	End Sub
End Class
