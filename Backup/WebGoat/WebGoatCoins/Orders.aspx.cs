using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Collections.Specialized;
using OWASP.WebGoat.NET.App_Code.DB;
using OWASP.WebGoat.NET.App_Code;

namespace OWASP.WebGoat.NET.WebGoatCoins
{
    public partial class Orders : System.Web.UI.Page
    {
        private IDbProvider du = Settings.CurrentDbProvider;

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            DataSet ds;

            // 1. Authentication Check: Retrieve customer number from a secure cookie session.
            if (Request.Cookies["customerNumber"] == null || !int.TryParse(Request.Cookies["customerNumber"].Value.ToString(), out id))
            {
                lblOutput.Text = "Sorry, unauthorized access detected. Please log in again.";
                return; // Terminate execution if not authenticated.
            }

            // 2. Capture URL parameter: e.g., ?customerID=112
            string urlParam = Request.QueryString["customerID"];

            // 🛡️ [SECURE: IDOR Prevention (A01:2021)] 
            // Logical check: If URL parameter exists, it must match the authenticated session ID.
            if (!string.IsNullOrEmpty(urlParam) && urlParam != id.ToString())
            {
                // Display strong visual warning for unauthorized access attempt.
                lblOutput.Text = "<br/><h2 style='color:red;'>🚨 [IDOR Attack Detected]</h2>" +
                                 "<p style='color:red;'><b>Attack detected! You cannot access other users' order details.</b></p>";

                GridView1.Visible = false; // Completely hide data grid to prevent information disclosure.
                return; // Halt process before any database query execution.
            }

            // 3. Data Retrieval: Fetch records only when session ID and request ID match.
            ds = du.GetOrders(id);

            if (!Page.IsPostBack) // Generate the data grid for UI display.
            {
                GridView1.DataSource = ds.Tables[0];
                GridView1.AutoGenerateColumns = false;

                // Configure data columns for the GridView.
                BoundField BoundFieldOrderNumber = new BoundField();
                BoundField BoundFieldStatus = new BoundField();
                BoundField BoundFieldRequiredDate = new BoundField();
                BoundField BoundFieldShippedDate = new BoundField();

                BoundFieldOrderNumber.DataField = "orderNumber";
                BoundFieldStatus.DataField = "status";
                BoundFieldRequiredDate.DataField = "requiredDate";
                BoundFieldShippedDate.DataField = "shippedDate";

                BoundFieldOrderNumber.HeaderText = "Order Number";
                BoundFieldStatus.HeaderText = "Status";
                BoundFieldRequiredDate.HeaderText = "Required Date";
                BoundFieldShippedDate.HeaderText = "Shipped Date";

                BoundFieldRequiredDate.DataFormatString = "{0:MM/dd/yyyy}";
                BoundFieldShippedDate.DataFormatString = "{0:MM/dd/yyyy}";

                GridView1.Columns.Add(BoundFieldOrderNumber);
                GridView1.Columns.Add(BoundFieldStatus);
                GridView1.Columns.Add(BoundFieldRequiredDate);
                GridView1.Columns.Add(BoundFieldShippedDate);

                GridView1.DataBind();
            }

            // Processing specific Order Details request.
            string orderNumber = Request["orderNumber"];
            if (orderNumber != null)
            {
                try
                {
                    DataSet dsOrderDetails = du.GetOrderDetails(int.Parse(orderNumber));
                    DetailsView1.DataSource = dsOrderDetails.Tables[0];
                    DetailsView1.DataBind();
                    PanelShowDetailSuccess.Visible = true;

                    // Allow customer to download product image securely.
                    string image = dsOrderDetails.Tables[0].Rows[0]["productImage"].ToString();
                    HyperLink1.Text = "Download Product Image";
                    HyperLink1.NavigateUrl = Request.RawUrl + "&image=" + image;
                }
                catch (Exception ex)
                {
                    PanelShowDetailFailure.Visible = true;
                    litErrorDetailMessage.Text = "Error finding order number " + orderNumber + ". Details: " + ex.Message;
                }
            }

            // Handle image download request.
            string target_image = Request["image"];
            if (!string.IsNullOrEmpty(target_image))
            {
                // 🛡️ [SECURE: Path Traversal Prevention]
                // Sanitize input: extract only the filename to prevent directory climbing attacks.
                string safeFileName = Path.GetFileName(target_image);
                FileInfo fi = new FileInfo(Server.MapPath("~/images/products/" + safeFileName));

                if (fi.Exists)
                {
                    lblOutput.Text = fi.FullName;

                    // Map file extensions to MIME types.
                    NameValueCollection imageExtensions = new NameValueCollection();
                    imageExtensions.Add(".jpg", "image/jpeg");
                    imageExtensions.Add(".gif", "image/gif");
                    imageExtensions.Add(".png", "image/png");

                    Response.ContentType = imageExtensions.Get(fi.Extension);
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + fi.Name);
                    Response.TransmitFile(fi.FullName);
                    Response.End();
                }
                else
                {
                    lblOutput.Text = "Image not found.";
                }
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Transform the first column into a functional hyperlink.
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink link = new HyperLink();
                link.Text = e.Row.Cells[0].Text;
                link.NavigateUrl = "Orders.aspx?orderNumber=" + link.Text;
                e.Row.Cells[0].Controls.Add(link);
            }
        }
    }
}