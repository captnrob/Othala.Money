<%@ Page Title="Contact" Language="VB" MasterPageFile="~/home.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.vb" Inherits="Othala.Money.Web.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="HomeContent" runat="server">
    <h2><%: Title %></h2>
    <p>Your contact page.</p>

<%--    <address>
        One Microsoft Way<br />
        Redmond, WA 98052-6399<br />
        <abbr title="Phone">P:</abbr>
        425.555.0100
    </address>--%>

    <address>
        <strong>Support:</strong><a href="mailto:Support@example.com">Support@OthalaSolutions.com</a><br />
        <strong>Sales:</strong><a href="mailto:Marketing@example.com">Sales@OthalaSolutions.com</a>
    </address>
</asp:Content>
