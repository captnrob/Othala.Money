<%@ Page Title="Sesion Expired" Language="VB" MasterPageFile="~/home.Master" AutoEventWireup="true" CodeBehind="SessionIsExpired.aspx.vb" Inherits="Othala.Money.Web.SessionIsExpired	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="HomeContent" runat="server">

	<div class="container with-padding">
		<div class="row">
			<div class="col-xs-12 col-md-4 col-md-offset-4">
				<div class="panel panel-default">
					<div class="panel-heading">
						<h2 class="panel-title">Session Expired</h2>
					</div>

					<div class="panel-body">

					<p>

						Your session has expired. Please return <a href="Default.aspx">Home</a> or <a href="Login.aspx">Login</a> again.
					</p>
					
					</div>
				</div>
			</div>
		</div>

	</div>

</asp:Content>
