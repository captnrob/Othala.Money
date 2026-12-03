<%@ Page Title="Account" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Account.aspx.vb" Inherits="Othala.Money.Web.Account
	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
	<h2><asp:Label  runat="server" id="lblAccountTitle"></asp:Label></h2>
	<h3><asp:Label runat="server" id="lblAccountEntity"></asp:Label></h3>
	<div class="container">

		<div class="Row">
			<div class="col-md-12" style="padding:5px 5px 5px 5px;">
				<div class="panel panel-default">
					<div class="panel-title panel-heading">
						<h2 class="panel-title">Account Information</h2>
					</div>
					<div class="panel-body">
						
						<div class="form-inline form row" role="form">
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="lblAccountType" class="control-label">Account Type:</label>
								<asp:Label runat="server" ID="lblAccountType" CssClass="labeltextCSS" ></asp:Label>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="lblAccountNumber" class="control-label">Account Number:</label>
								<asp:Label runat="server" ID="lblAccountNumber" CssClass="labeltextCSS" ></asp:Label>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="lblAcountOpenDate" class="control-label">Account Open Date:</label>
								<asp:Label runat="server" ID="lblAcountOpenDate" CssClass="labeltextCSS" ></asp:Label>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4" runat="server" id="divAccountCloseDate" visible="false">
								<label for="lblAcountCloseDate" class="control-label">Account Close Date:</label>
								<asp:Label runat="server" ID="lblAcountCloseDate" CssClass="labeltextCSS" ></asp:Label>
							</div>
							<div class="form-group col-xs-12 col-sm-6 col-md-4">
								<label for="lblAccountBalance" class="control-label">Account Balance:</label>
								<asp:Label runat="server" ID="lblAccountBalance" CssClass="labeltextCSS" ></asp:Label>
							</div>
						</div>
					</div>

					</div>
					
				</div>
			</div>
		<div class="Row">
			<div class ="col-md-12" style="padding-right:20px;">
				
				<div class="btn-toolbar pull-right">
					<div class="btn-group">
						<asp:Button runat="server" ID="btnNewTransaction" CssClass="btn btn-primary" OnClick="btnNewTransaction_Click" Text="New Transaction"  UseSubmitBehavior="true"/>
					</div>
				</div>
			</div>
			<div class="col-md-12" style="padding:20px 20px 5px 5px;">

				<asp:GridView runat="server" ID="gvAccountDetails" AllowPaging="true" AllowSorting="true" pagesize="25" CssClass="table table-bordered table-condensed table-striped" OnPageIndexChanging="gvAccountDetails_PageIndexChanging"
					 OnRowCommand="gvAccountDetails_RowCommand" OnRowDataBound="gvAccountDetails_RowDataBound" OnSorting="gvAccountDetails_Sorting" AutoGenerateColumns="false" BorderStyle="Solid" ToolTip="Click on the column headers to sort by that column.">
					<RowStyle CssClass="table_row" />
					<AlternatingRowStyle CssClass="table_altrow" />
					<HeaderStyle CssClass="table_header_row" />
					<PagerSettings Mode="NextPreviousFirstLast" FirstPageText="<<First  " PreviousPageText="<--Prev    " NextPageText="  Next--> " LastPageText="  Last>>" Position="TopAndBottom" PageButtonCount="5" />
					<Columns>
						<asp:BoundField HeaderText="Id" DataField="Id" SortExpression="Id" ItemStyle-Wrap="false" />
						<asp:BoundField HeaderText="Date" DataField="TransactionDate" SortExpression="TransactionDate" ItemStyle-Wrap="false" DataFormatString="{0:d}" />
						<asp:BoundField HeaderText="Type" DataField="TransactionType" SortExpression="TransactionType" ItemStyle-Wrap="false"  />
						<asp:BoundField HeaderText="Check #" DataField="CheckNumber" SortExpression="CheckNumber" ItemStyle-Wrap="false"/>
						<asp:BoundField HeaderText="Description" DataField="Description" SortExpression="Description" ItemStyle-Wrap="true" ItemStyle-Width="400px" />
						<asp:TemplateField HeaderText="Category" SortExpression="BudgetCategory">
							<ItemTemplate>
								<asp:Label runat="server" ID="lblBudgetCategory"></asp:Label>
							</ItemTemplate>
						</asp:TemplateField>
						<asp:BoundField HeaderText="Code" DataField="ReconcileCode" SortExpression="ReconcileCode" ItemStyle-Wrap="false" />
						<asp:TemplateField HeaderText="Amount" SortExpression="Amount">
							<ItemTemplate>
								<asp:Label runat="server" ID="lblAmount"></asp:Label>
							</ItemTemplate>
						</asp:TemplateField>
						<asp:TemplateField HeaderText="Edit" >
							<ItemTemplate>
								<asp:LinkButton runat="server" ID="btnEditTransaction" ToolTip="Edit this transaction" CommandName="EditTransaction" CommandArgument='<% #Eval("AccountDetailId")  %>' CssClass="btn btn-default btn-sm">
									 <span class="glyphicon glyphicon-edit"></span>
								</asp:LinkButton>
							</ItemTemplate>
						</asp:TemplateField>
					</Columns>
		
				</asp:GridView>

			</div>
		</div>
		<asp:HiddenField runat="server" ID="hdnAccountId" />
	</div>


</asp:Content>
