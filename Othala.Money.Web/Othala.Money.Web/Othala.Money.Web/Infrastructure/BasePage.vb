Imports Othala.Money.Interfaces

''' <summary>
''' Base class for every page that requires a signed-in user. Anonymous visitors are sent to the login
''' page (and returned afterwards); a stale sign-in goes to the session-expired page.
''' </summary>
Public Class BasePage
	Inherits Page

	''' <summary>The signed-in user; never Nothing once OnInit has run.</summary>
	Protected AuthUser As IReadOnlyUser = Nothing

	Protected Overrides Sub OnInit(e As EventArgs)
		AuthUser = WebAuthentication.GetSignedInUser(Context)

		If AuthUser Is Nothing Then
			If WebAuthentication.HasStaleTicket(Context) Then
				WebAuthentication.SignOut(Context)
				Response.Redirect("~/SessionIsExpired", endResponse:=True)
			Else
				Response.Redirect(FormsAuthentication.LoginUrl & "?ReturnUrl=" & HttpUtility.UrlEncode(Request.RawUrl), endResponse:=True)
			End If
		End If

		' Anti-CSRF: view state (and with it every postback) is only accepted from this user's session.
		ViewStateUserKey = Session.SessionID

		MyBase.OnInit(e)
	End Sub

End Class
