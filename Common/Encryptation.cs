using System.IO;
using System.Text;
using System.Security.Cryptography;
using System;

namespace Lumini.Common
{
    /// <summary>
    /// Convierte un tipo de dato base a un tipo de dato base que permite null.
    /// </summary>
    public static class Encryptation
    {
        /// <summary>
        /// Encripta un texto
        /// </summary>
        /// <param name="plainMessage">Texto a encriptar</param>
        /// <param name="password">Clave</param>
        /// <returns></returns>
        public static string Encrypt(string value )
        {
            string plainMessage = value;
            string password = "encrYpt_793";
            TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
            des.IV = new byte[8];
            PasswordDeriveBytes pdb = new PasswordDeriveBytes(password, new byte[0]);
            des.Key = pdb.CryptDeriveKey("RC2", "MD5", 128, new byte[8]);
            MemoryStream ms = new MemoryStream(plainMessage.Length * 2);
            CryptoStream encStream = new CryptoStream(ms, des.CreateEncryptor(),
            CryptoStreamMode.Write);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainMessage);
            encStream.Write(plainBytes, 0, plainBytes.Length);
            encStream.FlushFinalBlock();
            byte[] encryptedBytes = new byte[ms.Length];
            ms.Position = 0;
            ms.Read(encryptedBytes, 0, (int)ms.Length);
            encStream.Close();
            return Convert.ToBase64String(encryptedBytes);
        }

        /// <summary>
        /// Desencripta un texto
        /// </summary>
        /// <param name="encryptedBase64">El texto encriptado</param>
        /// <param name="password">Clave</param>
        /// <returns></returns>
        public static string Decrypt(string value)
        {
            string encryptedBase64 = value;
            string password = "encrYpt_793";
            TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
            des.IV = new byte[8];
            PasswordDeriveBytes pdb = new PasswordDeriveBytes(password, new byte[0]);
            des.Key = pdb.CryptDeriveKey("RC2", "MD5", 128, new byte[8]);
            byte[] encryptedBytes = Convert.FromBase64String(encryptedBase64);
            MemoryStream ms = new MemoryStream(encryptedBase64.Length);
            CryptoStream decStream = new CryptoStream(ms, des.CreateDecryptor(),
            CryptoStreamMode.Write);
            decStream.Write(encryptedBytes, 0, encryptedBytes.Length);
            decStream.FlushFinalBlock();
            byte[] plainBytes = new byte[ms.Length];
            ms.Position = 0;
            ms.Read(plainBytes, 0, (int)ms.Length);
            decStream.Close();
            return Encoding.UTF8.GetString(plainBytes);
        }

    }
}