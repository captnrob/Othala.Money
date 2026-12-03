<%@ Page Title="Othala Money Subscription Sign Up" Language="VB" MasterPageFile="~/Home.Master" AutoEventWireup="true" CodeBehind="SignUp.aspx.vb" Inherits="Othala.Money.Web.SignUp
	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="HomeContent" runat="server">

	<script type="text/javascript">
		function validateUserNameLength(oSrc, args) {
	   args.IsValid = (args.Value.length >= 7);
		}
		function validatePasswordLength(oSrc, args) {
			args.IsValid = (args.Value.length >= 8);
		}
	</script>

	<div class="row" style="padding-bottom:10px;">
		<h2><%: Title %>.</h2>
		<p>
			Sign up for your free two month subscription to Othala Money and start using it today!
		</p>

		<p>
			No credit card required at this time! If you don't like the application just stop using it and we will never charge you. 
			Toward the end of your first two months we will send you an invoice via PayPal for you to 
			continue your subscription for only $4.95 per month or get an entire year for only $49.95.
		</p>

	</div>

<div class="container with-padding">
		<div class="row">
			<div class="col-md-6 col-md-4 col-md-offset-2">
				<div class="panel panel-default">
					<div class="panel-heading">
						<h2 class="panel-title">Sign Up</h2>
					</div>

					<div class="panel-body">

						<asp:UpdatePanel runat="server">
							<ContentTemplate>
								<div class="form-group">

									<asp:Label ID="result_msg" runat="server" CssClass="label" Text="" Visible="True"></asp:Label>
									<div class="panel panel-default">
										<div class="panel-heading">
											<h2 class="panel-title">Subscriber Info</h2>
										</div>
										<div class="panel-body">

											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtFirstName" >First Name <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control col-md-12" ToolTip="Subscriber First Name"></asp:TextBox>
													<asp:RequiredFieldValidator runat="server" CssClass="" ValidationGroup="SignUp" ControlToValidate="txtFirstName" SetFocusOnError="true" 
														Display="Dynamic" ErrorMessage="Subscriber first name is required" Font-Size="11px" ForeColor="Red"></asp:RequiredFieldValidator>
												</div>
											</div>

											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtLastName">Last Name <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtLastName" runat="server"  CssClass="form-control col-md-12" ToolTip="Subscriber Last Name"></asp:TextBox>
													<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="form-control" ControlToValidate="txtLastName" 
														SetFocusOnError="true" Display="Dynamic" ErrorMessage="Subscriber last name is required" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RequiredFieldValidator>
												</div>
											</div>
											
											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtEmailAddress" >Email Address<sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtEmailAddress" runat="server" CssClass="form-control col-md-12" ToolTip="Subscriber Email Address" TextMode="Email"></asp:TextBox>
													<asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" 
														ControlToValidate="txtEmailAddress" ErrorMessage="Invalid Email Format" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp" ></asp:RegularExpressionValidator>
													<asp:RequiredFieldValidator runat="server" CssClass="" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp" ControlToValidate="txtEmailAddress" SetFocusOnError="true" 
														Display="Dynamic" ErrorMessage="Subscriber email is required"></asp:RequiredFieldValidator>
													<asp:CustomValidator ID="CustomValidator3" runat="server"  CssClass="form-control" ControlToValidate="txtEmailAddress" SetFocusOnError="true" 
														 Display="Dynamic" ErrorMessage="Email already registered" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp" OnServerValidate="CustomValidator3_ServerValidate"/> 
													
												</div>
											</div>

											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtAddress1">Mailing Address <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtAddress1" runat="server"  CssClass="form-control col-md-12" ToolTip="Subscriber Mailing Address line 1"></asp:TextBox>
													<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="form-control" ControlToValidate="txtAddress1" 
														SetFocusOnError="true" Display="Dynamic" ErrorMessage="Mailing Address is required" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RequiredFieldValidator>
												</div>
											</div>

											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<asp:TextBox ID="txtAddress2" runat="server"  CssClass="form-control col-md-12" ToolTip="Subscriber Mailing Address line 2"></asp:TextBox>
												</div>
											</div>
											
											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtCity">Mailing City <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtCity" runat="server"  CssClass="form-control col-md-12" ToolTip="Subscriber Mailing City"></asp:TextBox>
													<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="form-control" ControlToValidate="txtCity" 
														SetFocusOnError="true" Display="Dynamic" ErrorMessage="Mailing City is required" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RequiredFieldValidator>
												</div>
											</div>
											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="ddlState">Mailing State <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" ToolTip="Subscriber Mailing State" AutoPostBack="false" Width="100px" ></asp:DropDownList>
													<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="form-control" ControlToValidate="ddlState" InitialValue=""
														SetFocusOnError="true" Display="Dynamic" ErrorMessage="Mailing State is required" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RequiredFieldValidator>
												</div>
											</div>
											
											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtZipCode">Mailing Zip Code <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtZipCode" runat="server"  CssClass="form-control" ToolTip="Subscriber Mailing Zip Code" MaxLength="5" Width="100px"></asp:TextBox>
													<asp:RegularExpressionValidator ID="RegularExpressionValidator1" 
															runat="server" 
															ControlToValidate="txtZipCode"
															ErrorMessage="Mailing Zip Must be a US Zip Code" 
															SetFocusOnError="True" 
															ValidationExpression="\d{5}(-\d{4})?"
															Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RegularExpressionValidator>

	
												</div>
											</div>
										</div>
									</div>

									<div class="panel panel-default">
										<div class="panel-heading">
											<h2 class="panel-title">User Security Info</h2>
										</div>
										<div class="panel-body">


											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtUserName">User Name <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtUserName" runat="server"  CssClass="form-control col-md-12" ToolTip="Subscriber User Name"></asp:TextBox>
													<asp:CustomValidator id="CustomValidator2" runat="server"  CssClass="form-control" ControlToValidate="txtUserName" SetFocusOnError="true"  
													 Display="Dynamic" 
													 ErrorMessage = "User Name must be at least 7 characters"
													 ClientValidationFunction="validateUserNameLength" 
													Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp">
													</asp:CustomValidator>
													<asp:CustomValidator ID="CustomValidator1" runat="server"  CssClass="form-control" ControlToValidate="txtUserName" SetFocusOnError="true" 
														 Display="Dynamic" ErrorMessage="User Name already exists" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp" OnServerValidate="CustomValidator1_ServerValidate"/> 
													<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" CssClass="form-control" ControlToValidate="txtUserName" 
														SetFocusOnError="true" Display="Dynamic" ErrorMessage="Subscriber user name is required" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RequiredFieldValidator>
												</div>
											</div>

											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtPassword">
														Password (must be at least 8 characters and contain one uppercase, one lowercase, and one number)
														 <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup>
													</label>
													<asp:TextBox ID="txtPassword" runat="server"  CssClass="form-control col-md-12" ToolTip="Subscriber Password" TextMode="Password"></asp:TextBox>
													<asp:RegularExpressionValidator ID="RegularExpressionValidator2" 
															runat="server" 
															ControlToValidate="txtPassword"
															ErrorMessage="Password must be at least 8 characters and contain at least one uppercase, one lowercase, and one number" 
															SetFocusOnError="True" 
															ValidationExpression="(?=^.{7,}$)((?=.*\d)|(?=.*\W+))(?![.\n])(?=.*[A-Z])(?=.*[a-z]).*$"
															Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RegularExpressionValidator>
													<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" CssClass="form-control" ControlToValidate="txtPassword" 
														SetFocusOnError="true" Display="Dynamic" ErrorMessage="Password is required" Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"></asp:RequiredFieldValidator>
												</div>
											</div>

											<div class="form-group form-group-lg row">
												<div class="col-md-12">
													<label class="control-label" for="txtPassword2">Confirm Password <sup><i class="glyphicon glyphicon-asterisk" style="color:red;"></i></sup></label>
													<asp:TextBox ID="txtPassword2" runat="server"  CssClass="form-control col-md-12" ToolTip="Re-Enter your password" TextMode="Password"></asp:TextBox>
													<asp:CompareValidator runat="server" ID="Comp1" ControlToValidate="txtPassword" ControlToCompare="txtPassword2" Text="Passwords must match" 
														Font-Size="11px" ForeColor="Red" ValidationGroup="SignUp"  />
												</div>
											</div>



										</div>
									</div>

									<div class="row">
										<div class="col-md-12">
											<asp:Button ToolTip="Save your sign up info" CssClass="btn-block btn btn-lg btn-primary" ID="btnSignup" runat="server" OnClick="btnSignup_Click" Text="Sign Up" 
												UseSubmitBehavior="true" CausesValidation="true" ValidationGroup="SignUp" />
										</div>
									</div>
								</div>
							</ContentTemplate>

							<Triggers>
								<asp:PostBackTrigger ControlID="btnSignup" />
							</Triggers>
						</asp:UpdatePanel>

					</div>
				</div>
			</div>
		</div>

	</div>

</asp:Content>
