using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ScottishGlen_Asset_Tracker
{
    public partial class Vulnerabilities : Form
    {
        private readonly NvdService nvdService = new NvdService();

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

        // Method to format the Data Grid View
        private void FormatVulnerabilityGrid()
        {
            // Configures column headings
            dgvVulnerabilities.Columns["CVEID"].HeaderText = "CVE ID";
            dgvVulnerabilities.Columns["Description"].HeaderText = "Description";
            dgvVulnerabilities.Columns["Severity"].HeaderText = "Severity";
            dgvVulnerabilities.Columns["CVSSScore"].HeaderText = "CVSS Score";
            dgvVulnerabilities.Columns["CVSSVersion"].HeaderText = "CVSS Version";
            dgvVulnerabilities.Columns["PublishDate"].HeaderText = "Published Date";

            // Displays CVSS scores to one decimal space
            dgvVulnerabilities.Columns["CVSSScore"].DefaultCellStyle.Format = "0.0";

            // Sets column order
            dgvVulnerabilities.Columns["CVEID"].DisplayIndex = 0;
            dgvVulnerabilities.Columns["Description"].DisplayIndex = 1;
            dgvVulnerabilities.Columns["Severity"].DisplayIndex = 2;
            dgvVulnerabilities.Columns["CVSSScore"].DisplayIndex = 3;
            dgvVulnerabilities.Columns["CVSSVersion"].DisplayIndex = 4;
            dgvVulnerabilities.Columns["PublishDate"].DisplayIndex = 5;

            // Adds extra space
            dgvVulnerabilities.Columns["Description"].FillWeight = 300;

            // Allows long descriptions to wrap
            dgvVulnerabilities.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvVulnerabilities.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        }


        private async void btnCheck_Click(object sender, EventArgs e)
        {
            // If user role is not admin, deny access
            if (!AdminNeeded())
            {
                return;
            }

            // Checks that asset is selected
            if (cmbSoftwareAssets.SelectedIndex == -1 || cmbSoftwareAssets.SelectedItem == null)
            {
                MessageBox.Show("Please select a software asset to check.", "No Software Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieves the asset selected from the ComboBox
            DataRowView selectedSoftware = cmbSoftwareAssets.SelectedItem as DataRowView;

            if (selectedSoftware == null)
            {
                return;
            }

            // Retrieve software details
            int softwareAssetID = Convert.ToInt32(selectedSoftware["softwareAssetID"]);
            string OSName = selectedSoftware["OSName"].ToString();
            string OSVersion = selectedSoftware["OSVersion"].ToString();
            string manufacturer = selectedSoftware["manufacturer"].ToString();

            // Checks the software details are available
            if (string.IsNullOrWhiteSpace(OSName) || string.IsNullOrWhiteSpace(OSVersion) || string.IsNullOrWhiteSpace(manufacturer))
            {
                MessageBox.Show("Unable to check this software asset. The selected software asset has required information that is missing.", "Missing Software Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cpeMatch = CpeMapper.GetCpeMatch(OSName, OSVersion, manufacturer);

            // Checks if operating system is supported
            if (string.IsNullOrWhiteSpace(cpeMatch))
            {
                lblStatus.Text = "Status: Operating system not supported.";
                MessageBox.Show("The operating system or version is not supported by the vulnerability checker.", "Unsupported Software", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Prevents simultaneous requests
                btnCheck.Enabled = false;
                cmbSoftwareAssets.Enabled = false;

                // Clears previous vulnerability results
                dgvVulnerabilities.DataSource = null;

                // Displays the loading indicator
                progressBar.Visible = true;
                lblStatus.Text = "Status: Checking vulnerabilities...";

                // Retrieves matching HIGH and CRITICAL vulnerabilities
                List<VulnerabilitiesInfo> vulnerabilities = await nvdService.GetVulnerabilitiesAsync(cpeMatch);

                // Prevents updates after logout or form closure
                if (IsDisposed || Disposing || !Session.Admin)
                {
                    return;
                }

                // Displays retrieved vulnerabilities
                dgvVulnerabilities.DataSource = vulnerabilities;

                // Formats the DataGridView columns
                FormatVulnerabilityGrid();

                // Displays the result count
                lblStatus.Text = "Status: " + vulnerabilities.Count + " potential HIGH/CRITICAL vulnerabilities found.";

                // Handles empty results
                if (vulnerabilities.Count == 0)
                {
                    MessageBox.Show("No matching HIGH or CRITICAL vulnerabilities were returned by NVD.\n\n" + "This does not guarantee that the software is secure.", "No Matching Vulnerabilities", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (HttpRequestException ex)
            {
                if (!IsDisposed && !Disposing && Session.Admin)
                {
                    lblStatus.Text = "Status: API connection failed.";
                    MessageBox.Show("Unable to connect to the NVD API.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (TaskCanceledException)
            {
                if (!IsDisposed && !Disposing && Session.Admin)
                {
                    lblStatus.Text = "Status: Request timed out.";
                    MessageBox.Show("The NVD API request timed out. Try again later.", "Request Timed Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing && Session.Admin)
                {
                    lblStatus.Text = "Status: Unexpected error occurred.";
                    MessageBox.Show("An error occurred while processing the NVD response", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                // Resets controls
                if (!IsDisposed && !Disposing && Session.Admin)
                {
                    progressBar.Visible = false;
                    btnCheck.Enabled = true;
                    cmbSoftwareAssets.Enabled = true;
                }
            }
        }
    }
}
