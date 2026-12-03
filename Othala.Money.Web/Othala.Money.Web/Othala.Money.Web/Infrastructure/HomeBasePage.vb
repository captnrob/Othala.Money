Imports Othala.Money.Interfaces

''' <summary>
''' Base class for public pages on home.Master. Signed-in visitors see their name and menu instead of
''' the Login / Sign Up buttons.
''' </summary>
Public MustInherit Class HomeBasePage
	Inherits Page

	''' <summary>The signed-in user, or Nothing for anonymous visitors.</summary>
	Protected AuthUser As IReadOnlyUser = Nothing

	Protected Overrides Sub OnInitComplete(e As EventArgs)
		MyBase.OnInitComplete(e)

		AuthUser = WebAuthentication.GetSignedInUser(Context)
		Dim signedIn As Boolean = (AuthUser IsNot Nothing)

		SetVisible("LoginNavButton", Not signedIn)
		SetVisible("SignUpNavButton", Not signedIn)
		SetVisible("userNavControl", signedIn)

		Dim nameLabel As Label = TryCast(Master?.FindControl("LoginName1"), Label)
		If signedIn AndAlso nameLabel IsNot Nothing Then nameLabel.Text = "Welcome " & AuthUser.UserFirstName
	End Sub

	Private Sub SetVisible(controlId As String, visible As Boolean)
		Dim ctrl As Control = Master?.FindControl(controlId)
		If ctrl IsNot Nothing Then ctrl.Visible = visible
	End Sub

End Class
