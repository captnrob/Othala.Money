

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class UserToken
	Inherits OthalaBusinessBase
	Implements IUserToken


#Region "Private Members"
	Private _TokenDate As Date
	Private _UserAccountID As Integer
	Private _ExpiresDate As Date
	Private _SessionTimeout As Integer
	Private _SubscriberID As Integer
	Private _IsAdmin As Boolean

#End Region

#Region "Constructors"
	Public Sub New()
		MyBase.New()
		Initialize()
	End Sub

	Public Sub New(isAdmin As Boolean)
		MyBase.New()
		Initialize()
		_SessionTimeout = 5
		_ExpiresDate = Date.Now.AddMinutes(5)
		_UserAccountID = 99
		_IsAdmin = isAdmin
	End Sub
#End Region

#Region "Initialization"
	Private Sub Initialize()
		_TokenDate = Date.Now
		_UserAccountID = 0
		_ExpiresDate = Date.Now.AddMinutes(20)
		_SessionTimeout = 20
		_SubscriberID = 0
		_IsAdmin = False

		Me._brokenRules.ClearRules()
		Me._createSpName = "UserToken_Create"
		Me._deleteSpName = "UserToken_Delete"
		Me._loadSpName = "UserToken_Get"
		Me._updateSpName = "UserToken_Update"
		Me._validateSpName = ""


	End Sub
#End Region


#Region "Property Declarations"
	Public ReadOnly Property UserTokenID() As Integer Implements Interfaces.IUserToken.UserTokenID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property TokenDate() As Date Implements Interfaces.IUserToken.TokenDate
		Get
			Return _TokenDate
		End Get
	End Property

	Public ReadOnly Property UserAccountID() As Integer Implements Interfaces.IUserToken.UserAccountID
		Get
			Return _UserAccountID
		End Get
	End Property

	Public ReadOnly Property ExpiresDate() As Date Implements Interfaces.IUserToken.ExpiresDate
		Get
			Return _ExpiresDate
		End Get
	End Property

	Public ReadOnly Property SessionTimeout() As Integer Implements Interfaces.IUserToken.SessionTimeout
		Get
			Return _SessionTimeout
		End Get
	End Property

	Public ReadOnly Property IsExpired() As Boolean Implements Interfaces.IUserToken.IsExpired
		Get
			If _ExpiresDate < Date.Now Then
				Return True
			Else
				Return False
			End If

		End Get
	End Property

	Public ReadOnly Property SubscriberID() As Integer Implements Interfaces.IUserToken.SubscriberID
		Get
			Return _SubscriberID
		End Get
	End Property

	Public ReadOnly Property IsAdmin() As Boolean Implements Interfaces.IUserToken.IsAdmin
		Get
			Return _IsAdmin
		End Get
	End Property




	Public Overrides ReadOnly Property SaveParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
		Get

			Dim lstParams As New List(Of IOthalaDataParameter)
			If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))

			If Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@UserAccountId", _UserAccountID))

			lstParams.Add(New Othala.Common.OthalaDataParameter("@TokenDate", _TokenDate))
			lstParams.Add(New Othala.Common.OthalaDataParameter("@ExpiresDate", _ExpiresDate))

			Return lstParams
		End Get
	End Property

	Public Overrides ReadOnly Property LoadParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
		Get

			Dim lstParams As New List(Of IOthalaDataParameter)
			lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))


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
			_id = CType(dr.Item("UserTokenId"), Integer)
			_ExpiresDate = CType(dr.Item("ExpiresDate"), Date)
			_isNew = False
		ElseIf Me.IsDeleted Then
			Me.Initialize()
		End If
		_isDirty = False
		AfterSave()
	End Sub

	Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
		If Not IsDBNull(dr.Item("TokenID")) Then _id = CType(dr.Item("TokenID"), Integer)
		If Not IsDBNull(dr.Item("TokenDate")) Then _TokenDate = CType(dr.Item("TokenDate"), Date)

		If Not IsDBNull(dr.Item("UserAccountID")) Then _UserAccountID = CType(dr.Item("UserAccountID"), Integer)

		If Not IsDBNull(dr.Item("ExpiresDate")) Then _ExpiresDate = CType(dr.Item("ExpiresDate"), Date)

		If Not IsDBNull(dr.Item("SessionTimeout")) Then _SessionTimeout = CType(dr.Item("SessionTimeout"), Integer)

		' Present in the login (User_Authenticate) result; UserToken_Get doesn't return it, so keep the existing value then.
		If dr.Table.Columns.Contains("SubscriberID") AndAlso Not IsDBNull(dr.Item("SubscriberID")) Then _SubscriberID = CType(dr.Item("SubscriberID"), Integer)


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

			Me._isDirty = False
			Me._isNew = False
		End If
	End Sub

	Public Overrides Sub Undo()

		'Not Implemented
	End Sub

	Public Sub Renew() Implements Interfaces.IUserToken.Renew
		_isDirty = True
		_ExpiresDate = Date.Now.AddMinutes(_SessionTimeout)

	End Sub
#End Region
End Class
