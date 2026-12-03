Imports Othala.Money.Interfaces

''' <summary>
''' Row-level authorization applied by ObjectFactory to every load (the data-portal step in CSLA terms).
''' Any returned row that carries a SubscriberID must belong to the caller's subscriber; otherwise the
''' load is refused before the data reaches a business object.
''' </summary>
''' <remarks>
''' Tables without a SubscriberID column (e.g. Address, UserSecurityQuestion, UserAccountOption) are not
''' covered here and need their stored procedures scoped to the user instead.
''' </remarks>
Public NotInheritable Class DataAuthorization

	Private Const OwnerColumn As String = "SubscriberID"

	Private Sub New()
	End Sub

	''' <summary>Throws UnauthorizedAccessException if <paramref name="ds"/> holds another subscriber's rows.</summary>
	Public Shared Sub EnsureSubscriberOwnsData(ds As DataSet, token As IUserToken)
		If token Is Nothing Then Throw New UnauthorizedAccessException("No user token was supplied.")
		If token.IsAdmin OrElse ds Is Nothing Then Return

		For Each table As DataTable In ds.Tables
			If Not table.Columns.Contains(OwnerColumn) Then Continue For

			For Each row As DataRow In table.Rows
				If IsDBNull(row(OwnerColumn)) Then Continue For   'shared/system rows with no owner

				' Fail closed: a token with no known subscriber may not read subscriber-owned rows.
				If token.SubscriberID <= 0 OrElse Convert.ToInt32(row(OwnerColumn)) <> token.SubscriberID Then
					Throw New UnauthorizedAccessException("You do not have access to the requested data.")
				End If
			Next
		Next
	End Sub

End Class
