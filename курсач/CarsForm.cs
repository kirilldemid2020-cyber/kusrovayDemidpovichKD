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
    public partial class CarsForm : Form
    {
        private readonly DataManager _data;

        public CarsForm(DataManager data)
        {
            InitializeComponent();
            _data = data;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvCars.DataSource = null;
            dgvCars.DataSource = _data.Cars.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // --- НАЧАЛО ВАЛИДАЦИИ (Пункт 3.1) ---
                // 1. Проверка года
                if (!int.TryParse(txtYear.Text, out int year))
                {
                    MessageBox.Show("Ошибка: Год должен быть числом! (например, 2021)",
                                    "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Проверка пробега
                if (!int.TryParse(txtMileage.Text, out int mileage))
                {
                    MessageBox.Show("Ошибка: Пробег должен быть числом! (например, 15000)",
                                    "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Проверка на пустые текстовые поля
                if (string.IsNullOrWhiteSpace(txtModel.Text) || string.IsNullOrWhiteSpace(txtPlate.Text))
                {
                    MessageBox.Show("Ошибка: Заполните модель и госномер!",
                                    "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // --- КОНЕЦ ВАЛИДАЦИИ ---


                // Создаем объект автомобиля
                var car = new Car
                {
                    Id = _data.GetNextCarId(),
                    Model = txtModel.Text.Trim(), // Убираем лишние пробелы
                    Year = year,                  // Используем проверенную переменную
                    PlateNumber = txtPlate.Text.Trim(),
                    VIN = txtVIN.Text.Trim(),
                    Mileage = mileage,            // Используем проверенную переменную
                    Status = "Свободен"
                };


                // --- НАЧАЛО АВТОСОЗДАНИЯ ТАРИФА (Пункт 6) ---
                // Проверяем, есть ли уже тариф для такой модели
                var existingTariff = _data.GetTariffByModel(car.Model);

                if (existingTariff == null)
                {
                    // Если тарифа нет — создаем базовый
                    var newTariff = new Tariff
                    {
                        Id = _data.Tariffs.Count > 0 ? _data.Tariffs.Max(t => t.Id) + 1 : 1,
                        CarModel = car.Model,
                        DailyRate = 150.00m,          // Базовая цена за сутки
                        DailyRateDiscount = 130.00m,  // Цена при аренде от 3 суток
                        MileageLimit = 300,           // Лимит пробега в сутки
                        ExtraKmPrice = 0.20m          // Цена за км сверх лимита
                    };

                    _data.Tariffs.Add(newTariff);
                    _data.SaveTariffs();
                }
                // --- КОНЕЦ АВТОСОЗДАНИЯ ТАРИФА ---


                // Сохраняем автомобиль
                _data.Cars.Add(car);
                _data.SaveCars();
                RefreshGrid();

                MessageBox.Show($"Автомобиль добавлен!\nДля модели '{car.Model}' установлен базовый тариф (150 руб./сутки).",
                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Logger.Write($"Добавлен автомобиль: {car.Model} ({car.PlateNumber})");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow?.DataBoundItem is Car selectedCar)
            {
                bool hasActiveContracts = _data.Contracts
                    .Any(c => c.CarId == selectedCar.Id && c.Status == "Активен");

                if (hasActiveContracts)
                {
                    MessageBox.Show("Нельзя удалить автомобиль, который находится в аренде!",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить автомобиль {selectedCar.Model}?",
                                             "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    _data.Cars.Remove(selectedCar);
                    _data.SaveCars();
                    RefreshGrid();
                    Logger.Write($"Удален автомобиль: {selectedCar.Model} ({selectedCar.PlateNumber})");
                }
            }
            else
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string query = txtSearch.Text.Trim().ToLower();

            // Если поле пустое — показываем всех
            if (string.IsNullOrEmpty(query) || query == "введите модель или номер")
            {
                RefreshGrid();
                return;
            }

            // Ищем по модели ИЛИ по госномеру
            var result = _data.Cars
                .Where(c => c.Model.ToLower().Contains(query) ||
                            c.PlateNumber.ToLower().Contains(query))
                .ToList();

            dgvCars.DataSource = null;
            dgvCars.DataSource = result;

            if (result.Count == 0)
                MessageBox.Show("Ничего не найдено.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtSearch.Text = "";
            RefreshGrid();
        }

        private void CarsForm_Load(object sender, EventArgs e)
        {

            txtSearch.Text = "Введите модель или номер";
            txtSearch.ForeColor = System.Drawing.Color.Gray;

            txtSearch.Enter += (s, ev) => {
                if (txtSearch.Text == "Введите модель или номер")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = System.Drawing.Color.Black;
                }
            };
            txtSearch.Leave += (s, ev) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Введите модель или номер";
                    txtSearch.ForeColor = System.Drawing.Color.Gray;
                }
            };
            ThemeManager.ApplyTheme(this);
        }

        private void btnMaintenance_Click(object sender, EventArgs e)
        {

            if (dgvCars.CurrentRow?.DataBoundItem is Car selectedCar)
            {
                // Проверяем, не в аренде ли машина
                if (selectedCar.Status == "В аренде")
                {
                    MessageBox.Show("Нельзя отправить на ТО автомобиль, который находится в аренде!",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Переключаем статус
                if (selectedCar.Status == "Свободен")
                {
                    selectedCar.Status = "На обслуживании";
                    MessageBox.Show($"Автомобиль {selectedCar.Model} отправлен на ТО.");
                }
                else if (selectedCar.Status == "На обслуживании")
                {
                    selectedCar.Status = "Свободен";
                    MessageBox.Show($"Автомобиль {selectedCar.Model} вернулся с ТО и снова доступен для аренды.");
                }

                _data.SaveCars();
                Logger.Write($"Статус автомобиля {selectedCar.Model} изменён на «{selectedCar.Status}»");
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
            }
        }

        private void btnSortByModel_Click(object sender, EventArgs e)
        {

            dgvCars.DataSource = null;
            dgvCars.DataSource = _data.Cars.OrderBy(c => c.Model).ToList();
        }

        private void btnSortByYear_Click(object sender, EventArgs e)
        {

            dgvCars.DataSource = null;
            dgvCars.DataSource = _data.Cars.OrderByDescending(c => c.Year).ToList();
        }
        private bool _isEditing = false;
        private Car _editingCar = null;

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow?.DataBoundItem is Car selectedCar)
            {
                // Заполняем поля данными выбранной машины
                txtModel.Text = selectedCar.Model;
                txtYear.Text = selectedCar.Year.ToString();
                txtPlate.Text = selectedCar.PlateNumber;
                txtVIN.Text = selectedCar.VIN;
                txtMileage.Text = selectedCar.Mileage.ToString();

                _editingCar = selectedCar; // Запоминаем, кого редактируем
                btnSaveEdit.Enabled = true; // Включаем кнопку сохранения
                btnAdd.Enabled = false;     // Блокируем добавление, чтобы не путаться

                MessageBox.Show("Измените данные и нажмите «Сохранить изменения».");
            }
            else
            {
                MessageBox.Show("Выберите автомобиль в таблице.");
            }
        }

        private void btnSaveEdit_Click(object sender, EventArgs e)
        {
            if (_editingCar == null)
            {
                MessageBox.Show("Сначала выберите автомобиль для редактирования.");
                return;
            }

            try
            {
                // Валидация
                if (!int.TryParse(txtYear.Text, out int year))
                {
                    MessageBox.Show("Год должен быть числом!");
                    return;
                }
                if (!int.TryParse(txtMileage.Text, out int mileage))
                {
                    MessageBox.Show("Пробег должен быть числом!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtModel.Text) || string.IsNullOrWhiteSpace(txtPlate.Text))
                {
                    MessageBox.Show("Заполните модель и госномер!");
                    return;
                }

                // Обновляем данные
                _editingCar.Model = txtModel.Text.Trim();
                _editingCar.Year = year;
                _editingCar.PlateNumber = txtPlate.Text.Trim();
                _editingCar.VIN = txtVIN.Text.Trim();
                _editingCar.Mileage = mileage;

                _data.SaveCars();
                RefreshGrid();
                Logger.Write($"Изменен автомобиль: {_editingCar.Model}"); // Логирование
                MessageBox.Show("Данные обновлены!");

                // Сбрасываем режим
                _editingCar = null;
                btnSaveEdit.Enabled = false;
                btnAdd.Enabled = true; // Возвращаем кнопку добавления
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnSortByMileage_Click(object sender, EventArgs e)
        {

            dgvCars.DataSource = null;
            dgvCars.DataSource = _data.Cars.OrderBy(c => c.Mileage).ToList();
        }

        private void btnExportCars_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV файл (*.csv)|*.csv";
            sfd.FileName = $"Автопарк_{DateTime.Now:yyyy-MM-dd}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Заголовок таблицы
                    var lines = new List<string>();
                    lines.Add("ID;Модель;Год;Госномер;VIN;Пробег;Статус");

                    // Данные
                    foreach (var car in _data.Cars)
                    {
                        lines.Add($"{car.Id};{car.Model};{car.Year};{car.PlateNumber};{car.VIN};{car.Mileage};{car.Status}");
                    }

                    // Сохраняем в файл
                    File.WriteAllLines(sfd.FileName, lines, System.Text.Encoding.UTF8);
                    MessageBox.Show("Данные успешно экспортированы!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message);
                }
            }
        }
    }
}
