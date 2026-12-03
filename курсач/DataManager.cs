using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач
{
    public class DataManager
    {
        public static string DataFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        public List<Car> Cars { get; set; } = new List<Car>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<Contract> Contracts { get; set; } = new List<Contract>();
        public List<Tariff> Tariffs { get; set; } = new List<Tariff>();
        public List<User> Users { get; set; } = new List<User>();

        private string CarsFile => Path.Combine(DataFolder, "cars.txt");
        private string ClientsFile => Path.Combine(DataFolder, "clients.txt");
        private string ContractsFile => Path.Combine(DataFolder, "contracts.txt");
        private string TariffsFile => Path.Combine(DataFolder, "tariffs.txt");
        private string UsersFile => Path.Combine(DataFolder, "users.txt");

        public void LoadAll()
        {
            if (!Directory.Exists(DataFolder))
                Directory.CreateDirectory(DataFolder);

            Cars.Clear();
            if (File.Exists(CarsFile))
                foreach (var line in File.ReadAllLines(CarsFile))
                    if (!string.IsNullOrWhiteSpace(line))
                        Cars.Add(Car.FromFileString(line));

            Clients.Clear();
            if (File.Exists(ClientsFile))
                foreach (var line in File.ReadAllLines(ClientsFile))
                    if (!string.IsNullOrWhiteSpace(line))
                        Clients.Add(Client.FromFileString(line));

            Contracts.Clear();
            if (File.Exists(ContractsFile))
                foreach (var line in File.ReadAllLines(ContractsFile))
                    if (!string.IsNullOrWhiteSpace(line))
                        Contracts.Add(Contract.FromFileString(line));

            Tariffs.Clear();
            if (File.Exists(TariffsFile))
                foreach (var line in File.ReadAllLines(TariffsFile))
                    if (!string.IsNullOrWhiteSpace(line))
                        Tariffs.Add(Tariff.FromFileString(line));

            Users.Clear();
            if (File.Exists(UsersFile))
                foreach (var line in File.ReadAllLines(UsersFile))
                    if (!string.IsNullOrWhiteSpace(line))
                        Users.Add(User.FromFileString(line));

            // Пользователи по умолчанию
            if (Users.Count == 0)
            {
                Users.Add(new User(1, "admin", User.ComputeHash("admin123"), "Иванов И.И.", "Администратор"));
                Users.Add(new User(2, "manager", User.ComputeHash("manager123"), "Петров П.П.", "Менеджер"));
                Users.Add(new User(3, "mechanic", User.ComputeHash("mechanic123"), "Сидоров С.С.", "Механик"));
                SaveUsers();
            }

            // Тарифы по умолчанию
            if (Tariffs.Count == 0)
            {
                Tariffs.Add(new Tariff(1, "Geely Coolray", 130, 120, 300, 0.20m));
                Tariffs.Add(new Tariff(2, "Geely Emgrand", 100, 90, 300, 0.20m));
                Tariffs.Add(new Tariff(3, "Geely Cityray", 160, 140, 300, 0.20m));
                Tariffs.Add(new Tariff(4, "BELGEE X50+", 150, 130, 300, 0.20m));
                SaveTariffs();
            }
        }

        public void SaveCars() => File.WriteAllLines(CarsFile, Cars.Select(c => c.ToFileString()), Encoding.UTF8);
        public void SaveClients() => File.WriteAllLines(ClientsFile, Clients.Select(c => c.ToFileString()), Encoding.UTF8);
        public void SaveContracts() => File.WriteAllLines(ContractsFile, Contracts.Select(c => c.ToFileString()), Encoding.UTF8);
        public void SaveTariffs() => File.WriteAllLines(TariffsFile, Tariffs.Select(t => t.ToFileString()), Encoding.UTF8);
        public void SaveUsers() => File.WriteAllLines(UsersFile, Users.Select(u => u.ToFileString()), Encoding.UTF8);

        public int GetNextCarId() => Cars.Count == 0 ? 1 : Cars.Max(c => c.Id) + 1;
        public int GetNextClientId() => Clients.Count == 0 ? 1 : Clients.Max(c => c.Id) + 1;
        public int GetNextContractId() => Contracts.Count == 0 ? 1 : Contracts.Max(c => c.Id) + 1;

        public Client GetClientById(int id) => Clients.FirstOrDefault(c => c.Id == id);
        public Car GetCarById(int id) => Cars.FirstOrDefault(c => c.Id == id);
        public Tariff GetTariffByModel(string model) =>
            Tariffs.FirstOrDefault(t => t.CarModel.ToLower() == model.ToLower());

        public bool IsCarAvailable(int carId, DateTime start, DateTime end)
        {
            foreach (var c in Contracts.Where(c => c.CarId == carId && c.Status == "Активен"))
            {
                if (start < c.EndDate && end > c.StartDate)
                    return false;
            }
            return true;
        }

        public decimal CalculateCost(Tariff tariff, int days, int startMileage, int endMileage, decimal extra = 0)
        {
            decimal rate = days >= 3 ? tariff.DailyRateDiscount : tariff.DailyRate;
            decimal baseCost = rate * days;

            int total = endMileage - startMileage;
            int allowed = tariff.MileageLimit * days;
            decimal mileageCost = total > allowed ? (total - allowed) * tariff.ExtraKmPrice : 0;

            return baseCost + mileageCost + extra;
        }
    }
}
