using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your email address and password.");
                return;
            }
            else if (string.IsNullOrWhiteSpace(email)) {
                MessageBox.Show("Please enter your email address.");
                return;
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.");
                return;
            }

            try
            {
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW; Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to get users account
                    const string query =@"
                        SELECT (userID, employeeID, email, passwordHash, userRole)
                        FROM AssetTrackingDB.UserAccounts
                        WHERE email = @Email";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameters to prevent SQL injection
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowLoginError();
                                return;
                            }

                            string storedHash = reader["passwordHash"].ToString();
                            bool passwordValid = PasswordHash.VerifyPassword(password, storedHash);

                            if (!passwordValid)
                            {
                                ShowLoginError();
                                return;
                            }

                            int userID = Convert.ToInt32(reader["userID"]);
                            int employeeID = Convert.ToInt32(reader["employeeID"]);
                            string accountEmail = reader["email"].ToString();
                            string userRole = reader["userRole"].ToString();

                            if (userRole != "ITAdmin" &&  userRole != "Employee")
                            {
                                ShowLoginError();
                                return;
                            }

                            AppSession.StartSession(userID, employeeID, accountEmail, userRole);
                        }
                    }
                }

                txtPassword.Clear();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception)
            {
                AppSession.ClearSession();
                MessageBox.Show("An error occured when logging in.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnExit_Click(object sender, EventArgs e)
        {

        }

        
    }
}
