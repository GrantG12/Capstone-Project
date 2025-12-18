using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FInalProject
{
    internal class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 20;
        private const int Iterations = 10000;

        public static string HashPassword(string password)
        {
            // 1. Create the salt
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[SaltSize];
                rng.GetBytes(salt);
                // 2. Create the hash
                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
                byte[] hash = pbkdf2.GetBytes(HashSize);
                // 3. Combine the salt and hash (and iteration count)
                // The format is: [Salt][Hash]
                byte[] hashBytes = new byte[SaltSize + HashSize];
                Array.Copy(salt, 0, hashBytes, 0, SaltSize);
                Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);
                // 4. Convert to a base64 string for storage in NVARCHAR
                return Convert.ToBase64String(hashBytes);
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                // 1. Convert the base64 stored hash string back to bytes
                byte[] hashBytes = Convert.FromBase64String(storedHash);

                // Check if the hash is the correct length
                if (hashBytes.Length != SaltSize + HashSize)
                {
                    return false;
                }

                // 2. Extract the salt (first SaltSize bytes)
                byte[] salt = new byte[SaltSize];
                Array.Copy(hashBytes, 0, salt, 0, SaltSize);

                // 3. Extract the hash (remaining bytes)
                byte[] hash = new byte[HashSize];
                Array.Copy(hashBytes, SaltSize, hash, 0, HashSize);

                // 4. Re-hash the provided password using the stored salt
                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
                byte[] testHash = pbkdf2.GetBytes(HashSize);

                // 5. Compare the newly generated hash (testHash) with the stored hash
                // Use constant-time comparison to prevent timing attacks
                for (int i = 0; i < HashSize; i++)
                {
                    if (hash[i] != testHash[i])
                    {
                        return false; // Return immediately on mismatch
                    }
                }

                return true; // All bytes matched
            }
            catch (Exception)
            {
                // If any error occurs (invalid base64, null values, etc.), return false
                return false;
            }
        }
    }
}