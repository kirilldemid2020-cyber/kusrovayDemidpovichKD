using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace курсач
{
    public partial class MainForm : Form
    {
        private readonly DataManager _data;
        private readonly User _currentUser;

        public MainForm(DataManager data, User user)
        {
            InitializeComponent();
            _data = data;
            _currentUser = user;

            // Показываем кто вошел
            lblUserInfo.Text = $"Пользователь: {user.FullName} ({user.Role})";

            // Разграничение прав (например, Механик не видит договоры)
            if (_currentUser.Role == "Механик")
            {
                btnClients.Enabled = false;
                btnContracts.Enabled = false;
                btnReports.Enabled = false;
            }
            else if (_currentUser.Role == "Менеджер")
            {
                // Менеджер работает с клиентами и договорами, но не видит финансовые отчеты
                btnReports.Enabled = false;
            }
            else if (_currentUser.Role == "Администратор")
            {
                // Администратору доступно всё (ничего не блокируем)
            }
        }
        

        private void MainForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
        }

        private void btnCars_Click(object sender, EventArgs e)
        {

            // Открываем форму автопарка
            CarsForm carsForm = new CarsForm(_data);
            carsForm.ShowDialog(); // ShowDialog блокирует главное окно, пока не закроют это
        }

        private void btnClients_Click(object sender, EventArgs e)
        {

            ClientsForm clientsForm = new ClientsForm(_data);
            clientsForm.ShowDialog();
        }

        private void btnContracts_Click(object sender, EventArgs e)
        {

            ContractsForm contractsForm = new ContractsForm(_data);
            contractsForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {

            ReportsForm reportsForm = new ReportsForm(_data);
            reportsForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Logger.Write("Выход из программы");
            Application.Exit();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnTheme_Click(object sender, EventArgs e)
        {

            // Переключаем флаг темы
            ThemeManager.IsDarkMode = !ThemeManager.IsDarkMode;

            // Меняем текст на кнопке
            btnTheme.Text = ThemeManager.IsDarkMode ? "Светлая тема" : "Тёмная тема";

            // Применяем тему ко всем открытым формам
            ApplyThemeToAllForms();
        }
        private void ApplyThemeToAllForms()
        {
            // Применяем к текущей форме
            ThemeManager.ApplyTheme(this);

            // Применяем ко всем дочерним формам (если они открыты)
            foreach (Form form in Application.OpenForms)
            {
                ThemeManager.ApplyTheme(form);
            }
        }
        private bool isBelarusian = false;
        private void button1_Click_1(object sender, EventArgs e)
        {
            isBelarusian = !isBelarusian;

            if (isBelarusian)
            {
                this.Text = "Галоўнае меню - Аўтапракат";

                btnCars.Text = "Аўтапарк";
                btnClients.Text = "Кліенты";
                btnContracts.Text = "Дамовы арэнды";
                btnReports.Text = "Справаздачы";
                btnTheme.Text = "Цёмная тэма";
                btnLang.Text = "На рускую";

                // Меняем надпись пользователя (роль переводим вручную)
                string roleBel = _currentUser.Role == "Администратор" ? "Адміністратар" :
                                 _currentUser.Role == "Менеджер" ? "Мэнэджар" :
                                 _currentUser.Role == "Механик" ? "Мэханік" : _currentUser.Role;

                lblUserInfo.Text = $"Карыстальнік: {_currentUser.FullName} ({roleBel})";
            }
            else
            {
                this.Text = "Главное меню - Автопрокат";

                btnCars.Text = "Автопарк";
                btnClients.Text = "Клиенты";
                btnContracts.Text = "Договоры аренды";
                btnReports.Text = "Отчеты";
                btnTheme.Text = "Тёмная тема";
                btnLang.Text = "На беларускую";

                // Возвращаем русский текст
                lblUserInfo.Text = $"Пользователь: {_currentUser.FullName} ({_currentUser.Role})";
            }
        }

        private void btnResetData_Click(object sender, EventArgs e)
        {

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить ВСЕ данные (машины, клиенты, договоры)?\n" +
                "Это действие необратимо!",
                "Подтверждение сброса",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string dataFolder = DataManager.DataFolder;
                    if (Directory.Exists(dataFolder))
                    {
                        Directory.Delete(dataFolder, true); // Удаляем папку со всеми файлами
                        Logger.Write("Сброс базы данных");
                    }
                    MessageBox.Show("Данные удалены. Программа будет перезапущена.");

                    Application.Restart(); // Перезапуск
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }
    }
}
