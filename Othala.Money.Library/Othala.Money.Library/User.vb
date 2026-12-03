

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class User
	Inherits OthalaBusinessBase
	Implements IUser



	Public Enum enmFields
		UserAccountName = 0
		UserFirstName = 1
		UserLastName = 2
		UserLoginName = 3
		UserAccountStatusID = 4
		UserRoleID = 5
		UserEmailAddress = 6
		SubscriberID = 7
		IsDeleted = 8

	End Enum
#Region "Private Members"

	Private _UserAccountName As String
	Private _UserFirstName As String
	Private _UserLastName As String
	Private _AccountCreated As Date
	Private _UserLoginName As String
	Private _UserPassword As String
	Private _UserAccountStatusID As UserAccountStatus
	Private _LastLoginDate As Date
	Private _UserRoleID As UserRoles
	Private _UserEmailAddress As String
	Private _SubscriberID As Integer
	Private _MustChangePassword As Boolean
	Private _UserToken As IUserToken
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

		_UserAccountName = ""
		_UserFirstName = ""
		_UserLastName = ""
		_AccountCreated = Date.MinValue
		_UserLoginName = ""
		_UserPassword = ""
		_UserAccountStatusID = UserAccountStatus.Active
		_LastLoginDate = Date.MinValue
		_UserRoleID = New UserRoles()
		_UserEmailAddress = ""
		_SubscriberID = 0
		_MustChangePassword = 0
		_UserToken = New UserToken()

		Me._brokenRules.ClearRules()
		Me._createSpName = "User_Create"
		Me._deleteSpName = "User_Delete"
		Me._loadSpName = "User_Get"
		Me._updateSpName = "User_Update"
		Me._validateSpName = ""

		Me._brokenRules.AddRule("UserAccountName", "User Account Name", Validation.ValidationRuleType.IsRequired)




		Me._brokenRules.AddRule("UserLoginName", "User Name", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("UserLoginName", "User Name", Validation.ValidationRuleType.StringMustBeLongerThanX, 6)


		Me._brokenRules.AddRule("UserPassword", "Password", Validation.ValidationRuleType.IsRequired)

		Me._brokenRules.AddRule("UserPassword", "Password", Validation.ValidationRuleType.PasswordMustBeValid)




		Me._brokenRules.AddRule("UserEmailAddress", "Email Address", Validation.ValidationRuleType.MustbeValidEmail)

		Me._brokenRules.AddRule("UserEmailAddress", "Email Address", Validation.ValidationRuleType.IsRequired)


		Me._brokenRules.AddRule("SubscriberID", "Subscriber ID", Validation.ValidationRuleType.IsRequired)





		ValidateMe()
	End Sub
#End Region

#Region "Validation"
	Private Sub ValidateMe()
		_brokenRules.CheckRules("UserAccountName", _UserAccountName)



		_brokenRules.CheckRules("UserLoginName", _UserLoginName)

		' _UserPassword holds a hash, so only presence can be checked here; the plaintext is checked in ChangePassword.
		_brokenRules.CheckRules("UserPassword", _UserPassword)
		


		_brokenRules.CheckRules("UserEmailAddress", _UserEmailAddress)

		_brokenRules.CheckRules("SubscriberID", _SubscriberID)



	End Sub
#End Region

#Region "Property Declarations"
	Public ReadOnly Property UserAccountID() As Integer Implements Interfaces.IUser.UserAccountID
		Get
			Return _id
		End Get
	End Property

	Public Property UserAccountName() As String Implements Interfaces.IUser.UserAccountName
		Get
			Return _UserAccountName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _UserAccountName <> value Then
					Dim oldValue As String = _UserAccountName
					If Not Me.BeforeEdit("UserAccountName", _UserAccountName, value) Then
						_UserAccountName = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserAccountName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserAccountName", oldValue, _UserAccountName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property UserFirstName() As String Implements Interfaces.IUser.UserFirstName
		Get
			Return _UserFirstName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _UserFirstName <> value Then
					Dim oldValue As String = _UserFirstName
					If Not Me.BeforeEdit("UserFirstName", _UserFirstName, value) Then
						_UserFirstName = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserFirstName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserFirstName", oldValue, _UserFirstName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property UserLastName() As String Implements Interfaces.IUser.UserLastName
		Get
			Return _UserLastName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _UserLastName <> value Then
					Dim oldValue As String = _UserLastName
					If Not Me.BeforeEdit("UserLastName", _UserLastName, value) Then
						_UserLastName = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserLastName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserLastName", oldValue, _UserLastName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public ReadOnly Property AccountCreated() As Date Implements Interfaces.IUser.AccountCreated
		Get
			Return _AccountCreated
		End Get
	End Property

	Public ReadOnly Property UserToken() As IUserToken Implements Interfaces.IUser.UserToken
		Get
			Return _UserToken
		End Get
	End Property

	Public Property UserLoginName() As String Implements Interfaces.IUser.UserLoginName
		Get
			Return _UserLoginName
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _UserLoginName <> value Then
					Dim oldValue As String = _UserLoginName
					If Not Me.BeforeEdit("UserLoginName", _UserLoginName, value) Then
						_UserLoginName = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserLoginName, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserLoginName", oldValue, _UserLoginName)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property



	Public Property UserAccountStatusID() As UserAccountStatus Implements Interfaces.IUser.UserAccountStatusID
		Get
			Return _UserAccountStatusID
		End Get
		Set(ByVal value As UserAccountStatus)
			If Not Me._isDeleted Then
				If _UserAccountStatusID <> value Then
					Dim oldValue As String = _UserAccountStatusID
					If Not Me.BeforeEdit("UserAccountStatusID", _UserAccountStatusID, value) Then
						_UserAccountStatusID = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserAccountStatusID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserAccountStatusID", oldValue, _UserAccountStatusID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public ReadOnly Property LastLoginDate() As Date Implements Interfaces.IUser.LastLoginDate
		Get
			Return _LastLoginDate
		End Get
	End Property

	Public Property UserRoleID() As UserRoles Implements Interfaces.IUser.UserRoleID
		Get
			Return _UserRoleID
		End Get
		Set(ByVal value As UserRoles)
			If Not Me._isDeleted Then
				If _UserRoleID <> value Then
					Dim oldValue As String = _UserRoleID
					If Not Me.BeforeEdit("UserRoleID", _UserRoleID, value) Then
						_UserRoleID = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserRoleID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserRoleID", oldValue, _UserRoleID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property UserEmailAddress() As String Implements Interfaces.IUser.UserEmailAddress
		Get
			Return _UserEmailAddress
		End Get
		Set(ByVal value As String)
			If Not Me._isDeleted Then
				If _UserEmailAddress <> value Then
					Dim oldValue As String = _UserEmailAddress
					If Not Me.BeforeEdit("UserEmailAddress", _UserEmailAddress, value) Then
						_UserEmailAddress = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.UserEmailAddress, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("UserEmailAddress", oldValue, _UserEmailAddress)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public Property SubscriberID() As Integer Implements Interfaces.IUser.SubscriberID
		Get
			Return _SubscriberID
		End Get
		Set(ByVal value As Integer)
			If Not Me._isDeleted Then
				If _SubscriberID <> value Then
					Dim oldValue As String = _SubscriberID
					If Not Me.BeforeEdit("SubscriberID", _SubscriberID, value) Then
						_SubscriberID = value
						Me._undoMgr.SetLastEdited(Me, User.enmFields.SubscriberID, oldValue)
						ValidateMe()
						_isDirty = (oldValue <> value)
						Me.AfterEdit("SubscriberID", oldValue, _SubscriberID)
					End If
				End If
			Else
				Throw New Exception("Cannot edit deleted object.")
			End If
		End Set


	End Property

	Public ReadOnly Property MustChangePassword() As Boolean Implements Interfaces.IUser.MustChangePassword
		Get
			Return _MustChangePassword
		End Get
	End Property




	Public Overrides ReadOnly Property SaveParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
		Get

			Dim lstParams As New List(Of IOthalaDataParameter)
			If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserAccountName", _UserAccountName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserFirstName", _UserFirstName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserLastName", _UserLastName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserLoginName", _UserLoginName))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserPassword", _UserPassword))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserAccountStatusID", _UserAccountStatusID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserRoleID", _UserRoleID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@UserEmailAddress", _UserEmailAddress))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@SubscriberID", _SubscriberID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@MustChangePassword", _MustChangePassword))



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
			_id = CType(dr.Item("UserAccountId"), Integer)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("UserAccountID")) Then _id = CType(dr.Item("UserAccountID"), Integer)

		If Not IsDBNull(dr.Item("UserAccountName")) Then _UserAccountName = dr.Item("UserAccountName").ToString

		If Not IsDBNull(dr.Item("UserFirstName")) Then _UserFirstName = dr.Item("UserFirstName").ToString

		If Not IsDBNull(dr.Item("UserLastName")) Then _UserLastName = dr.Item("UserLastName").ToString

		If Not IsDBNull(dr.Item("AccountCreated")) Then _AccountCreated = CType(dr.Item("AccountCreated"), Date)

		If Not IsDBNull(dr.Item("UserLoginName")) Then _UserLoginName = dr.Item("UserLoginName").ToString

		If Not IsDBNull(dr.Item("UserPassword")) Then _UserPassword = dr.Item("UserPassword").ToString

		If Not IsDBNull(dr.Item("UserAccountStatusID")) Then _UserAccountStatusID = CType(dr.Item("UserAccountStatusID"), UserAccountStatus)

		If Not IsDBNull(dr.Item("LastLoginDate")) Then _LastLoginDate = CType(dr.Item("LastLoginDate"), Date)

		If Not IsDBNull(dr.Item("UserRoleID")) Then _UserRoleID = CType(dr.Item("UserRoleID"), UserRoles)

		If Not IsDBNull(dr.Item("UserEmailAddress")) Then _UserEmailAddress = dr.Item("UserEmailAddress").ToString

		If Not IsDBNull(dr.Item("SubscriberID")) Then _SubscriberID = CType(dr.Item("SubscriberID"), Integer)

		If Not IsDBNull(dr.Item("MustChangePassword")) Then _MustChangePassword = dr.Item("MustChangePassword")

		_UserToken.LoadData(dr)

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
				Me._undoMgr.StartUndo()
				Select Case ur.ChangedField

					Case Is = enmFields.UserAccountName
						Me.UserAccountName = ur.OldValue

					Case Is = enmFields.UserFirstName
						Me.UserFirstName = ur.OldValue

					Case Is = enmFields.UserLastName
						Me.UserLastName = ur.OldValue

					Case Is = enmFields.UserLoginName
						Me.UserLoginName = ur.OldValue


					Case Is = enmFields.UserEmailAddress
						Me.UserEmailAddress = ur.OldValue

					Case Is = enmFields.SubscriberID
						Me.SubscriberID = ur.OldValue



					Case Is = User.enmFields.IsDeleted
						Me._isDeleted = ur.OldValue
				End Select
				ValidateMe()
				Me._undoMgr.FinishUndo()
			End If
		End If
	End Sub
	Public Sub ChangePassword(NewPassword As String) Implements Interfaces.IUser.ChangePassword
		' Rules that need the plaintext must run here; only the salted hash is kept.
		_brokenRules.CheckRules("UserPassword", NewPassword)
		If String.IsNullOrEmpty(NewPassword) Then
			_UserPassword = ""
		Else
			_UserPassword = Othala.Common.PasswordHasher.Hash(NewPassword)
		End If
		_isDirty = True
		_MustChangePassword = False
		ValidateMe()
	End Sub
#End Region

End Class
