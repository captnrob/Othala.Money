Imports System.Web.Optimization
Imports Othala.Common

Public Class Global_asax
	Inherits HttpApplication

	Sub Application_Start(sender As Object, e As EventArgs)
		' Fires when the application is started
		RouteConfig.RegisterRoutes(RouteTable.Routes)
		BundleConfig.RegisterBundles(BundleTable.Bundles)
	End Sub

	''' <summary>HTTPS only: redirect plain-HTTP page requests, and send HSTS on HTTPS (except to localhost).</summary>
	Sub Application_BeginRequest(sender As Object, e As EventArgs)
		If Not Request.IsSecureConnection Then
			If Request.HttpMethod = "GET" OrElse Request.HttpMethod = "HEAD" Then
				' Https:Port is only needed when HTTPS isn't on 443 (e.g. IIS Express in development).
				Dim httpsPort As String = ConfigurationManager.AppSettings("Https:Port")
				Dim target As New UriBuilder(Request.Url) With {
					.Scheme = Uri.UriSchemeHttps,
					.Port = If(String.IsNullOrEmpty(httpsPort), -1, Integer.Parse(httpsPort))}
				Response.Redirect(target.Uri.AbsoluteUri, endResponse:=False)
			Else
				Response.StatusCode = 403
				Response.SubStatusCode = 4   '403.4 = SSL required; never accept a form post over plain HTTP
			End If
			CompleteRequest()
		ElseIf Not Request.IsLocal Then
			Response.AppendHeader("Strict-Transport-Security", "max-age=31536000")
		End If
	End Sub

	''' <summary>
	''' Turns the two expected failures into proper responses: access to another subscriber's data
	''' (UnauthorizedAccessException) becomes a 403 page, and an expired data-access token
	''' (SessionException) signs the user out. Anything else is logged and left to customErrors.
	''' </summary>
	Sub Application_Error(sender As Object, e As EventArgs)
		Dim ex As Exception = Server.GetLastError()
		If ex Is Nothing Then Return

		If FindInChain(Of UnauthorizedAccessException)(ex) IsNot Nothing Then
			System.Diagnostics.Trace.TraceWarning("Access denied: {0} {1} user={2}", Request.HttpMethod, Request.RawUrl, Context.User?.Identity?.Name)
			Server.ClearError()
			Response.Clear()
			Server.Execute("~/Error.aspx?code=403")
			CompleteRequest()
		ElseIf FindInChain(Of SessionException)(ex) IsNot Nothing Then
			Server.ClearError()
			WebAuthentication.SignOut(Context)
			Response.Redirect("~/SessionIsExpired", endResponse:=False)
			CompleteRequest()
		Else
			System.Diagnostics.Trace.TraceError("Unhandled error on {0} {1}: {2}", Request.HttpMethod, Request.RawUrl, ex)
		End If
	End Sub

	Private Shared Function FindInChain(Of T As Exception)(ex As Exception) As T
		While ex IsNot Nothing
			Dim match As T = TryCast(ex, T)
			If match IsNot Nothing Then Return match
			ex = ex.InnerException
		End While
		Return Nothing
	End Function
End Class
