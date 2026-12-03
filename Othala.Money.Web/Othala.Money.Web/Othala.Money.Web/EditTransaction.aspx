<%@ Page Title="Account" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditTransaction.aspx.vb" Inherits="Othala.Money.Web.EditTransaction
	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
	<h2><asp:Label  runat="server" id="lblAccountTitle"></asp:Label></h2>
	<h3><asp:Label runat="server" id="lblAccountEntity"></asp:Label></h3>
	<div class="container">
		<div class="Row">
			<div class="col-md-12" style="padding:5px 5px 5px 5px;">
				<div class="panel panel-default">
					<div class="panel-title panel-heading">
						<h2 class="panel-title">Transaction</h2>
					</div>
					<div class="panel-body">
						<div class="col-md-12" style="padding-left: 100px; padding-right:100px;">
							<asp:Label runat="server" CssClass="label label-danger" ID="lblValidationErrors"></asp:Label>
						</div>
						<div class="form-inline form row" role="form">
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="txtTransactionDate" class="control-label">Date:</label>
								<asp:TextBox runat="server" ID="txtTransactionDate" CssClass="labeltextCSS"  TextMode="Date"  ValidationGroup="Transaction"></asp:TextBox>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="ddlTransactionType" class="control-label">Type:</label>
								<asp:DropDownList runat="server" ID="ddlTransactionType" AutoPostBack="true"  ValidationGroup="Transaction" >

								</asp:DropDownList>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4" runat="server" id="divCheckNumber">
								<label for="txtCheckNumber" class="control-label">Check Number:</label>
								<asp:TextBox runat="server" ID="txtCheckNumber" CssClass="labeltextCSS" TextMode="Number"  ValidationGroup="Transaction"></asp:TextBox>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="txtDescription" class="control-label">Description:</label>
								<asp:TextBox runat="server" ID="txtDescription" CssClass="labeltextCSS" Wrap="true"  TextMode="MultiLine"  ValidationGroup="Transaction"></asp:TextBox>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4" runat="server" id="divBudgetCategory">
								<label for="ddlBudgetCategory" class="control-label">Category:</label>
								<asp:DropDownList runat="server" ID="ddlBudgetCategory" AutoPostBack="true"  ValidationGroup="Transaction">

								</asp:DropDownList>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4" runat="server" id="divReconcileCode" >
								<label for="ddlReconciledCode" class="control-label">Category:</label>
								<asp:DropDownList runat="server" ID="ddlReconciledCode" AutoPostBack="true"  ValidationGroup="Transaction">

								</asp:DropDownList>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="txtAmount" class="control-label">Amount:</label>
								<asp:TextBox runat="server" ID="txtAmount" CssClass="labeltextCSS"  ValidationGroup="Transaction"></asp:TextBox>
								<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
									ControlToValidate="txtAmount" ErrorMessage="Please enter a valid dollar amount." 
									ValidationExpression="^\$?([0-9]{1,3},([0-9]{3},)*[0-9]{3}|[0-9]+)(.[0-9][0-9])?$" 
									ValidationGroup="Transaction"></asp:RegularExpressionValidator>
							</div>
							<div class="form-group col-md-12">
								<label for="txtNote" class="control-label">Memo:</label>
								<asp:TextBox runat="server" ID="txtNote" CssClass="labeltextCSS" TextMode="MultiLine" Wrap="true"  ></asp:TextBox>
							</div>
						</div>
					</div>
					<div class="panel-footer">
							<div class="col-xs-12">
								<asp:Button ToolTip="Cancel Changes" CssClass="btn-block btn btn-warning" ID="btnCancel" runat="server" OnClick="btnCancel_Click" Text="Cancel" UseSubmitBehavior="false" CausesValidation="false" />
								<asp:Button ToolTip="Save Changes" CssClass="btn-block btn btn-primary" ID="btnSaveTransaction" runat="server" OnClick="btnSaveTransaction_Click" Text="Save" UseSubmitBehavior="true" CausesValidation="true" ValidationGroup="Transaction" />
							</div>
					</div>
					</div>
					
				</div>
			</div>
			<asp:HiddenField runat="server" ID="hdnAccountDetailId" />
			<asp:HiddenField runat="server" ID="hdnAccountId" />
	</div>


</asp:Content>
