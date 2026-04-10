<%@ Page Title="" Language="C#" MasterPageFile="~/Resources/Master-Pages/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="OWASP.WebGoat.NET.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContentPlaceHolder" runat="server">
    <!-- Dynamic page title update (Preserving Page directive) -->
    <script type="text/javascript">
        document.title = "Overview | GlobalConnect Careers";
    </script>
    <style>
        .dashboard-header {
            color: #1e293b;
            font-size: 26px;
            font-weight: 700;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #e2e8f0;
        }
        .dashboard-description {
            color: #475569;
            font-size: 16px;
            line-height: 1.6;
            background: #f8fafc;
            padding: 25px;
            border-radius: 8px;
            border-left: 4px solid #2563eb;
            margin-bottom: 30px;
        }
        .setup-section {
            margin-top: 40px;
            padding-top: 20px;
            border-top: 1px dashed #cbd5e1;
        }
        .setup-btn {
            background-color: #2563eb !important;
            color: white !important;
            border: none !important;
            padding: 12px 24px !important;
            border-radius: 6px !important;
            font-size: 15px !important;
            font-weight: 600 !important;
            cursor: pointer !important;
            transition: all 0.2s ease !important;
        }
        .setup-btn:hover {
            background-color: #1d4ed8 !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="HelpContentPlaceholder" runat="server">
    Welcome to the GlobalConnect Applicant Support Portal. Here you can find guidance on how to use the dashboard and manage your applications.
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="BodyContentPlaceholder" runat="server">
    <h1 class="dashboard-header clearfix">Welcome to GlobalConnect Careers</h1>
    
    <div class="dashboard-description">
        Welcome to GlobalConnect's integrated recruitment and HR management dashboard. Please use the left menu to browse the latest job openings and manage your applications. Our system securely safeguards your valuable personal information and application history, ensuring transparent and prompt feedback throughout the entire hiring process.
    </div>

    <asp:Label ID="lblOutput" runat="server" CssClass="notice-msg"></asp:Label>
    
    <div class="setup-section">
        <asp:Button ID="ButtonProceed" CssClass="setup-btn" SkinID="Button" runat="server" 
            Text="Initialize Profile Settings" onclick="ButtonProceed_Click"/>
    </div>

</asp:Content>
