using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач
{
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string PassportData { get; set; }
        public string DriverLicense { get; set; }
        public int DrivingExperience { get; set; }
        public int Age { get; set; }

        public Client() { }

        public Client(int id, string fullName, string phone, string passport,
                      string license, int experience, int age)
        {
            Id = id;
            FullName = fullName;
            Phone = phone;
            PassportData = passport;
            DriverLicense = license;
            DrivingExperience = experience;
            Age = age;
        }

        public string ToFileString()
        {
            return $"{Id};{FullName};{Phone};{PassportData};{DriverLicense};{DrivingExperience};{Age}";
        }

        public static Client FromFileString(string line)
        {
            var p = line.Split(';');
            return new Client(
                int.Parse(p[0]),
                p[1],
                p[2],
                p[3],
                p[4],
                int.Parse(p[5]),
                int.Parse(p[6])
            );
        }

        public override string ToString()
        {
            return $"{FullName} ({Phone})";
        }
    }
}
