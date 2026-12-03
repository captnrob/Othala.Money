<%@ Page Title="Othala Money Home Page" Language="VB" MasterPageFile="~/home.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="Othala.Money.Web._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="HomeContent" runat="server">

	<div class="contentdiv" >

			<div class="jumbotron" >
				<asp:Image runat="server" ID ="logo" AlternateText="Logo" ImageUrl="~/Images/othalaMoneyLogo.png" Width="175px" ImageAlign="Left" BorderStyle="None" Height="200" />
				<h1 style="color:#145314;font-weight:bold;">Othala Money</h1>
				<p class="lead" style="color:#5A865A;font-weight:bold;">
					Welcome to Othala Money - Your complete solution for personal financial management.

				</p>


			</div>
			<div class="row">
				<p style="color:#5A865A; font-size:medium;">
					Othala Money provides a place to connect all your accounts in one place and organize everything into an easy to understand system for personal financial management. 
					Whether your goal is to get out of debt, get control of your budget, save for the future, or plan for retirement, Othala Money can help. 
					You don't have to be a financial wizard or a spreadsheets guru to use this tool. 
			
				</p>
				<p style="color:#5A865A; font-size:small;">
					<span style="font-weight:bold; font-size:medium;">Features:</span>
					<asp:BulletedList runat="server" BulletStyle="Disc" ForeColor="Green">
						<asp:ListItem Text="Plan and track debt repayment strategies. Forecast when you will be debt-free based on current debt payments."></asp:ListItem>
						<asp:ListItem Text="Track bank accounts, credit cards, loans, utility accounts, investment accounts and more."></asp:ListItem>
						<asp:ListItem Text="Alerts let you know when a scheduled payment is due or if a scheduled payment could result in an overdraft"></asp:ListItem>
						<asp:ListItem Text="Keeping accounts balanced on a daily basis avoids the monthly headache of reconciling your checking account."></asp:ListItem>
						<asp:ListItem Text="Budgets are based on your pay schedules not arbitrary schedules like monthly or weekly. "></asp:ListItem>
						<asp:ListItem Text="Allocating funds to budget accounts helps you stick to your budget."></asp:ListItem>
						<asp:ListItem Text="256-bit encryption means your data is secure."></asp:ListItem>
						<asp:ListItem Text="Set up additional authorized users to give them access to personal financial data at an access level that you define (i.e. give your spouse full access and your tax preparer access to reports only)"></asp:ListItem>
						<asp:ListItem Text="Cloud hosted servers means you can access your data from anywhere that has an Internet connection."></asp:ListItem>
						<asp:ListItem Text="Transaction entry system allows you to split a single transaction into multiple budget categories. (i.e. You spent $200 on a single debit card transaction but $100 of it was on groceries, $50 was on clothes, and $50 was on gifts)"></asp:ListItem>
						<asp:ListItem Text="Summary screen allows you to view your current financial situation at a glance"></asp:ListItem>
						<asp:ListItem Text="Setup wizard walks you through the process of setting up your accounts and importing data with plenty of helpful tips."></asp:ListItem>
					</asp:BulletedList>
					 
					

				</p>

			</div>
			<div class="row">

				<div class="col-md-6">
					<h2>Referral Program</h2>
					<p>
						Refer friends and get a free month for each referral who signs up for a paid subscription.
					</p>
					<p>
						<a class="btn btn-default" href="~/referAfriend.aspx">Learn more &raquo;</a>
					</p>
				</div>

			</div>

	</div>


</asp:Content>
