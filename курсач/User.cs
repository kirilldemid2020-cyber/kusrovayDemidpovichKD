using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace курсач
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; } // Администратор / Менеджер / Механик

        public User() { }

        public User(int id, string login, string hash, string fullName, string role)
        {
            Id = id;
            Login = login;
            PasswordHash = hash;
            FullName = fullName;
            Role = role;
        }

        public static string ComputeHash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return System.BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        public string ToFileString()
        {
            return $"{Id};{Login};{PasswordHash};{FullName};{Role}";
        }

        public static User FromFileString(string line)
        {
            var p = line.Split(';');
            return new User(int.Parse(p[0]), p[1], p[2], p[3], p[4]);
        }

        public override string ToString()
        {
            return $"{FullName} ({Role})";
        }
    }
}
