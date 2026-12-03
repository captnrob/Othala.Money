

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Account
	Inherits OthalaBusinessBase
	Implements IAccount




	Public Enum enmFields
		EntityID = 0
		AccountNumber = 1
		AccountTypeID = 2
		AccountOpenDate = 3
		AccountCloseDate = 4
		AccountName = 6
		AllocationAccountID = 7
		PaymentAmount = 8
		CurrentReconcileBalance = 9
		CurrentReconcileAvailableBalance = 10
		AccountAPR = 11
		IsDeleted = 12
		SubscriberID = 13
		AccountStatus = 14
		CreditLimit = 15
	End Enum
#Region "Private Members"
	Private _EntityID As Integer
	Private _AccountNumber As String
	Private _AccountTypeID As AccountTypes
	Private _AccountOpenDate As Date
	Private _AccountCloseDate As Date
	Private _Note As INote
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
	Private _CreditLimit As Double
#End Region

#Region "Constructors"
	Public Sub New(iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		Initialize()
	End Sub

	Public Sub New(ByVal ds As DataSet, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		Initialize()
		Me.LoadData(ds)
	End Sub

	Public Sub New(ByVal dr As DataRow, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		Initialize()
		Me.LoadData(dr)
	End Sub
#End Region

#Region "Initialization"
	Private Sub Initialize()
		_EntityID = 0
		_AccountNumber = ""
		_AccountTypeID = New AccountTypes
		_AccountOpenDate = Date.MinValue
		_AccountCloseDate = Date.MinValue
		_Note = New Note(_UserID)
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

		Me.Children.Add(_Note)

		Me._brokenRules.ClearRules()
		Me._createSpName = "Account_Create"
		Me._deleteSpName = "Account_Delete"
		Me._loadSpName = "Account_Get"
		Me._updateSpName = "Account_Update"
		Me._validateSpName = ""

		Me._brokenRules.AddRule("EntityID", "Entity ID", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("AccountNumber", "Account Number", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("AccountType", "Account Type", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("AccountOpenDate", "Account Open Date", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("AccountOpenDate", "Account Open Date", Validation.ValidationRuleType.DateMustBeValid)

		Me._brokenRules.AddRule("AccountOpenDate", "Account Open Date", Validation.ValidationRuleType.DateMustBeInPast)

		Me._brokenRules.AddRule("AccountOpenDate", "Account Open Date", Validation.ValidationRuleType.MustNotBeNull)

		Me._brokenRules.AddRule("AccountCloseDate", "Account Close Date", Validation.ValidationRuleType.DateMustBeValid)

		Me._brokenRules.AddRule("AccountName", "Account Name", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("AccountName", "Account Name", Validation.ValidationRuleType.StringMustBeShorterThanX, 26)









		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()
		_brokenRules.CheckRules("EntityID", _EntityID)

		_brokenRules.CheckRules("AccountNumber", _AccountNumber)

		_brokenRules.CheckRules("AccountType", _AccountTypeID)

		_brokenRules.CheckRules("AccountOpenDate", _AccountOpenDate)

		_brokenRules.CheckRules("AccountCloseDate", _AccountCloseDate)

		_brokenRules.CheckRules("AccountName", _AccountName)





	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property AccountID() As Integer Implements Interfaces.IAccount.AccountID
		Get
			Return _id
		End Get
	End Property

	Public Property EntityID() As Integer Implements Interfaces.IAccount.EntityID
		Get
			Return _EntityID
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _EntityID <> value Then
					Dim oldValue As String = _EntityID
					If Not Me.BeforeEdit("EntityID", _EntityID, value) Then
						_EntityID = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.EntityID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("EntityID", oldValue, _EntityID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AccountNumber() As String Implements Interfaces.IAccount.AccountNumber
		Get
			Return _AccountNumber
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _AccountNumber <> value Then
					Dim oldValue As String = _AccountNumber
					If Not Me.BeforeEdit("AccountNumber", _AccountNumber, value) Then
						_AccountNumber = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountNumber, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountNumber", oldValue, _AccountNumber)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AccountTypeID() As AccountTypes Implements Interfaces.IAccount.AccountTypeID
		Get
			Return _AccountTypeID
		End Get
		Set(ByVal value As AccountTypes)
			If Not Me._isDeleted Then
				If _AccountTypeID <> value Then
					Dim oldValue As String = _AccountTypeID
					If Not Me.BeforeEdit("AccountType", _AccountTypeID, value) Then
						_AccountTypeID = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountTypeID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountType", oldValue, _AccountTypeID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AccountOpenDate() As Date Implements Interfaces.IAccount.AccountOpenDate
		Get
			Return _AccountOpenDate
		End Get
		Set(ByVal value As Date)
			If Not Me._isDeleted Then
				If _AccountOpenDate <> value Then
					Dim oldValue As String = _AccountOpenDate
					If Not Me.BeforeEdit("AccountOpenDate", _AccountOpenDate, value) Then
						_AccountOpenDate = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountOpenDate, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountOpenDate", oldValue, _AccountOpenDate)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AccountCloseDate() As Date Implements Interfaces.IAccount.AccountCloseDate
		Get
			Return _AccountCloseDate
		End Get
		Set(ByVal value As Date)
			If Not Me._isDeleted Then
				If _AccountCloseDate <> value Then
					Dim oldValue As String = _AccountCloseDate
					If Not Me.BeforeEdit("AccountCloseDate", _AccountCloseDate, value) Then
						_AccountCloseDate = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountCloseDate, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountCloseDate", oldValue, _AccountCloseDate)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property





	Public Property AccountName() As String Implements Interfaces.IAccount.AccountName
		Get
			Return _AccountName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _AccountName <> value Then
					Dim oldValue As String = _AccountName
					If Not Me.BeforeEdit("AccountName", _AccountName, value) Then
						_AccountName = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountName", oldValue, _AccountName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AllocationAccountID() As Integer Implements Interfaces.IAccount.AllocationAccountID
		Get
			Return _AllocationAccountID
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _AllocationAccountID <> value Then
					Dim oldValue As String = _AllocationAccountID
					If Not Me.BeforeEdit("AllocationAccountID", _AllocationAccountID, value) Then
						_AllocationAccountID = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AllocationAccountID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AllocationAccountID", oldValue, _AllocationAccountID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property PaymentAmount() As Double Implements Interfaces.IAccount.PaymentAmount
		Get
			Return _PaymentAmount
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _PaymentAmount <> value Then
					Dim oldValue As String = _PaymentAmount
					If Not Me.BeforeEdit("PaymentAmount", _PaymentAmount, value) Then
						_PaymentAmount = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.PaymentAmount, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("PaymentAmount", oldValue, _PaymentAmount)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property CurrentReconcileBalance() As Double Implements Interfaces.IAccount.CurrentReconcileBalance
		Get
			Return _CurrentReconcileBalance
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _CurrentReconcileBalance <> value Then
					Dim oldValue As String = _CurrentReconcileBalance
					If Not Me.BeforeEdit("CurrentReconcileBalance", _CurrentReconcileBalance, value) Then
						_CurrentReconcileBalance = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.CurrentReconcileBalance, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("CurrentReconcileBalance", oldValue, _CurrentReconcileBalance)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property CurrentReconcileAvailableBalance() As Double Implements Interfaces.IAccount.CurrentReconcileAvailableBalance
		Get
			Return _CurrentReconcileAvailableBalance
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _CurrentReconcileAvailableBalance <> value Then
					Dim oldValue As String = _CurrentReconcileAvailableBalance
					If Not Me.BeforeEdit("CurrentReconcileAvailableBalance", _CurrentReconcileAvailableBalance, value) Then
						_CurrentReconcileAvailableBalance = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.CurrentReconcileAvailableBalance, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("CurrentReconcileAvailableBalance", oldValue, _CurrentReconcileAvailableBalance)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AccountAPR() As Double Implements Interfaces.IAccount.AccountAPR
		Get
			Return _AccountAPR
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _AccountAPR <> value Then
					Dim oldValue As String = _AccountAPR
					If Not Me.BeforeEdit("AccountAPR", _AccountAPR, value) Then
						_AccountAPR = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountAPR, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountAPR", oldValue, _AccountAPR)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property CreditLimit() As Double Implements Interfaces.IAccount.CreditLimit
		Get
			Return _CreditLimit
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _CreditLimit <> value Then
					Dim oldValue As String = _CreditLimit
					If Not Me.BeforeEdit("CreditLimit", _CreditLimit, value) Then
						_CreditLimit = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.CreditLimit, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("CreditLimit", oldValue, _CreditLimit)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property
	Public ReadOnly Property AccountBalance As Double Implements Interfaces.IAccount.AccountBalance
		Get
			Return _AccountBalance
		End Get
	End Property
	Public ReadOnly Property ReconciledBalance As Double Implements Interfaces.IAccount.ReconciledBalance
		Get
			Return _ReconciledBalance
		End Get
	End Property
	Public ReadOnly Property OutstandingBalance As Double Implements Interfaces.IAccount.OutstandingBalance
		Get
			Return _OutstandingBalance
		End Get
	End Property
	Public Property AccountStatus() As AccountStatuses Implements Interfaces.IAccount.AccountStatus
		Get
			Return _AccountStatus

		End Get
		Set(ByVal value As AccountStatuses)
			If Not Me._isDeleted Then
				If _AccountTypeID <> value Then
					Dim oldValue As String = _AccountStatus
					If Not Me.BeforeEdit("AccountStaus", _AccountStatus, value) Then
						_AccountStatus = value
						Me._undoMgr.SetLastEdited(Me, Account.enmFields.AccountStatus, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountStatus", oldValue, _AccountStatus)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property


	Public Overrides ReadOnly Property SaveParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
		Get

			Dim lstParams As New List(Of IOthalaDataParameter)
			If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@EntityID", _EntityID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountNumber", _AccountNumber))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountTypeID", _AccountTypeID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountOpenDate", _AccountOpenDate))

			If _AccountCloseDate > Date.MinValue Then
				lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountCloseDate", _AccountCloseDate))
			End If

			lstParams.Add(New Othala.Common.OthalaDataParameter("@NoteID", _Note.NoteID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountName", _AccountName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AllocationAccountID", _AllocationAccountID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@PaymentAmount", _PaymentAmount))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@ReconcileBalance", _CurrentReconcileBalance))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@ReconcileAvlbBalance", _CurrentReconcileAvailableBalance))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@APR", _AccountAPR))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@CreditLimit", _CreditLimit))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountStatus", _AccountStatus))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))


			Return lstParams
		End Get
	End Property


#End Region

#Region "Methods"
	Public Overloads Overrides Sub DataSaved(ByVal iId As Integer)
		If Me.IsNew Then
			_id = iId
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub DataSaved(ByVal dr As System.Data.DataRow)
		If Me.IsNew Then
			_id = CType(dr.Item("AccountId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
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


		ValidateMe()
		Me._isDirty = False
		Me._isNew = False
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows
				If _id = 0 Then
					LoadData(dr)
				End If
			Next
			ValidateMe()
			Me._isDirty = False
			Me._isNew = False
		End If
	End Sub

	Public Overrides Sub Undo()
		Dim ur As UndoRecord = Nothing
		Dim LastChangeDate As Date = Date.MinValue
		Dim LastChangeUID As String = ""

		If Me._undoMgr.HasUndoItems Then
			ur = Me._undoMgr.GetLastChange
			LastChangeDate = ur.ChangeTime
			LastChangeUID = Me._undoMgr.GetLastChange.ChangedObjectUid
		End If

		If Me.IsParent Then
			'Get Most recent change to child objects
			For Each obj As IOthalaBusinessBase In Me._children
				If obj.LastChangedUid <> "" AndAlso Date.Compare(obj.LastChangedDate, LastChangeDate) > 0 Then
					LastChangeUID = obj.LastChangedUid
					LastChangeDate = obj.LastChangedDate
				End If
			Next

			'loop thru children again and call undo if any match the last changed UID
			For Each obj As IOthalaBusinessBase In Me._children
				If obj.Uid = LastChangeUID Then
					obj.Undo()
				End If
			Next
		End If


		If ur IsNot Nothing AndAlso Me.Uid = LastChangeUID Then
			Me._undoMgr.StartUndo()

			Select Case ur.ChangedField
				Case Is = enmFields.EntityID
					Me.EntityID = ur.OldValue

				Case Is = enmFields.AccountNumber
					Me.AccountNumber = ur.OldValue


				Case Is = enmFields.AccountOpenDate
					Me.AccountOpenDate = ur.OldValue

				Case Is = enmFields.AccountCloseDate
					Me.AccountCloseDate = ur.OldValue

				Case Is = enmFields.AccountName
					Me.AccountName = ur.OldValue

				Case Is = enmFields.AllocationAccountID
					Me.AllocationAccountID = ur.OldValue

				Case Is = enmFields.PaymentAmount
					Me.PaymentAmount = ur.OldValue

				Case Is = enmFields.CurrentReconcileBalance
					Me.CurrentReconcileBalance = ur.OldValue

				Case Is = enmFields.CurrentReconcileAvailableBalance
					Me.CurrentReconcileAvailableBalance = ur.OldValue

				Case Is = enmFields.AccountAPR
					Me.AccountAPR = ur.OldValue
				Case Is = enmFields.CreditLimit
					Me.CreditLimit = ur.OldValue
				Case Is = enmFields.AccountStatus
					Me.AccountStatus = ur.OldValue

				Case Is = Employer.enmFields.IsDeleted
					Me._isDeleted = ur.OldValue
			End Select
			ValidateMe()
			Me._undoMgr.FinishUndo()
		End If

	End Sub
#End Region


	Public Property Note As Interfaces.INote Implements Interfaces.IAccount.Note
		Get
			Return _Note
		End Get
		Set(value As Interfaces.INote)
			_Note = value
		End Set
	End Property
End Class
