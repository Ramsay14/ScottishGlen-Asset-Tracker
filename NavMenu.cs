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

        private void NavigateTo(Form newForm)
        {
            Form currentForm = this.FindForm();

            if (currentForm == null)
            return;

            currentForm.Hide();
            newForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigateTo(new Dashboard());
        }

        private void btnHardwareAssets_Click(object sender, EventArgs e)
        {
            NavigateTo(new HardwareAssets());
        }

        private void btnSoftwareAssets_Click(object sender, EventArgs e)
        {
            NavigateTo(new SoftwareAssets());
        }

        private void btnLinkAssets_Click(object sender, EventArgs e)
        {
            NavigateTo(new LinkAssets());
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            NavigateTo(new Employees());
        }

        private void btnVulnerabilities_Click(object sender, EventArgs e)
        {
            NavigateTo(new Vulnerabilities());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
