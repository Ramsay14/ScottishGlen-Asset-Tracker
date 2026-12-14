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
    public partial class EditEmployee : Form
    {
        // Variable to store asset ID being edited
        private int employeeID;

        public EditEmployee(int employeeID)
        {
            InitializeComponent();
            this.employeeID = employeeID;
        }

        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to edit employee information.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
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

        // Method to load employee details into the form
        private void LoadEmployees(string searchTerm = "")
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
                        SELECT firstName, lastName, email, departmentID
                        FROM AssetTrackingDB.Employees
                        WHERE employeeID = @EmployeeID;";


                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstName.Text = reader["firstName"].ToString();
                                txtLastName.Text = reader["lastName"].ToString();
                                txtEmail.Text = reader["email"].ToString();

                                cmbDepartment.SelectedValue = Convert.ToInt32(reader["departmentID"]);
                            }
                            else
                            {
                                MessageBox.Show("This employee could not be found.","Emloyee Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not retrieve employee information from the database: ", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }


        private void EditEmployee_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            LoadDepartments();
            LoadEmployees();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
