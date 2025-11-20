using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreManagement.Services;
using ShoeStoreManagement.Utilities;
using ShoeStoreManagement.Forms;
using ShoeStoreManagement.Models;

namespace ShoeStoreManagement.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;

        public LoginForm()
        {
            InitializeComponent();
            ApplyStyles();
        }

        private void InitializeComponent()
        {
            // Основные настройки формы
            this.Text = "Обувной магазин - Авторизация";
            this.Size = new Size(400, 550); // Увеличили высоту для логотипа
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Панель заголовка с логотипом
            var headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 120;
            headerPanel.BackColor = Constants.Colors.SecondaryBackground;

            // Логотип
            try
            {
                string logoPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "logo.png");
                if (System.IO.File.Exists(logoPath))
                {
                    var logoPicture = new PictureBox();
                    logoPicture.Image = System.Drawing.Image.FromFile(logoPath);
                    logoPicture.SizeMode = PictureBoxSizeMode.Zoom;
                    logoPicture.Size = new Size(20, 60);
                    logoPicture.Location = new Point(20, 30);
                    headerPanel.Controls.Add(logoPicture);
                }
            }
            catch
            {
                // Если логотип не загружен, продолжаем без него
            }

            var titleLabel = new Label();
            titleLabel.Text = "ОБУВНОЙ МАГАЗИН";
            titleLabel.Font = new Font("Times New Roman", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.Black;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(80, 40);

            headerPanel.Controls.Add(titleLabel);

            // Остальной код остается без изменений...
            var mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Constants.Colors.PrimaryBackground;

            // Сдвигаем все элементы вниз из-за увеличенного заголовка
            int startY = 30;

            // Поле логина
            var lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Font = new Font("Times New Roman", 12);
            lblLogin.Location = new Point(50, startY);
            lblLogin.AutoSize = true;

            txtLogin = new TextBox();
            txtLogin.Name = "txtLogin";
            txtLogin.Font = new Font("Times New Roman", 12);
            txtLogin.Location = new Point(50, startY + 30);
            txtLogin.Size = new Size(300, 30);
            txtLogin.TabIndex = 0;

            // Поле пароля
            var lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Times New Roman", 12);
            lblPassword.Location = new Point(50, startY + 80);
            lblPassword.AutoSize = true;

            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Font = new Font("Times New Roman", 12);
            txtPassword.Location = new Point(50, startY + 110);
            txtPassword.Size = new Size(300, 30);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TabIndex = 1;

            // Кнопка входа
            var btnLogin = new Button();
            btnLogin.Name = "btnLogin";
            btnLogin.Text = "ВОЙТИ";
            btnLogin.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            btnLogin.Location = new Point(50, startY + 170);
            btnLogin.Size = new Size(300, 40);
            btnLogin.BackColor = Constants.Colors.Accent;
            btnLogin.ForeColor = Color.Black;
            btnLogin.TabIndex = 2;
            btnLogin.Click += BtnLogin_Click;

            // Кнопка гостя
            var btnGuest = new Button();
            btnGuest.Name = "btnGuest";
            btnGuest.Text = "ВОЙТИ КАК ГОСТЬ";
            btnGuest.Font = new Font("Times New Roman", 10);
            btnGuest.Location = new Point(50, startY + 230);
            btnGuest.Size = new Size(300, 35);
            btnGuest.BackColor = Color.LightGray;
            btnGuest.ForeColor = Color.Black;
            btnGuest.TabIndex = 3;
            btnGuest.Click += BtnGuest_Click;

       

            mainPanel.Controls.AddRange(new Control[] {
        lblLogin, txtLogin,
        lblPassword, txtPassword,
        btnLogin, btnGuest,
      
    });

            this.Controls.AddRange(new Control[] { mainPanel, headerPanel });

            txtPassword.KeyPress += TxtPassword_KeyPress;
        }
        private void ApplyStyles()
        {
            // Установка шрифта по умолчанию
            this.Font = new Font("Times New Roman", 10);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Валидация
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Аутентификация
            try
            {
                var user = AuthService.Authenticate(login, password);

                if (user != null)
                {
                    Session.CurrentUser = user;

                    MessageBox.Show("Добро пожаловать, " + user.FullName + "!",
                                  "Успешный вход",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Открываем главную форму
                    OpenMainForm();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль",
                                  "Ошибка авторизации",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Text = "";
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при авторизации: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuest_Click(object sender, EventArgs e)
        {
            // Создаем временного пользователя-гостя
            Session.CurrentUser = new User
            {
                UserID = 0,
                Login = "guest",
                FirstName = "Гость",
                LastName = "",
                Patronymic = "",
                RoleID = Constants.Roles.Guest,
                RoleName = "Гость"
            };

            MessageBox.Show("Вы вошли как гость. Доступен ограниченный функционал.",
                          "Гостевой вход",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

            OpenMainForm();
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Обработка нажатия Enter в поле пароля
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                BtnLogin_Click(sender, e);
            }
        }

        private void OpenMainForm()
        {
            var mainForm = new MainForm();
            mainForm.Show();
            this.Hide(); // Скрываем форму авторизации
        }
    }
}