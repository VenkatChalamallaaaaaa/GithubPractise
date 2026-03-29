using ItjobCafeApi.Models.IdentityManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace ItjobCafeApi.Helper
{
    public static class SecurityManager
    {
        private const string _alg = "HmacSHA256";
        private const string _salt = "KKHHITJOBCAFE";
        private const int _expirationMinutes = 180;
        public static string GenerateToken(string username, string Hashedpassword, string ip, string userAgent, long ticks)
        {
            string hash = string.Join(":", new string[] { username, Hashedpassword, ticks.ToString() });
            string hashLeft = "";
            string hashRight = "";

            using (HMAC hmac = HMACSHA256.Create(_alg))
            {

                hmac.Key = Encoding.UTF8.GetBytes(Hashedpassword);
                hmac.ComputeHash(Encoding.UTF8.GetBytes(hash));
                hashLeft = Convert.ToBase64String(hmac.Hash);
                hashRight = string.Join(":", new string[] { username, Hashedpassword, ticks.ToString() });
            }

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Join(":", hashLeft, hashRight)));
        }

        public static string GetHashedPassword(string password)
        {
            string key = string.Join(":", new string[] { password, _salt });

            using (HMAC hmac = HMACSHA256.Create(_alg))
            {
                // Hash the key.
                hmac.Key = Encoding.UTF8.GetBytes(_salt);
                hmac.ComputeHash(Encoding.UTF8.GetBytes(key));
                return Convert.ToBase64String(hmac.Hash);
            }
        }

        public static SecurityCheckModel IsTokenValid(string token, string ip, string userAgent, string hash = "")
        {
            var model = new SecurityCheckModel();
            bool result = false;

            try
            {
                // Base64 decode the string, obtaining the token:username:timeStamp.
                string key = Encoding.UTF8.GetString(Convert.FromBase64String(token));

                // Split the parts.
                string[] parts = key.Split(new char[] { ':' });
                if (parts.Length == 4)
                {
                    // Get the hash message, username, and timestamp.
                    string pwd = parts[0];
                    string username = parts[1];
                    string password = parts[2];
                    //long ticks = long.Parse(parts[2]);
                    //  DateTime timeStamp = new DateTime(ticks);
                    model.UserID = username;

                    var date = System.DateTime.Now.ToShortDateString();

                   
                    var computedToken = GenerateToken(username, password, "IPADDRESS", "USERAGENT", Convert.ToDateTime(date).Ticks);
                        result = (token == computedToken);
                   
                    model.IsTokenValid = result;
                }
            }
            catch
            {
            }
            return model;
        }
    }
}
