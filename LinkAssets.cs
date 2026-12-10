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

        private void LinkAssets_Load(object sender, EventArgs e)
        {
            LoadHardwareAssets();
            LoadSoftwareAssets();
            LoadAssetLinks();
        }

        // Method to load hardware assets from the database
        private void LoadHardwareAssets()
        {
            try
            {
                // Connection string to connect to the SQL Server database
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to retrieve hardware assets from the database
                    const string query =
                        "SELECT hardwareAssetID, CONCAT (systemName, ' - ', manufacturer, ' ', model) AS Hardware " +
                        "FROM AssetTrackingDB.HardwareAssets " +
                        "ORDER BY systemName";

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
            try
            {
                // Connection string to connect to the SQL Server database
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to retrieve software assets from the database
                    const string query =
                        "SELECT softwareAssetID, CONCAT (OSName, ' ', OSVersion, ' - ', manufacturer) AS Software " +
                        "FROM AssetTrackingDB.SoftwareAssets " +
                        "ORDER BY OSName";

                    // SqlDataAdapter fills the DataTable with data from the query
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable hardwareTable = new DataTable();
                        adapter.Fill(hardwareTable);

                        cmbSoftwareAssets.DataSource = hardwareTable;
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
            try
            {
                // Connection string to connect to the SQL Server database
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to retrieve asset links from the database, joining hardware and software assets
                    const string query =
                        "SELECT AssetLinks.linkID AS [Link ID], HardwareAssets.systemName AS [Hardware], HardwareAssets.manufacturer AS [Hardware Manufacturer], HardwareAssets.model AS [Hardware Model], SoftwareAssets.OSName AS [Software], SoftwareAssets.OSVersion AS [OS Version], SoftwareAssets.manufacturer AS [Software Manufacturer], AssetLinks.linkDate AS [Link Date] " +
                        "FROM AssetTrackingDB.AssetLinks " +
                        "INNER JOIN AssetTrackingDB.HardwareAssets ON AssetLinks.hardwareAssetID = HardwareAssets.hardwareAssetID" +
                        "INNER JOIN AssetTrackingDB.SoftwareAssets ON AssetLinks.softwareAssetID = SoftwareAssets.softwareAssetID" +
                        "ORDER BY AssetLinks.linkDate DESC;";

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
    }
}
