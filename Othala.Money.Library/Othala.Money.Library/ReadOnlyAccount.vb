

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyAccount
	Inherits OthalaReadOnlyBusinessBase
	Implements IReadOnlyAccount




	Private _EntityID As Integer
	Private _AccountNumber As String
	Private _AccountTypeID As AccountTypes
	Private _AccountOpenDate As Date
	Private _AccountCloseDate As Date
	Private _Note As IReadOnlyNote
	Private _UserID As Integer
	Private _AccountName As String
	Private _AllocationAccountID As Integer
	Private _PaymentAmount As Double
	Private _CurrentReconcileBalance As Double
	Private _CurrentReconcileAvailableBalance As Double
	Private _AccountAPR As Double
	Private _AccountBalance As Double
	Private _ReconciledBalance As Double
	Private _OutstandingBalance As Double
	Private _AccountStatus As AccountStatuses
	Private _CreditLimit As double

	Public Sub New(iUserId As Integer)
		MyBase.New()

		Me._loadSpName = "Account_Get"
		_UserID = iUserId
		_EntityID = 0
		_AccountNumber = ""
		_AccountTypeID = New AccountTypes
		_AccountOpenDate = Date.MinValue
		_AccountCloseDate = Date.MinValue
		_Note = New ReadOnlyNote(_UserID)

		_AccountName = ""
		_AllocationAccountID = 0
		_PaymentAmount = 0
		_CurrentReconcileBalance = 0
		_CurrentReconcileAvailableBalance = 0
		_AccountAPR = 0
		_AccountBalance = 0
		_ReconciledBalance = 0
		_OutstandingBalance = 0
		_AccountStatus = 1
		_CreditLimit = 0

	End Sub
	Public Sub New(ByVal dr As DataRow, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_EntityID = 0
		_AccountNumber = ""
		_AccountTypeID = New AccountTypes
		_AccountOpenDate = Date.MinValue
		_AccountCloseDate = Date.MinValue
		_Note = New ReadOnlyNote(_UserID)

		_AccountName = ""
		_AllocationAccountID = 0
		_PaymentAmount = 0
		_CurrentReconcileBalance = 0
		_CurrentReconcileAvailableBalance = 0
		_AccountAPR = 0

		_AccountBalance = 0
		_ReconciledBalance = 0
		_OutstandingBalance = 0
		_AccountStatus = 1
		_CreditLimit = 0

		Me._loadSpName = "Account_Get"
		LoadData(dr)
	End Sub
	Public Sub New(ByVal ds As DataSet, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_EntityID = 0
		_AccountNumber = ""
		_AccountTypeID = New AccountTypes
		_AccountOpenDate = Date.MinValue
		_AccountCloseDate = Date.MinValue
		_Note = New ReadOnlyNote(_UserID)

		_AccountName = ""
		_AllocationAccountID = 0
		_PaymentAmount = 0
		_CurrentReconcileBalance = 0
		_CurrentReconcileAvailableBalance = 0
		_AccountAPR = 0
		_AccountBalance = 0
		_ReconciledBalance = 0
		_OutstandingBalance = 0
		_AccountStatus = 1
		_CreditLimit = 0

		Me._loadSpName = "Account_Get"
		LoadData(ds)
	End Sub

	Public ReadOnly Property AccountID() As Integer Implements Interfaces.IReadOnlyAccount.AccountID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property EntityID() As Integer Implements Interfaces.IReadOnlyAccount.EntityID
		Get
			Return _EntityID
		End Get
	End Property

	Public ReadOnly Property AccountNumber() As String Implements Interfaces.IReadOnlyAccount.AccountNumber
		Get
			Return _AccountNumber
		End Get
	End Property

	Public ReadOnly Property AccountTypeID() As AccountTypes Implements Interfaces.IReadOnlyAccount.AccountTypeID
		Get
			Return _AccountTypeID
		End Get
	End Property

	Public ReadOnly Property AccountOpenDate() As Date Implements Interfaces.IReadOnlyAccount.AccountOpenDate
		Get
			Return _AccountOpenDate
		End Get
	End Property

	Public ReadOnly Property AccountCloseDate() As Date Implements Interfaces.IReadOnlyAccount.AccountCloseDate
		Get
			Return _AccountCloseDate
		End Get
	End Property

	Public ReadOnly Property Note() As IReadOnlyNote Implements Interfaces.IReadOnlyAccount.Note
		Get
			Return _Note
		End Get
	End Property

	Public ReadOnly Property AccountName() As String Implements Interfaces.IReadOnlyAccount.AccountName
		Get
			Return _AccountName
		End Get
	End Property

	Public ReadOnly Property AllocationAccountID() As Integer Implements Interfaces.IReadOnlyAccount.AllocationAccountID
		Get
			Return _AllocationAccountID
		End Get
	End Property

	Public ReadOnly Property PaymentAmount() As Double Implements Interfaces.IReadOnlyAccount.PaymentAmount
		Get
			Return _PaymentAmount
		End Get
	End Property

	Public ReadOnly Property CurrentReconcileBalance() As Double Implements Interfaces.IReadOnlyAccount.CurrentReconcileBalance
		Get
			Return _CurrentReconcileBalance
		End Get
	End Property

	Public ReadOnly Property CurrentReconcileAvailableBalance() As Double Implements Interfaces.IReadOnlyAccount.CurrentReconcileAvailableBalance
		Get
			Return _CurrentReconcileAvailableBalance
		End Get
	End Property

	Public ReadOnly Property AccountAPR() As Double Implements Interfaces.IReadOnlyAccount.AccountAPR
		Get
			Return _AccountAPR
		End Get
	End Property

	Public ReadOnly Property CreditLimit() As Double Implements Interfaces.IReadOnlyAccount.CreditLimit
		Get
			Return _CreditLimit
		End Get
	End Property

	Public ReadOnly Property AccountBalance() As Double Implements Interfaces.IReadOnlyAccount.AccountBalance
		Get
			Return _AccountBalance
		End Get
	End Property

	Public ReadOnly Property ReconciledBalance() As Double Implements Interfaces.IReadOnlyAccount.ReconciledBalance
		Get
			Return _ReconciledBalance
		End Get
	End Property

	Public ReadOnly Property OutstandingBalance() As Double Implements Interfaces.IReadOnlyAccount.OutstandingBalance
		Get
			Return _OutstandingBalance
		End Get
	End Property

	Public ReadOnly Property AccountStatus() As AccountStatuses Implements Interfaces.IReadOnlyAccount.AccountStatus
		Get
			Return _AccountStatus
		End Get
	End Property


	Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows
				If Not IsDBNull(dr.Item("ID")) Then
					If Me._id = 0 Then
						LoadData(dr)
					End If

				End If
			Next
		End If

	End Sub
	Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

		If Not IsDBNull(dr.Item("ID")) Then _id = CType(dr.Item("ID"), Integer)
		If Not IsDBNull(dr.Item("EntityID")) Then _EntityID = CType(dr.Item("EntityID"), Integer)
		If Not IsDBNull(dr.Item("AccountNumber")) Then _AccountNumber = dr.Item("AccountNumber").ToString
		If Not IsDBNull(dr.Item("AccountTypeID")) Then _AccountTypeID = CType(dr.Item("AccountTypeID"), AccountTypes)
		If Not IsDBNull(dr.Item("AccountOpenDate")) Then _AccountOpenDate = CType(dr.Item("AccountOpenDate"), Date)
		If Not IsDBNull(dr.Item("AccountCloseDate")) Then _AccountCloseDate = CType(dr.Item("AccountCloseDate"), Date)
		If Not IsDBNull(dr.Item("AccountName")) Then _AccountName = dr.Item("AccountName").ToString
		If Not IsDBNull(dr.Item("AllocationAccountID")) Then _AllocationAccountID = CType(dr.Item("AllocationAccountID"), Integer)
		If Not IsDBNull(dr.Item("PaymentAmount")) Then _PaymentAmount = CType(dr.Item("PaymentAmount"), Double)
		If Not IsDBNull(dr.Item("ReconcileBalance")) Then _CurrentReconcileBalance = CType(dr.Item("ReconcileBalance"), Double)
		If Not IsDBNull(dr.Item("ReconcileAvlbBalance")) Then _CurrentReconcileAvailableBalance = CType(dr.Item("ReconcileAvlbBalance"), Double)
		If Not IsDBNull(dr.Item("APR")) Then _AccountAPR = CType(dr.Item("APR"), Double)
		If Not IsDBNull(dr.Item("CreditLimit")) Then _CreditLimit = CType(dr.Item("CreditLimit"), Double)
		If Not IsDBNull(dr.Item("AccountBalance")) Then _AccountBalance = CType(dr.Item("AccountBalance"), Double)
		If Not IsDBNull(dr.Item("ReconciledBalance")) Then _ReconciledBalance = CType(dr.Item("ReconciledBalance"), Double)
		If Not IsDBNull(dr.Item("OutstandingBalance")) Then _OutstandingBalance = CType(dr.Item("OutstandingBalance"), Double)
		If Not IsDBNull(dr.Item("AccountStatus")) Then _AccountStatus = CType(dr.Item("AccountStatus"), AccountStatuses)

		_Note.LoadData(dr)


	End Sub


End Class
