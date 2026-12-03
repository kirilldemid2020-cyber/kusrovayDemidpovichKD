using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач
{
    public class Tariff
    {
        public int Id { get; set; }
        public string CarModel { get; set; }
        public decimal DailyRate { get; set; }
        public decimal DailyRateDiscount { get; set; }
        public int MileageLimit { get; set; }
        public decimal ExtraKmPrice { get; set; }

        public Tariff() { }

        public Tariff(int id, string model, decimal rate, decimal discount, int limit, decimal extra)
        {
            Id = id;
            CarModel = model;
            DailyRate = rate;
            DailyRateDiscount = discount;
            MileageLimit = limit;
            ExtraKmPrice = extra;
        }

        public string ToFileString()
        {
            return $"{Id};{CarModel};{DailyRate:F2};{DailyRateDiscount:F2};{MileageLimit};{ExtraKmPrice:F2}";
        }

        public static Tariff FromFileString(string line)
        {
            var p = line.Split(';');
            return new Tariff(
                int.Parse(p[0]),
                p[1],
                decimal.Parse(p[2]),
                decimal.Parse(p[3]),
                int.Parse(p[4]),
                decimal.Parse(p[5])
            );
        }

        public override string ToString()
        {
            return $"{CarModel} — {DailyRate} руб./сутки";
        }
    }
}
