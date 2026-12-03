

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Subscriber
	Inherits OthalaBusinessBase
	Implements ISubscriber


	Public Enum enmFields
		FirstName = 0
		LastName = 1
		SubscriptionLevel = 2
		IsDeleted = 3

	End Enum

#Region "Private Members"

	Private _FirstName As String
	Private _LastName As String
	Private WithEvents _Address As IAddress
	Private _AccountCreatedDate As Date
	Private _AccountClosedDate As Date
	Private _SubscriptionLevel As SubscriptionLevels
	Private _UserID As Integer
#End Region

#Region "Constructors"
	Public Sub New()
		MyBase.New()
		Initialize()
	End Sub

	Public Sub New(ByVal ds As DataSet)
		MyBase.New()
		Initialize()
		Me.LoadData(ds)
	End Sub

	Public Sub New(ByVal dr As DataRow)
		MyBase.New()
		Initialize()
		Me.LoadData(dr)
	End Sub
#End Region

#Region "Initialization"
	Private Sub Initialize()

		_FirstName = ""
		_LastName = ""
		_Address = New Address(_UserID)
		_Address.DoNotDelete = True
		_AccountCreatedDate = Date.MinValue
		_AccountClosedDate = Date.MinValue
		_SubscriptionLevel = New SubscriptionLevels()
		Me._children.Add(_Address)

		Me._brokenRules.ClearRules()
		Me._createSpName = "Subscriber_Create"
		Me._deleteSpName = "Subscriber_Delete"
		Me._loadSpName = "Subscriber_Get"
		Me._updateSpName = "Subscriber_Update"
		Me._validateSpName = ""


		Me._brokenRules.AddRule("LastName", "Last Name", Validation.ValidationRuleType.IsRequired)


		Me._brokenRules.AddRule("SubscriptionLevel", "SubscriptionLevel", Validation.ValidationRuleType.IsRequired)





		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()

		_brokenRules.CheckRules("LastName", _LastName)

		_brokenRules.CheckRules("SubscriptionLevel", _SubscriptionLevel)



	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property SubscriberID() As Integer Implements Interfaces.ISubscriber.SubscriberID
		Get
			Return _id
		End Get
	End Property

	Public Property FirstName() As String Implements Interfaces.ISubscriber.FirstName
		Get
			Return _FirstName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _FirstName <> value Then
					Dim oldValue As String = _FirstName
					If Not Me.BeforeEdit("FirstName", _FirstName, value) Then
						_FirstName = value
						Me._undoMgr.SetLastEdited(Me, Subscriber.enmFields.FirstName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("FirstName", oldValue, _FirstName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property LastName() As String Implements Interfaces.ISubscriber.LastName
		Get
			Return _LastName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _LastName <> value Then
					Dim oldValue As String = _LastName
					If Not Me.BeforeEdit("LastName", _LastName, value) Then
						_LastName = value
						Me._undoMgr.SetLastEdited(Me, Subscriber.enmFields.LastName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("LastName", oldValue, _LastName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public ReadOnly Property Address() As IAddress Implements Interfaces.ISubscriber.Address
		Get
			Return _Address
		End Get
	End Property

	Public ReadOnly Property AccountCreatedDate() As Date Implements Interfaces.ISubscriber.AccountCreatedDate
		Get
			Return _AccountCreatedDate
		End Get
	End Property

	Public ReadOnly Property AccountClosedDate() As Date Implements Interfaces.ISubscriber.AccountClosedDate
		Get
			Return _AccountClosedDate
		End Get
	End Property

	Public Property SubscriptionLevel() As SubscriptionLevels Implements Interfaces.ISubscriber.SubscriptionLevel
		Get
			Return _SubscriptionLevel
		End Get
		Set(ByVal value As SubscriptionLevels)
			If Not Me._isDeleted Then
				If _SubscriptionLevel <> value Then
					Dim oldValue As String = _SubscriptionLevel
					If Not Me.BeforeEdit("SubscriptionLevel", _SubscriptionLevel, value) Then
						_SubscriptionLevel = value
						Me._undoMgr.SetLastEdited(Me, Subscriber.enmFields.SubscriptionLevel, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("SubscriptionLevel", oldValue, _SubscriptionLevel)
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
			lstParams.Add(New Othala.Common.OthalaDataParameter("@FirstName", _FirstName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@LastName", _LastName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@SubscriptionLevelID", _SubscriptionLevel))

			If Me._Address.Id > 0 Then lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressID", _Address.Id))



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
			_id = CType(dr.Item("SubscriberId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("SubscriberID")) Then _id = CType(dr.Item("SubscriberID"), Integer)

		If Not IsDBNull(dr.Item("FirstName")) Then _FirstName = dr.Item("FirstName").ToString

		If Not IsDBNull(dr.Item("LastName")) Then _LastName = dr.Item("LastName").ToString

		Me._Address.LoadData(dr)


		If Not IsDBNull(dr.Item("AccountCreatedDate")) Then _AccountCreatedDate = CType(dr.Item("AccountCreatedDate"), Date)

		If Not IsDBNull(dr.Item("AccountClosedDate")) Then _AccountClosedDate = CType(dr.Item("AccountClosedDate"), Date)

		If Not IsDBNull(dr.Item("SubscriptionLevelID")) Then _SubscriptionLevel = CType(dr.Item("SubscriptionLevelID"), SubscriptionLevels)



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

			'loop thru children again
			For Each obj As IOthalaBusinessBase In Me._children
				If obj.Uid = LastChangeUID Then
					obj.Undo()
				End If
			Next
		End If


		If ur IsNot Nothing AndAlso Me.Uid = LastChangeUID Then
			Me._undoMgr.StartUndo()
			Select Case ur.ChangedField

				Case Is = enmFields.FirstName
					Me.FirstName = ur.OldValue

				Case Is = enmFields.LastName
					Me.LastName = ur.OldValue




				Case Is = Subscriber.enmFields.IsDeleted
					Me._isDeleted = ur.OldValue
			End Select
			ValidateMe()
			Me._undoMgr.FinishUndo()
		End If

	End Sub
#End Region
End Class
