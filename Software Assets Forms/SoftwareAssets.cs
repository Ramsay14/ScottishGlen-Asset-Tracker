using ScottishGlen_Asset_Tracker.Hardware_Assets_Forms;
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
    public partial class SoftwareAssets : Form
    {
        public SoftwareAssets()
        {
            InitializeComponent();
        }

        // Loads the software assets when the form is loaded
        private void StartSoftwareAssets(object sender, EventArgs e)
        {
            // Checks if the user is logged in before allowing access
            if (!Session.LoggedIn)
            {
                MessageBox.Show("Access denied. You must be logged in to access software assets.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            Permissions();
            LoadSoftwareAssets();
        }


        // Sets controls based on user roles
        private void Permissions()
        {
            // Only an admin can see and access these elements
            bool admin = Session.Admin;

            btnAdd.Visible = admin;
            btnEdit.Visible = admin;
            btnDelete.Visible = admin;
        }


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


        // Method to load the software assets from the database
        private void LoadSoftwareAssets(string searchTerm = "")
        {
            // If user is not logged in, no data will be displayed in the data grid view
            if (!Session.LoggedIn)
            {
                dgvSoftwareAssets.DataSource = null;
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

                    // SQL query to grab software assets using search terms and user roles
                    const string query = @" 
                        SELECT  
                            SoftwareAssets.softwareAssetID AS [Asset ID],
                            SoftwareAssets.OSName AS [OS Name],
                            SoftwareAssets.OSVersion AS [OS Version],
                            SoftwareAssets.manufacturer AS [Manufacturer]
                    FROM AssetTrackingDB.SoftwareAssets
                    WHERE 
                        (
                        @Admin = 1 
                        OR EXISTS
                            (
                            SELECT 1
                            FROM AssetTrackingDB.AssetLinks
                            INNER JOIN assetTrackingDB.HardwareAssets
                                ON AssetLinks.hardwareAssetID = HardwareAssets.hardwareAssetID
                            WHERE AssetLinks.softwareAssetID = SoftwareAssets.softwareAssetID
                            AND HardwareAssets.employeeID = @EmployeeID
                            )
                        )
                    AND
                        (
                            SoftwareAssets.softwareAssetID LIKE @SearchTerm OR
                            SoftwareAssets.OSName LIKE @SearchTerm OR
                            SoftwareAssets.OSVersion LIKE @SearchTerm OR
                            SoftwareAssets.manufacturer LIKE @SearchTerm
                        )
                    ORDER BY SoftwareAssets.softwareAssetID;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameter to prevent SQL injection
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm.Trim() + "%");
                        // Passes the users role and employee ID
                        cmd.Parameters.Add("@Admin", SqlDbType.Bit).Value = Session.Admin;
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Session.EmployeeID;

                        // Fills the DataGridView with the software assets data
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable softwareTable = new DataTable();
                            adapter.Fill(softwareTable);
                            dgvSoftwareAssets.DataSource = softwareTable;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve software assets from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler to clear the search box when clicked
        private void txtSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }


        // Event handler to filter the software assets based on the search term
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSoftwareAssets(txtSearch.Text);
        }

        // Event handler to refresh the software assets list
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadSoftwareAssets();
        }

        // Event handler to open the AddSoftwareAsset form
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // If user role is not admin, deny access
            if (!AdminNeeded())
            {
                return;
            }

            using (AddSoftwareAsset addAsset = new AddSoftwareAsset())
            {
                // Auto refreshes data grid view
                if (addAsset.ShowDialog(this) == DialogResult.OK)
                {
                    LoadSoftwareAssets(dgvSoftwareAssets.Text);
                }
            }
        }


        // Event handler to open the EditSoftwareAsset form
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // If user role is not admin, deny access
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if a row has been selected
            if (dgvSoftwareAssets.SelectedRows.Count == 0)
            {
                MessageBox.Show("No asset selected. Please select a software asset to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected asset ID from DataGridView
            int assetID = Convert.ToInt32(dgvSoftwareAssets.SelectedRows[0].Cells["Asset ID"].Value);

            using (EditSoftwareAsset editAsset = new EditSoftwareAsset(assetID))
            {
                // Auto refreshes data grid view
                if (editAsset.ShowDialog(this) == DialogResult.OK)
                {
                    LoadSoftwareAssets(dgvSoftwareAssets.Text);
                }
            }
        }


        // Event handler to delete the selected software asset
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // If user role is not admin, deny access
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if a row has been selected
            if (dgvSoftwareAssets.SelectedRows.Count == 0)
            {
                MessageBox.Show("No asset selected. Please select an asset to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected asset ID from DataGridView
            int assetID = Convert.ToInt32(dgvSoftwareAssets.SelectedRows[0].Cells["Asset ID"].Value);

            // Confirmation dialog for deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this software asset?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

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
                        // SQL query to delete the asset link for the selected asset
                        const string linkQuery = @"
                            DELETE FROM AssetTrackingDB.AssetLinks
                            WHERE softwareAssetID = @AssetID;";

                        using (SqlCommand cmd = new SqlCommand(linkQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@AssetID", assetID);
                            cmd.ExecuteNonQuery();
                        }

                        // SQL query to delete the asset link for the selected asset
                        const string assetQuery = @"
                            DELETE FROM AssetTrackingDB.SoftwareAssets
                            WHERE softwareAssetID = @AssetID;";

                        using (SqlCommand cmd = new SqlCommand(assetQuery, connection, transaction))
                        {
                            // Uses parameter to prevent SQL injection
                            cmd.Parameters.AddWithValue("@AssetID", assetID);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            // Checks if the asset was found and deleted
                            if (rowsAffected != 1)
                            {
                                transaction.Rollback();
                                MessageBox.Show("This asset could not be found.", "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        // Commit both deletions if successful
                        transaction.Commit();
                        MessageBox.Show("Software asset deleted successfully.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadSoftwareAssets(); // Refreshes the DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting the software asset: " + ex.Message, "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
