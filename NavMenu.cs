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
            this.Load += NavMenuLoad; // Applies permissions when loaded
        }

        // Checks whether the control or a parent control is being displayed inside the Visual Studio designer
        private bool IsInDesignMode()
        {
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
            {
                return true;
            }

            Control control = this;

            while (control != null)
            {
                if (control.Site != null &&
                    control.Site.DesignMode)
                {
                    return true;
                }

                control = control.Parent;
            }

            return false;
        }

        //
        private void NavMenuLoad(object sender, EventArgs e)
        {
            // Stops permissions from affecting the designer
            if (IsInDesignMode())
            {
                return;
            }

            Permissions();
        }

        // Displays nav options based on the users role
        private void Permissions()
        {
            // Checks if user is an ITAdmin
            bool admin = Session.Admin;

            // Nav options for all users
            btnDashboard.Visible = Session.LoggedIn;
            btnHardware.Visible = Session.LoggedIn;
            btnSoftware.Visible = Session.LoggedIn;
            btnLogout.Visible = Session.LoggedIn;

            // Nav options only available for admins
            btnLink.Visible = admin;
            btnEmployees.Visible = admin;
            btnVuln.Visible = admin;
        }


        // Checks if user has admin permissions
        private bool AdminNeeded()
        {
            if (!Session.Admin)
            {
                MessageBox.Show("Access denied. You do not have the required permissions to access this feature.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        // Method to navigate between forms
        private void NavigateTo(Form newForm)
        {
            // Stops navigation if theres no session
            if (!Session.LoggedIn)
            {
                newForm.Dispose();
                return;
            }

            // Get the form that contains nav menu
            Form currentForm = this.FindForm();

            if (currentForm == null)
            {
                newForm.Dispose();
                return;
            }

            // Hides the current form
            currentForm.Hide();
            // Shows the new form
            newForm.Show();

            // Closes the previous unless its the dashboard
            if (!(currentForm is Dashboard))
            {
                currentForm.Close();
            } 
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            if (!Session.LoggedIn)
            {
                return;
            }

            Form currentForm = this.FindForm();

            if (currentForm is Dashboard)
            {
                return; // Already on the Dashboard, do nothing
            }

            // Retrieves existing Dashboard instance
            Dashboard dashboard = Application.OpenForms.OfType<Dashboard>().FirstOrDefault();

            if (dashboard != null)
            {
                // Opens dashboard
                dashboard.Show();
                // Closes previous form
                currentForm.Close();
            }
        }

        private void btnHardwareAssets_Click(object sender, EventArgs e)
        {
            if (!Session.LoggedIn)
            {
                return;
            }

            Form currentForm = this.FindForm();
 
            if (currentForm is Hardware_Assets_Forms.HardwareAssets)
            {
                return; // Already on the HardwareAssets form, do nothing
            }

             // Open HardwareAssets form
             NavigateTo(new Hardware_Assets_Forms.HardwareAssets());
        }

        private void btnSoftwareAssets_Click(object sender, EventArgs e)
        {
            if (!Session.LoggedIn)
            {
                return;
            }

            Form currentForm = this.FindForm();

            if (currentForm is Software_Assets_Forms.SoftwareAssets)
            {
                return; // Already on the SoftwareAssets form, do nothing
            }

            // Open SoftwareAssets form
            NavigateTo(new Software_Assets_Forms.SoftwareAssets());
        }

        private void btnLinkAssets_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded()) 
            { 
                return; 
            }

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
            if (!AdminNeeded())
            {
                return;
            }

            Form currentForm = this.FindForm();

            if (currentForm is Employee_Forms.Employees)
            {
                return; // Already on the Employees form, do nothing
            }

            // Navigate to the Employees form
            NavigateTo(new Employee_Forms.Employees());
        }

        private void btnVulnerabilities_Click(object sender, EventArgs e)
        {
            if (!AdminNeeded())
            {
                return;
            }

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
            if (!Session.LoggedIn)
            {
                return;
            }

            // Requests confirmation before logging out
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // Indicates that login for should reopen
            Program.RequestLogout();
            // Clears session info
            Session.ClearSession();

            // Takes a snapshot of all current open forms
            Form[] openForms = Application.OpenForms.Cast<Form>().ToArray();

            // Closes all forms 
            foreach (Form form in openForms)
            {
                // Except Dashboard
                if (!(form is Dashboard) && !form.IsDisposed)
                {
                    form.Close();
                }
            }

            // Closes Dashboard
            foreach (Form form in openForms)
            {
                if (form is Dashboard && !form.IsDisposed)
                {
                    form.Close();
                }
            }
        }
    }
}
