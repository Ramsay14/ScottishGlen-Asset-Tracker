using ScottishGlen_Asset_Tracker.Employee_Forms;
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

namespace ScottishGlen_Asset_Tracker.Hardware_Assets_Forms
{
    public partial class HardwareAssets : Form
    {
        public HardwareAssets()
        {
            InitializeComponent();
        }

        // Loads the hardware assets when the form is loaded
        private void StartHardwareAssets(object sender, EventArgs e)
        {
            // Checks if the user is logged in before allowing access
            if (!Session.LoggedIn) 
            {
                MessageBox.Show("Access denied. You must be logged in to access hardware assets.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            Permissions();
            LoadHardwareAssets();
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
                MessageBox.Show("Access denied. You do not have the required permissions to manage hardware assets.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        // Method to load the hardware assets from the database
        private void LoadHardwareAssets(string searchTerm = "")
        {
            // If user is not logged in, no data will be displayed in the data grid view
            if (!Session.LoggedIn)
            {
                dgvHardwareAssets.DataSource = null;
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

                    // SQL query to grab hardware assets and employee using search terms and user roles
                    const string query = @" 
                        SELECT  
                            HardwareAssets.hardwareAssetID AS [Asset ID],
                            HardwareAssets.systemName AS [System Name],
                            HardwareAssets.manufacturer AS [Manufacturer],
                            HardwareAssets.model AS [Model],
                            HardwareAssets.hardwareType AS [Hardware Type],
                            HardwareAssets.IPAddress AS [IP Address],
                            HardwareAssets.purchaseDate AS [Purchase Date],
                            HardwareAssets.notes AS [Notes],
                            Employees.firstName + ' ' + Employees.lastName AS [Assigned To]
                    FROM AssetTrackingDB.HardwareAssets
                    INNER JOIN AssetTrackingDB.Employees ON HardwareAssets.employeeID = Employees.employeeID
                    WHERE
                        (@Admin = 1 OR HardwareAssets.employeeID = @EmployeeID)
                        AND
                        (HardwareAssets.systemName LIKE @SearchTerm OR
                        HardwareAssets.manufacturer LIKE @SearchTerm OR
                        HardwareAssets.model LIKE @SearchTerm OR
                        HardwareAssets.hardwareType LIKE @SearchTerm OR
                        HardwareAssets.IPAddress LIKE @SearchTerm OR
                        Employees.firstName + ' ' + Employees.lastName LIKE @SearchTerm) 
                    ORDER BY HardwareAssets.hardwareAssetID;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameter to prevent SQL injection
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm.Trim() + "%");
                        // Passes the users role and employee ID
                        cmd.Parameters.Add("@Admin", SqlDbType.Bit).Value = Session.Admin;
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Session.EmployeeID;

                        // Fills the DataGridView with the hardware assets data
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable hardwareTable = new DataTable();
                            adapter.Fill(hardwareTable);
                            dgvHardwareAssets.DataSource = hardwareTable;
                        }
                    }
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve hardware assets from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Event handler to clear the search box when clicked
        private void txtSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }


        // Event handler to filter the hardware assets based on the search term
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadHardwareAssets(txtSearch.Text);
        }


        // Event handler to reload the hardware assets
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadHardwareAssets();
        }


        // Event handler to open the AddHardwareAsset form
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            using (AddHardwareAsset addAsset = new AddHardwareAsset())
            {
                // Auto refreshes data grid view
                if (addAsset.ShowDialog(this) == DialogResult.OK)
                {
                    LoadHardwareAssets(dgvHardwareAssets.Text);
                }
            }
        }


        // Event handler to open the EditHardwareAsset form
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if a row has been selected
            if (dgvHardwareAssets.SelectedRows.Count == 0)
            {
                MessageBox.Show("No asset selected. Please select an hardware asset to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected asset ID from DataGridView
            int assetID = Convert.ToInt32(dgvHardwareAssets.SelectedRows[0].Cells["Asset ID"].Value);

            using (EditHardwareAsset editAsset = new EditHardwareAsset(assetID))
            {
                // Auto refreshes data grid view
                if (editAsset.ShowDialog(this) == DialogResult.OK)
                {
                    LoadHardwareAssets(dgvHardwareAssets.Text);
                }
            }
        }


        // Event handler to delete the selected hardware asset
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if a row has been selected
            if (dgvHardwareAssets.SelectedRows.Count == 0)
            {
                MessageBox.Show("No asset selected. Please select an asset to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected asset ID from DataGridView
            int assetID = Convert.ToInt32(dgvHardwareAssets.SelectedRows[0].Cells["Asset ID"].Value);

            // Confirmation dialog for deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this hardware asset?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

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
                            WHERE hardwareAssetID = @AssetID;";

                        using (SqlCommand cmd = new SqlCommand(linkQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@AssetID", assetID);
                            cmd.ExecuteNonQuery();
                        }

                        // SQL query to delete the asset link for the selected asset
                        const string assetQuery = @"
                            DELETE FROM AssetTrackingDB.HardwareAssets
                            WHERE hardwareAssetID = @AssetID;";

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
                        MessageBox.Show("Hardware asset deleted successfully.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadHardwareAssets(); // Refreshes the DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting the hardware asset: " + ex.Message, "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
