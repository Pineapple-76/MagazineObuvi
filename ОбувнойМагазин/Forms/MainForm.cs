using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreManagement.Utilities;

namespace ShoeStoreManagement.Forms
{
    public partial class MainForm : Form
    {
        private Label lblUserInfo;
        private Button btnOrders;

        public MainForm()
        {
            InitializeComponent();
            ApplyStyles();
            UpdateUserInfo();
        }

        private void InitializeComponent()
        {
            // Основные настройки формы
            this.Text = "Обувной магазин - Главная";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // Панель заголовка
            var headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 80;
            headerPanel.BackColor = Constants.Colors.SecondaryBackground;

            // Заголовок
            var titleLabel = new Label();
            titleLabel.Text = "ОБУВНОЙ МАГАЗИН - СИСТЕМА УПРАВЛЕНИЯ";
            titleLabel.Font = new Font("Times New Roman", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.Black;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 25);

            // Информация о пользователе
            lblUserInfo = new Label();
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Font = new Font("Times New Roman", 10);
            lblUserInfo.ForeColor = Color.Black;
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(700, 30);

            headerPanel.Controls.AddRange(new Control[] { titleLabel, lblUserInfo });

            // Панель навигации
            var navPanel = new Panel();
            navPanel.Dock = DockStyle.Left;
            navPanel.Width = 200;
            navPanel.BackColor = Color.White;
            navPanel.BorderStyle = BorderStyle.FixedSingle;

            // Кнопки навигации
            var btnProducts = new Button();
            btnProducts.Name = "btnProducts";
            btnProducts.Text = "ТОВАРЫ";
            btnProducts.Font = new Font("Times New Roman", 12);
            btnProducts.Location = new Point(10, 20);
            btnProducts.Size = new Size(180, 40);
            btnProducts.BackColor = Constants.Colors.Accent;
            btnProducts.Click += BtnProducts_Click;

            btnOrders = new Button();
            btnOrders.Name = "btnOrders";
            btnOrders.Text = "ЗАКАЗЫ";
            btnOrders.Font = new Font("Times New Roman", 12);
            btnOrders.Location = new Point(10, 70);
            btnOrders.Size = new Size(180, 40);
            btnOrders.BackColor = Constants.Colors.Accent;
            btnOrders.Click += BtnOrders_Click;

            var btnLogout = new Button();
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "ВЫХОД";
            btnLogout.Font = new Font("Times New Roman", 12);
            btnLogout.Location = new Point(10, 600);
            btnLogout.Size = new Size(180, 40);
            btnLogout.BackColor = Color.LightCoral;
            btnLogout.Click += BtnLogout_Click;

            navPanel.Controls.AddRange(new Control[] { btnProducts, btnOrders, btnLogout });

            // Основная панель контента
            var contentPanel = new Panel();
            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Constants.Colors.PrimaryBackground;

            // Добавление элементов на форму
            this.Controls.AddRange(new Control[] { contentPanel, navPanel, headerPanel });

            // Настройка видимости кнопок в зависимости от роли
            UpdateNavigationVisibility();
        }

        private void ApplyStyles()
        {
            this.Font = new Font("Times New Roman", 10);
        }

        private void UpdateUserInfo()
        {
            if (lblUserInfo != null && Session.CurrentUser != null)
            {
                lblUserInfo.Text = Session.CurrentUser.FullName + " (" + Session.CurrentUser.RoleName + ")";
            }
        }

        private void UpdateNavigationVisibility()
        {
            if (btnOrders != null)
            {
                btnOrders.Visible = Session.IsManager || Session.IsAdmin;
            }
        }

        private void BtnProducts_Click(object sender, EventArgs e)
        {
            var productForm = new ProductCatalogForm();
            productForm.ShowDialog();
        }

        private void BtnOrders_Click(object sender, EventArgs e)
        {
            if (Session.IsManager || Session.IsAdmin)
            {
                var ordersForm = new OrdersForm();
                ordersForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Доступ запрещен. Недостаточно прав.",
                              "Ошибка доступа",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?",
                                       "Подтверждение выхода",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Logout();

                // Возвращаемся к форме авторизации
                var loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // При закрытии главной формы выходим из приложения
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
            base.OnFormClosing(e);
        }
    }
}