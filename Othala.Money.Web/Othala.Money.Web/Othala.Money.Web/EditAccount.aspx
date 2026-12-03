<%@ Page Title="Edit Account" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditAccount.aspx.vb" Inherits="Othala.Money.Web.EditAccount
	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

	<div class="container">
		<div class="Row">
			<div class="col-md-12" style="padding:5px 5px 5px 5px;">
				<div class="panel panel-default">
					<div class="panel-title panel-heading">
						<h2 class="panel-title">Transaction</h2>
					</div>
					<div class="panel-body">
						
						<div class="form-inline form row" role="form">
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="txtAccountName" class="control-label">Date:</label>
								<asp:TextBox runat="server" ID="txtAccountName" CssClass="labeltextCSS"  TextMode="Date"></asp:TextBox>
							</div>

						</div>
					</div>
					<div class="panel-footer">
							<div class="col-xs-12">
								<asp:Button ToolTip="Cancel Changes" CssClass="btn-block btn btn-warning" ID="btnCancel" runat="server" OnClick="btnCancel_Click" Text="Cancel" UseSubmitBehavior="false" CausesValidation="false" />
								<asp:Button ToolTip="Save Changes" CssClass="btn-block btn btn-primary" ID="btnSaveAccount" runat="server" OnClick="btnSaveAccount_Click" Text="Save" UseSubmitBehavior="true" CausesValidation="true" ValidationGroup="Transaction" />
							</div>
					</div>
					</div>
					
				</div>
			</div>
	</div>


</asp:Content>
