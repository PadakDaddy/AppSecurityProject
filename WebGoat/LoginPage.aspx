<%@ Page Title="" Language="C#" MasterPageFile="~/Resources/Master-Pages/Site.Master" AutoEventWireup="true" CodeBehind="LoginPage.aspx.cs" Inherits="OWASP.WebGoat.NET.LoginPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContentPlaceHolder" runat="server">
    <!-- Dynamic page title update (Preserving Page directive) -->
    <script type="text/javascript">
        document.title = "Applicant Portal Login | GlobalConnect Careers";
    </script>
    <style>
        .career-portal-container {
            max-width: 450px;
            margin: 60px auto;
            padding: 40px;
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.08);
            font-family: 'Inter', 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            text-align: center;
        }
        .career-portal-logo {
            width: 56px;
            height: 56px;
            background: #2563eb;
            color: white;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
            font-weight: 700;
            margin: 0 auto 20px;
            letter-spacing: -1px;
        }
        .career-portal-title {
            color: #1e293b;
            font-size: 28px;
            font-weight: 700;
            margin-bottom: 8px;
            letter-spacing: -0.5px;
        }
        .career-portal-subtitle {
            color: #64748b;
            font-size: 15px;
            margin-bottom: 30px;
        }
        .action-container {
            display: flex;
            flex-direction: column;
            gap: 12px;
            margin-top: 25px;
        }
        .btn-applicant {
            background-color: #2563eb;
            color: white;
            border: none;
            padding: 14px 24px;
            border-radius: 8px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.2s ease;
            width: 100%;
        }
        .btn-applicant:hover {
            background-color: #1d4ed8;
            transform: translateY(-1px);
            box-shadow: 0 4px 12px rgba(37, 99, 235, 0.2);
        }
        .btn-recruiter {
            background-color: #f8fafc;
            color: #475569;
            border: 1px solid #e2e8f0;
            padding: 14px 24px;
            border-radius: 8px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.2s ease;
            width: 100%;
        }
        .btn-recruiter:hover {
            background-color: #f1f5f9;
            color: #1e293b;
            border-color: #cbd5e1;
        }
        .notice-msg {
            color: #ef4444;
            font-size: 14px;
            margin-bottom: 15px;
            display: block;
            min-height: 20px;
        }
        .separator {
            margin: 30px 0;
            border: 0;
            border-top: 1px solid #e2e8f0;
        }
        .footer-text {
            color: #94a3b8;
            font-size: 13px;
        }
        .clearfix::after {
            content: "";
            clear: both;
            display: table;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="HelpContentPlaceholder" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="BodyContentPlaceholder" runat="server">
    <div class="career-portal-container">
        <div class="career-portal-logo">GC</div>
        <h1 class="career-portal-title clearfix">Applicant Portal Login</h1>
        <p class="career-portal-subtitle">GlobalConnect Careers</p>
        
        <div class="notice-msg">
            <asp:Literal runat="server" EnableViewState="False" ID="labelMessage"></asp:Literal>
        </div>
    
        <div class="action-container">
            <asp:Button ID="buttonLogOn" SkinID="Button" CssClass="btn-applicant" runat="server" Text="General Applicant Login" OnClick="ButtonLogOn_Click" />
            <asp:Button ID="buttonAdminLogOn" SkinID="Button" CssClass="btn-recruiter" runat="server" Text="Corporate Recruiter Login" OnClick="ButtonAdminLogOn_Click" />
        </div>
        
        <hr class="separator" />
        <p class="footer-text">Secure Access Portal<br />© GlobalConnect, Inc. All rights reserved.</p>
    </div>
</asp:Content>
