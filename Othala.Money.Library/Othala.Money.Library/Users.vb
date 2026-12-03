

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class Users
	Inherits Core.Library.OthalaBusinessListBase
	Implements IUsers


	Private _SubscriberID As Integer

	Public Sub New()
		MyBase.New()
		_loadSpName = "Users_Get"
	End Sub

	Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each r As DataRow In ds.Tables(0).Rows
				AddItem(New User(r))
			Next
		End If
	End Sub

	Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
		Dim lr As User
		Dim iRecordCount As Integer = 0
		While dr.Read
			If Me._id = 0 Then Me._id = dr.Item("UserID")
			lr = Me.FindById(dr.Item("UserID"))
			If lr IsNot Nothing Then
				lr.DataSaved(dr.Item("UserID"))
			End If
			iRecordCount += 1
		End While
		Me._isDirty = False
		Me._isNew = False
		If iRecordCount = 0 Then
			Throw New Exception("Error in Users_DataSaved: No data returned")
		End If
	End Sub

	Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
		Dim acct As User
		If ds.Tables.Count >= 1 AndAlso ds.Tables(0).Rows.Count > 0 Then

			For Each dr As DataRow In ds.Tables(0).Rows
				acct = New User()
				acct.LoadData(dr)
				Me.AddItem(acct)
			Next
			'Else
			'    Throw New Exception("Error in Users_LoadData: No data to load.")
		End If
	End Sub

	Public ReadOnly Property SubscriberID As Object Implements Interfaces.IUsers.SubscriberID
		Get
			Return _SubscriberID
		End Get

	End Property

	Public Sub SetSubscriberID(iSubscriberID As Integer) Implements Othala.Money.Interfaces.IUsers.SetSubscriberID
		_SubscriberID = iSubscriberID
	End Sub

	Public Function FindByUserName(userName As String) As IUser Implements IUsers.FindByUserName
		Dim objUser As IUser = Nothing

		For Each u As IUser In _businessList

			If u.UserLoginName.ToLower = userName.ToLower Then
				objUser = u
			End If

		Next
		Return objUser
	End Function
	Public Function FindByEmailAddress(emailAddress As String) As IUser Implements IUsers.FindByEmailAddress
		Dim objUser As IUser = Nothing

		For Each u As IUser In _businessList

			If u.UserEmailAddress.ToLower = emailAddress.ToLower Then
				objUser = u
			End If

		Next
		Return objUser
	End Function

	Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
		Get
			Dim lstParams As New List(Of IOthalaDataParameter)

			lstParams.Add(New Othala.Common.OthalaDataParameter("@SubscriberID", _SubscriberID))



			Return lstParams
		End Get
	End Property

End Class
