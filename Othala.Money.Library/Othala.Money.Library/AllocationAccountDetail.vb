

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class AllocationAccountDetail
	Inherits OthalaBusinessBase
	Implements IAllocationAccountDetail


	Public Enum enmFields
		AllocationAccountID = 0
		AllocationDate = 1
		AllocationAmount = 2
		IsDeleted = 3

	End Enum
#Region "Private Members"
	Private _AllocationAccountID As Integer
	Private _AllocationDate As Date
	Private _AllocationAmount As Double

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
		_AllocationAccountID = 0
		_AllocationDate = Date.MinValue
		_AllocationAmount = 0


		Me._brokenRules.ClearRules()
		Me._createSpName = "AllocationAccountDetail_Create"
		Me._deleteSpName = "AllocationAccountDetail_Delete"
		Me._loadSpName = "AllocationAccountDetail_Get"
		Me._updateSpName = "AllocationAccountDetail_Update"
		Me._validateSpName = ""

		Me._brokenRules.AddRule("AllocationAccountID", "Allocation Account ID", Validation.ValidationRuleType.IsRequired)


		Me._brokenRules.AddRule("AllocationDate", "Allocation Date", Validation.ValidationRuleType.IsRequired)


		

		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()
		_brokenRules.CheckRules("AllocationAccountID", _AllocationAccountID)

		_brokenRules.CheckRules("AllocationDate", _AllocationDate)

		

	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property AllocationAccountDetailID() As Integer Implements Interfaces.IAllocationAccountDetail.AllocationAccountDetailID
		Get
			Return _id
		End Get
	End Property

	Public Property AllocationAccountID() As Integer Implements Interfaces.IAllocationAccountDetail.AllocationAccountID
		Get
			Return _AllocationAccountID
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _AllocationAccountID <> value Then
					Dim oldValue As String = _AllocationAccountID
					If Not Me.BeforeEdit("AllocationAccountID", _AllocationAccountID, value) Then
						_AllocationAccountID = value
						Me._undoMgr.SetLastEdited(Me, AllocationAccountDetail.enmFields.AllocationAccountID, oldValue)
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

	Public Property AllocationDate() As Date Implements Interfaces.IAllocationAccountDetail.AllocationDate
		Get
			Return _AllocationDate
		End Get
		Set(ByVal value As Date)
			If Not Me._isDeleted Then
				If _AllocationDate <> value Then
					Dim oldValue As String = _AllocationDate
					If Not Me.BeforeEdit("AllocationDate", _AllocationDate, value) Then
						_AllocationDate = value
						Me._undoMgr.SetLastEdited(Me, AllocationAccountDetail.enmFields.AllocationDate, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AllocationDate", oldValue, _AllocationDate)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property AllocationAmount() As Double Implements Interfaces.IAllocationAccountDetail.AllocationAmount
		Get
			Return _AllocationAmount
		End Get
		Set(ByVal value As Double)
			If Not Me._isDeleted Then
				If _AllocationAmount <> value Then
					Dim oldValue As String = _AllocationAmount
					If Not Me.BeforeEdit("AllocationAmount", _AllocationAmount, value) Then
						_AllocationAmount = value
						Me._undoMgr.SetLastEdited(Me, AllocationAccountDetail.enmFields.AllocationAmount, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("AllocationAmount", oldValue, _AllocationAmount)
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
			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@AllocationAccountID", _AllocationAccountID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AllocationDate", _AllocationDate))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@AllocationAmount", _AllocationAmount))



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
			_id = CType(dr.Item("AllocationAccountDetailId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("AllocationAccountDetailID")) Then _id = CType(dr.Item("AllocationAccountDetailID"), Integer)
		If Not IsDBNull(dr.Item("AllocationAccountID")) Then _AllocationAccountID = CType(dr.Item("AllocationAccountID"), Integer)

		If Not IsDBNull(dr.Item("AllocationDate")) Then _AllocationDate = CType(dr.Item("AllocationDate"), Date)

		If Not IsDBNull(dr.Item("AllocationAmount")) Then _AllocationAmount = CType(dr.Item("AllocationAmount"), Double)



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
				If obj.LastChangedUID <> "" AndAlso Date.Compare(obj.LastChangedDate, LastChangeDate) > 0 Then
					LastChangeUID = obj.LastChangedUID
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
				Case Is = enmFields.AllocationAccountID
					Me.AllocationAccountID = ur.OldValue

				Case Is = enmFields.AllocationDate
					Me.AllocationDate = ur.OldValue

				Case Is = enmFields.AllocationAmount
					Me.AllocationAmount = ur.OldValue
					
				Case Is = Employer.enmFields.IsDeleted
					Me._isDeleted = ur.OldValue
			End Select
			ValidateMe()
			Me._undoMgr.FinishUndo()
		End If

	End Sub
#End Region
End Class
