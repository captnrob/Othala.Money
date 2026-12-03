Public Class SiteMaster
	Inherits MasterPage

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
		Dim user = WebAuthentication.GetSignedInUser(Context)
		LoginName1.Text = If(user Is Nothing, String.Empty, "Welcome " & user.UserFirstName)
	End Sub
End Class
