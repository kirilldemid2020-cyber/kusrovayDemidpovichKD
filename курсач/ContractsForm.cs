using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace курсач
{
    public partial class ContractsForm : Form
    {
        private readonly DataManager _data;

        public ContractsForm(DataManager data)
        {
            InitializeComponent();
            _data = data;
            LoadComboBoxes();
            RefreshGrid();

            // --- ПОДПИСКА НА СОБЫТИЯ ДЛЯ АВТОПЕРЕСЧЕТА ---
            cmbCar.SelectedIndexChanged += (s, ev) => UpdateCost();          // при смене машины
            dtpStart.ValueChanged += (s, ev) => UpdateCost();                // при смене даты начала
            dtpEnd.ValueChanged += (s, ev) => UpdateCost();                  // при смене даты окончания
            txtStartMileage.TextChanged += (s, ev) => UpdateCost();          // при изменении пробега

            // Первичный расчет при открытии формы
            UpdateCost();
        }

        private void LoadComboBoxes()
        {
            cmbClient.DataSource = _data.Clients.ToList();
            cmbClient.DisplayMember = "FullName";

            // Показываем только свободные машины
            cmbCar.DataSource = _data.Cars.Where(c => c.Status == "Свободен").ToList();
            cmbCar.DisplayMember = "Model";
        }

        private void RefreshGrid()
        {
            dgvContracts.DataSource = null;
            dgvContracts.DataSource = _data.Contracts.ToList();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            var client = (Client)cmbClient.SelectedItem;
            var car = (Car)cmbCar.SelectedItem;

            if (client == null || car == null)
            {
                MessageBox.Show("Выберите клиента и автомобиль!");
                return;
            }

            // --- НАЧАЛО ПРОВЕРКИ ВОЗРАСТА И СТАЖА ---
            if (client.Age < 21)
            {
                MessageBox.Show($"Клиент {client.FullName} моложе 21 года. Аренда запрещена!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (client.DrivingExperience < 2)
            {
                MessageBox.Show($"У клиента {client.FullName} стаж вождения менее 2 лет. Аренда запрещена!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // --- КОНЕЦ ПРОВЕРКИ ---

            if (!_data.IsCarAvailable(car.Id, dtpStart.Value, dtpEnd.Value))
            {
                MessageBox.Show("Этот автомобиль уже занят на выбранные даты!");
                return;
            }

            try
            {
                // Считаем дни
                int days = (int)(dtpEnd.Value.Date - dtpStart.Value.Date).TotalDays;
                if (days <= 0) days = 1;

                int startMileage = int.Parse(txtStartMileage.Text);

                // Берем тариф по модели
                var tariff = _data.GetTariffByModel(car.Model);
                if (tariff == null)
                {
                    MessageBox.Show("Для этой модели не найден тариф!");
                    return;
                }

                // Считаем стоимость (пока без учета конечного пробега)
                
                decimal cost = _data.CalculateCost(tariff, days, startMileage, startMileage);

                // --- НАЧАЛО СКИДКИ ДЛЯ ПОСТОЯННЫХ КЛИЕНТОВ ---
                // Проверяем, есть ли у клиента завершенные договоры
                bool isRegularClient = _data.Contracts
                    .Any(c => c.ClientId == client.Id && c.Status == "Завершен");

                if (isRegularClient)
                {
                    cost = cost * 0.95m; // Скидка 5%
                    MessageBox.Show($"Клиент {client.FullName} является постоянным. Применена скидка 5%.\nИтоговая стоимость: {cost:F2} руб.",
                                    "Скидка");
                }
                var contract = new Contract
                {
                    Id = _data.GetNextContractId(),
                    ClientId = client.Id,
                    CarId = car.Id,
                    StartDate = dtpStart.Value,
                    EndDate = dtpEnd.Value,
                    StartMileage = startMileage,
                    EndMileage = 0,
                    TotalCost = cost,
                    Status = "Активен"
                };

                _data.Contracts.Add(contract);

                // Меняем статус машины
                car.Status = "В аренде";
                _data.SaveContracts();
                _data.SaveCars();

                lblCost.Text = $"Итого: {cost:F2} руб.";
                LoadComboBoxes();
                RefreshGrid();
                MessageBox.Show($"Договор успешно создан!\nСтоимость: {cost:F2} руб.");
                Logger.Write($"Оформлен договор №{contract.Id} на сумму {contract.TotalCost:F2} руб.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении: " + ex.Message);
            }
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {

            if (dgvContracts.CurrentRow?.DataBoundItem is Contract contract)
            {
                if (contract.Status == "Завершен")
                {
                    MessageBox.Show("Этот договор уже завершен.");
                    return;
                }

                // Запрашиваем конечный пробег (можно сделать красивое окно, но для простоты используем InputBox)
                // Создаем простенькое окно для ввода пробега
                Form prompt = new Form()
                {
                    Width = 300,
                    Height = 150,
                    Text = "Возврат автомобиля",
                    StartPosition = FormStartPosition.CenterScreen
                };
                Label textLabel = new Label() { Left = 20, Top = 20, Text = "Введите конечный пробег (км):", AutoSize = true };
                TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 240 };
                Button confirmation = new Button() { Text = "OK", Left = 100, Width = 100, Top = 80, DialogResult = DialogResult.OK };
                confirmation.Click += (s, ev) => { prompt.Close(); };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                string input = "";
                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    input = inputBox.Text;
                }

                if (int.TryParse(input, out int endMileage))
                {
                    if (endMileage < contract.StartMileage)
                    {
                        MessageBox.Show("Конечный пробег не может быть меньше начального!");
                        return;
                    }

                    var car = _data.GetCarById(contract.CarId);
                    var tariff = _data.GetTariffByModel(car.Model);
                    int days = (int)(contract.EndDate.Date - contract.StartDate.Date).TotalDays;
                    if (days <= 0) days = 1;

                    // Пересчитываем стоимость с учетом сверхлимитного пробега
                    decimal finalCost = _data.CalculateCost(tariff, days, contract.StartMileage, endMileage);

                    contract.EndMileage = endMileage;
                    contract.TotalCost = finalCost;
                    contract.Status = "Завершен";

                    car.Status = "Свободен";
                    car.Mileage = endMileage;

                    _data.SaveContracts();
                    _data.SaveCars();

                    LoadComboBoxes();
                    RefreshGrid();
                    MessageBox.Show($"Автомобиль возвращен.\nИтоговая стоимость: {finalCost:F2} руб.");
                    Logger.Write($"Завершен договор №{contract.Id}. Итоговая сумма: {finalCost:F2} руб.");
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            // Проверяем, выбран ли договор в таблице
            if (dgvContracts.CurrentRow?.DataBoundItem is Contract contract)
            {
                // Находим клиента и машину по их Id
                var client = _data.GetClientById(contract.ClientId);
                var car = _data.GetCarById(contract.CarId);

                if (client == null || car == null)
                {
                    MessageBox.Show("Ошибка: не удалось найти данные клиента или автомобиля.");
                    return;
                }

                // Формируем текст договора
                string text = "==================================================\n";
                text += "           ДОГОВОР АРЕНДЫ АВТОМОБИЛЯ\n";
                text += "==================================================\n\n";
                text += $"Номер договора: {contract.Id}\n";
                text += $"Дата оформления: {contract.StartDate:dd.MM.yyyy}\n\n";

                text += "--- ДАННЫЕ АРЕНДАТОРА ---\n";
                text += $"ФИО: {client.FullName}\n";
                text += $"Телефон: {client.Phone}\n";
                text += $"Паспорт: {client.PassportData}\n";
                text += $"Вод. удостоверение: {client.DriverLicense}\n";
                text += $"Стаж вождения: {client.DrivingExperience} лет\n\n";

                text += "--- ДАННЫЕ АВТОМОБИЛЯ ---\n";
                text += $"Модель: {car.Model}\n";
                text += $"Год выпуска: {car.Year}\n";
                text += $"Госномер: {car.PlateNumber}\n";
                text += $"VIN: {car.VIN}\n\n";

                text += "--- УСЛОВИЯ АРЕНДЫ ---\n";
                text += $"Период аренды: с {contract.StartDate:dd.MM.yyyy HH:mm} по {contract.EndDate:dd.MM.yyyy HH:mm}\n";
                text += $"Пробег при выдаче: {contract.StartMileage} км\n";
                text += $"Итоговая стоимость: {contract.TotalCost:F2} руб.\n\n";

                text += "--------------------------------------------------\n";
                text += "Подпись Арендодателя: ___________________\n";
                text += "Подпись Арендатора:   ___________________\n";

                // Сохраняем в файл
                try
                {
                    // Файл сохранится в папке с программой (рядом с exe)
                    string fileName = $"Договор_{contract.Id}.txt";

                    // Чтобы сохранить на Рабочий стол, можно использовать Environment.GetFolderPath
                    // string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    // string fileName = Path.Combine(desktop, $"Договор_{contract.Id}.txt");

                    File.WriteAllText(fileName, text, System.Text.Encoding.UTF8);

                    MessageBox.Show($"Договор успешно сохранен в файл:\n{fileName}\n\nВы можете открыть его и распечатать.",
                                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Logger.Write($"Напечатан договор №{contract.Id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Выберите договор в таблице, чтобы распечатать его.");
            }
        }
        private void UpdateCost()
        {
            // Проверяем, выбрана ли машина
            var car = (Car)cmbCar.SelectedItem;
            if (car == null)
            {
                lblCost.Text = "Итого: 0 руб.";
                return;
            }

            // Ищем тариф для этой машины
            var tariff = _data.GetTariffByModel(car.Model);
            if (tariff == null)
            {
                lblCost.Text = "Итого: (нет тарифа)";
                return;
            }

            // Считаем количество дней (минимум 1)
            int days = (int)(dtpEnd.Value.Date - dtpStart.Value.Date).TotalDays;
            if (days <= 0) days = 1;

            // Берем начальный пробег из поля (если пусто или ошибка — 0)
            int startMileage = 0;
            int.TryParse(txtStartMileage.Text, out startMileage);

            // Считаем предварительную стоимость
            // Пока пробег в конце равен начальному (сверхлимит посчитаем при возврате)
            decimal cost = _data.CalculateCost(tariff, days, startMileage, startMileage);

            // Выводим на экран
            lblCost.Text = $"Итого: {cost:F2} руб. ({days} сут.)";
        }

        private void ContractsForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
        }

       

        private void dgvContracts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            // Проверяем, что кликнули по строке (а не по заголовку)
            if (e.RowIndex < 0) return;

            if (dgvContracts.CurrentRow?.DataBoundItem is Contract contract)
            {
                var client = _data.GetClientById(contract.ClientId);
                var car = _data.GetCarById(contract.CarId);

                if (client == null || car == null)
                {
                    MessageBox.Show("Не удалось найти данные клиента или машины.");
                    return;
                }

                string info = $"=== ДЕТАЛИ ДОГОВОРА №{contract.Id} ===\n\n" +
                              $"Клиент: {client.FullName}\n" +
                              $"Телефон: {client.Phone}\n" +
                              $"Автомобиль: {car.Model} ({car.PlateNumber})\n" +
                              $"Период: с {contract.StartDate:dd.MM.yyyy HH:mm} по {contract.EndDate:dd.MM.yyyy HH:mm}\n" +
                              $"Пробег при выдаче: {contract.StartMileage} км\n" +
                              $"Пробег при возврате: {(contract.EndMileage == 0 ? "—" : contract.EndMileage.ToString() + " км")}\n" +
                              $"Стоимость: {contract.TotalCost:F2} руб.\n" +
                              $"Статус: {contract.Status}";

                MessageBox.Show(info, "Детали договора", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private Contract _editingContract = null;
        private void btnEditContract_Click(object sender, EventArgs e)
        {
            if (dgvContracts.CurrentRow?.DataBoundItem is Contract selectedContract)
            {
                if (selectedContract.Status == "Завершен")
                {
                    MessageBox.Show("Нельзя редактировать завершенный договор!");
                    return;
                }

                // Заполняем даты и пробег
                dtpStart.Value = selectedContract.StartDate;
                dtpEnd.Value = selectedContract.EndDate;
                txtStartMileage.Text = selectedContract.StartMileage.ToString();

                _editingContract = selectedContract;

                // --- УПРАВЛЯЕМ КНОПКАМИ ---
                btnCreate.Enabled = false;      // Блокируем создание
                btnSaveContract.Enabled = true; // ВКЛЮЧАЕМ кнопку сохранения

                MessageBox.Show("Измените даты и нажмите «Сохранить изменения».");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveContract_Click(object sender, EventArgs e)
        {
            if (_editingContract == null) return;

            try
            {
                // Проверяем, что ввели число для пробега
                if (!int.TryParse(txtStartMileage.Text, out int startMileage))
                {
                    MessageBox.Show("Ошибка: Пробег должен быть числом!", "Валидация");
                    return;
                }

                int days = (int)(dtpEnd.Value.Date - dtpStart.Value.Date).TotalDays;
                if (days <= 0) days = 1;

                var car = _data.GetCarById(_editingContract.CarId);
                var tariff = _data.GetTariffByModel(car.Model);

                decimal newCost = _data.CalculateCost(tariff, days, startMileage, startMileage);

                // Обновляем данные договора
                _editingContract.StartDate = dtpStart.Value;
                _editingContract.EndDate = dtpEnd.Value;
                _editingContract.StartMileage = startMileage;
                _editingContract.TotalCost = newCost;

                _data.SaveContracts();
                Logger.Write($"Изменён договор №{_editingContract.Id}");
                RefreshGrid();

                MessageBox.Show($"Договор №{_editingContract.Id} обновлен!\nНовая стоимость: {newCost:F2} руб.");

                // --- ВОЗВРАЩАЕМ КНОПКИ В ИСХОДНОЕ СОСТОЯНИЕ ---
                _editingContract = null;
                btnCreate.Enabled = true;         // Включаем кнопку создания
                btnSaveContract.Enabled = false;  // Выключаем кнопку сохранения (она станет серой)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
