

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyAllocationAccount
	Inherits OthalaReadOnlyBusinessBase
	Implements IReadOnlyAllocationAccount



	Private _BudgetCategoryID As Integer
	Private _AllocationAccountName As String
	Private _AllocationAccountBalance As Double
	Private _UserID As Integer

	Public Sub New(iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		Me._loadSpName = "AllocationAccount_Get"
		_AllocationAccountBalance = 0
		_BudgetCategoryID = 0
		_AllocationAccountName = ""

	End Sub
	Public Sub New(ByVal dr As DataRow, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_BudgetCategoryID = 0
		_AllocationAccountName = ""
		_AllocationAccountBalance = 0


		Me._loadSpName = "AllocationAccount_Get"
		LoadData(dr)
	End Sub
	Public Sub New(ByVal ds As DataSet, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_BudgetCategoryID = 0
		_AllocationAccountName = ""
		_AllocationAccountBalance = 0

		Me._loadSpName = "AllocationAccount_Get"
		LoadData(ds)
	End Sub

	Public ReadOnly Property AllocationAccountID() As Integer Implements IReadOnlyAllocationAccount.AllocationAccountID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property BudgetCategoryID() As Integer Implements IReadOnlyAllocationAccount.BudgetCategoryID
		Get
			Return _BudgetCategoryID
		End Get
	End Property

	Public ReadOnly Property AllocationAccountBalance() As Double Implements IReadOnlyAllocationAccount.AllocationAccountBalance
		Get
			Return AllocationAccountBalance
		End Get
	End Property
	Public ReadOnly Property AllocationAccountName() As String Implements IReadOnlyAllocationAccount.AllocationAccountName
		Get
			Return _AllocationAccountName
		End Get
	End Property



	Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows
				If Not IsDBNull(dr.Item("AllocationAccountId")) Then
					If Me._id = 0 Then
						LoadData(dr)
					End If

				End If
			Next
		End If

	End Sub
	Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

		If Not IsDBNull(dr.Item("AllocationAccountID")) Then _id = CType(dr.Item("AllocationAccountID"), Integer)

		If Not IsDBNull(dr.Item("BudgetCategoryID")) Then _BudgetCategoryID = CType(dr.Item("BudgetCategoryID"), Integer)

		If Not IsDBNull(dr.Item("AllocationAccountName")) Then _AllocationAccountName = dr.Item("AllocationAccountName").ToString

		If Not IsDBNull(dr.Item("AllocationAccountBalance")) Then _AllocationAccountBalance = CType(dr.Item("AllocationAccountBalance"), Integer)



	End Sub


End Class
