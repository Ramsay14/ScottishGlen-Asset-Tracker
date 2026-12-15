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
    public partial class Vulnerabilities : Form
    {
        public Vulnerabilities()
        {
            InitializeComponent();
        }

        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to check vulnerabilities.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        private void Vulnerabilities_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            progressBar.Visible = false;
            lblStatus.Text = "Status: Ready to check";

            LoadSoftwareAssets();
        }


        // Method to load the software assets from the database
        private void LoadSoftwareAssets()
        {
            // If user is not logged in, no data will be displayed in the data grid view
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

                    // SQL query to grab software assets details
                    const string query = @" 
                        SELECT  softwareAssetID,
                                OSName,
                                OSVersion,
                                manufacturer,
                                CONCAT (OSName, ' - ', OSVersion, ' - ', manufacturer) AS Software
                        FROM AssetTrackingDB.SoftwareAssets
                        ORDER BY OSName, OSVersion;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Fills the ComboBox with the software assets data
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable softwareAssets = new DataTable();
                            adapter.Fill(softwareAssets);

                            cmbSoftwareAssets.DisplayMember = "Software";
                            cmbSoftwareAssets.ValueMember = "softwareAssetID";
                            cmbSoftwareAssets.DataSource = softwareAssets;
                            cmbSoftwareAssets.SelectedIndex = -1;

                            // Checks that software assets exist
                            if (softwareAssets.Rows.Count == 0)
                            {
                                btnCheck.Enabled = false;
                                lblStatus.Text = "Status: No software assets available.";
                            }
                            else
                            {
                                btnCheck.Enabled = true;
                                lblStatus.Text = "Status: Ready to check.";
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Prevents checks if software assets could not be retrieved
                cmbSoftwareAssets.DataSource = null;
                btnCheck.Enabled = false;
                lblStatus.Text = "Status: Failed to load software assets";

                MessageBox.Show("Could not retrieve software assets from the database.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
