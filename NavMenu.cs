using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker
{
    public partial class NavMenu : UserControl
    {
        public NavMenu()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show();
        }

        private void btnHardwareAssets_Click(object sender, EventArgs e)
        {
            HardwareAssets hardwareAssetsForm = new HardwareAssets();
            hardwareAssetsForm.Show();
        }

        private void btnSoftwareAssets_Click(object sender, EventArgs e)
        {
            SoftwareAssets softwareAssetsForm = new SoftwareAssets();
            softwareAssetsForm.Show();
        }

        private void btnLinkAssets_Click(object sender, EventArgs e)
        {
            LinkAssets linkAssetsForm = new LinkAssets();
            linkAssetsForm.Show();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            Employees employeesForm = new Employees();
            employeesForm.Show();
        }

        private void btnVulnerabilities_Click(object sender, EventArgs e)
        {
            Vulnerabilities vulnerabilitiesForm = new Vulnerabilities();
            vulnerabilitiesForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
