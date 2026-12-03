''' <summary>Friendly error page for 403, 404 and unexpected errors (see Global.asax and customErrors).</summary>
Public Class ErrorPage
	Inherits Page

	Protected Property Heading As String
	Protected Property Message As String

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
		Dim code As Integer
		If Not Integer.TryParse(Request.QueryString("code"), code) Then code = 500

		Select Case code
			Case 403
				Heading = "Access denied"
				Message = "You don't have access to that page or record."
			Case 404
				Heading = "Page not found"
				Message = "The page you asked for doesn't exist or has moved."
			Case Else
				code = 500
				Heading = "Something went wrong"
				Message = "An unexpected error occurred. It has been logged; please try again in a few minutes."
		End Select

		Response.StatusCode = code
		Response.TrySkipIisCustomErrors = True   'keep this page instead of IIS's own error page
	End Sub

End Class
