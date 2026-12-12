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

        // Method to navigate to a new form and hide the current form
        private void NavigateTo(Form newForm)
        {
            // Get the current form that contains this UserControl
            Form currentForm = this.FindForm();

            // Checks if the current form is null before attempting to hide it
            if (currentForm == null)
            return;

            // Hide the current form and show the new form
            currentForm.Hide();
            newForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();

            if (currentForm is Dashboard)
            {
                return; // Already on the Dashboard, do nothing
            }

            // Navigate to the Dashboard form
            NavigateTo(new Dashboard());
        }

        private void btnHardwareAssets_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();

            if (currentForm is Hardware_Assets_Forms.AddHardwareAsset)
            {
                return; // Already on the HardwareAssets form, do nothing
            }

            // Navigate to the HardwareAssets form
            NavigateTo(new Hardware_Assets_Forms.AddHardwareAsset());
        }

        private void btnSoftwareAssets_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();

            if (currentForm is Software_Assets_Forms.SoftwareAssets)
            {
                return; // Already on the SoftwareAssets form, do nothing
            }

            // Navigate to the SoftwareAssets form
            NavigateTo(new Software_Assets_Forms.SoftwareAssets());
        }

        private void btnLinkAssets_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();

            if (currentForm is LinkAssets)
            {
                return; // Already on the LinkAssets form, do nothing
            }

            // Navigate to the LinkAssets form
            NavigateTo(new LinkAssets());
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();

            if (currentForm is Employees)
            {
                return; // Already on the Employees form, do nothing
            }

            // Navigate to the Employees form
            NavigateTo(new Employees());
        }

        private void btnVulnerabilities_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();

            if (currentForm is Vulnerabilities)
            {
                return; // Already on the Vulnerabilities form, do nothing
            }

            // Navigate to the Vulnerabilities form
            NavigateTo(new Vulnerabilities());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Closes the application when Logout button is clicked
            Application.Exit();
        }
    }
}
