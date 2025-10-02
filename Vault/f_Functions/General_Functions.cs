using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Vault.DB_General
{ 
    //General_Functions gf = new General_Functions();
    class General_Functions
    {


        // Encrypt the Item password using the master password
        public (string encryptedBase64, string ivBase64, string saltBase64) get_encrypted_pw(string masterPassword, string item_password, int iterations)
        {
            // --- Generate random salt ---
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);



            // --- Derive AES key from master password + salt ---
            using var pbkdf2 = new Rfc2898DeriveBytes(masterPassword, salt, iterations, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(32); //  AES key

            // --- Encrypt the password ---
            using var aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();                   // Generate random IV
            aes.Mode = CipherMode.CBC;          // CBC mode
            aes.Padding = PaddingMode.PKCS7;    // PKCS7 padding
            byte[] iv = aes.IV;                 // Save IV for storage

            byte[] plainBytes = Encoding.UTF8.GetBytes(item_password);
            byte[] encryptedPassword;
            using (var encryptor = aes.CreateEncryptor())
            {
                encryptedPassword = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
            }

            // --- Convert to Base64 for DB storage ---
            string encryptedBase64 = Convert.ToBase64String(encryptedPassword);
            string ivBase64 = Convert.ToBase64String(iv);
            string saltBase64 = Convert.ToBase64String(salt);

            return (encryptedBase64, ivBase64, saltBase64);
        }


    }
}
