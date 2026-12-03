<%@ Page Language="VB" AutoEventWireup="true" CodeBehind="Error.aspx.vb" Inherits="Othala.Money.Web.ErrorPage" EnableViewState="false" EnableSessionState="false" %>
<%-- Deliberately standalone (no master page, no session, no server controls) so it can't fail while
     reporting another failure. Used for 403 (access denied), 404 and unexpected errors. --%>
<!DOCTYPE html>
<html lang="en">
<head>
	<meta charset="utf-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<title><%: Heading %> - Othala Money</title>
	<link href="<%: ResolveUrl("~/Content/bootstrap.min.css") %>" rel="stylesheet" />
</head>
<body>
	<div class="container" style="padding-top: 60px;">
		<div class="row">
			<div class="col-xs-12 col-md-6 col-md-offset-3">
				<div class="panel panel-default">
					<div class="panel-heading">
						<h1 class="panel-title"><%: Heading %></h1>
					</div>
					<div class="panel-body">
						<p><%: Message %></p>
						<p><a href="<%: ResolveUrl("~/") %>">Return to the home page</a></p>
					</div>
				</div>
			</div>
		</div>
	</div>
</body>
</html>
