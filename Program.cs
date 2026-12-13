using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Application.Run(new CreateAccount());

            // Clears session before application starts
            Session.ClearSession();

            // Shows the login form before the dashboard
            using (Login login = new Login())
            {
                // Opens the dashboard if the user has logged in successfully
                if (login.ShowDialog() == DialogResult.OK && Session.LoggedIn)
                {
                    Application.Run(new Dashboard());
                }
            }

            // Clears session after exiting application
            Session.ClearSession();
        }
    }
}
