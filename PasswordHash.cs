using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ScottishGlen_Asset_Tracker
{
    public static class PasswordHash
    {
        // Defines salt size
        private const int SaltSize = 16;
        // Defines hash size
        private const int HashSize = 32;
        // Included to mitigate brute force attacks
        private const int Iterations = 120000;


        // Method to salt and hash user password
        public static string HashPassword(string password)
        {
            // Array to store random salt
            byte[] salt = new byte[SaltSize];

            // Creates a secure random salt
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            // PBKDF2 derives a hash from the salt and password  
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                // Generates the password hash
                byte[] hash = pbkdf2.GetBytes(HashSize);

                // Returns the information to store in the database
                return "PBKDF2$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
            }
        }


        // Verifies submitted password against the password hash
        public static bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                // Splits the hash components
                string[] parts = storedHash.Split('$');

                // Checks the hash format
                if (parts.Length != 4 || parts[0] != "PBKDF2$")
                {
                    return false;
                }

                int iterations = int.Parse(parts[1]);
                // Converts stored hash and salt into byte arrays 
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);

                // Validates the information before verification
                if (Iterations < 10000 || Iterations > 1000000 || salt.Length != SaltSize || expectedHash.Length != HashSize)
                {
                    return false;
                }

                // Hashes the inputted password
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    byte[] actualHash = pbkdf2.GetBytes(HashSize);
                    // Compares every byte
                    int difference = 0;

                    for (int i = 0; i < HashSize; i++)
                    {
                        difference |= actualHash[i] ^ expectedHash[i];
                    }

                    // Returns true if both passwords match
                    return difference == 0;
                }
            }
            catch
            {
                // Returns false if invalid
                return false;
            }
        }
    }
}
