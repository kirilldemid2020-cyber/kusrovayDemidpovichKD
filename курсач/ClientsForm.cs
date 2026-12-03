using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace курсач
{
    public partial class ClientsForm : Form
    {
        private readonly DataManager _data;

        public ClientsForm(DataManager data)
        {
            InitializeComponent();
            _data = data;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvClients.DataSource = null;
            dgvClients.DataSource = _data.Clients.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // ... (ваш код получения значений из текстбоксов) ...
                string fullName = txtFullName.Text == "Введите ФИО" ? "" : txtFullName.Text;
                string phone = txtPhone.Text == "Введите телефон" ? "" : txtPhone.Text;
                string passport = txtPassport.Text == "Введите паспорт" ? "" : txtPassport.Text;
                string license = txtLicense.Text == "Введите права" ? "" : txtLicense.Text;
                string exp = txtExp.Text == "Стаж (лет)" ? "0" : txtExp.Text;
                string age = txtAge.Text == "Возраст" ? "0" : txtAge.Text;

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show("Введите ФИО клиента!");
                    return;
                }

                // --- НАЧАЛО ПРОВЕРКИ ВОЗРАСТА И СТАЖА ---
                int ageValue = int.Parse(age);
                int expValue = int.Parse(exp);

                if (ageValue < 21)
                {
                    MessageBox.Show("Отказ в регистрации: возраст клиента меньше 21 года.\nСогласно правилам компании, аренда разрешена с 21 года.",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Прерываем добавление
                }

                if (expValue < 2)
                {
                    MessageBox.Show("Отказ в регистрации: стаж вождения менее 2 лет.\nСогласно правилам компании, стаж должен быть не менее 2 лет.",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Прерываем добавление
                }
                // --- КОНЕЦ ПРОВЕРКИ ---

                var client = new Client
                {
                    Id = _data.GetNextClientId(),
                    FullName = fullName,
                    Phone = phone,
                    PassportData = passport,
                    DriverLicense = license,
                    DrivingExperience = expValue,
                    Age = ageValue
                };

                _data.Clients.Add(client);
                _data.SaveClients();
                RefreshGrid();
                MessageBox.Show("Клиент добавлен!");
                Logger.Write($"Добавлен клиент: {client.FullName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is Client selectedClient)
            {
                // --- ПРОВЕРКА НА АКТИВНЫЕ ДОГОВОРЫ ---
                bool hasActiveContracts = _data.Contracts
                    .Any(c => c.ClientId == selectedClient.Id && c.Status == "Активен");

                if (hasActiveContracts)
                {
                    MessageBox.Show("Нельзя удалить клиента, у которого есть активный договор аренды!\n" +
                                    "Сначала завершите или отмените все его договоры.",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Прерываем удаление
                }
                // ------------------------------------

                // Подтверждение удаления
                var result = MessageBox.Show($"Удалить клиента {selectedClient.FullName}?",
                                             "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _data.Clients.Remove(selectedClient);
                    _data.SaveClients();
                    RefreshGrid();
                    Logger.Write($"Удален клиент: {selectedClient.FullName}");
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента в таблице.");
            }
        }

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            // Устанавливаем подсказки для полей ввода
            SetPlaceholder(txtFullName, "Введите ФИО");
            SetPlaceholder(txtPhone, "Введите телефон");
            SetPlaceholder(txtPassport, "Введите паспорт");
            SetPlaceholder(txtLicense, "Введите права");
            SetPlaceholder(txtExp, "Стаж (лет)");
            SetPlaceholder(txtAge, "Возраст");
            ThemeManager.ApplyTheme(this);
        }
        private void SetPlaceholder(TextBox textBox, string placeholderText)
        {
            // Устанавливаем текст подсказки
            textBox.Text = placeholderText;
            textBox.ForeColor = System.Drawing.Color.Gray;

            // Когда пользователь кликает на поле (входит в него) — очищаем текст
            textBox.Enter += (s, ev) =>
            {
                if (textBox.Text == placeholderText)
                {
                    textBox.Text = "";
                    textBox.ForeColor = System.Drawing.Color.Black;
                }
            };

            // Когда пользователь уходит с поля (выходит) и ничего не ввел — возвращаем подсказку
            textBox.Leave += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholderText;
                    textBox.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {

            dgvClients.DataSource = null;
            dgvClients.DataSource = _data.Clients.OrderBy(c => c.FullName).ToList();
        }

        private void btnSortByExp_Click(object sender, EventArgs e)
        {

            dgvClients.DataSource = null;
            dgvClients.DataSource = _data.Clients.OrderByDescending(c => c.DrivingExperience).ToList();
        }

        private void btnSortByAge_Click(object sender, EventArgs e)
        {

            dgvClients.DataSource = null;
            dgvClients.DataSource = _data.Clients.OrderBy(c => c.Age).ToList();
        }

        private void btnExportClients_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV файл (*.csv)|*.csv";
            sfd.FileName = $"Клиенты_{DateTime.Now:yyyy-MM-dd}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = new List<string>();
                    lines.Add("ID;ФИО;Телефон;Паспорт;Права;Стаж;Возраст");

                    foreach (var client in _data.Clients)
                    {
                        lines.Add($"{client.Id};{client.FullName};{client.Phone};{client.PassportData};{client.DriverLicense};{client.DrivingExperience};{client.Age}");
                    }

                    File.WriteAllLines(sfd.FileName, lines, System.Text.Encoding.UTF8);
                    MessageBox.Show("Данные успешно экспортированы!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message);
                }
            }
        }
        private Client _editingClient = null;
        private void btnEditClient_Click(object sender, EventArgs e)
        {

            if (dgvClients.CurrentRow?.DataBoundItem is Client selectedClient)
            {
                // Заполняем поля
                txtFullName.Text = selectedClient.FullName;
                txtPhone.Text = selectedClient.Phone;
                txtPassport.Text = selectedClient.PassportData;
                txtLicense.Text = selectedClient.DriverLicense;
                txtExp.Text = selectedClient.DrivingExperience.ToString();
                txtAge.Text = selectedClient.Age.ToString();

                _editingClient = selectedClient;
                btnSaveEditClient.Enabled = true;
                btnAdd.Enabled = false;
            }
            else MessageBox.Show("Выберите клиента.");
        }

        private void btnSaveEditClient_Click(object sender, EventArgs e)
        {

            if (_editingClient == null) return;

            try
            {
                if (!int.TryParse(txtAge.Text, out int age) || age < 21)
                {
                    MessageBox.Show("Возраст должен быть числом и не менее 21!");
                    return;
                }
                if (!int.TryParse(txtExp.Text, out int exp) || exp < 2)
                {
                    MessageBox.Show("Стаж должен быть числом и не менее 2 лет!");
                    return;
                }

                // Обновляем
                _editingClient.FullName = txtFullName.Text.Trim();
                _editingClient.Phone = txtPhone.Text.Trim();
                _editingClient.PassportData = txtPassport.Text.Trim();
                _editingClient.DriverLicense = txtLicense.Text.Trim();
                _editingClient.Age = age;
                _editingClient.DrivingExperience = exp;

                _data.SaveClients();
                RefreshGrid();
                MessageBox.Show("Клиент обновлен!");
                Logger.Write($"Изменен клиент: {_editingClient.FullName}");

                _editingClient = null;
                btnSaveEditClient.Enabled = false;
                btnAdd.Enabled = true;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}
