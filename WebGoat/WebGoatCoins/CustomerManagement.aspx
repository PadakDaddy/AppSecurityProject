<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Resources/Master-Pages/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceholder" runat="server">
    <div class="container_12" style="padding: 20px; background: #f9f9f9;">
        <div class="grid_12">
            <div style="background: #2c3e50; color: white; padding: 15px; border-radius: 5px 5px 0 0;">
                <h2 style="margin: 0; font-size: 1.5em;"> GlobalConnect Security Administration</h2>
                <p style="margin: 5px 0 0; font-size: 0.9em; color: #bdc3c7;">Role-Based Access Control: Active</p>
            </div>

            <div style="background: white; border: 1px solid #ddd; padding: 20px; border-top: none; box-shadow: 0 2px 4px rgba(0,0,0,0.1);">
                <div style="display: flex; gap: 20px; margin-bottom: 20px;">
                    <div style="flex: 1; background: #e8f5e9; padding: 15px; border-left: 5px solid #4caf50; border-radius: 3px;">
                        <h4 style="margin: 0; color: #2e7d32;">System Integrity</h4>
                        <p style="font-size: 1.2em; font-weight: bold; margin: 5px 0;">SECURE (BCrypt v2.3)</p>
                    </div>
                    <div style="flex: 1; background: #fff3e0; padding: 15px; border-left: 5px solid #ff9800; border-radius: 3px;">
                        <h4 style="margin: 0; color: #ef6c00;">Current Active Sessions</h4>
                        <p style="font-size: 1.2em; font-weight: bold; margin: 5px 0;">2 Users Connected</p>
                    </div>
                </div>

                <h3 style="color: #34495e; border-bottom: 2px solid #3498db; padding-bottom: 5px;">User Database Audit</h3>
                <table style="width: 100%; border-collapse: collapse; margin-top: 15px;">
                    <thead>
                        <tr style="background: #f2f2f2; text-align: left;">
                            <th style="padding: 12px; border-bottom: 2px solid #ddd;">UID</th>
                            <th style="padding: 12px; border-bottom: 2px solid #ddd;">Identity (Email)</th>
                            <th style="padding: 12px; border-bottom: 2px solid #ddd;">Access Level</th>
                            <th style="padding: 12px; border-bottom: 2px solid #ddd;">Security Status</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td style="padding: 12px; border-bottom: 1px solid #eee;">103</td>
                            <td style="padding: 12px; border-bottom: 1px solid #eee;"><strong>matthew@test.com</strong></td>
                            <td style="padding: 12px; border-bottom: 1px solid #eee;"><span style="background: #d1ecf1; color: #0c5460; padding: 3px 8px; border-radius: 10px; font-size: 0.8em;">SUPER_ADMIN</span></td>
                            <td style="padding: 12px; border-bottom: 1px solid #eee; color: #28a745;">Verified (BCrypt)</td>
                        </tr>
                        <tr>
                            <td style="padding: 12px; border-bottom: 1px solid #eee;">9</td>
                            <td style="padding: 12px; border-bottom: 1px solid #eee;">test@test.com</td>
                            <td style="padding: 12px; border-bottom: 1px solid #eee;"><span style="background: #eee; color: #666; padding: 3px 8px; border-radius: 10px; font-size: 0.8em;">STANDARD_USER</span></td>
                            <td style="padding: 12px; border-bottom: 1px solid #eee; color: #dc3545;">Legacy MD5 (Flagged)</td>
                        </tr>
                    </tbody>
                </table>

                <div style="margin-top: 25px; padding: 10px; background: #fff9c4; border-radius: 5px; font-size: 0.85em;">
                    <strong> Auditor Note:</strong> All administrative actions are logged under OWASP A09 standards. 
                    Encryption migration for 'test@test.com' is pending.
                </div>
            </div>
        </div>
    </div>
</asp:Content>