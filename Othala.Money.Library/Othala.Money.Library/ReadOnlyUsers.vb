

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyUsers
	Inherits OthalaReadOnlyBusinessListBase
	Implements IReadOnlyUsers


	Private _SubscriberID As Integer

	Public Sub New()
		MyBase.New()
		Me._loadSpName = "Users_Get"
	End Sub





	Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows

				Me._readOnlylist.Add(New ReadOnlyUser(dr))
			Next
		End If
	End Sub


	Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
		Return CType(x, Othala.Money.Interfaces.IReadOnlyUser).UserAccountID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyUser).UserAccountID)
	End Function

	Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
		Return CType(y, Othala.Money.Interfaces.IReadOnlyUser).UserAccountID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyUser).UserAccountID)
	End Function



	Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
		Get
			Return CType(MyBase.Item(index), IReadOnlyUser)
		End Get
	End Property

	Public ReadOnly Property SubscriberID As Object Implements Interfaces.IReadOnlyUsers.SubscriberID
		Get
			Return _SubscriberID
		End Get
	End Property

	Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
		Get
			Dim lstParams As New List(Of IOthalaDataParameter)

			lstParams.Add(New Othala.Common.OthalaDataParameter("@SubscriberID", _SubscriberID))



			Return lstParams
		End Get
	End Property
	Public Sub SetSubscriberID(iSubscriberID As Integer) Implements Othala.Money.Interfaces.IReadOnlyUsers.SetSubscriberID
		_SubscriberID = iSubscriberID
	End Sub

	Public Function FindByUserName(userName As String) As IReadOnlyUser Implements IReadOnlyUsers.FindByUserName

		Dim objUser As IReadOnlyUser = Nothing

		For Each u As IReadOnlyUser In _readOnlylist
			If u.UserLoginName.ToLower = userName.ToLower Then
				objUser = u
			End If

		Next
		Return objUser


	End Function

	Public Function FindByEmailAddress(emailAddress As String) As IReadOnlyUser Implements IReadOnlyUsers.FindByEmailAddress
		Dim objUser As IReadOnlyUser = Nothing

		For Each u As IReadOnlyUser In _readOnlylist
			If u.UserEmailAddress.ToLower = emailAddress.ToLower Then
				objUser = u
			End If

		Next
		Return objUser
	End Function
End Class
