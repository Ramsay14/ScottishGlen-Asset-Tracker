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

        private void OpenForm(Form newForm)
        {
            Form currentForm = this.FindForm();

            if (currentForm != null)
            {
                currentForm.Hide();
                newForm.Show();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard();
            OpenForm(dashboardForm);
        }

        private void btnHardwareAssets_Click(object sender, EventArgs e)
        {
            HardwareAssets hardwareAssetsForm = new HardwareAssets();
            OpenForm(hardwareAssetsForm);
        }

        private void btnSoftwareAssets_Click(object sender, EventArgs e)
        {
            SoftwareAssets softwareAssetsForm = new SoftwareAssets();
            OpenForm(softwareAssetsForm);
        }

        private void btnLinkAssets_Click(object sender, EventArgs e)
        {
            LinkAssets linkAssetsForm = new LinkAssets();
            OpenForm(linkAssetsForm);
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            Employees employeesForm = new Employees();
            OpenForm(employeesForm);
        }

        private void btnVulnerabilities_Click(object sender, EventArgs e)
        {
            Vulnerabilities vulnerabilitiesForm = new Vulnerabilities();
            OpenForm(vulnerabilitiesForm);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
