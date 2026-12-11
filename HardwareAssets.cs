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
    public partial class HardwareAssets : Form
    {
        public HardwareAssets()
        {
            InitializeComponent();
        }

        // Method to load the hardware assets from the database
        private void LoadHardwareAssets(object sender, EventArgs e)
        {
            try
            {
                // Connection string to connect to the SQL Server database
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to grab hardware assets and employee assigned to each asset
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
                    ORDER BY HardwareAssets.hardwareAssetID;";

                    // Fills the DataGridView with the hardware assets data
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable hardwareTable = new DataTable();
                        adapter.Fill(hardwareTable);
                        dgvHardwareAssets.DataSource = hardwareTable;
                    }
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve hardware assets from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Event handler to reload the hardware assets
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHardwareAssets(sender, e);
        }


        // Event handler to open the AddHardwareAsset form
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddHardwareAsset addAsset = new AddHardwareAsset();
            addAsset.Show();
        }


        // Event handler to open the EditHardwareAsset form
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Checks if a row has been selected
            if (dgvHardwareAssets.SelectedRows.Count == 0)
            {
                MessageBox.Show("No asset selected. Please select an asset to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Grabs the selected asset ID from DataGridView
            int assetID = Convert.ToInt32(dgvHardwareAssets.SelectedRows[0].Cells["Asset ID"].Value);

            // Opens the EditHardwareAsset form and passes the selected asset ID to it
            EditHardwareAsset editAsset = new EditHardwareAsset(assetID);
            editAsset.Show();
        }

        
    }
}
