

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class AccountDetail
	Inherits OthalaBusinessBase
	Implements IAccountDetail




	Public Enum enmFields
		AccountID
		TransactionDate
		CheckNumber
		Description
		TransactionType
		BudgetCategory
		ReconcileCode
		Amount
		InterestAmount
		SubscriberID
		IsDeleted

	End Enum
#Region "Private Members"
	Private _AccountID As Integer
	Private _TransactionDate As Date
	Private _CheckNumber As Integer
	Private _Description As String
	Private _TransactionType As TransactionTypes
	Private _BudgetCategory As IBudgetCategory
	Private _ReconcileCode As ReconcileCode
	Private _Note As INote
	Private _Amount As Double
	Private _InterestAmount As Double
	Private _SubscriberID As Integer
	Private _UserID As Integer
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
		_AccountID = 0
		_TransactionDate = Date.Today
		_CheckNumber = 0
		_Description = ""
		_TransactionType = New TransactionTypes
		_BudgetCategory = New BudgetCategory(_UserID)
		_ReconcileCode = ReconcileCode.Outstanding
		_Note = New Note(_UserID)
		_Amount = 0
		_InterestAmount = 0
		_SubscriberID = 0

		Me.Children.Add(_BudgetCategory)
		Me.Children.Add(_Note)

		Me._brokenRules.ClearRules()
		Me._createSpName = "AccountDetail_Create"
		Me._deleteSpName = "AccountDetail_Delete"
		Me._loadSpName = "AccountDetail_Get"
		Me._updateSpName = "AccountDetail_Update"
		Me._validateSpName = ""

		Me._brokenRules.AddRule("AccountID", "Account ID", Validation.ValidationRuleType.IsRequired)
		Me._brokenRules.AddRule("TransactionDate", "Transaction Date", Validation.ValidationRuleType.IsRequired)
		Me._brokenRules.AddRule("TransactionDate", "Transaction Date", Validation.ValidationRuleType.DateMustBeValid)
		Me._brokenRules.AddRule("Description", "Description", Validation.ValidationRuleType.StringMustBeShorterThanX, 256)
		Me._brokenRules.AddRule("TransactionType", "TransactionType", Validation.ValidationRuleType.IsRequired)


		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()
		_brokenRules.CheckRules("AccountID", _AccountID)
		_brokenRules.CheckRules("TransactionDate", _TransactionDate)
		_brokenRules.CheckRules("Description", _Description)
		_brokenRules.CheckRules("TransactionType", _TransactionType)
	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property AccountDetailID() As Integer Implements Interfaces.IAccountDetail.AccountDetailID
		Get
			Return _id
		End Get
	End Property

	Public Property AccountID() As Integer Implements Interfaces.IAccountDetail.AccountID
		Get
			Return _AccountID
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _AccountID <> value Then
					Dim oldValue As String = _AccountID
					If Not Me.BeforeEdit("AccountID", _AccountID, value) Then
						_AccountID = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.AccountID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AccountID", oldValue, _AccountID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property


	Public Property TransactionDate() As Date Implements Interfaces.IAccountDetail.TransactionDate
		Get
			Return _TransactionDate
		End Get
		Set(ByVal value As Date)
			If Not Me._isDeleted Then
				If _TransactionDate <> value Then
					Dim oldValue As String = _TransactionDate
					If Not Me.BeforeEdit("TransactionDate", _TransactionDate, value) Then
						_TransactionDate = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.TransactionDate, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("TransactionDate", oldValue, _TransactionDate)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property CheckNumber() As Integer Implements Interfaces.IAccountDetail.CheckNumber
		Get
			Return _CheckNumber
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _CheckNumber <> value Then
					Dim oldValue As String = _CheckNumber
					If Not Me.BeforeEdit("CheckNumber", _CheckNumber, value) Then
						_CheckNumber = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.CheckNumber, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("CheckNumber", oldValue, _CheckNumber)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property Description() As String Implements Interfaces.IAccountDetail.Description
		Get
			Return _Description
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _Description <> value Then
					Dim oldValue As String = _Description
					If Not Me.BeforeEdit("Description", _Description, value) Then
						_Description = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.Description, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("Description", oldValue, _Description)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property TransactionType() As TransactionTypes Implements Interfaces.IAccountDetail.TransactionType
		Get
			Return _TransactionType
		End Get
		Set(ByVal value As TransactionTypes)
			If Not Me._isDeleted Then
				If _TransactionType <> value Then
					Dim oldValue As String = _TransactionType
					If Not Me.BeforeEdit("TransactionType", _TransactionType, value) Then
						_TransactionType = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.TransactionType, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("TransactionType", oldValue, _TransactionType)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property BudgetCategory As Interfaces.IBudgetCategory Implements Interfaces.IAccountDetail.BudgetCategory
		Get
			Return _BudgetCategory

		End Get
		Set(value As Interfaces.IBudgetCategory)
			If Not Me._isDeleted Then
				If _BudgetCategory.Id <> value.Id Then
					Dim oldValue As Interfaces.IBudgetCategory = _BudgetCategory
					If Not Me.BeforeEdit("BudgetCategory", _BudgetCategory, value) Then
						_BudgetCategory = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.BudgetCategory, oldValue)
						ValidateMe()
						_isDirty = (oldValue.BudgetCategoryID <> value.BudgetCategoryID)
						Me.AfterEdit("BudgetCategory", oldValue, _BudgetCategory)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set
	End Property

	Public Property ReconcileCode() As ReconcileCode Implements Interfaces.IAccountDetail.ReconcileCode
		Get
			Return _ReconcileCode
		End Get
		Set(ByVal value As ReconcileCode)
			If Not Me._isDeleted Then
				If _ReconcileCode <> value Then
					Dim oldValue As String = _ReconcileCode
					If Not Me.BeforeEdit("ReconcileCode", _ReconcileCode, value) Then
						_ReconcileCode = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.ReconcileCode, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("ReconcileCode", oldValue, _ReconcileCode)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property



	Public Property Amount() As Double Implements Interfaces.IAccountDetail.Amount
		Get
			Return _Amount
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _Amount <> value Then
					Dim oldValue As String = _Amount
					If Not Me.BeforeEdit("Amount", _Amount, value) Then
						_Amount = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.Amount, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("Amount", oldValue, _Amount)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property InterestAmount() As Double Implements Interfaces.IAccountDetail.InterestAmount
		Get
			Return _InterestAmount
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _InterestAmount <> value Then
					Dim oldValue As String = _InterestAmount
					If Not Me.BeforeEdit("InterestAmount", _InterestAmount, value) Then
						_InterestAmount = value
						Me._undoMgr.SetLastEdited(Me, AccountDetail.enmFields.InterestAmount, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("InterestAmount", oldValue, _InterestAmount)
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
			lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountID", _AccountID))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@TransactionDate", _TransactionDate))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@CheckNumber", _CheckNumber))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@Description", _Description))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@TransactionTypeID", _TransactionType))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetCategoryID", _BudgetCategory.Id))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@ReconcileCodeID", _ReconcileCode))
			If Note.NoteID > 0 Then lstParams.Add(New Othala.Common.OthalaDataParameter("@NoteID", _Note.NoteID))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@Amount", _Amount))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@InterestAmount", _InterestAmount))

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
			_id = CType(dr.Item("AccountDetailId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("AccountDetailID")) Then _id = CType(dr.Item("AccountDetailID"), Integer)
		If Not IsDBNull(dr.Item("AccountID")) Then _AccountID = CType(dr.Item("AccountID"), Integer)
		If Not IsDBNull(dr.Item("TransactionDate")) Then _TransactionDate = CType(dr.Item("TransactionDate"), Date)
		If Not IsDBNull(dr.Item("CheckNumber")) Then _CheckNumber = CType(dr.Item("CheckNumber"), Integer)
		If Not IsDBNull(dr.Item("Description")) Then _Description = dr.Item("Description").ToString
		If Not IsDBNull(dr.Item("TransactionTypeID")) Then _TransactionType = CType(dr.Item("TransactionTypeID"), TransactionTypes)
		If Not IsDBNull(dr.Item("ReconcileCodeID")) Then _ReconcileCode = CType(dr.Item("ReconcileCodeID"), ReconcileCode)
		If Not IsDBNull(dr.Item("Amount")) Then _Amount = CType(dr.Item("Amount"), Double)
		If Not IsDBNull(dr.Item("InterestAmount")) Then _InterestAmount = CType(dr.Item("InterestAmount"), Double)
		If Not IsDBNull(dr.Item("SubscriberID")) Then _SubscriberID = CType(dr.Item("SubscriberID"), Integer)

		_BudgetCategory.LoadData(dr)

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
				Case Is = enmFields.AccountID
					Me.AccountID = ur.OldValue
				Case Is = enmFields.TransactionDate
					Me.TransactionDate = ur.OldValue
				Case Is = enmFields.CheckNumber
					Me.CheckNumber = ur.OldValue
				Case Is = enmFields.Description
					Me.Description = ur.OldValue
				Case Is = enmFields.Amount
					Me.Amount = ur.OldValue
				Case Is = enmFields.InterestAmount
					Me.InterestAmount = ur.OldValue
				Case Is = Employer.enmFields.IsDeleted
					Me._isDeleted = ur.OldValue
			End Select
			ValidateMe()
			Me._undoMgr.FinishUndo()
		End If

	End Sub
#End Region


	Public Property Note As Interfaces.INote Implements Interfaces.IAccountDetail.Note
		Get
			Return _Note
		End Get
		Set(value As Interfaces.INote)
			_Note = value
		End Set
	End Property
End Class
