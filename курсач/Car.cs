using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string PlateNumber { get; set; }
        public string VIN { get; set; }
        public int Mileage { get; set; }
        public string Status { get; set; } // Свободен / В аренде / На обслуживании

        public Car() { }

        public Car(int id, string model, int year, string plate, string vin, int mileage, string status)
        {
            Id = id;
            Model = model;
            Year = year;
            PlateNumber = plate;
            VIN = vin;
            Mileage = mileage;
            Status = status;
        }

        public string ToFileString()
        {
            return $"{Id};{Model};{Year};{PlateNumber};{VIN};{Mileage};{Status}";
        }

        public static Car FromFileString(string line)
        {
            var p = line.Split(';');
            return new Car(
                int.Parse(p[0]),
                p[1],
                int.Parse(p[2]),
                p[3],
                p[4],
                int.Parse(p[5]),
                p[6]
            );
        }

        public override string ToString()
        {
            return $"{Model} ({PlateNumber})";
        }
    }
}
