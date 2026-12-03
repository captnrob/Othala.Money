

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyUser
	Inherits OthalaReadOnlyBusinessBase
	Implements IReadOnlyUser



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
	Private _IsAuthenticated As Boolean
	Private _UserToken As IUserToken

	Public Sub New()
		MyBase.New()

		Me._loadSpName = "User_Get"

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
		_MustChangePassword = False
		_IsAuthenticated = False
		_UserToken = New UserToken()
	End Sub
	Public Sub New(ByVal dr As DataRow)
		MyBase.New()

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
		_MustChangePassword = False
		_IsAuthenticated = False
		_UserToken = New UserToken()


		Me._loadSpName = "User_Get"
		LoadData(dr)
	End Sub
	Public Sub New(ByVal ds As DataSet)
		MyBase.New()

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
		_MustChangePassword = False
		_IsAuthenticated = False
		_UserToken = New UserToken()

		Me._loadSpName = "User_Get"
		LoadData(ds)
	End Sub

	Public ReadOnly Property UserAccountID() As Integer Implements Interfaces.IReadOnlyUser.UserAccountID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property UserAccountName() As String Implements Interfaces.IReadOnlyUser.UserAccountName
		Get
			Return _UserAccountName
		End Get
	End Property

	Public ReadOnly Property UserFirstName() As String Implements Interfaces.IReadOnlyUser.UserFirstName
		Get
			Return _UserFirstName
		End Get
	End Property

	Public ReadOnly Property UserLastName() As String Implements Interfaces.IReadOnlyUser.UserLastName
		Get
			Return _UserLastName
		End Get
	End Property

	Public ReadOnly Property AccountCreated() As Date Implements Interfaces.IReadOnlyUser.AccountCreated
		Get
			Return _AccountCreated
		End Get
	End Property

	Public ReadOnly Property UserLoginName() As String Implements Interfaces.IReadOnlyUser.UserLoginName
		Get
			Return _UserLoginName
		End Get
	End Property


	Public ReadOnly Property UserAccountStatusID() As UserAccountStatus Implements Interfaces.IReadOnlyUser.UserAccountStatusID
		Get
			Return _UserAccountStatusID
		End Get
	End Property

	Public ReadOnly Property LastLoginDate() As Date Implements Interfaces.IReadOnlyUser.LastLoginDate
		Get
			Return _LastLoginDate
		End Get
	End Property

	Public ReadOnly Property UserRoleID() As UserRoles Implements Interfaces.IReadOnlyUser.UserRoleID
		Get
			Return _UserRoleID
		End Get
	End Property

	Public ReadOnly Property UserEmailAddress() As String Implements Interfaces.IReadOnlyUser.UserEmailAddress
		Get
			Return _UserEmailAddress
		End Get
	End Property

	Public ReadOnly Property SubscriberID() As Integer Implements Interfaces.IReadOnlyUser.SubscriberID
		Get
			Return _SubscriberID
		End Get
	End Property

	Public ReadOnly Property MustChangePassword() As Boolean Implements Interfaces.IReadOnlyUser.MustChangePassword
		Get
			Return _MustChangePassword
		End Get
	End Property

	Public ReadOnly Property IsAuthenticated() As Boolean Implements Interfaces.IReadOnlyUser.IsAuthenticated
		Get
			Return _IsAuthenticated
		End Get
	End Property

    Protected Property UserToken() As IUserToken Implements Interfaces.IReadOnlyUser.UserToken

        Get
            Return _UserToken
        End Get
        Set
            _UserToken = Value

        End Set

    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows
				If Not IsDBNull(dr.Item("UserAccountId")) Then
					If Me._id = 0 Then
						LoadData(dr)
					End If

				End If
			Next
		End If

	End Sub
	Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

		If Not IsDBNull(dr.Item("UserAccountID")) Then
			_id = CType(dr.Item("UserAccountID"), Integer)
		End If

		If Not IsDBNull(dr.Item("UserAccountName")) Then _UserAccountName = dr.Item("UserAccountName").ToString

		If Not IsDBNull(dr.Item("UserFirstName")) Then _UserFirstName = dr.Item("UserFirstName").ToString

		If Not IsDBNull(dr.Item("UserLastName")) Then _UserLastName = dr.Item("UserLastName").ToString

		If Not IsDBNull(dr.Item("AccountCreated")) Then _AccountCreated = CType(dr.Item("AccountCreated"), Date)

		If Not IsDBNull(dr.Item("UserLoginName")) Then _UserLoginName = dr.Item("UserLoginName").ToString

		' The password hash is deliberately not loaded into read-only users (it is never needed outside login).

		If Not IsDBNull(dr.Item("UserAccountStatusID")) Then _UserAccountStatusID = CType(dr.Item("UserAccountStatusID"), UserAccountStatus)

		If Not IsDBNull(dr.Item("LastLoginDate")) Then _LastLoginDate = CType(dr.Item("LastLoginDate"), Date)

		If Not IsDBNull(dr.Item("UserRoleID")) Then _UserRoleID = CType(dr.Item("UserRoleID"), UserRoles)

		If Not IsDBNull(dr.Item("UserEmailAddress")) Then _UserEmailAddress = dr.Item("UserEmailAddress").ToString

		If Not IsDBNull(dr.Item("SubscriberID")) Then _SubscriberID = CType(dr.Item("SubscriberID"), Integer)

		If Not IsDBNull(dr.Item("MustChangePassword")) Then _MustChangePassword = dr.Item("MustChangePassword")

		_UserToken.LoadData(dr)

	End Sub



	Public Sub MarkAuthenticated() Implements Interfaces.IReadOnlyUser.MarkAuthenticated
		_IsAuthenticated = (_id > 0)
	End Sub

End Class
