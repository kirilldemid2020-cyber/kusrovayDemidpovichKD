using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace курсач
{
    public partial class LoginForm : Form
    {
        // 1. Объявляем переменную для работы с данными
        private readonly DataManager _data;

        // 2. Создаем конструктор, который принимает DataManager
        public LoginForm(DataManager data)
        {
            InitializeComponent(); // Этот метод создается автоматически, не удаляйте его
            _data = data;          // Сохраняем переданные данные в переменную
        }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль!";
                return;
            }

            string hash = User.ComputeHash(password);
            var user = _data.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == hash);

            if (user == null)
            {
                MessageBox.Show ("Неверный логин или пароль!");
                return;
            }
            Logger.CurrentUser = user.FullName;                      // <- добавить
            Logger.Write($"Вход в систему. Роль: {user.Role}");
            // Если пользователь найден, открываем главную форму (ее мы создадим позже)
            // Пока просто покажем сообщение, чтобы проверить работу
            MessageBox.Show($"Добро пожаловать, {user.FullName}!\nВаша роль: {user.Role}");

            
            var mainForm = new MainForm(_data, user);
             mainForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
        }
    }
}
