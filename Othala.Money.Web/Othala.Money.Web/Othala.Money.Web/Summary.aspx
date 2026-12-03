<%@ Page Title="Summary" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Summary.aspx.vb" Inherits="Othala.Money.Web.Summary
	" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
	<h2><%: Title %>.</h2>
	<p>Summary screen widgets go here</p>

	<asp:HyperLink ID="lnkChecking" runat="server" Text="Checking" Visible="false" />
</asp:Content>
