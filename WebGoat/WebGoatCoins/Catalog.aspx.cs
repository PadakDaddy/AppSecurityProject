using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using OWASP.WebGoat.NET.App_Code.DB;
using OWASP.WebGoat.NET.App_Code;

namespace OWASP.WebGoat.NET.WebGoatCoins
{
    public partial class Catalog : System.Web.UI.Page
    {
        private IDbProvider du = Settings.CurrentDbProvider;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayAllProducts();
            }
        }

        private void DisplayAllProducts()
        {
            lblOutput.Text = ""; 
            DataSet ds = du.GetProductsAndCategories();

            if (ds != null && ds.Tables.Contains("categories"))
            {
                foreach (DataRow catRow in ds.Tables["categories"].Rows)
                {
                    lblOutput.Text += "<p/><h2 class='title-regular-2 clearfix'>Category: " + Server.HtmlEncode(catRow["catName"].ToString()) + "</h2><hr/><p/>\n";

                    foreach (DataRow prodRow in catRow.GetChildRows("cat_prods"))
                    {
                        RenderProductHtml(prodRow);
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblOutput.Text = "";
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                DisplayAllProducts();
                return;
            }

            DataSet ds = du.GetProductsBySearch(keyword);

            if (ds != null && ds.Tables.Contains("products") && ds.Tables["products"].Rows.Count > 0)
            {
                // Fix: Stop XSS. Encode the search keyword so scripts become safe text.
                lblOutput.Text = "<h3 style='color:#2c3e50;'>🔎 Search Results for: '" + Server.HtmlEncode(keyword) + "'</h3><hr/>";
                foreach (DataRow prodRow in ds.Tables["products"].Rows)
                {
                    RenderProductHtml(prodRow);
                }
            }
            else
            {
                // Fix: Stop XSS. Encode the keyword even in error messages.
                lblOutput.Text = "<p style='color:red; font-weight:bold; margin-top:20px;'>No products found matching: '" + Server.HtmlEncode(keyword) + "'</p>";
            }
        }

        private void RenderProductHtml(DataRow prodRow)
        {
            try
            {
                string imgFile = prodRow["productImage"].ToString();
                string pName = prodRow["productName"].ToString();
                string pCode = prodRow["productCode"].ToString();

                lblOutput.Text += "<div class='product' align='center' style='display:inline-block; margin:10px; border:1px solid #eee; padding:10px; width:180px; vertical-align:top;'>\n";
                lblOutput.Text += "<img src='./images/products/" + imgFile + "' style='max-width:120px; height:auto;'/><br/>\n";

                // Fix: Stop XSS. Encode product names from the database.
                lblOutput.Text += "<div style='margin-top:10px; height:40px;'><strong>" + Server.HtmlEncode(pName) + "</strong></div>\n";

                // Fix: Stop XSS in links. Use UrlEncode for URL parameters.
                lblOutput.Text += "<a href=\"ProductDetails.aspx?productNumber=" + Server.UrlEncode(pCode) + "\" class='button-small'>\n"; 
                lblOutput.Text += "🔍 More Info\n";
                lblOutput.Text += "</a>\n";
                lblOutput.Text += "</div>\n";
            }
            catch (Exception ex)
            {
                lblOutput.Text += "";
            }
        }
    }
}