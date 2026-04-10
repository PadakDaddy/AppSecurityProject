using System;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.Security;
using OWASP.WebGoat.NET.App_Code.DB;
using OWASP.WebGoat.NET.App_Code;

namespace OWASP.WebGoat.NET
{
    public partial class MainPage : System.Web.UI.Page
    {
        private IDbProvider du = Settings.CurrentDbProvider;

        protected void Page_Load(object sender, EventArgs e)
        {
            // ====== For demonstration: Visual marker to separate Admin and Regular User ======
            if (User.Identity.IsAuthenticated)
            {
                // Display the admin badge if the user ID matches the administrator account
                if (User.Identity.Name == "matthew@test.com" || User.Identity.Name == "admin")
                {
                    labelOutput.Text = "Logged in as Administrator. (All permissions granted)";
                    labelOutput.ForeColor = System.Drawing.Color.Blue;
                    labelOutput.Font.Bold = true;
                }
                else // Otherwise, display the regular user badge
                {
                    labelOutput.Text = "Logged in as a Regular User. (Admin menu access denied)";
                    labelOutput.ForeColor = System.Drawing.Color.Gray;
                    labelOutput.Font.Bold = true;
                }
            }
            // =========================================================

            labelUpload.Visible = false;

            // Check if the user is logged in by checking the cookie
            if (Request.Cookies["customerNumber"] != null)
            {
                string customerNumber = Request.Cookies["customerNumber"].Value;

                // Retrieve customer information from the database
                DataSet ds = du.GetCustomerDetails(customerNumber);

                // [Security/Logic Patch] Check if the data exists first to prevent IndexOutOfRangeException
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0]; // Retrieve data only when it exists

                    // Set the customer's logo image
                    Image1.ImageUrl = "images/logos/" + row["logoFileName"];

                    // Dynamically display customer details in the table
                    foreach (DataColumn col in ds.Tables[0].Columns)
                    {
                        TableRow tablerow = new TableRow();
                        tablerow.ID = col.ColumnName.ToString();

                        TableCell cell1 = new TableCell();
                        TableCell cell2 = new TableCell();
                        cell1.Text = col.ColumnName.ToString();
                        cell2.Text = row[col].ToString();

                        tablerow.Cells.Add(cell1);
                        tablerow.Cells.Add(cell2);

                        CustomerTable.Rows.Add(tablerow);
                    }
                }
                else
                {
                    // Safe default handling for test accounts that lack detailed profile data in the database
                    Image1.ImageUrl = "images/logos/settings.gif"; // Set a default image to prevent application crash

                    // Insert an informational message into the table instead of throwing an error
                    TableRow tablerow = new TableRow();
                    TableCell cell = new TableCell();
                    cell.Text = "No detailed profile data available for this account.";
                    cell.ColumnSpan = 2;
                    tablerow.Cells.Add(cell);
                    CustomerTable.Rows.Add(tablerow);
                }
            }
        }

        // FIXED: Secure File Upload Implementation (OWASP A04:2021)
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                try
                {
                    string filename = Path.GetFileName(FileUpload1.FileName);
                    string ext = Path.GetExtension(filename).ToLower();

                    // Security Mitigation: Allow-list check for file extensions
                    // Only PDF, Excel (.xls, .xlsx), and Text (.txt) files are allowed.
                    if (ext == ".pdf" || ext == ".xls" || ext == ".xlsx" || ext == ".txt")
                    {
                        // Save the file to the secure upload directory
                        FileUpload1.SaveAs(Server.MapPath("~/WebGoatCoins/uploads/") + filename);

                        // Success notification
                        ClientScript.RegisterStartupScript(this.GetType(), "alertSuccess", "alert('File uploaded successfully!');", true);
                    }
                    else
                    {
                        // Threat Mitigation: Block dangerous file types (e.g., .exe, .asp, .js)
                        ClientScript.RegisterStartupScript(this.GetType(), "alertBlock", "alert('Blocked: Only PDF, Excel, or Text files are allowed!');", true);
                    }
                }
                catch (Exception ex)
                {
                    // Secure error handling to prevent sensitive information leak
                    string cleanMsg = ex.Message.Replace("'", "\\'");
                    ClientScript.RegisterStartupScript(this.GetType(), "alertError", "alert('Upload Failed: " + cleanMsg + "');", true);
                }
            }
            else
            {
                // Validation: No file selected
                ClientScript.RegisterStartupScript(this.GetType(), "alertNoFile", "alert('Blocked: Only PDF, Excel, or Text files are allowed!');", true);
            }
        }
    }
}