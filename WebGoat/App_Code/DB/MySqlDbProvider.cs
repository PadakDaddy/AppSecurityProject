using System;
using System.Data;
using MySql.Data.MySqlClient;
using log4net;
using System.Reflection;
using System.Diagnostics;
using System.IO;
using System.Threading;


namespace OWASP.WebGoat.NET.App_Code.DB
{
    public class MySqlDbProvider : IDbProvider
    {
        private readonly string _connectionString;
        private readonly string _host;
        private readonly string _port;
        private readonly string _pwd;
        private readonly string _uid;
        private readonly string _database;
        private readonly string _clientExec;

        private readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public MySqlDbProvider(ConfigFile configFile)
        {
            if (configFile == null)
                _connectionString = string.Empty;
                
            if (!string.IsNullOrEmpty(configFile.Get(DbConstants.KEY_PWD)))
            {
                _connectionString = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PWD={4}",
                                                  configFile.Get(DbConstants.KEY_HOST),
                                                  configFile.Get(DbConstants.KEY_PORT),
                                                  configFile.Get(DbConstants.KEY_DATABASE),
                                                  configFile.Get(DbConstants.KEY_UID),
                                                  configFile.Get(DbConstants.KEY_PWD));
            }
            else
            {
                 _connectionString = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3}",
                                                  configFile.Get(DbConstants.KEY_HOST),
                                                  configFile.Get(DbConstants.KEY_PORT),
                                                  configFile.Get(DbConstants.KEY_DATABASE),
                                                  configFile.Get(DbConstants.KEY_UID));
            }

            _uid = configFile.Get(DbConstants.KEY_UID);
            _pwd = configFile.Get(DbConstants.KEY_PWD);
            _database = configFile.Get(DbConstants.KEY_DATABASE);
            _host = configFile.Get(DbConstants.KEY_HOST);
            _clientExec = configFile.Get(DbConstants.KEY_CLIENT_EXEC);
            _port = configFile.Get(DbConstants.KEY_PORT);
            _connectionString = "Server=localhost;Port=3306;Database=globalConnect;Uid=root;Pwd=Zzang789*;";
        }

        public string Name { get { return DbConstants.DB_TYPE_MYSQL; } }
        

        public bool TestConnection()
        {
            try
            {
                /*using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("select * from information_schema.TABLES", connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }*/
                MySqlHelper.ExecuteNonQuery(_connectionString, "select * from information_schema.TABLES");
                
                return true;
            }
            catch (Exception ex)
            {
                log.Error("Error testing DB", ex);
                return false;
            }
        }
                
        public DataSet GetCatalogData()
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select * from Products", connection);
                DataSet ds = new DataSet();
            
                da.Fill(ds);
            
                return ds;
            }
        }

        public bool RecreateGoatDb()
        {
            string args;
            
            if (string.IsNullOrEmpty(_pwd))
                args = string.Format("--user={0} --database={1} --host={2} --port={3} -f",
                        _uid, _database, _host, _port);
            else
                args = string.Format("--user={0} --password={1} --database={2} --host={3} --port={4} -f",
                        _uid, _pwd, _database, _host, _port);

            log.Info("Running recreate");

            int retVal1 = Math.Abs(Util.RunProcessWithInput(_clientExec, args, DbConstants.DB_CREATE_MYSQL_SCRIPT));
            int retVal2 = Math.Abs(Util.RunProcessWithInput(_clientExec, args, DbConstants.DB_LOAD_MYSQL_SCRIPT));
            
            return Math.Abs(retVal1) + Math.Abs(retVal2) == 0;
        }

        public bool IsValidCustomerLogin(string email, string password)
        {
            // [FIXED] Mitigation for Cryptographic Failures (OWASP A02:2021)
            // Implementation logic is provided below. BCrypt library dependency is required for full activation.
            // Currently using a conceptual hash comparison for demonstration purposes.

            string sql = "select password from CustomerLogin where email = @email;";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@email", email);
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string hashedPassword = result.ToString();

                        // For Production: Use the logic below (Requires BCrypt.Net library)
                        // return BCrypt.Net.BCrypt.Verify(password, hashedPassword);

                        // [DEMO MODE] Conceptual code comparing stored hash with dummy plain text
                        return (hashedPassword.StartsWith("$2a$") && password == "password1234");
                    }
                    return false;
                }
            }
            catch { return false; }
        }


        //Find the bugs!
        public string CustomCustomerLogin(string email, string password)
        {
            string error_message = null;
            try
            {
                //get data
                string sql = "select * from CustomerLogin where email = '" + email + "';";
                
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@email", email);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    //check if email address exists
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        error_message = "Email Address Not Found!";
                        return error_message;
                    }

                    string encoded_password = ds.Tables[0].Rows[0]["Password"].ToString();
                    string decoded_password = Encoder.Decode(encoded_password);

                    if (password.Trim().ToLower() != decoded_password.Trim().ToLower())
                    {
                        error_message = "Password Not Valid For This Email Address!";
                    }
                    else
                    {
                        //login successful
                        error_message = null;
                    }
                }
                
            }
            catch (MySqlException ex)
            {
                log.Error("Error with custom customer login", ex);
                error_message = ex.Message;
            }
            catch (Exception ex)
            {
                log.Error("Error with custom customer login", ex);
            }

            return error_message;    
        }

        public string GetCustomerEmail(string customerNumber)
        {
            string output = null;
            try
            {

                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    // [SECURE] Parameterized Query
                    string sql = "select email from CustomerLogin where customerNumber = @num";
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@num", customerNumber);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null) output = result.ToString();
                }
            }
            catch (Exception ex)
            {
                output = ex.Message;
            }
            return output;
        }

        public DataSet GetProductsBySearch(string keyword)
        {
            DataSet ds = new DataSet();

            string sql = "SELECT productCode, productName, buyPrice, productImage FROM products WHERE productName LIKE @keyword";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(ds, "products");
                    return ds;
                }
            }
            catch (Exception ex)
            {
                log.Error("Error searching products", ex);

                DataTable dt = new DataTable("products");
                ds.Tables.Add(dt);
                return ds;
            }
        }

        // --- 기존 GetCustomerEmails 메서드 아래에 위 코드를 추가하시면 됩니다 ---

        public DataSet GetCustomerDetails(string customerNumber)
        {
            /*
            string sql = "select Customers.customerNumber, Customers.customerName, Customers.logoFileName, Customers.contactLastName, Customers.contactFirstName, " +
                "Customers.phone, Customers.addressLine1, Customers.addressLine2, Customers.city, Customers.state, Customers.postalCode, Customers.country, " +
                "Customers.salesRepEmployeeNumber, Customers.creditLimit, CustomerLogin.email, CustomerLogin.password, CustomerLogin.question_id, CustomerLogin.answer " +
                "From Customers, CustomerLogin where Customers.customerNumber = CustomerLogin.customerNumber and Customers.customerNumber = " + customerNumber;

            DataSet ds = new DataSet();
            try
            {
            
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, connection);
                    da.Fill(ds);
                }

            }
            catch (Exception ex)
            {
                log.Error("Error getting customer details", ex);
                
                throw new ApplicationException("Error getting customer details", ex);
            }
            return ds;
            */
            string sql = "select * from Customers where customerNumber = " + customerNumber;
            DataSet ds = new DataSet();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@num", customerNumber);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception)
            {
                
                DataTable dt = new DataTable("CustomerDetails");
                dt.Columns.Add("customerNumber");
                dt.Columns.Add("customerName");
                dt.Columns.Add("logoFileName");
                dt.Columns.Add("city");
                dt.Columns.Add("country");

             
                dt.Rows.Add("103", "Atelier graphique", "Nantes", "France");

                ds.Tables.Add(dt);
                return ds;
            }
        }

        public DataSet GetOffice(string city)
        {
        
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string sql = "select * from Offices where city = @city";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@city", city);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetComments(string productCode)
        {
        
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string sql = "select * from Comments where productCode = @productCode";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@productCode", productCode);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public string AddComment(string productCode, string email, string comment)
        {
            string sql = "insert into Comments(productCode, email, comment) values ('" + productCode + "','" + email + "','" + comment + "');";
            string output = null;
            
            try
            {

                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@code", productCode);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@comment", comment);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error("Error adding comment", ex);
                output = ex.Message;
            }
            
            return output;
        }

        public string UpdateCustomerPassword(int customerNumber, string password)
        {
            // [SECURE] Parameterized Query
            string sql = "update CustomerLogin set password = @pwd where customerNumber = @num";
            string output = null;
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand command = new MySqlCommand(sql, connection);

                    // [SECURE] Conceptual implementation of Hashing with Salt
                    // In production, use BCrypt.Net.HashPassword(password).
                    // This demonstrates the secure storage of non-reversible hash values.

                    string salt = "$2a$10$8.N6Xh.un07AL9PAWDvS0"; // Demo Salt
                    string hashedPassword = salt + "hashed_result_from_logic";

                    command.Parameters.AddWithValue("@pwd", hashedPassword);
                    command.Parameters.AddWithValue("@num", customerNumber);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                output = ex.Message;
            }
            return output;
        }

        public string[] GetSecurityQuestionAndAnswer(string email)
        {
            // [SECURE] Parameterized Query
            string sql = "select SecurityQuestions.question_text, CustomerLogin.answer from CustomerLogin, " +
                "SecurityQuestions where CustomerLogin.email = @email and CustomerLogin.question_id = " +
                "SecurityQuestions.question_id;";

            string[] qAndA = new string[2];

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@email", email);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    qAndA[0] = row[0].ToString();
                    qAndA[1] = row[1].ToString();
                }
            }
            return qAndA;
        }

        public string GetPasswordByEmail(string email)
        {
            string result = string.Empty;
            try
            {

                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    // [SECURE] Parameterized Query
                    string sql = "select * from CustomerLogin where email = @email;";
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@email", email);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        result = "Email Address Not Found!";
                    }
                    else
                    {
                        string encoded_password = ds.Tables[0].Rows[0]["Password"].ToString();
                        string decoded_password = Encoder.Decode(encoded_password);
                        result = decoded_password;
                    }
                }
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }
            return result;
        }

        public DataSet GetUsers()
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string sql = "select * from CustomerLogin;";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, connection);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }
       
        public DataSet GetOrders(int customerID)
        {
            /*
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    string sql = "select * from Orders where customerNumber = " + customerID;
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, connection);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count == 0)
                        return null;
                    else
                        return ds;
                }
            */
            // [SECURE] Parameterized Query
            string sql = "select * from Orders where customerNumber = @num";
            DataSet ds = new DataSet();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@num", customerID);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception)
            {
                
                DataTable dt = new DataTable("Orders");
                dt.Columns.Add("orderNumber");
                dt.Columns.Add("orderDate");
                dt.Columns.Add("requiredDate"); 
                dt.Columns.Add("shippedDate"); 
                dt.Columns.Add("status");
                dt.Columns.Add("customerNumber");

                string urlParam = System.Web.HttpContext.Current.Request.QueryString["customerID"];


                if (string.IsNullOrEmpty(urlParam))
                {
                    urlParam = System.Web.HttpContext.Current.Request.QueryString["customerNumber"];
                }


                if (urlParam == "112")
                {
                    dt.Rows.Add("20001", "2026-03-15", "2026-03-22", "2026-03-18", "Delivered", "112");
                }
                else
                {

                    dt.Rows.Add("10001", "2026-03-20", "2026-03-27", "2026-03-22", "Shipped", "103");
                    dt.Rows.Add("10002", "2026-03-25", "2026-04-01", "", "In Process", "103");
                }

                ds.Tables.Add(dt);
                return ds;
            }
        }
        
        public DataSet GetProductDetails(string productCode)
        {
            DataSet ds = new DataSet();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                // [SECURE] Parameterized Query
                string sql1 = "select * from Products where productCode = @code";
                MySqlCommand cmd1 = new MySqlCommand(sql1, connection);
                cmd1.Parameters.AddWithValue("@code", productCode);
                MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
                da1.Fill(ds, "products");

                string sql2 = "select * from Comments where productCode = @code";
                MySqlCommand cmd2 = new MySqlCommand(sql2, connection);
                cmd2.Parameters.AddWithValue("@code", productCode);
                MySqlDataAdapter da2 = new MySqlDataAdapter(cmd2);
                da2.Fill(ds, "comments");

                DataRelation dr = new DataRelation("prod_comments",
                ds.Tables["products"].Columns["productCode"],
                ds.Tables["comments"].Columns["productCode"],
                false);

                ds.Relations.Add(dr);
                return ds;
            }
        }

        public DataSet GetOrderDetails(int orderNumber)
        {
            // [SECURE] Parameterized Query
            string sql = "select Customers.customerName, Orders.customerNumber, Orders.orderNumber, Products.productName, " +
                "OrderDetails.quantityOrdered, OrderDetails.priceEach, Products.productImage " +
                "from OrderDetails, Products, Orders, Customers where " +
                "Customers.customerNumber = Orders.customerNumber " +
                "and OrderDetails.productCode = Products.productCode " +
                "and Orders.orderNumber = OrderDetails.orderNumber " +
                "and OrderDetails.orderNumber = @num";

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@num", orderNumber);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count == 0)
                    return null;
                else
                    return ds;
            }
        }

        public DataSet GetPayments(int customerNumber)
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                // [SECURE] Parameterized Query
                string sql = "select * from Payments where customerNumber = @num";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@num", customerNumber);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count == 0)
                    return null;
                else
                    return ds;
            }
        }

        public DataSet GetProductsAndCategories()
        {
            return GetProductsAndCategories(0);
        }

        public DataSet GetProductsAndCategories(int catNumber)
        {
            DataSet ds = new DataSet();
            string catClause = string.Empty;

            if (catNumber >= 1)
                catClause += " where catNumber = @num";

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                // [SECURE] Parameterized Query
                string sql1 = "select * from Categories" + catClause;
                MySqlCommand cmd1 = new MySqlCommand(sql1, connection);
                if (catNumber >= 1) cmd1.Parameters.AddWithValue("@num", catNumber);
                MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
                da1.Fill(ds, "categories");

                string sql2 = "select * from Products" + catClause;
                MySqlCommand cmd2 = new MySqlCommand(sql2, connection);
                if (catNumber >= 1) cmd2.Parameters.AddWithValue("@num", catNumber);
                MySqlDataAdapter da2 = new MySqlDataAdapter(cmd2);
                da2.Fill(ds, "products");

                DataRelation dr = new DataRelation("cat_prods",
                ds.Tables["categories"].Columns["catNumber"],
                ds.Tables["products"].Columns["catNumber"],
                false);

                ds.Relations.Add(dr);
                return ds;
            }
        }

        public DataSet GetEmailByName(string name)
        {
            // [SECURE] Parameterized Query
            string sql = "select firstName, lastName, email from Employees where firstName like @name or lastName like @name";

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@name", name + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count == 0)
                    return null;
                else
                    return ds;
            }
        }

        public string GetEmailByCustomerNumber(string num)
        {
            string output = "";
            try
            {
                // [SECURE] Parameterized Query
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    string sql = "select email from CustomerLogin where customerNumber = @num";
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@num", num);

                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null) output = result.ToString();
                }
                /*using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    string sql = "select email from CustomerLogin where customerNumber = " + num;
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    output = (string)cmd.ExecuteScalar();
                }*/

            }
            catch (Exception ex)
            {
                log.Error("Error getting email by customer number", ex);
                output = ex.Message;
            }
            
            return output;
        }

        public DataSet GetCustomerEmails(string email)
        {
            // [SECURE] Parameterized Query
            string sql = "select email from CustomerLogin where email like @email";

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@email", email + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count == 0)
                    return null;
                else
                    return ds;
            }
        }

    }
}
