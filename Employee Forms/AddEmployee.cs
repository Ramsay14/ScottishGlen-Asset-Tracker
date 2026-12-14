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

namespace ScottishGlen_Asset_Tracker.Employee_Forms
{
    public partial class AddEmployee : Form
    {
        public AddEmployee()
        {
            InitializeComponent();
        }

        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to manage employee information.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        private void AddEmployee_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            LoadDepartments();
        }


        private void LoadDepartments()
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
                        SELECT departmentID, departmentName
                        FROM AssetTrackingDB.Departments      
                        ORDER BY departmentName;";


                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable departments = new DataTable();
                        adapter.Fill(departments);

                        cmbDepartment.DisplayMember = "departmentName";
                        cmbDepartment.ValueMember = "departmentID";
                        cmbDepartment.DataSource = departments;

                        cmbDepartment.SelectedIndex = -1;
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not retrieve departments from the database: ", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Checks for empty fields
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email) || cmbDepartment.SelectedIndex == -1 || cmbDepartment.SelectedValue == null)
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

            int departmentID = Convert.ToInt32(cmbDepartment.SelectedValue);

            try
            {
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW; Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to insert new asset into the database
                    const string query = @"
                        INSERT INTO AssetTrackingDB.Employees (firstName, lastName, email, departmentID) 
                        VALUES (@FirstName, @LastName, @Email, @DepartmentID)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameters to prevent SQL injection
                        cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 100).Value = firstName;
                        cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 100).Value = lastName;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 255).Value = email;
                        cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;

                        // Executes the query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != 1)
                        {
                            MessageBox.Show("The employee could not be add.", "Insert Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (SqlException ex)
            {
                // Checks if account already exists
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("An employee with this email address already exists.", "Duplicate Employee", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("A database error occured while adding the employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
