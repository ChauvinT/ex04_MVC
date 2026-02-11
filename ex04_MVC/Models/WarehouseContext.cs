using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.Models
{
    public class WarehouseContext
    {
        public List<Entrepot> Warehouses { get; } = new List<Entrepot>();

        public WarehouseContext()
        {
            string input = "Hello, World!";
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }

                Entrepot PARIS = new Entrepot { Id = "1", Name = "Entrepot de Paris", Address = "10 rue du csharp", PostalCode = "75000", Code = sb.ToString() };
                Entrepot NANTES = new Entrepot { Id = "2", Name = "Entrepot de Nantes", Address = "15 rue du .net", PostalCode = "44300" };

                string inputTexte = "Hello, World!";
                string expectedHash = "65a8e27d8879283831b664bd8b7f0ad4"; // Known MD5 hash
                string actualHash = ComputeMD5Hash(inputTexte);

                CompareHashMD5(expectedHash, actualHash);


                Warehouses.Add(PARIS);
                Warehouses.Add(NANTES);
            }


        }

        public static string ComputeMD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                // Convert the input string to a byte array and compute the hash.
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                // Convert the byte array to a hexadecimal string.
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // Format as hexadecimal
                }
                return sb.ToString();
            }
        }

        public bool CompareHashMD5(string firstValue, string secondValue)
        {
            bool bEqual = false;
            if (firstValue.Length == secondValue.Length)
            {
                int i = 0;
                while ((i < firstValue.Length) && (firstValue[i] == secondValue[i]))
                {
                    i += 1;
                }
                if (i == firstValue.Length)
                {
                    bEqual = true;
                }
            }

            if (bEqual)
                return true;
            else
                return false;
        }
    }
}
