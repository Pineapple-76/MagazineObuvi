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
    public partial class ProductCatalogForm : Form
    {
        private List<Product> allProducts;
        private List<Product> filteredProducts;
        private FlowLayoutPanel productsPanel;
        private TextBox txtSearch;
        private ComboBox cmbSupplierFilter;
        private ComboBox cmbSort;
        private Button btnAddProduct;

        public ProductCatalogForm()
        {
            InitializeComponent();
            LoadProducts();
            ApplyFilters();
        }

        private void InitializeComponent()
        {
            this.Text = "Каталог товаров";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Times New Roman", 10);

            // Панель управления
            var controlPanel = new Panel();
            controlPanel.Dock = DockStyle.Top;
            controlPanel.Height = 100;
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

            // Фильтр по поставщику
            var lblSupplier = new Label();
            lblSupplier.Text = "Поставщик:";
            lblSupplier.Location = new Point(300, 15);
            lblSupplier.AutoSize = true;

            cmbSupplierFilter = new ComboBox();
            cmbSupplierFilter.Location = new Point(380, 12);
            cmbSupplierFilter.Size = new Size(150, 25);
            cmbSupplierFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplierFilter.SelectedIndexChanged += CmbSupplierFilter_SelectedIndexChanged;

            // Сортировка
            var lblSort = new Label();
            lblSort.Text = "Сортировка:";
            lblSort.Location = new Point(550, 15);
            lblSort.AutoSize = true;

            cmbSort = new ComboBox();
            cmbSort.Location = new Point(630, 12);
            cmbSort.Size = new Size(150, 25);
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Items.AddRange(new object[] {
                "По количеству (возр.)",
                "По количеству (убыв.)",
                "По цене (возр.)",
                "По цене (убыв.)",
                "По скидке (убыв.)"
            });
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += CmbSort_SelectedIndexChanged;

            // Кнопка добавления товара (только для администратора)
            btnAddProduct = new Button();
            btnAddProduct.Text = "ДОБАВИТЬ ТОВАР";
            btnAddProduct.Location = new Point(800, 10);
            btnAddProduct.Size = new Size(150, 30);
            btnAddProduct.BackColor = Constants.Colors.Accent;
            btnAddProduct.Visible = Session.IsAdmin;
            btnAddProduct.Click += BtnAddProduct_Click;

            controlPanel.Controls.AddRange(new Control[] {
                lblSearch, txtSearch,
                lblSupplier, cmbSupplierFilter,
                lblSort, cmbSort,
                btnAddProduct
            });

            // Панель товаров
            productsPanel = new FlowLayoutPanel();
            productsPanel.Dock = DockStyle.Fill;
            productsPanel.AutoScroll = true;
            productsPanel.BackColor = Constants.Colors.PrimaryBackground;
            productsPanel.Padding = new Padding(10);

            this.Controls.AddRange(new Control[] { productsPanel, controlPanel });

            var btnDeleteProduct = new Button();
            btnDeleteProduct.Text = "УДАЛИТЬ ТОВАР";
            btnDeleteProduct.Location = new Point(800, 50);
            btnDeleteProduct.Size = new Size(150, 30);
            btnDeleteProduct.BackColor = Color.LightCoral;
            btnDeleteProduct.Visible = Session.IsAdmin;
            btnDeleteProduct.Click += BtnDeleteProduct_Click;

            // Добавляем в controlPanel
            controlPanel.Controls.Add(btnDeleteProduct);
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = ProductService.GetAllProducts();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке товаров: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            var suppliers = allProducts
                .Select(p => p.Supplier)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            cmbSupplierFilter.Items.Clear();
            cmbSupplierFilter.Items.Add("Все поставщики");
            cmbSupplierFilter.Items.AddRange(suppliers.ToArray());
            cmbSupplierFilter.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (allProducts == null) return;

            filteredProducts = allProducts.ToList();

            // Применение поиска
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                var searchTerm = txtSearch.Text.ToLower();
                filteredProducts = filteredProducts.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm) ||
                    p.Article.ToLower().Contains(searchTerm) ||
                    p.CategoryName.ToLower().Contains(searchTerm) ||
                    p.ManufacturerName.ToLower().Contains(searchTerm) ||
                    p.Supplier.ToLower().Contains(searchTerm)
                ).ToList();
            }

            // Применение фильтра по поставщику
            if (cmbSupplierFilter.SelectedIndex > 0)
            {
                var selectedSupplier = cmbSupplierFilter.SelectedItem.ToString();
                filteredProducts = filteredProducts.Where(p => p.Supplier == selectedSupplier).ToList();
            }

            // Применение сортировки
            switch (cmbSort.SelectedIndex)
            {
                case 0: // По количеству (возр.)
                    filteredProducts = filteredProducts.OrderBy(p => p.StockQuantity).ToList();
                    break;
                case 1: // По количеству (убыв.)
                    filteredProducts = filteredProducts.OrderByDescending(p => p.StockQuantity).ToList();
                    break;
                case 2: // По цене (возр.)
                    filteredProducts = filteredProducts.OrderBy(p => p.Price).ToList();
                    break;
                case 3: // По цене (убыв.)
                    filteredProducts = filteredProducts.OrderByDescending(p => p.Price).ToList();
                    break;
                case 4: // По скидке (убыв.)
                    filteredProducts = filteredProducts.OrderByDescending(p => p.Discount).ToList();
                    break;
            }

            DisplayProducts();
        }

        private void DisplayProducts()
        {
            productsPanel.Controls.Clear();

            if (filteredProducts == null || filteredProducts.Count == 0)
            {
                var noProductsLabel = new Label();
                noProductsLabel.Text = "Товары не найдены";
                noProductsLabel.Font = new Font("Times New Roman", 14);
                noProductsLabel.AutoSize = true;
                productsPanel.Controls.Add(noProductsLabel);
                return;
            }

            foreach (var product in filteredProducts)
            {
                var productCard = CreateProductCard(product);
                productsPanel.Controls.Add(productCard);
            }
        }

        private Panel CreateProductCard(Product product)
        {

            var card = new Panel();
            card.Size = new Size(350, 200);
            card.Margin = new Padding(10);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.BackColor = GetProductCardColor(product);
            card.Padding = new Padding(10);

            // Изображение товара
            var pictureBox = new PictureBox();
            pictureBox.Size = new Size(80, 80);
            pictureBox.Location = new Point(10, 10);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;

            // Загрузка изображения
            LoadProductImage(pictureBox, product);

            // Остальной код создания карточки остается без изменений...
            var titleLabel = new Label();
            titleLabel.Text = $"{product.CategoryName} | {product.Name}";
            titleLabel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            titleLabel.Location = new Point(100, 10);
            titleLabel.Size = new Size(230, 20);
            titleLabel.AutoEllipsis = true;

            var descLabel = new Label();
            descLabel.Text = $"Описание: {product.Description}";
            descLabel.Font = new Font("Times New Roman", 8);
            descLabel.Location = new Point(100, 35);
            descLabel.Size = new Size(230, 30);
            descLabel.AutoEllipsis = true;

            var manufacturerLabel = new Label();
            manufacturerLabel.Text = $"Производитель: {product.ManufacturerName}";
            manufacturerLabel.Font = new Font("Times New Roman", 8);
            manufacturerLabel.Location = new Point(100, 65);
            manufacturerLabel.AutoSize = true;

            var supplierLabel = new Label();
            supplierLabel.Text = $"Поставщик: {product.Supplier}";
            supplierLabel.Font = new Font("Times New Roman", 8);
            supplierLabel.Location = new Point(100, 85);
            supplierLabel.AutoSize = true;

            // Цена
            var pricePanel = new Panel();
            pricePanel.Location = new Point(100, 105);
            pricePanel.Size = new Size(150, 20);

            if (product.HasDiscount)
            {
                var oldPriceLabel = new Label();
                oldPriceLabel.Text = $"{product.Price:C}";
                oldPriceLabel.Font = new Font("Times New Roman", 8, FontStyle.Strikeout);
                oldPriceLabel.ForeColor = Color.Red;
                oldPriceLabel.AutoSize = true;

                var newPriceLabel = new Label();
                newPriceLabel.Text = $"{product.FinalPrice:C}";
                newPriceLabel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
                newPriceLabel.ForeColor = Color.Black;
                newPriceLabel.Location = new Point(oldPriceLabel.Width + 5, 0);
                newPriceLabel.AutoSize = true;

                pricePanel.Controls.AddRange(new Control[] { oldPriceLabel, newPriceLabel });
            }
            else
            {
                var priceLabel = new Label();
                priceLabel.Text = $"{product.Price:C}";
                priceLabel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
                priceLabel.AutoSize = true;
                pricePanel.Controls.Add(priceLabel);
            }

            // Дополнительная информация
            var unitLabel = new Label();
            unitLabel.Text = $"Ед. изм.: {product.Unit}";
            unitLabel.Font = new Font("Times New Roman", 8);
            unitLabel.Location = new Point(10, 150);
            unitLabel.AutoSize = true;

            var stockLabel = new Label();
            stockLabel.Text = $"На складе: {product.StockQuantity}";
            stockLabel.Font = new Font("Times New Roman", 8);
            stockLabel.Location = new Point(120, 150);
            stockLabel.AutoSize = true;

            var discountLabel = new Label();
            discountLabel.Text = $"Скидка: {product.Discount}%";
            discountLabel.Font = new Font("Times New Roman", 8, FontStyle.Bold);
            discountLabel.Location = new Point(220, 150);
            discountLabel.AutoSize = true;

            // Двойной клик для редактирования (только для администратора)
            if (Session.IsAdmin)
            {
                card.DoubleClick += (s, e) => EditProduct(product);
            }

            card.Controls.AddRange(new Control[] {
        pictureBox, titleLabel, descLabel, manufacturerLabel, supplierLabel,
        pricePanel, unitLabel, stockLabel, discountLabel
    });

            return card;
        }

        private void LoadProductImage(PictureBox pictureBox, Product product)
        {
            try
            {
                // Прямой путь к изображению по ProductID
                string imagePath = System.IO.Path.Combine(Application.StartupPath, "ProductImages", product.ProductID + ".jpg");

                if (System.IO.File.Exists(imagePath))
                {
                    pictureBox.Image = Image.FromFile(imagePath);
                }
                else
                {
                    // Заглушка если изображение не найдено
                    CreateProgrammaticDefaultImage(pictureBox);
                }
            }
            catch
            {
                CreateProgrammaticDefaultImage(pictureBox);
            }
        }

        private void SetDefaultImage(PictureBox pictureBox)
        {
            try
            {
                // Пробуем загрузить стандартную заглушку
                string defaultImagePath = System.IO.Path.Combine(Application.StartupPath, "ProductImages", "picture.png");
                if (System.IO.File.Exists(defaultImagePath))
                {
                    pictureBox.Image = Image.FromFile(defaultImagePath);
                }
                else
                {
                    // Создаем программную заглушку
                    CreateProgrammaticDefaultImage(pictureBox);
                }
            }
            catch
            {
                CreateProgrammaticDefaultImage(pictureBox);
            }
        }

        private void CreateProgrammaticDefaultImage(PictureBox pictureBox)
        {
            var defaultImage = new Bitmap(pictureBox.Width, pictureBox.Height);
            using (var g = Graphics.FromImage(defaultImage))
            {
                g.Clear(Color.LightGray);
                using (var font = new Font("Times New Roman", 8))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var text = "Нет фото";
                    var textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                                (pictureBox.Width - textSize.Width) / 2,
                                (pictureBox.Height - textSize.Height) / 2);
                }
                g.DrawRectangle(Pens.DarkGray, 0, 0, pictureBox.Width - 1, pictureBox.Height - 1);
            }
            pictureBox.Image = defaultImage;
        }

        private Color GetProductCardColor(Product product)
        {
            if (product.IsOutOfStock)
                return Constants.Colors.OutOfStock;
            else if (product.HasHighDiscount)
                return Constants.Colors.HighDiscount;
            else
                return Constants.Colors.PrimaryBackground;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbSupplierFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            var editForm = new ProductEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Обновляем список товаров после добавления
                LoadProducts();
                ApplyFilters();
            }
        }

        private void EditProduct(Product product)
        {
            var editForm = new ProductEditForm(product);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Обновляем список товаров после редактирования
                LoadProducts();
                ApplyFilters();
            }
        }
        private void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция удаления товара будет реализована в следующем модуле",
                          "В разработке",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}