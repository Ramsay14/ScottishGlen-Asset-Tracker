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
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadRoles();
        }


        // Method to load employee details into the form
        private void LoadEmployees()
        {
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
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable employees = new DataTable();
                    adapter.Fill(employees);

                    // Displays employee names
                    cmbEmployee.DataSource = employees;
                    cmbEmployee.DisplayMember = "Name";
                    cmbEmployee.ValueMember = "employeeID";

                    cmbEmployee.SelectedIndex = -1;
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
    }
}
