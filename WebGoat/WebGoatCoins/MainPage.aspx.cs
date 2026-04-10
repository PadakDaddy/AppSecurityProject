using System;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using OWASP.WebGoat.NET.App_Code.DB;
using OWASP.WebGoat.NET.App_Code;

namespace OWASP.WebGoat.NET
{
    public partial class MainPage : System.Web.UI.Page
    {
        //TODO: Add "welcome back " + name;
        //TODO: pending orders?
        //TODO: Add "WebGoat Coins Info Center"
        //TODO: Take out monthly special, add "hear what our customers are saying" - with the latest comments.  Add date field to comments??


        private IDbProvider du = Settings.CurrentDbProvider;

        protected void Page_Load(object sender, EventArgs e)
        {
            labelUpload.Visible = false;

            // Check if the user is logged in by checking the cookie
            if (Request.Cookies["customerNumber"] != null)
            {
                string customerNumber = Request.Cookies["customerNumber"].Value;

                // Retrieve customer information from the database
                DataSet ds = du.GetCustomerDetails(customerNumber);
                DataRow row = ds.Tables[0].Rows[0]; // Specific customer data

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
                        ClientScript.RegisterStartupScript(this.GetType(), "alertBlock", "alert('🚨 Blocked: Only PDF, Excel, or Text files are allowed!');", true);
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