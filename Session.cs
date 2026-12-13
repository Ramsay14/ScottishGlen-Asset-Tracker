using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScottishGlen_Asset_Tracker
{

    // Stores the user details 
    public static class Session
    {
        public static int UserID { get; private set; }
        public static int EmployeeID { get; private set; }
        public static string Email {  get; private set; }
        public static string Role { get; private set; }

        // Checks if a user is logged in
        public static bool LoggedIn
        {
            get
            {
                return UserID > 0;
            }
        }

        // Checks if current user is an IT Admin
        public static bool Admin { 
            get
            {
                return LoggedIn && Role == "ITAdmin"; 
            } 
        }

        // Starts session after login
        public static void StartSession(int userID, int employeeID, string accountEmail, string userRole)
        {
            UserID = userID;
            EmployeeID = employeeID;
            Email = accountEmail;
            Role = userRole;
        }

        // Clears session info when logging out
        public static void ClearSession()
        {
            UserID = 0;
            EmployeeID = 0;
            Email = null;
            Role = null;
        }
    }
}
