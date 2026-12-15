using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker
{
    internal static class Program
    {
        public static bool LogoutRequested { get; private set; }

        public static void RequestLogout()
        {
            LogoutRequested = true;
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Allows user to login after logging out
                while (true)
                {
                    // Clears session before application starts
                    Session.ClearSession();

                    LogoutRequested = false;

                    //Shows the login form before the dashboard
                    using (Login login = new Login())
                    {
                        // Exits program if login fails
                        if (login.ShowDialog() != DialogResult.OK || !Session.LoggedIn)
                        {
                            break;
                        }
                    }

                    // Starts application
                    using (Dashboard dashboard = new Dashboard())
                    {
                        Application.Run(dashboard);
                    }

                    // Clears users info
                    Session.ClearSession();

                    if (!LogoutRequested)
                    {
                        break;
                    }
                }
            }
            finally
            {
                // Clears session after exiting application
                Session.ClearSession();
            }
        }
    }
}
