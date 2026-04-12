<%@ Page Title="" Language="C#" MasterPageFile="~/Resources/Master-Pages/Site.Master" AutoEventWireup="true" CodeBehind="Catalog.aspx.cs" Inherits="OWASP.WebGoat.NET.WebGoatCoins.Catalog" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContentPlaceHolder" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HelpContentPlaceholder" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="BodyContentPlaceholder" runat="server">
    <h1 class="title-regular-4 clearfix">Product Catalog</h1>
    
    <div style="margin: 20px 0; padding: 15px; background: #f0f4f8; border: 1px solid #d1d9e1; border-radius: 5px;">
        <span style="font-weight: bold; margin-right: 10px;">Find Products:</span>
        <asp:TextBox ID="txtSearch" runat="server" Width="250px" placeholder="Enter product name..."></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="button-small" />
        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="Page_Load" CssClass="button-small-gray" />
    </div>

    <div class="notice">
        <asp:Literal runat="server" EnableViewState="False" ID="labelMessage">
            A full listing of all our current offerings. Click on "More Info" to see the details for that item!
        </asp:Literal>
    </div>
    
    <asp:Label ID="lblOutput" runat="server" Text=""></asp:Label>
</asp:Content>
