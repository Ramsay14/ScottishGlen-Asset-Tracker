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
    public partial class LinkAssets : Form
    {
        public LinkAssets()
        {
            InitializeComponent();
        }

        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to link assets.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LinkAssets_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            LoadHardwareAssets();
            LoadSoftwareAssets();
            LoadAssetLinks();
        }

        // Method to load hardware assets from the database
        private void LoadHardwareAssets()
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

                    // SQL query to retrieve hardware assets from the database
                    const string query =@"
                        SELECT hardwareAssetID, CONCAT (systemName, ' - ', manufacturer, ' ', model) AS Hardware
                        FROM AssetTrackingDB.HardwareAssets
                        ORDER BY systemName;";

                    // SqlDataAdapter fills the DataTable with data from the query
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable hardwareTable = new DataTable();
                        adapter.Fill(hardwareTable);

                        cmbHardwareAssets.DataSource = hardwareTable;
                        cmbHardwareAssets.DisplayMember = "Hardware";
                        cmbHardwareAssets.ValueMember = "hardwareAssetID";
                        cmbHardwareAssets.SelectedIndex = -1; // No selection by default
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading hardware assets from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Method to load software assets from the database
        private void LoadSoftwareAssets()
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

                    // SQL query to retrieve software assets from the database
                    const string query = @"
                        SELECT softwareAssetID, CONCAT (OSName, ' ', OSVersion, ' - ', manufacturer) AS Software
                        FROM AssetTrackingDB.SoftwareAssets
                        ORDER BY OSName;";

                    // SqlDataAdapter fills the DataTable with data from the query
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable softwareTable = new DataTable();
                        adapter.Fill(softwareTable);

                        cmbSoftwareAssets.DataSource = softwareTable;
                        cmbSoftwareAssets.DisplayMember = "Software";
                        cmbSoftwareAssets.ValueMember = "softwareAssetID";
                        cmbSoftwareAssets.SelectedIndex = -1; // No selection by default
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading software assets from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Method to load asset links from the database
        private void LoadAssetLinks()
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

                    // SQL query to retrieve asset links from the database, joining hardware and software assets
                    const string query = @"
                        SELECT 
                            AssetLinks.linkID AS [Link ID], HardwareAssets.systemName AS [Hardware], HardwareAssets.manufacturer AS [Hardware Manufacturer], HardwareAssets.model AS [Hardware Model], 
                            SoftwareAssets.OSName AS [Software], SoftwareAssets.OSVersion AS [OS Version], SoftwareAssets.manufacturer AS [Software Manufacturer], AssetLinks.linkDate AS [Link Date]
                        FROM AssetTrackingDB.AssetLinks
                        INNER JOIN AssetTrackingDB.HardwareAssets 
                            ON AssetLinks.hardwareAssetID = HardwareAssets.hardwareAssetID
                        INNER JOIN AssetTrackingDB.SoftwareAssets 
                            ON AssetLinks.softwareAssetID = SoftwareAssets.softwareAssetID
                        ORDER BY AssetLinks.linkDate DESC;";

                    // SqlDataAdapter fills the DataTable with data from the query
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable assetLinksTable = new DataTable();
                        adapter.Fill(assetLinksTable);
                        dgvAssetsLinked.DataSource = assetLinksTable;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading asset links from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Method to save the selected assets that should been linked to the database
        private void SaveAssetLink()
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            // Check that a hardware and software asset has been selected, if not, show an error message and return
            if (cmbHardwareAssets.SelectedIndex == -1 && cmbSoftwareAssets.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both hardware and software assets.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbHardwareAssets.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a hardware asset.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSoftwareAssets.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a software asset.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get the hardware and software asset IDs that have been selected from the combo boxes
                int hardwareID = Convert.ToInt32(cmbHardwareAssets.SelectedValue);
                int softwareID = Convert.ToInt32(cmbSoftwareAssets.SelectedValue);

                // Connection string to connect to the SQL Server database
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to insert a new asset link into the database
                    const string query = @"
                        INSERT INTO AssetTrackingDB.AssetLinks (hardwareAssetID, softwareAssetID)
                        VALUES (@hardwareAssetID, @softwareAssetID);";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Parameters were added to the SQL command to prevent SQL injection
                        cmd.Parameters.Add("@hardwareAssetID", SqlDbType.Int).Value = hardwareID;
                        cmd.Parameters.Add("@softwareAssetID", SqlDbType.Int).Value = softwareID;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected != 1)
                        {
                            MessageBox.Show("The asset link could not be created.", "Insert Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                MessageBox.Show("Hardware and software assets linked successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAssetLinks(); // Refresh the list to show the new link

                cmbHardwareAssets.SelectedIndex = -1; // Reset the hardware asset selection
                cmbSoftwareAssets.SelectedIndex = -1; // Reset the software asset selection
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("These assets are already linked.", "Asset Link Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Error saving asset link to the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Event handler for the "Link Assets" button click event. Calls the SaveAssetLink method to save the selected assets to the database
        private void btnLinkAssets_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            SaveAssetLink();
        }


        // Event handler for the "Refresh" button click event. Calls the load methods to refresh the data displayed
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHardwareAssets();
            LoadSoftwareAssets();
            LoadAssetLinks();
        }
    }
}
