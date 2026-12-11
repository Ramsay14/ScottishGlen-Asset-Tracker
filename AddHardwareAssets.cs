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

namespace ScottishGlen_Asset_Tracker
{
    public partial class AddHardwareAssets : Form
    {
        public AddHardwareAssets()
        {
            InitializeComponent();
        }

        public string systemName { get; set; }
        public string manufacturer { get; set; }
        public string model { get; set; }
        public string hardwareType { get; set; }
        public string IPAddress { get; set; }

        public AddHardwareAssets GrabHardwareInfo()
        {
            AddHardwareAssets hardwareInfo = new AddHardwareAssets();

            try
            {
                // Uses WMI to get system information
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                    "SELECT Name, Manufacturer, Model, SystemType " +
                    "FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject system in searcher.Get())
                    {
                        // Assigns the system information retrieved to the hardwareInfo object
                        hardwareInfo.systemName = system["Name"]?.ToString();
                        hardwareInfo.manufacturer = system["Manufacturer"]?.ToString();
                        hardwareInfo.model = system["Model"]?.ToString();
                        hardwareInfo.hardwareType = system["SystemType"]?.ToString();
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
                                hardwareInfo.IPAddress = ip.Address.ToString();
                                break;
                            }
                        }

                        if (!string.IsNullOrEmpty(hardwareInfo.IPAddress))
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

            return hardwareInfo;
        }

        private void GrabEmployeeList()
        {
            try
            {
                const string connectionString =
                    "Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql2507934;Persist Security Info=True;User ID=mssql2507934;Password=6ehwx7VQMW;Encrypt=False;Connect Timeout=10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    const string query =
                        "SELECT employeeID, firstName + ' ' + lastName AS fullName " +
                        "FROM AssetTrackingDB.Employees " +
                        "ORDER BY lastName, firstName";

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

        private void AddAsset_Load(object sender, EventArgs e)
        {
            AddHardwareAssets systemInfo = GrabHardwareInfo();

            txtSystemName.Text = systemInfo.systemName;
            txtManufacturer.Text = systemInfo.manufacturer;
            txtModel.Text = systemInfo.model;
            txtHardwareType.Text = systemInfo.hardwareType;
            txtIPAddress.Text = systemInfo.IPAddress;

            GrabEmployeeList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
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

                    const string query =
                        "INSERT INTO AssetTrackingDB.HardwareAssets (systemName, manufacturer, model, hardwareType, IPAddress, purchaseDate, notes, employeeID) " +
                        "VALUES (@SystemName, @Manufacturer, @Model, @HardwareType, @IPAddress, @PurchaseDate, @AdditionalNotes, @EmployeeID)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SystemName", txtSystemName.Text);
                        command.Parameters.AddWithValue("@Manufacturer", txtManufacturer.Text);
                        command.Parameters.AddWithValue("@Model", txtModel.Text);
                        command.Parameters.AddWithValue("@HardwareType", txtHardwareType.Text);
                        command.Parameters.AddWithValue("@IPAddress", txtIPAddress.Text);
                        command.Parameters.AddWithValue("@PurchaseDate", txtPurchaseDate.Text);
                        command.Parameters.AddWithValue("@AdditionalNotes", txtAdditionalNotes.Text);
                        command.Parameters.AddWithValue("@EmployeeID", cmbEmployee.SelectedValue);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Asset added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the asset successfully: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtPurchaseDate.Text = string.Empty;
            txtAdditionalNotes.Text = string.Empty;
            cmbEmployee.SelectedIndex = -1;

            MessageBox.Show("Asset addition cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();

            HardwareAssets hardwareAssets = new HardwareAssets();
            hardwareAssets.Show();
        }
    }
}

