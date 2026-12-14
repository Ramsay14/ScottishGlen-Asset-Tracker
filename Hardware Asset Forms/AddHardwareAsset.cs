using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Management;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace ScottishGlen_Asset_Tracker.Hardware_Assets_Forms
{
    public partial class AddHardwareAsset : Form
    {
        public AddHardwareAsset()
        {
            InitializeComponent();
        }

        // Holds the hardware information
        public string systemName { get; set; }
        public string manufacturer { get; set; }
        public string model { get; set; }
        public string hardwareType { get; set; }
        public string IPAddress { get; set; }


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


        // Method to grab hardware information from the system
        public void LoadHardwareInfo()
        {   
            try
            {
                const string query = @"
                    SELECT Name, Manufacturer, Model, SystemType
                    FROM Win32_ComputerSystem";

                // Uses WMI to get system information
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject system in searcher.Get())
                    {
                        // Assigns the system information retrieved to the fields
                        txtSystemName.Text = system["Name"].ToString();
                        txtManufacturer.Text = system["Manufacturer"].ToString();
                        txtModel.Text = system["Model"].ToString();
                        txtHardwareType.Text = system["SystemType"].ToString();
                    }
                }

                // Gets the IP address of the system
                foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (adapter.OperationalStatus == OperationalStatus.Up)
                    {
                        foreach (UnicastIPAddressInformation ip in adapter.GetIPProperties().UnicastAddresses)
                        {
                            if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                txtIPAddress.Text = ip.Address.ToString();
                                break;
                            }
                        }

                        if (!string.IsNullOrEmpty(txtIPAddress.Text))
                        {
                            break;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Could not retrieve hardware information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Method to load employee details into ComboBox
        private void LoadEmployeeList()
        {
            if (!AdminNeeded())
            {
                return;
            }

            try
            {
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to grab employee details
                    const string query =@"
                        SELECT employeeID, firstName + ' ' + lastName AS fullName
                        FROM AssetTrackingDB.Employees
                        ORDER BY lastName, firstName";

                    // Inputs employee details into the ComboBox 
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable employeeTable = new DataTable();
                        adapter.Fill(employeeTable);

                        cmbEmployee.DisplayMember = "fullName";
                        cmbEmployee.ValueMember = "employeeID";
                        cmbEmployee.DataSource = employeeTable;
                        cmbEmployee.SelectedIndex = -1;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not retrieve employees from the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Event handler for the form load event
        private void AddAsset_Load(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                this.Close();
                return;
            }

            // Loads the hardware information when the form is loaded
            LoadHardwareInfo();
            // Runs the method to load the employee list into the ComboBox
            LoadEmployeeList();
        }


        // Event handler for the Add button click event
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

            // Checks if an employee has been selected
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    const string query = @"
                        INSERT INTO AssetTrackingDB.HardwareAssets (systemName, manufacturer, model, hardwareType, IPAddress, purchaseDate, notes, employeeID)
                        VALUES (@SystemName, @Manufacturer, @Model, @HardwareType, @IPAddress, @PurchaseDate, @AdditionalNotes, @EmployeeID)";

                    // Executes the SQL command to add the new hardware asset to the database
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Uses parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@SystemName", txtSystemName.Text);
                        cmd.Parameters.AddWithValue("@Manufacturer", txtManufacturer.Text);
                        cmd.Parameters.AddWithValue("@Model", txtModel.Text);
                        cmd.Parameters.AddWithValue("@HardwareType", txtHardwareType.Text);
                        cmd.Parameters.AddWithValue("@IPAddress", txtIPAddress.Text);
                        cmd.Parameters.AddWithValue("@PurchaseDate", txtPurchaseDate.Text);
                        cmd.Parameters.AddWithValue("@AdditionalNotes", txtAdditionalNotes.Text);
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Convert.ToInt32(cmbEmployee.SelectedValue);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Hardware asset added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Hardware asset could not be added.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the asset successfully: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Event handler for the Cancel button click event
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Clears the form fields
            txtPurchaseDate.Text = string.Empty;
            txtAdditionalNotes.Text = string.Empty;
            cmbEmployee.SelectedIndex = -1;

            MessageBox.Show("Asset addition cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}

