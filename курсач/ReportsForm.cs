using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace курсач
{
    public partial class ReportsForm : Form
    {
        private readonly DataManager _data;

        public ReportsForm(DataManager data)
        {
            InitializeComponent();
            _data = data;
        }
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRevenue_Click(object sender, EventArgs e)
        {

            // Берем только завершенные договоры за выбранный период
            var contracts = _data.Contracts
                .Where(c => c.StartDate >= dtpFrom.Value.Date && c.StartDate <= dtpTo.Value.Date && c.Status == "Завершен")
                .ToList();

            decimal total = contracts.Sum(c => c.TotalCost);

            txtReport.Text = "=== ОТЧЕТ ПО ВЫРУЧКЕ ===\r\n" +
                             $"Период: {dtpFrom.Value:dd.MM.yyyy} - {dtpTo.Value:dd.MM.yyyy}\r\n" +
                             $"Количество завершенных договоров: {contracts.Count}\r\n" +
                             $"Итоговая выручка: {total:F2} руб.\r\n\r\n" +
                             "Детализация:\r\n";

            foreach (var c in contracts)
            {
                var client = _data.GetClientById(c.ClientId);
                var car = _data.GetCarById(c.CarId);
                txtReport.Text += $"Договор №{c.Id} от {c.StartDate:dd.MM.yyyy} | {client?.FullName} | {car?.Model} | {c.TotalCost:F2} руб.\r\n";
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

            int total = _data.Cars.Count;
            int rented = _data.Cars.Count(c => c.Status == "В аренде");
            int free = _data.Cars.Count(c => c.Status == "Свободен");
            double percent = total > 0 ? (double)rented / total * 100 : 0;

            txtReport.Text = "=== ЗАГРУЗКА АВТОПАРКА ===\r\n" +
                             $"Всего автомобилей: {total}\r\n" +
                             $"Находится в аренде: {rented}\r\n" +
                             $"Свободно: {free}\r\n" +
                             $"Коэффициент загрузки: {percent:F1}%\r\n\r\n" +
                             "Текущий статус по машинам:\r\n";

            foreach (var car in _data.Cars)
            {
                txtReport.Text += $"{car.Model} ({car.PlateNumber}) - {car.Status}\r\n";
            }
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
        }

        private void btnSaveReport_Click(object sender, EventArgs e)
        {

            // Проверяем, есть ли что сохранять
            if (string.IsNullOrWhiteSpace(txtReport.Text))
            {
                MessageBox.Show("Сначала сформируйте отчет!");
                return;
            }

            // Открываем диалоговое окно сохранения файла
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Сохранить отчет";
            sfd.Filter = "Текстовый файл (*.txt)|*.txt|CSV файл (*.csv)|*.csv";
            sfd.FileName = $"Отчет_{DateTime.Now:yyyy-MM-dd_HH-mm}.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Сохраняем текст в файл в кодировке UTF-8
                    File.WriteAllText(sfd.FileName, txtReport.Text, System.Text.Encoding.UTF8);
                    MessageBox.Show($"Отчет успешно сохранен:\n{sfd.FileName}", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Logger.Write("Сохранён отчёт: " + sfd.FileName);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message);
                }
            }
        }
    }
}
