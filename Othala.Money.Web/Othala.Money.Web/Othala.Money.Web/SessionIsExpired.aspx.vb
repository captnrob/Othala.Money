Public Class SessionIsExpired

	Inherits Page

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
		WebAuthentication.SignOut(Context)
	End Sub

End Class
