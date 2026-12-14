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
using System.Net.Mail;
using System.Linq.Expressions;

namespace ScottishGlen_Asset_Tracker
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }

        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to create accounts.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            LoadEmployees();
            LoadRoles();
        }


        // Method to load employee details into the form
        private void LoadEmployees()
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            try
            {
                // Connection string to connect to the SQL Server database
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to grab employee details
                    const string query = @" 
                        SELECT AssetTrackingDB.Employees.employeeID,
                            CONCAT(AssetTrackingDB.Employees.firstName, ' ', AssetTrackingDB.Employees.lastName) AS Name
                        FROM AssetTrackingDB.Employees
                        WHERE NOT EXISTS
                            (SELECT 1
                            FROM AssetTrackingDB.UserAccounts
                            WHERE AssetTrackingDB.UserAccounts.employeeID = AssetTrackingDB.Employees.employeeID)
                        ORDER BY AssetTrackingDB.Employees.firstName, AssetTrackingDB.Employees.lastName;";


                    // Retrieves employees from database
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable employees = new DataTable();
                        adapter.Fill(employees);

                        // Displays employee names
                        cmbEmployee.DataSource = employees;
                        cmbEmployee.DisplayMember = "Name";
                        cmbEmployee.ValueMember = "employeeID";

                        cmbEmployee.SelectedIndex = -1;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve employees from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Method to display the roles in the ComboBox
        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("ITAdmin");
            cmbRole.Items.Add("Employee");
            cmbRole.SelectedIndex = -1;
        }


        // Method to check that email is in the correct format
        private bool EmailValidation(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email;
            }
            catch (FormatException)
            {
                return false;
            }
        }


        // Event handler for Create Account button
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            // Stores the data in entered fields on the form
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm = txtConfirm.Text.Trim();

            // Checks an employee has been selected
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Checks for empty fields
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirm) || cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Checks email is valid
            if (!EmailValidation(email))
            {
                MessageBox.Show("Please enter a valid email.", "Invalid Email Address", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sets password minimum length and checks it has been met
            if (password.Length < 10)
            {
                MessageBox.Show("Password must contain at least 10 characters.", "Password Too Short", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Checks that the Password and Confirm Password fields match
            if (password != confirm)
            {
                MessageBox.Show("The passwords do not match.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieves selected employee and user role
            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);
            string role = cmbRole.SelectedItem.ToString();

            try
            {
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW; Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to insert new asset into the database
                    const string query = @"
                        INSERT INTO AssetTrackingDB.UserAccounts (employeeID, email, passwordHash, userRole) 
                        VALUES (@EmployeeID, @Email, @Password, @UserRole)";

                    // Generates salted password hash
                    string passwordHash = PasswordHash.HashPassword(password);

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameters to prevent SQL injection
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;
                        cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100).Value = passwordHash;
                        cmd.Parameters.Add("@UserRole", SqlDbType.VarChar, 10).Value = role;

                        // Executes the query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != 1)
                        {
                            MessageBox.Show("The account could not be created.", "Account Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (SqlException ex)
            {
                // Checks if account already exists
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("An account already exists for this employee or email address. ", "Invalid Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("A database error occured while creating your account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An unexpected error occured while creating your account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Event handler for Cancel button
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Clears the form fields
            txtEmail.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtConfirm.Text = string.Empty;
            cmbEmployee.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;

            MessageBox.Show("Account creation cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
