using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using ShoeStoreManagement.Models;
using ShoeStoreManagement.Services;
using ShoeStoreManagement.Utilities;

namespace ShoeStoreManagement.Forms
{
    public partial class OrdersForm : Form
    {
        private List<Order> allOrders;
        private List<Order> filteredOrders;
        private FlowLayoutPanel ordersPanel;
        private TextBox txtSearch;
        private ComboBox cmbStatusFilter;
        private Button btnAddOrder;

        public OrdersForm()
        {
            InitializeComponent();
            LoadOrders();
            ApplyFilters();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление заказами";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Times New Roman", 10);

            // Панель управления
            var controlPanel = new Panel();
            controlPanel.Dock = DockStyle.Top;
            controlPanel.Height = 80;
            controlPanel.BackColor = Constants.Colors.SecondaryBackground;
            controlPanel.Padding = new Padding(10);

            // Поиск
            var lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.Location = new Point(20, 15);
            lblSearch.AutoSize = true;

            txtSearch = new TextBox();
            txtSearch.Location = new Point(80, 12);
            txtSearch.Size = new Size(200, 25);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Фильтр по статусу
            var lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Location = new Point(300, 15);
            lblStatus.AutoSize = true;

            cmbStatusFilter = new ComboBox();
            cmbStatusFilter.Location = new Point(350, 12);
            cmbStatusFilter.Size = new Size(150, 25);
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;

            // Кнопка добавления заказа (только для администратора)
            btnAddOrder = new Button();
            btnAddOrder.Text = "ДОБАВИТЬ ЗАКАЗ";
            btnAddOrder.Location = new Point(520, 10);
            btnAddOrder.Size = new Size(150, 30);
            btnAddOrder.BackColor = Constants.Colors.Accent;
            btnAddOrder.Visible = Session.IsAdmin;
            btnAddOrder.Click += BtnAddOrder_Click;

            controlPanel.Controls.AddRange(new Control[] {
                lblSearch, txtSearch,
                lblStatus, cmbStatusFilter,
                btnAddOrder
            });

            // Панель заказов
            ordersPanel = new FlowLayoutPanel();
            ordersPanel.Dock = DockStyle.Fill;
            ordersPanel.AutoScroll = true;
            ordersPanel.BackColor = Constants.Colors.PrimaryBackground;
            ordersPanel.Padding = new Padding(10);

            this.Controls.AddRange(new Control[] { ordersPanel, controlPanel });

            LoadStatusFilter();
        }

        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Все статусы");
            cmbStatusFilter.Items.Add("Новый");
            cmbStatusFilter.Items.Add("Завершен");
            cmbStatusFilter.Items.Add("В обработке");
            cmbStatusFilter.Items.Add("Отменен");
            cmbStatusFilter.SelectedIndex = 0;
        }

        private void LoadOrders()
        {
            try
            {
                allOrders = OrderService.GetAllOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заказов: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            if (allOrders == null) return;

            filteredOrders = allOrders.ToList();

            // Применение поиска
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                var searchTerm = txtSearch.Text.ToLower();
                filteredOrders = filteredOrders.Where(o =>
                    o.OrderCode.ToLower().Contains(searchTerm) ||
                    o.CustomerName.ToLower().Contains(searchTerm) ||
                    o.PickupAddress.ToLower().Contains(searchTerm) ||
                    o.PickupCode.ToLower().Contains(searchTerm)
                ).ToList();
            }

            // Применение фильтра по статусу
            if (cmbStatusFilter.SelectedIndex > 0)
            {
                var selectedStatus = cmbStatusFilter.SelectedItem.ToString();
                filteredOrders = filteredOrders.Where(o => o.StatusName == selectedStatus).ToList();
            }

            // Сортировка по дате заказа (новые сверху)
            filteredOrders = filteredOrders.OrderByDescending(o => o.OrderDate).ToList();

            DisplayOrders();
        }

        private void DisplayOrders()
        {
            ordersPanel.Controls.Clear();

            if (filteredOrders == null || filteredOrders.Count == 0)
            {
                var noOrdersLabel = new Label();
                noOrdersLabel.Text = "Заказы не найдены";
                noOrdersLabel.Font = new Font("Times New Roman", 14);
                noOrdersLabel.AutoSize = true;
                ordersPanel.Controls.Add(noOrdersLabel);
                return;
            }

            foreach (var order in filteredOrders)
            {
                var orderCard = CreateOrderCard(order);
                ordersPanel.Controls.Add(orderCard);
            }
        }

        private Panel CreateOrderCard(Order order)
        {
            var card = new Panel();
            card.Size = new Size(900, 120);
            card.Margin = new Padding(10);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.BackColor = GetOrderCardColor(order);
            card.Padding = new Padding(15);

            // Артикул заказа
            var codeLabel = new Label();
            codeLabel.Text = order.OrderCode;
            codeLabel.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            codeLabel.Location = new Point(10, 10);
            codeLabel.AutoSize = true;

            // Статус заказа
            var statusLabel = new Label();
            statusLabel.Text = "Статус: " + order.StatusName;
            statusLabel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            statusLabel.Location = new Point(200, 10);
            statusLabel.AutoSize = true;

            // Адрес пункта выдачи
            var addressLabel = new Label();
            addressLabel.Text = "Адрес: " + order.PickupAddress;
            addressLabel.Font = new Font("Times New Roman", 9);
            addressLabel.Location = new Point(10, 40);
            addressLabel.Size = new Size(500, 20);
            addressLabel.AutoEllipsis = true;

            // Дата заказа
            var orderDateLabel = new Label();
            orderDateLabel.Text = "Дата заказа: " + order.OrderDate.ToString("dd.MM.yyyy");
            orderDateLabel.Font = new Font("Times New Roman", 9);
            orderDateLabel.Location = new Point(10, 65);
            orderDateLabel.AutoSize = true;

            // Дата доставки
            var deliveryDateLabel = new Label();
            deliveryDateLabel.Text = "Дата доставки: " + (order.DeliveryDate.HasValue ?
                order.DeliveryDate.Value.ToString("dd.MM.yyyy") : "не указана");
            deliveryDateLabel.Font = new Font("Times New Roman", 9);
            deliveryDateLabel.Location = new Point(200, 65);
            deliveryDateLabel.AutoSize = true;

            // Клиент
            var customerLabel = new Label();
            customerLabel.Text = "Клиент: " + order.CustomerName;
            customerLabel.Font = new Font("Times New Roman", 9);
            customerLabel.Location = new Point(400, 65);
            customerLabel.AutoSize = true;

            // Код получения
            var pickupCodeLabel = new Label();
            pickupCodeLabel.Text = "Код получения: " + order.PickupCode;
            pickupCodeLabel.Font = new Font("Times New Roman", 9, FontStyle.Bold);
            pickupCodeLabel.Location = new Point(600, 10);
            pickupCodeLabel.AutoSize = true;

            // Кнопки действий
            var buttonsPanel = new Panel();
            buttonsPanel.Location = new Point(600, 40);
            buttonsPanel.Size = new Size(250, 60);

            var btnViewDetails = new Button();
            btnViewDetails.Text = "Просмотр";
            btnViewDetails.Size = new Size(80, 25);
            btnViewDetails.BackColor = Constants.Colors.Accent;
            btnViewDetails.Click += (s, e) => ViewOrderDetails(order);

            var btnEdit = new Button();
            btnEdit.Text = "Редактировать";
            btnEdit.Location = new Point(90, 0);
            btnEdit.Size = new Size(80, 25);
            btnEdit.BackColor = Color.LightBlue;
            btnEdit.Visible = Session.IsAdmin;
            btnEdit.Click += (s, e) => EditOrder(order);

            var btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Location = new Point(180, 0);
            btnDelete.Size = new Size(60, 25);
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.Visible = Session.IsAdmin;
            btnDelete.Click += (s, e) => DeleteOrder(order);

            buttonsPanel.Controls.AddRange(new Control[] { btnViewDetails, btnEdit, btnDelete });

            card.Controls.AddRange(new Control[] {
                codeLabel, statusLabel, addressLabel,
                orderDateLabel, deliveryDateLabel, customerLabel,
                pickupCodeLabel, buttonsPanel
            });

            return card;
        }

        private Color GetOrderCardColor(Order order)
        {
            // Разные цвета для разных статусов
            switch (order.StatusName)
            {
                case "Новый":
                    return Color.LightYellow;
                case "В обработке":
                    return Color.LightBlue;
                case "Завершен":
                    return Color.LightGreen;
                case "Отменен":
                    return Color.LightCoral;
                default:
                    return Constants.Colors.PrimaryBackground;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void BtnAddOrder_Click(object sender, EventArgs e)
        {
            var editForm = new OrderEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                ApplyFilters();
            }
        }

        private void ViewOrderDetails(Order order)
        {
            try
            {
                var orderDetails = OrderService.GetOrderDetails(order.OrderID);
                ShowOrderDetailsDialog(order, orderDetails);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке деталей заказа: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditOrder(Order order)
        {
            var editForm = new OrderEditForm(order);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                ApplyFilters();
            }
        }

        private void DeleteOrder(Order order)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить заказ {order.OrderCode}?",
                                       "Подтверждение удаления",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    OrderService.DeleteOrder(order.OrderID);
                    MessageBox.Show("Заказ успешно удален!", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    ApplyFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении заказа: " + ex.Message,
                                  "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowOrderDetailsDialog(Order order, List<OrderDetail> orderDetails)
        {
            var detailsForm = new Form();
            detailsForm.Text = "Детали заказа: " + order.OrderCode;
            detailsForm.Size = new Size(500, 400);
            detailsForm.StartPosition = FormStartPosition.CenterParent;
            detailsForm.Font = new Font("Times New Roman", 10);

            var mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Padding = new Padding(20);

            var infoLabel = new Label();
            infoLabel.Text = $"Заказ: {order.OrderCode}\n" +
                           $"Статус: {order.StatusName}\n" +
                           $"Клиент: {order.CustomerName}\n" +
                           $"Адрес: {order.PickupAddress}\n" +
                           $"Дата заказа: {order.OrderDate:dd.MM.yyyy}\n" +
                           $"Код получения: {order.PickupCode}";
            infoLabel.AutoSize = true;
            infoLabel.Location = new Point(10, 10);

            var detailsLabel = new Label();
            detailsLabel.Text = "Состав заказа:";
            detailsLabel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            detailsLabel.AutoSize = true;
            detailsLabel.Location = new Point(10, 100);

            var detailsList = new ListBox();
            detailsList.Location = new Point(10, 130);
            detailsList.Size = new Size(450, 150);
            detailsList.Font = new Font("Times New Roman", 9);

            foreach (var detail in orderDetails)
            {
                detailsList.Items.Add($"{detail.ProductName} ({detail.ProductArticle}) - {detail.Quantity} шт. x {detail.Price:C} = {detail.Total:C}");
            }

            var totalLabel = new Label();
            totalLabel.Text = $"Итого: {orderDetails.Sum(d => d.Total):C}";
            totalLabel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            totalLabel.AutoSize = true;
            totalLabel.Location = new Point(10, 290);

            var btnClose = new Button();
            btnClose.Text = "ЗАКРЫТЬ";
            btnClose.Location = new Point(350, 320);
            btnClose.Size = new Size(100, 30);
            btnClose.BackColor = Constants.Colors.Accent;
            btnClose.Click += (s, e) => detailsForm.Close();

            mainPanel.Controls.AddRange(new Control[] {
                infoLabel, detailsLabel, detailsList, totalLabel, btnClose
            });

            detailsForm.Controls.Add(mainPanel);
            detailsForm.ShowDialog();
        }
    }
}