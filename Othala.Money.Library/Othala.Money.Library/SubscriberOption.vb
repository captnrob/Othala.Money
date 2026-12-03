

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class SubscriberOption
	Inherits OthalaBusinessBase
	Implements ISubscriberOption


	Public Enum Fields
		OptionName = 0
		OptionSetting = 1
		IsDeleted = 2

	End Enum
#Region "Private Members"

	Private ReadOnly _userId As Integer
	Private _optionName As String
	Private _optionSetting As Integer

#End Region

#Region "Constructors"
	Public Sub New(iUserId As Integer)
		MyBase.New()
		_userId = iUserId
		Initialize()
	End Sub

	Public Sub New(ByVal ds As DataSet, iUserId As Integer)
		MyBase.New()
		_userId = iUserId
		Initialize()
		Me.LoadData(ds)
	End Sub

	Public Sub New(ByVal dr As DataRow, iUserId As Integer)
		MyBase.New()
		_userId = iUserId
		Initialize()
		Me.LoadData(dr)
	End Sub
#End Region

#Region "Initialization"
	Private Sub Initialize()


		_optionName = ""
		_optionSetting = 0


		Me._brokenRules.ClearRules()
		Me._createSpName = "SubscriberOption_Create"
		Me._deleteSpName = "SubscriberOption_Delete"
		Me._loadSpName = "SubscriberOption_Get"
		Me._updateSpName = "SubscriberOption_Update"
		Me._validateSpName = ""

		Me._brokenRules.AddRule("OptionName", "Option", Validation.ValidationRuleType.IsRequired)


		Me._brokenRules.AddRule("OptionSetting", "Setting", Validation.ValidationRuleType.IsRequired)





		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()
		_brokenRules.CheckRules("OptionName", _optionName)

		_brokenRules.CheckRules("OptionSetting", _optionSetting)



	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property SubscriberOptionID() As Integer Implements Interfaces.ISubscriberOption.SubscriberOptionID
		Get
			Return _id
		End Get
	End Property



	Public Property OptionName() As String Implements Interfaces.ISubscriberOption.OptionName
		Get
			Return _optionName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _optionName <> value Then
					Dim oldValue As String = _optionName
					If Not Me.BeforeEdit("OptionName", _optionName, value) Then
						_optionName = value
						Me._undoMgr.SetLastEdited(Me, SubscriberOption.Fields.OptionName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("OptionName", oldValue, _optionName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property OptionSetting() As Integer Implements Interfaces.ISubscriberOption.OptionSetting
		Get
			Return _optionSetting
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _optionSetting <> value Then
					Dim oldValue As Integer = _optionSetting
					If Not Me.BeforeEdit("OptionSetting", _optionSetting, value) Then
						_optionSetting = value
						Me._undoMgr.SetLastEdited(Me, SubscriberOption.Fields.OptionSetting, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("OptionSetting", oldValue, _optionSetting)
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
			lstParams.Add(New Othala.Common.OthalaDataParameter("@OptionName", _optionName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@OptionSetting", _optionSetting))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _userId))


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
			_id = CType(dr.Item("SubscriberOptionId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("SubscriberOptionID")) Then _id = CType(dr.Item("SubscriberOptionID"), Integer)


		If Not IsDBNull(dr.Item("OptionName")) Then _optionName = dr.Item("OptionName").ToString

		If Not IsDBNull(dr.Item("OptionSetting")) Then _optionSetting = CType(dr.Item("OptionSetting"), Integer)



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
		If Me._undoMgr.HasUndoItems Then
			Dim ur As UndoRecord = Me._undoMgr.GetLastChange()

			If ur IsNot Nothing AndAlso Me.Uid = ur.ChangedObjectUid Then
				_undoMgr.StartUndo()
				Select Case ur.ChangedField

					Case Is = Fields.OptionName
						Me.OptionName = ur.OldValue

					Case Is = Fields.OptionSetting
						Me.OptionSetting = ur.OldValue



					Case Is = SubscriberOption.Fields.IsDeleted
						Me._isDeleted = ur.OldValue
				End Select
				ValidateMe()
				Me._undoMgr.FinishUndo()
			End If
		End If
	End Sub
#End Region
End Class
