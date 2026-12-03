<%@ Page Title="Othala Money Login" Language="VB" MasterPageFile="~/home.Master" AutoEventWireup="true" CodeBehind="Login.aspx.vb" Inherits="Othala.Money.Web.Login	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="HomeContent" runat="server">

	<div class="container with-padding">
		<div class="row">
			<div class="col-xs-12 col-md-4 col-md-offset-4">
				<div class="panel panel-default">
					<div class="panel-heading">
						<h2 class="panel-title">Login</h2>
					</div>

					<div class="panel-body">

						<asp:UpdatePanel runat="server">
							<ContentTemplate>
								<div class="form-group">

									<asp:Label ID="result_msg" runat="server" CssClass="label" Text="" Visible="True"></asp:Label>

									<p>
										Please enter your login credentials.
									</p>


									<div class="form-group form-group-lg row">
										<div class="col-xs-12">
											<label class="control-label" for="MainContent_username_text">User Name/Email Address <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
											<asp:TextBox ID="username_text" runat="server" CssClass="form-control" ToolTip="Enter your user name or email address"></asp:TextBox>
											<asp:RequiredFieldValidator runat="server" CssClass="" ValidationGroup="Login" ControlToValidate="username_text" SetFocusOnError="true" Display="Dynamic" ErrorMessage="You must enter a username or email address"></asp:RequiredFieldValidator>
										</div>
									</div>

									<div class="form-group form-group-lg row">
										<div class="col-xs-12">
											<label class="control-label" for="MainContent_password_text">Password <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
											<asp:TextBox ID="password_text" runat="server" TextMode="Password" CssClass="form-control" ToolTip="Enter your password"></asp:TextBox>
											<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="form-control" ControlToValidate="password_text" SetFocusOnError="true" Display="Dynamic" ErrorMessage="You must enter a password" ValidationGroup="Login"></asp:RequiredFieldValidator>
										</div>
									</div>

									<div class="row">
										<div class="col-xs-12">
											<asp:Button ToolTip="Log in to the application" CssClass="btn-block btn btn-lg btn-primary" ID="btnLogin" runat="server" OnClick="btnLogin_Click" Text="Log In" UseSubmitBehavior="true" CausesValidation="true" ValidationGroup="Login" />
										</div>
									</div>
									<hr />
									<div class="row">
										<div class="col-xs-12">
											<small>Have you forgotten your login information? Click this link to recover your credentials. 
												<a href="recovery.aspx" title="Click here to recover your User Name/email address or password">Password/User Name Recovery</a>
											</small>
										</div>
									</div>
								</div>
							</ContentTemplate>

							<Triggers>
								<asp:PostBackTrigger ControlID="btnLogin" />
							</Triggers>
						</asp:UpdatePanel>

					</div>
				</div>
			</div>
		</div>

	</div>

</asp:Content>
