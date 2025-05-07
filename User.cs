using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AnthonyKerbageProject
{
    internal class User
    {
        private string username;
        private string password;
        private string email;

        public static List<User> Users = new List<User>();

        public User(string username, string password, string email)
        {
            this.username = username;
            this.password = password;
            this.email = email;
        }

        public static int SignIn(string username, string password)
        {
            string hashedUsername = ComputeSha256Hash(username);
            string hashedPassword = ComputeSha256Hash(password);

            for (int i = 0; i < Users.Count; i++)
            {
                if (Users[i].username == hashedUsername && Users[i].password == hashedPassword)
                {
                    return i;
                }
            }
            return -1;
        }

        public static bool SignUp(string username, string password, string email)
        {
            string hashedUsername = ComputeSha256Hash(username);

            foreach (var user in Users)
            {
                if (user.username == hashedUsername)
                    return false; 
            }

            string hashedPassword = ComputeSha256Hash(password);
            string hashedEmail = ComputeSha256Hash(email);

            User newUser = new User(hashedUsername, hashedPassword, hashedEmail);
            Users.Add(newUser);
            SaveUsers("Users.csv");
            return true;
        }

        private string getCSVINFO()
        {
            return this.username + "," + this.password + "," + this.email;
        }

        private static void SaveUsers(string filename)
        {
            using (StreamWriter sw = new StreamWriter(filename))
            {
                foreach (var user in Users)
                {
                    sw.WriteLine(user.getCSVINFO());
                }
            }
        }

        public static void ImportUsers(string filename)
        {
            try
            {
                using (StreamReader sr = new StreamReader(filename))
                {
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] info = line.Split(',');
                        if (info.Length == 3)
                        {
                            User user = new User(info[0], info[1], info[2]);
                            Users.Add(user);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Import Error: " + e.Message);
            }
        }

        public static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

    }
}
