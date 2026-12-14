using ScottishGlen_Asset_Tracker.Hardware_Assets_Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker.Software_Assets_Forms
{
    public partial class AddSoftwareAsset : Form
    {
        public AddSoftwareAsset()
        {
            InitializeComponent();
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

        private void AddSoftwareAsset_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            // Loads the software information when the form is loaded
            LoadSoftwareInfo();
        }

        // Holds the software information
        public string OSName { get; set; }
        public string OSVersion { get; set; }
        public string manufacturer { get; set; }
 


        // Method to grab software information from the system
        public void LoadSoftwareInfo()
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            try
            {
                const string query = @"
                    SELECT Caption, Version, Manufacturer
                    FROM Win32_OperatingSystem";

                // Uses WMI to get OS information
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject system in searcher.Get())
                    {
                        // Assigns the system information retrieved to the fields
                        txtOSName.Text = system["Caption"].ToString();
                        txtOSVersion.Text = system["Version"].ToString();
                        txtManufacturer.Text = system["Manufacturer"].ToString();
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Could not retrieve software information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            try
            {
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW; Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to insert new asset into the database
                    const string query =@"
                        INSERT INTO AssetTrackingDB.SoftwareAssets (OSName, OSVersion, manufacturer)
                        VALUES (@Caption, @Version, @Manufacturer)";

                    // Executes the SQL command to add the new software asset to the database
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@Caption", txtOSName.Text);
                        cmd.Parameters.AddWithValue("@Version", txtOSVersion.Text);
                        cmd.Parameters.AddWithValue("@Manufacturer", txtManufacturer.Text);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Software asset added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Software asset could not be added.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the asset successfully: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Asset addition cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }  
    }
}
