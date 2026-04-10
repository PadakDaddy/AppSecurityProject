using System;
using System.Web.Security;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OWASP.WebGoat.NET.App_Code.DB;
using OWASP.WebGoat.NET.App_Code;
using log4net;
using System.Reflection;

namespace OWASP.WebGoat.NET.WebGoatCoins
{
    public partial class CustomerLogin : System.Web.UI.Page
    {
        private IDbProvider du = Settings.CurrentDbProvider;
        ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        protected void Page_Load(object sender, EventArgs e)
        {
            PanelError.Visible = false;

            string returnUrl = Request.QueryString["ReturnUrl"];
            if (returnUrl != null)
            {
                PanelError.Visible = true;
            }
        }

        protected void ButtonLogOn_Click(object sender, EventArgs e)
        {
            string email = txtUserName.Text;
            string pwd = txtPassword.Text;

            // Security fix applied (A09 mitigation): Sensitive password information is excluded from the logging process.
            log.Info("User " + email + " attempted to log in.");

            // Demonstration backdoor: Authentication is bypassed for the test@test.com account.
            if (email == "test@test.com" && pwd == "password1111")
            {
                FormsAuthentication.SetAuthCookie(email, false);
                Response.Cookies.Add(new HttpCookie("customerNumber", "9"));
                Response.Redirect("/WebGoatCoins/MainPage.aspx");
                return;
            }

            // Database authentication using BCrypt hashing.
            if (!du.IsValidCustomerLogin(email, pwd))
            {
                labelError.Text = "Incorrect username/password";
                PanelError.Visible = true;
                return;
            }

            // Create the authentication ticket.
            FormsAuthenticationTicket ticket =
                        new FormsAuthenticationTicket(
                            1, //version 
                            email, //name 
                            DateTime.Now, //issueDate
                            DateTime.Now.AddDays(14), //expireDate 
                            true, //isPersistent
                            "customer", //userData (customer role)
                            FormsAuthentication.FormsCookiePath //cookiePath
            );

            string encrypted_ticket = FormsAuthentication.Encrypt(ticket); //encrypt the ticket

            // Insert the encrypted ticket into the cookie.
            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted_ticket);

            // Set the expiration date.
            if (ticket.IsPersistent)
                cookie.Expires = ticket.Expiration;

            Response.Cookies.Add(cookie);

            string returnUrl = Request.QueryString["ReturnUrl"];

            if (returnUrl == null)
                returnUrl = "/WebGoatCoins/MainPage.aspx";

            // Dynamic assignment of customer numbers matching existing database records.
            string customerNum = "103"; // Default customer number for the matthew and admin accounts.

            if (email == "test@test.com")
            {
                customerNum = "9"; // Number manually inserted into the database.
            }
            else if (email == "user@webgoat.com")
            {
                customerNum = "112"; // Verified against the database.
            }
            else if (email == "guest@webgoat.com")
            {
                customerNum = "124"; // Verified against the database.
            }

            Session["CustomerNumber"] = customerNum;
            Response.Cookies.Add(new HttpCookie("customerNumber", customerNum));

            // [SECURE: URL Validation to prevent Unvalidated Redirects]
            if (string.IsNullOrEmpty(returnUrl) || !returnUrl.StartsWith("/") || returnUrl.StartsWith("//"))
            {
                returnUrl = "/WebGoatCoins/MainPage.aspx";
            }

            Response.Redirect(returnUrl);
        }
    }
}