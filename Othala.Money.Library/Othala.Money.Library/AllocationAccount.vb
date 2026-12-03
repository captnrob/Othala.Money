

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class AllocationAccount
	Inherits OthalaBusinessBase
	Implements IAllocationAccount


	Public Enum enmFields
		BudgetCategoryID = 0
		AllocationAccountName = 1
		IsDeleted = 2

	End Enum
#Region "Private Members"
	Private _BudgetCategoryID As Integer
	Private _AllocationAccountName As String
	Private _AllocationAccountBalance As Double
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
		_BudgetCategoryID = 0
		_AllocationAccountName = ""
		_AllocationAccountBalance = 0
		Me._brokenRules.ClearRules()
		Me._createSpName = "AllocationAccount_Create"
		Me._deleteSpName = "AllocationAccount_Delete"
		Me._loadSpName = "AllocationAccount_Get"
		Me._updateSpName = "AllocationAccount_Update"
		Me._validateSpName = ""

		Me._brokenRules.AddRule("BudgetCategoryID", "Budget Category", Validation.ValidationRuleType.IsRequired)


		Me._brokenRules.AddRule("AllocationAccountName", "Allocation Account Name", Validation.ValidationRuleType.IsRequired)




		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()
		_brokenRules.CheckRules("BudgetCategoryID", _BudgetCategoryID)

		_brokenRules.CheckRules("AllocationAccountName", _AllocationAccountName)



	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property AllocationAccountID() As Integer Implements IAllocationAccount.AllocationAccountID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property AllocationAccountBalance As Double Implements IAllocationAccount.AllocationAccountBalance
		Get
			Return _AllocationAccountBalance
		End Get
	End Property


	Public Property BudgetCategoryID() As Integer Implements IAllocationAccount.BudgetCategoryID
		Get
			Return _BudgetCategoryID
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _BudgetCategoryID <> value Then
					Dim oldValue As String = _BudgetCategoryID
					If Not Me.BeforeEdit("BudgetCategoryID", _BudgetCategoryID, value) Then
						_BudgetCategoryID = value
						Me._undoMgr.SetLastEdited(Me, AllocationAccount.enmFields.BudgetCategoryID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("BudgetCategoryID", oldValue, _BudgetCategoryID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AllocationAccountName() As String Implements IAllocationAccount.AllocationAccountName
		Get
			Return _AllocationAccountName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _AllocationAccountName <> value Then
					Dim oldValue As String = _AllocationAccountName
					If Not Me.BeforeEdit("AllocationAccountName", _AllocationAccountName, value) Then
						_AllocationAccountName = value
						Me._undoMgr.SetLastEdited(Me, AllocationAccount.enmFields.AllocationAccountName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AllocationAccountName", oldValue, _AllocationAccountName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property




	Public Overrides ReadOnly Property SaveParameters() As List(Of IOthalaDataParameter)
		Get

			Dim lstParams As New List(Of IOthalaDataParameter)
			If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetCategoryID", _BudgetCategoryID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AllocationAccountName", _AllocationAccountName))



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
			_id = CType(dr.Item("AllocationAccountId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("AllocationAccountID")) Then _id = CType(dr.Item("AllocationAccountID"), Integer)
		If Not IsDBNull(dr.Item("BudgetCategoryID")) Then _BudgetCategoryID = CType(dr.Item("BudgetCategoryID"), Integer)
		If Not IsDBNull(dr.Item("AllocationAccountName")) Then _AllocationAccountName = dr.Item("AllocationAccountName").ToString
		If Not IsDBNull(dr.Item("AllocationAccountBalance")) Then _AllocationAccountBalance = CType(dr.Item("AllocationAccountBalance"), Double)



		ValidateMe()
		Me._isDirty = False
		Me._isNew = False
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal ds As DataSet)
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
				Case Is = enmFields.BudgetCategoryID
					Me.BudgetCategoryID = ur.OldValue

				Case Is = enmFields.AllocationAccountName
					Me.AllocationAccountName = ur.OldValue



				Case Is = Employer.enmFields.IsDeleted
					Me._isDeleted = ur.OldValue
			End Select
			ValidateMe()
			Me._undoMgr.FinishUndo()
		End If

	End Sub
#End Region
End Class
