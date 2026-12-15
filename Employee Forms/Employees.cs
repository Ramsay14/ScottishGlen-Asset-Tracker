using ScottishGlen_Asset_Tracker.Hardware_Assets_Forms;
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

namespace ScottishGlen_Asset_Tracker.Employee_Forms
{
    public partial class Employees : Form
    {
        public Employees()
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

        private void Employees_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            LoadEmployees();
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
                        SELECT 
                            Employees.employeeID AS [Employee ID],
                            Employees.firstName AS [First Name],
                            Employees.lastName AS [Last Name],
                            Employees.email AS [Email],
                            Departments.departmentName AS [Department],
                            UserAccounts.userRole AS [Role]
                        FROM AssetTrackingDB.Employees
                        INNER JOIN AssetTrackingDB.Departments ON Employees.departmentID = Departments.departmentID
                        LEFT JOIN AssetTrackingDB.UserAccounts ON Employees.employeeID = UserAccounts.employeeID
                        WHERE 
                            Employees.firstName LIKE @SearchTerm OR 
                            Employees.lastName LIKE @SearchTerm OR
                            CONCAT (Employees.firstName, ' ', Employees.lastName) LIKE @SearchTerm OR 
                            Departments.departmentName LIKE @SearchTerm OR 
                            UserAccounts.userRole LIKE @SearchTerm         
                        ORDER BY Employees.lastName, Employees.firstName;";


                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, -1).Value = "%" + searchTerm.Trim() + "%";

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable employees = new DataTable();
                            adapter.Fill(employees);

                            dgvEmployees.DataSource = employees;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve employees from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            LoadEmployees(txtSearch.Text);
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadEmployees();
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            using (AddEmployee addEmployee = new AddEmployee())
            {
                // Auto refreshes data grid view
                if (addEmployee.ShowDialog(this) == DialogResult.OK)
                {
                    LoadEmployees(dgvEmployees.Text);
                }
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            // Checks if a row has been selected
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("No employee selected. Please select an employees details to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected asset ID from DataGridView
            int employeeID = Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["Employee ID"].Value);

            using (EditEmployee editEmployee = new EditEmployee(employeeID))
            {
                // Auto refreshes data grid view
                if (editEmployee.ShowDialog(this) == DialogResult.OK)
                {
                    LoadEmployees(dgvEmployees.Text);
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if a row has been selected
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("No employee selected. Please select an employee to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected employee ID and name from DataGridView
            int employeeID = Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["Employee ID"].Value);
            string firstName = dgvEmployees.SelectedRows[0].Cells["First Name"].Value.ToString();
            string lastName = dgvEmployees.SelectedRows[0].Cells["Last Name"].Value.ToString();

            // Prevents user from deleting themselves
            if (employeeID == Session.EmployeeID)
            {
                MessageBox.Show("You cannot delete your own employee record.", "Deletion Prevented", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmation dialog for deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this employee record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            //
            if (result != DialogResult.Yes)
            {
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

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Checks for assigned assets for the employee
                        const string checkQuery = @"
                            SELECT COUNT(*)
                            FROM AssetTrackingDB.HardwareAssets
                            WHERE employeeID = @EmployeeID;";

                        using (SqlCommand cmd = new SqlCommand(checkQuery, connection, transaction))
                        {
                            cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;

                            int assignedAssets = Convert.ToInt32(cmd.ExecuteScalar());
                            
                            if (assignedAssets > 0)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Employee still has assets assigned to them. You must reassign their asset before deleting the employee.", "Deletion Prevention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        // SQL query to delete the employees account
                        const string deleteAccountQuery = @"
                            DELETE FROM AssetTrackingDB.UserAccounts
                            WHERE employeeID = @EmployeeID;";

                        using (SqlCommand cmd = new SqlCommand(deleteAccountQuery, connection, transaction))
                        {
                            // Uses parameter to prevent SQL injection
                            cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;
                            cmd.ExecuteNonQuery();
                        }

                        // SQL query to delete the employees records
                        const string deleteEmployeeQuery = @"
                            DELETE FROM AssetTrackingDB.Employees
                            WHERE employeeID = @EmployeeID;";

                        using (SqlCommand cmd = new SqlCommand(deleteEmployeeQuery, connection, transaction))
                        {
                            // Uses parameter to prevent SQL injection
                            cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected != 1)
                            {
                                transaction.Rollback(); // Prevents a partial deletion
                                MessageBox.Show("Employee could not be deleted.", "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Commit both deletions if successful
                        transaction.Commit();
                    }
                }
                MessageBox.Show("Employee deleted successfully.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadEmployees(dgvEmployees.Text); // Refreshes the DataGridView
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("This employee cannot be deleted.", "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } 
                else
                {
                    MessageBox.Show("A database error occurred while deleting the employee.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            using (CreateAccount createAccount = new CreateAccount())
            {
                // Auto refreshes data grid view
                if (createAccount.ShowDialog(this) == DialogResult.OK)
                {
                    LoadEmployees(dgvEmployees.Text);
                }
            }
        }
    }
}
