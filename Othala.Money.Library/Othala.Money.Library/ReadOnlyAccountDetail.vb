

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyAccountDetail
	Inherits OthalaReadOnlyBusinessBase
	Implements IReadOnlyAccountDetail



	Private _AccountID As Integer
	Private _TransactionDate As Date
	Private _CheckNumber As Integer
	Private _Description As String
	Private _TransactionType As TransactionTypes
	Private _BudgetCategory As IReadOnlyBudgetCategory
	Private _ReconcileCode As ReconcileCode
	Private _Note As IReadOnlyNote
	Private _Amount As Double
	Private _InterestAmount As Double
	Private _UserID As Integer


	Public Sub New(iUserId As Integer)
		MyBase.New()

		Me._loadSpName = "AccountDetail_Get"

		_UserID = iUserId
		_AccountID = 0
		_TransactionDate = Date.MinValue
		_CheckNumber = 0
		_Description = ""
		_TransactionType = New TransactionTypes
		_BudgetCategory = New ReadOnlyBudgetCategory(iUserId)
		_ReconcileCode = New ReconcileCode
		_Note = New ReadOnlyNote(_UserID)
		_Amount = 0
		_InterestAmount = 0

		
	End Sub
	Public Sub New(ByVal dr As DataRow, iUserId As Integer)
		MyBase.New()

		_UserID = iUserId
		_AccountID = 0
		_TransactionDate = Date.MinValue
		_CheckNumber = 0
		_Description = ""
		_TransactionType = New TransactionTypes
		_BudgetCategory = New ReadOnlyBudgetCategory(_UserID)
		_ReconcileCode = New ReconcileCode
		_Note = New ReadOnlyNote(_UserID)
		_Amount = 0
		_InterestAmount = 0


		Me._loadSpName = "AccountDetail_Get"
		LoadData(dr)
	End Sub
	Public Sub New(ByVal ds As DataSet, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_AccountID = 0
		_TransactionDate = Date.MinValue
		_CheckNumber = 0
		_Description = ""
		_TransactionType = New TransactionTypes
		_BudgetCategory = New ReadOnlyBudgetCategory(_UserID)
		_ReconcileCode = New ReconcileCode
		_Note = New ReadOnlyNote(_UserID)
		_Amount = 0
		_InterestAmount = 0

		Me._loadSpName = "AccountDetail_Get"
		LoadData(ds)
	End Sub

	Public ReadOnly Property AccountDetailID() As Integer Implements Interfaces.IReadOnlyAccountDetail.AccountDetailID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property AccountID() As Integer Implements Interfaces.IReadOnlyAccountDetail.AccountID
		Get
			Return _AccountID
		End Get
	End Property

 
	Public ReadOnly Property TransactionDate() As Date Implements Interfaces.IReadOnlyAccountDetail.TransactionDate
		Get
			Return _TransactionDate
		End Get
	End Property

	Public ReadOnly Property CheckNumber() As Integer Implements Interfaces.IReadOnlyAccountDetail.CheckNumber
		Get
			Return _CheckNumber
		End Get
	End Property

	Public ReadOnly Property Description() As String Implements Interfaces.IReadOnlyAccountDetail.Description
		Get
			Return _Description
		End Get
	End Property

	Public ReadOnly Property TransactionType() As TransactionTypes Implements Interfaces.IReadOnlyAccountDetail.TransactionType
		Get
			Return _TransactionType
		End Get
	End Property

	Public ReadOnly Property BudgetCategory() As IReadOnlyBudgetCategory Implements Interfaces.IReadOnlyAccountDetail.BudgetCategory
		Get
			Return _BudgetCategory
		End Get
	End Property

	Public ReadOnly Property ReconcileCode() As ReconcileCode Implements Interfaces.IReadOnlyAccountDetail.ReconcileCode
		Get
			Return _ReconcileCode
		End Get
	End Property

	Public ReadOnly Property Note() As IReadOnlyNote Implements Interfaces.IReadOnlyAccountDetail.Note
		Get
			Return _Note
		End Get
	End Property

	Public ReadOnly Property Amount() As Double Implements Interfaces.IReadOnlyAccountDetail.Amount
		Get
			Return _Amount
		End Get
	End Property

	Public ReadOnly Property InterestAmount() As Double Implements Interfaces.IReadOnlyAccountDetail.InterestAmount
		Get
			Return _InterestAmount
		End Get
	End Property

	Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows
				If Not IsDBNull(dr.Item("AccountDetailId")) Then
					If Me._id = 0 Then
						LoadData(dr)
					End If

				End If
			Next
		End If

	End Sub
	Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

		If Not IsDBNull(dr.Item("AccountDetailID")) Then _id = CType(dr.Item("AccountDetailID"), Integer)

		If Not IsDBNull(dr.Item("AccountID")) Then _AccountID = CType(dr.Item("AccountID"), Integer)
		
		If Not IsDBNull(dr.Item("TransactionDate")) Then _TransactionDate = CType(dr.Item("TransactionDate"), Date)

		If Not IsDBNull(dr.Item("CheckNumber")) Then _CheckNumber = CType(dr.Item("CheckNumber"), Integer)

		If Not IsDBNull(dr.Item("Description")) Then _Description = dr.Item("Description").ToString

		If Not IsDBNull(dr.Item("TransactionTypeID")) Then _TransactionType = CType(dr.Item("TransactionTypeID"), TransactionTypes)

		If Not IsDBNull(dr.Item("ReconcileCodeID")) Then _ReconcileCode = CType(dr.Item("ReconcileCodeID"), ReconcileCode)

		If Not IsDBNull(dr.Item("Amount")) Then _Amount = CType(dr.Item("Amount"), Double)

		If Not IsDBNull(dr.Item("InterestAmount")) Then _InterestAmount = CType(dr.Item("InterestAmount"), Double)

		_BudgetCategory.LoadData(dr)

		_Note.LoadData(dr)


	End Sub


End Class
