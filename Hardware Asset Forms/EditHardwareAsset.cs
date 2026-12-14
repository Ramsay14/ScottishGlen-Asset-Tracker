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

namespace ScottishGlen_Asset_Tracker.Hardware_Assets_Forms
{
    public partial class EditHardwareAsset : Form
    {
        public EditHardwareAsset(int assetID)
        {
            InitializeComponent();
            hardwareAssetID = assetID;
        }


        // Variable to store asset ID being edited
        private int hardwareAssetID;


        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to manage hardware assets.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        // Event handler for the form load event
        private void EditHardwareAsset_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            LoadEmployees();
            LoadHardwareAsset();
        }

        // Method to load the hardware asset details into the form fields
        private void LoadHardwareAsset()
        {
            if (!AdminNeeded())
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

                    // SQL query to grab assets details and employee assigned to the selected asset
                    const string query = @" 
                        
                        SELECT 
                            hardwareAssetID,
                            systemName,
                            manufacturer,
                            model,
                            hardwareType,
                            IPAddress,
                            purchaseDate,
                            notes,
                            employeeID
                        FROM AssetTrackingDB.HardwareAssets
                        WHERE hardwareAssetID = @hardwareAssetID;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Add parameter to prevent SQL injection
                        cmd.Parameters.AddWithValue("@hardwareAssetID", hardwareAssetID);

                        // Execute the query and read the data
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate the form fields with the asset details
                                txtSystemName.Text = reader["systemName"].ToString();
                                txtManufacturer.Text = reader["manufacturer"].ToString();
                                txtModel.Text = reader["model"].ToString();
                                txtHardwareType.Text = reader["hardwareType"].ToString();
                                txtIPAddress.Text = reader["IPAddress"].ToString();
                                txtPurchaseDate.Text = reader["purchaseDate"].ToString();
                                txtAdditionalNotes.Text = reader["notes"].ToString();
                                cmbEmployee.SelectedValue = Convert.ToInt32(reader["employeeID"]);
                            }                        
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The selected asset could not be found: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }


        // Method to load the list of employees
        private void LoadEmployees()
        {
            if (!AdminNeeded())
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

                    // SQL query to grab employees names and ID
                    const string query = @"
                        SELECT
                            employeeID,
                            firstName + ' ' + lastName AS fullName  
                        FROM AssetTrackingDB.Employees
                        ORDER BY lastName;";

                    // Fills the ComboBox with the employees data
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable Employees = new DataTable();
                        adapter.Fill(Employees);

                        cmbEmployee.DisplayMember = "fullName";
                        cmbEmployee.ValueMember = "employeeID";
                        cmbEmployee.DataSource = Employees;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve employees from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }


        // Event handler for the Save button click event
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            // Checks if all required fields are filled
            if (string.IsNullOrWhiteSpace(txtSystemName.Text) || string.IsNullOrWhiteSpace(txtManufacturer.Text) || string.IsNullOrWhiteSpace(txtModel.Text)
                || string.IsNullOrWhiteSpace(txtHardwareType.Text) || string.IsNullOrWhiteSpace(txtIPAddress.Text) || string.IsNullOrWhiteSpace(txtPurchaseDate.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    // SQL query to update the hardware asset details in the database
                    const string query = @"
                        UPDATE AssetTrackingDB.HardwareAssets
                        SET 
                            systemName = @systemName,
                            manufacturer = @manufacturer,
                            model = @model,
                            hardwareType = @hardwareType,
                            IPAddress = @IPAddress,
                            purchaseDate = @purchaseDate,
                            notes = @notes,
                            employeeID = @employeeID
                        WHERE hardwareAssetID = @hardwareAssetID; ";

                    // Executes the query with parameters and trim to prevent SQL injection
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@systemName", txtSystemName.Text.Trim());
                        cmd.Parameters.AddWithValue("@manufacturer", txtManufacturer.Text.Trim());
                        cmd.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@hardwareType", txtHardwareType.Text.Trim());
                        cmd.Parameters.AddWithValue("@IPAddress", txtIPAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@purchaseDate", txtPurchaseDate.Text.Trim());
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtAdditionalNotes.Text) ? (object)DBNull.Value : txtAdditionalNotes.Text.Trim()); // Allows null values for notes
                        cmd.Parameters.Add("@employeeID", SqlDbType.Int).Value = Convert.ToInt32(cmbEmployee.SelectedValue);
                        cmd.Parameters.Add("@hardwareAssetID",SqlDbType.Int).Value = hardwareAssetID;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Hardware asset edited successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        } 
                        else
                        {
                            MessageBox.Show("No changes were made to the hardware asset.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not update the hardware asset: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Event handler for the Cancel button click event
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Clears all input fields
            txtPurchaseDate.Text = string.Empty;
            txtAdditionalNotes.Text = string.Empty;
            cmbEmployee.SelectedIndex = -1;

            MessageBox.Show("Asset edit cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        } 
    }
}
