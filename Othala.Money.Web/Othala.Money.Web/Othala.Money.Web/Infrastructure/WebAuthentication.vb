Imports System.Globalization
Imports System.Web.Security
Imports Othala.Money.Interfaces

''' <summary>
''' Sign-in state for the web app. A user is signed in only when BOTH hold:
'''  - a valid forms-authentication ticket (encrypted, HttpOnly, Secure cookie), and
'''  - the matching IReadOnlyUser (with its data-access token) in session.
''' Requiring both means a stolen or fixated session id alone is useless, and an auth cookie that has
''' outlived its session (timeout, app restart) is treated as an expired session.
''' </summary>
Public NotInheritable Class WebAuthentication

	Private Const SessionKey As String = "AuthUser"
	Private Const SessionCookieName As String = "ASP.NET_SessionId"

	Private Sub New()
	End Sub

	''' <summary>Starts a signed-in session for a user that ObjectFactory.AuthenticateUser has verified.</summary>
	Public Shared Sub SignIn(context As HttpContext, user As IReadOnlyUser)
		If user Is Nothing OrElse Not user.IsAuthenticated Then Throw New ArgumentException("User is not authenticated.", NameOf(user))
		context.Session.Clear()   'drop anything left from an earlier sign-in in this browser session
		context.Session(SessionKey) = user
		FormsAuthentication.SetAuthCookie(user.Id.ToString(CultureInfo.InvariantCulture), createPersistentCookie:=False)
	End Sub

	''' <summary>The signed-in user, or Nothing if the request isn't fully signed in (see class remarks).</summary>
	Public Shared Function GetSignedInUser(context As HttpContext) As IReadOnlyUser
		If context Is Nothing OrElse Not context.Request.IsAuthenticated OrElse context.Session Is Nothing Then Return Nothing

		Dim user As IReadOnlyUser = TryCast(context.Session(SessionKey), IReadOnlyUser)
		If user Is Nothing OrElse Not user.IsAuthenticated Then Return Nothing
		If user.Id.ToString(CultureInfo.InvariantCulture) <> context.User.Identity.Name Then Return Nothing   'session/ticket mismatch
		If user.UserToken Is Nothing OrElse user.UserToken.IsExpired Then Return Nothing
		Return user
	End Function

	''' <summary>True if the browser still presents an auth ticket but the session behind it is gone or invalid.</summary>
	Public Shared Function HasStaleTicket(context As HttpContext) As Boolean
		Return context.Request.IsAuthenticated AndAlso GetSignedInUser(context) Is Nothing
	End Function

	''' <summary>Ends the session and removes both the auth and session cookies.</summary>
	Public Shared Sub SignOut(context As HttpContext)
		FormsAuthentication.SignOut()
		If context.Session IsNot Nothing Then
			context.Session.Clear()
			context.Session.Abandon()
		End If
		context.Response.Cookies.Add(New HttpCookie(SessionCookieName, String.Empty) With {
			.Expires = Date.UtcNow.AddYears(-1), .HttpOnly = True, .Secure = context.Request.IsSecureConnection})
	End Sub

End Class
