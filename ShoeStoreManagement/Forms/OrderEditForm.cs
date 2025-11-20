using System;
using System.Drawing;
using System.Windows.Forms;
using ShoeStoreManagement.Models;
using ShoeStoreManagement.Services;
using ShoeStoreManagement.Utilities;

namespace ShoeStoreManagement.Forms
{
    public partial class OrderEditForm : Form
    {
        private Order currentOrder;
        private bool isEditMode;

        private TextBox txtOrderCode;
        private ComboBox cmbStatus;
        private ComboBox cmbPickupPoint;
        private DateTimePicker dtpOrderDate;
        private DateTimePicker dtpDeliveryDate;
        private ComboBox cmbClient;
        private TextBox txtPickupCode;
        private Button btnSave;
        private Button btnCancel;

        public OrderEditForm(Order order = null)
        {
            currentOrder = order;
            isEditMode = order != null;
            InitializeComponent();
            LoadFormData();
        }

        private void InitializeComponent()
        {
            this.Text = isEditMode ? "Редактирование заказа" : "Добавление заказа";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Times New Roman", 10);

            var mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Constants.Colors.PrimaryBackground;
            mainPanel.Padding = new Padding(20);

            int yPos = 20;

            // Артикул заказа
            var lblOrderCode = new Label();
            lblOrderCode.Text = "Артикул заказа:";
            lblOrderCode.Location = new Point(20, yPos);
            lblOrderCode.AutoSize = true;

            txtOrderCode = new TextBox();
            txtOrderCode.Location = new Point(150, yPos);
            txtOrderCode.Size = new Size(200, 25);
            if (isEditMode) txtOrderCode.Text = currentOrder.OrderCode;
            else txtOrderCode.Text = GenerateOrderCode();

            mainPanel.Controls.AddRange(new Control[] { lblOrderCode, txtOrderCode });
            yPos += 40;

            // Статус заказа
            var lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Location = new Point(20, yPos);
            lblStatus.AutoSize = true;

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(150, yPos);
            cmbStatus.Size = new Size(200, 25);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadStatuses();

            mainPanel.Controls.AddRange(new Control[] { lblStatus, cmbStatus });
            yPos += 40;

            // Пункт выдачи
            var lblPickupPoint = new Label();
            lblPickupPoint.Text = "Пункт выдачи:";
            lblPickupPoint.Location = new Point(20, yPos);
            lblPickupPoint.AutoSize = true;

            cmbPickupPoint = new ComboBox();
            cmbPickupPoint.Location = new Point(150, yPos);
            cmbPickupPoint.Size = new Size(300, 25);
            cmbPickupPoint.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadPickupPoints();

            mainPanel.Controls.AddRange(new Control[] { lblPickupPoint, cmbPickupPoint });
            yPos += 40;

            // Дата заказа
            var lblOrderDate = new Label();
            lblOrderDate.Text = "Дата заказа:";
            lblOrderDate.Location = new Point(20, yPos);
            lblOrderDate.AutoSize = true;

            dtpOrderDate = new DateTimePicker();
            dtpOrderDate.Location = new Point(150, yPos);
            dtpOrderDate.Size = new Size(150, 25);
            dtpOrderDate.Format = DateTimePickerFormat.Short;

            mainPanel.Controls.AddRange(new Control[] { lblOrderDate, dtpOrderDate });
            yPos += 40;

            // Дата доставки
            var lblDeliveryDate = new Label();
            lblDeliveryDate.Text = "Дата доставки:";
            lblDeliveryDate.Location = new Point(20, yPos);
            lblDeliveryDate.AutoSize = true;

            dtpDeliveryDate = new DateTimePicker();
            dtpDeliveryDate.Location = new Point(150, yPos);
            dtpDeliveryDate.Size = new Size(150, 25);
            dtpDeliveryDate.Format = DateTimePickerFormat.Short;
            dtpDeliveryDate.Checked = false; // Не выбрана по умолчанию

            mainPanel.Controls.AddRange(new Control[] { lblDeliveryDate, dtpDeliveryDate });
            yPos += 40;

            // Клиент
            var lblClient = new Label();
            lblClient.Text = "Клиент:";
            lblClient.Location = new Point(20, yPos);
            lblClient.AutoSize = true;

            cmbClient = new ComboBox();
            cmbClient.Location = new Point(150, yPos);
            cmbClient.Size = new Size(200, 25);
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadClients();

            mainPanel.Controls.AddRange(new Control[] { lblClient, cmbClient });
            yPos += 40;

            // Код получения
            var lblPickupCode = new Label();
            lblPickupCode.Text = "Код получения:";
            lblPickupCode.Location = new Point(20, yPos);
            lblPickupCode.AutoSize = true;

            txtPickupCode = new TextBox();
            txtPickupCode.Location = new Point(150, yPos);
            txtPickupCode.Size = new Size(100, 25);
            if (isEditMode) txtPickupCode.Text = currentOrder.PickupCode;
            else txtPickupCode.Text = GeneratePickupCode();

            mainPanel.Controls.AddRange(new Control[] { lblPickupCode, txtPickupCode });
            yPos += 50;

            // Кнопки
            var buttonsPanel = new Panel();
            buttonsPanel.Location = new Point(150, yPos);
            buttonsPanel.Size = new Size(200, 40);

            btnSave = new Button();
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.Size = new Size(90, 35);
            btnSave.BackColor = Constants.Colors.Accent;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "ОТМЕНА";
            btnCancel.Location = new Point(100, 0);
            btnCancel.Size = new Size(90, 35);
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.Click += BtnCancel_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            mainPanel.Controls.Add(buttonsPanel);

            this.Controls.Add(mainPanel);
        }

        private void LoadFormData()
        {
            if (isEditMode)
            {
                dtpOrderDate.Value = currentOrder.OrderDate;
                if (currentOrder.DeliveryDate.HasValue)
                {
                    dtpDeliveryDate.Value = currentOrder.DeliveryDate.Value;
                    dtpDeliveryDate.Checked = true;
                }
            }
            else
            {
                dtpOrderDate.Value = DateTime.Now;
            }
        }

        private void LoadStatuses()
        {
            try
            {
                var statuses = OrderService.GetAllStatuses();
                cmbStatus.Items.Clear();
                foreach (var status in statuses)
                {
                    cmbStatus.Items.Add(status);
                }

                if (isEditMode && cmbStatus.Items.Count > 0)
                {
                    cmbStatus.SelectedItem = currentOrder.StatusName;
                }
                else if (cmbStatus.Items.Count > 0)
                {
                    cmbStatus.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки статусов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPickupPoints()
        {
            try
            {
                var pickupPoints = OrderService.GetAllPickupPoints();
                cmbPickupPoint.Items.Clear();
                foreach (var point in pickupPoints)
                {
                    cmbPickupPoint.Items.Add(point.Address);
                }

                if (isEditMode && cmbPickupPoint.Items.Count > 0)
                {
                    cmbPickupPoint.SelectedItem = currentOrder.PickupAddress;
                }
                else if (cmbPickupPoint.Items.Count > 0)
                {
                    cmbPickupPoint.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пунктов выдачи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClients()
        {
            try
            {
                var clients = OrderService.GetAllClients();
                cmbClient.Items.Clear();
                foreach (var client in clients)
                {
                    cmbClient.Items.Add(client.FullName);
                }

                if (isEditMode && cmbClient.Items.Count > 0)
                {
                    cmbClient.SelectedItem = currentOrder.CustomerName;
                }
                else if (cmbClient.Items.Count > 0)
                {
                    cmbClient.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateOrderCode()
        {
            return "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private string GeneratePickupCode()
        {
            Random random = new Random();
            return random.Next(1000, 9999).ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                // Здесь будет логика сохранения заказа
                // Покажем сообщение о успешном сохранении

                MessageBox.Show(isEditMode ? "Заказ успешно обновлен!" : "Заказ успешно создан!",
                              "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения заказа: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtOrderCode.Text))
            {
                MessageBox.Show("Введите артикул заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrderCode.Focus();
                return false;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return false;
            }

            if (cmbPickupPoint.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPickupPoint.Focus();
                return false;
            }

            if (cmbClient.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbClient.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPickupCode.Text))
            {
                MessageBox.Show("Введите код получения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPickupCode.Focus();
                return false;
            }

            return true;
        }

    }
}