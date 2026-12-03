Imports Othala.Money.Interfaces
Imports Othala.Money.Server


Public Class Login

	Inherits Page

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
		If Not IsPostBack AndAlso WebAuthentication.GetSignedInUser(Context) IsNot Nothing Then
			Response.Redirect(FormsAuthentication.DefaultUrl, endResponse:=True)
		End If
	End Sub


	Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs)
		If Not Page.IsValid Then Return

		Try
			Dim user As IReadOnlyUser = ObjectFactory.AuthenticateUser(username_text.Text.Trim(), password_text.Text)

			If user.IsAuthenticated Then
				WebAuthentication.SignIn(Context, user)
				' GetRedirectUrl only honours a ReturnUrl within this site; otherwise it uses defaultUrl.
				Response.Redirect(FormsAuthentication.GetRedirectUrl(user.Id.ToString(), False), endResponse:=False)
				Context.ApplicationInstance.CompleteRequest()
			Else
				ShowErrorMessage(result_msg, "Login failed. Either your user name or password is incorrect.")
				password_text.Text = ""
				username_text.Focus()
			End If

		Catch ex As Exception
			System.Diagnostics.Trace.TraceError("Login error: {0}", ex)
			ShowErrorMessage(result_msg, "We couldn't sign you in right now. Please try again in a few minutes.")
		End Try

	End Sub

	Public Sub ShowErrorMessage(ctrl As Label, message As String)
		ctrl.Visible = True
		ctrl.CssClass = "label label-danger"
		ctrl.Text = message
	End Sub
	Public Sub ClearMessage(ctrl As Label)

		ctrl.Visible = False
		ctrl.CssClass = ""
		ctrl.Text = String.Empty
	End Sub

End Class
