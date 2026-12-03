using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач
{
    public class Contract
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int CarId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StartMileage { get; set; }
        public int EndMileage { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } // Активен / Завершен / Отменен

        public Contract() { }

        public Contract(int id, int clientId, int carId, DateTime start, DateTime end,
                        int startMileage, int endMileage, decimal totalCost, string status)
        {
            Id = id;
            ClientId = clientId;
            CarId = carId;
            StartDate = start;
            EndDate = end;
            StartMileage = startMileage;
            EndMileage = endMileage;
            TotalCost = totalCost;
            Status = status;
        }

        public string ToFileString()
        {
            return $"{Id};{ClientId};{CarId};{StartDate:yyyy-MM-dd HH:mm};" +
                   $"{EndDate:yyyy-MM-dd HH:mm};{StartMileage};{EndMileage};{TotalCost:F2};{Status}";
        }

        public static Contract FromFileString(string line)
        {
            var p = line.Split(';');
            return new Contract(
                int.Parse(p[0]),
                int.Parse(p[1]),
                int.Parse(p[2]),
                DateTime.Parse(p[3]),
                DateTime.Parse(p[4]),
                int.Parse(p[5]),
                int.Parse(p[6]),
                decimal.Parse(p[7]),
                p[8]
            );
        }

        public override string ToString()
        {
            return $"Договор №{Id} от {StartDate:dd.MM.yyyy}";
        }
    }
}
