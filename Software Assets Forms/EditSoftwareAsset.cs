using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker.Software_Assets_Forms
{
    public partial class EditSoftwareAsset : Form
    {
        public EditSoftwareAsset(int assetID)
        {
            InitializeComponent();
            softwareAssetID = assetID;
        }

        // Variable to store the software asset ID
        private int softwareAssetID;

        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to manage software assets.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        // Event handler for the form load event
        private void EditSoftwareAsset_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            LoadSoftwareAsset();
        }

        // Method to load the software asset details into the form fields
        private void LoadSoftwareAsset()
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
                            softwareAssetID,
                            OSName,
                            OSVersion,
                            manufacturer
                        FROM AssetTrackingDB.SoftwareAssets
                        WHERE softwareAssetID = @softwareAssetID;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Add parameter to prevent SQL injection
                        cmd.Parameters.AddWithValue("@softwareAssetID", softwareAssetID);

                        // Execute the query and read the data
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate the form fields with the asset details
                                txtOSName.Text = reader["OSName"].ToString();
                                txtOSVersion.Text = reader["OSVersion"].ToString();
                                txtManufacturer.Text = reader["manufacturer"].ToString();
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


        // Event handler for the Save button click event
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if all required fields are filled
            if (string.IsNullOrWhiteSpace(txtOSName.Text) || string.IsNullOrWhiteSpace(txtOSVersion.Text) || string.IsNullOrWhiteSpace(txtManufacturer.Text))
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
                            UPDATE AssetTrackingDB.SoftwareAssets
                            SET 
                                OSName = @OSName,
                                OSVersion = @OSVersion,
                                manufacturer = @Manufacturer
                            WHERE softwareAssetID = @softwareAssetID; ";

                    // Executes the query with parameters and trim to prevent SQL injection
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@softwareAssetID", softwareAssetID);
                        cmd.Parameters.AddWithValue("@OSName", txtOSName.Text.Trim());
                        cmd.Parameters.AddWithValue("@OSVersion", txtOSVersion.Text.Trim());
                        cmd.Parameters.AddWithValue("@Manufacturer", txtManufacturer.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Software asset edited successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No changes were made to the software asset.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not update the software asset: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Event handler for the Cancel button click event
        private void btnCancel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Asset edit cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
