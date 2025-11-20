using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using ShoeStoreManagement.Models;
using ShoeStoreManagement.Services;
using ShoeStoreManagement.Utilities;

namespace ShoeStoreManagement.Forms
{
    public partial class ProductEditForm : Form
    {
        private Product currentProduct;
        private bool isEditMode;
        private string newImagePath;

        private TextBox txtArticle;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private TextBox txtDescription;
        private ComboBox cmbManufacturer;
        private TextBox txtSupplier;
        private TextBox txtPrice;
        private TextBox txtUnit;
        private TextBox txtStockQuantity;
        private TextBox txtDiscount;
        private PictureBox picProductImage;
        private Button btnSelectImage;
        private Button btnSave;
        private Button btnCancel;

        public ProductEditForm(Product product = null)
        {
            currentProduct = product;
            isEditMode = product != null;
            InitializeComponent();
            LoadFormData();
        }

        private void InitializeComponent()
        {
            this.Text = isEditMode ? "Редактирование товара" : "Добавление товара";
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Times New Roman", 10);

            // Основная панель
            var mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Constants.Colors.PrimaryBackground;
            mainPanel.Padding = new Padding(20);

            int yPos = 20;

            // Артикул (только для редактирования)
            if (isEditMode)
            {
                var lblArticle = new Label();
                lblArticle.Text = "Артикул:";
                lblArticle.Location = new Point(20, yPos);
                lblArticle.AutoSize = true;

                txtArticle = new TextBox();
                txtArticle.Location = new Point(150, yPos);
                txtArticle.Size = new Size(200, 25);
                txtArticle.Text = currentProduct.Article;
                txtArticle.ReadOnly = true;
                txtArticle.BackColor = Color.LightGray;

                mainPanel.Controls.AddRange(new Control[] { lblArticle, txtArticle });
                yPos += 40;
            }

            // Наименование товара
            var lblName = new Label();
            lblName.Text = "Наименование:";
            lblName.Location = new Point(20, yPos);
            lblName.AutoSize = true;

            txtName = new TextBox();
            txtName.Location = new Point(150, yPos);
            txtName.Size = new Size(400, 25);
            if (isEditMode) txtName.Text = currentProduct.Name;

            mainPanel.Controls.AddRange(new Control[] { lblName, txtName });
            yPos += 40;

            // Категория
            var lblCategory = new Label();
            lblCategory.Text = "Категория:";
            lblCategory.Location = new Point(20, yPos);
            lblCategory.AutoSize = true;

            cmbCategory = new ComboBox();
            cmbCategory.Location = new Point(150, yPos);
            cmbCategory.Size = new Size(200, 25);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadCategories();

            mainPanel.Controls.AddRange(new Control[] { lblCategory, cmbCategory });
            yPos += 40;

            // Производитель
            var lblManufacturer = new Label();
            lblManufacturer.Text = "Производитель:";
            lblManufacturer.Location = new Point(20, yPos);
            lblManufacturer.AutoSize = true;

            cmbManufacturer = new ComboBox();
            cmbManufacturer.Location = new Point(150, yPos);
            cmbManufacturer.Size = new Size(200, 25);
            cmbManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadManufacturers();

            mainPanel.Controls.AddRange(new Control[] { lblManufacturer, cmbManufacturer });
            yPos += 40;

            // Поставщик
            var lblSupplier = new Label();
            lblSupplier.Text = "Поставщик:";
            lblSupplier.Location = new Point(20, yPos);
            lblSupplier.AutoSize = true;

            txtSupplier = new TextBox();
            txtSupplier.Location = new Point(150, yPos);
            txtSupplier.Size = new Size(400, 25);
            if (isEditMode) txtSupplier.Text = currentProduct.Supplier;

            mainPanel.Controls.AddRange(new Control[] { lblSupplier, txtSupplier });
            yPos += 40;

            // Описание
            var lblDescription = new Label();
            lblDescription.Text = "Описание:";
            lblDescription.Location = new Point(20, yPos);
            lblDescription.AutoSize = true;

            txtDescription = new TextBox();
            txtDescription.Location = new Point(150, yPos);
            txtDescription.Size = new Size(400, 60);
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            if (isEditMode) txtDescription.Text = currentProduct.Description;

            mainPanel.Controls.AddRange(new Control[] { lblDescription, txtDescription });
            yPos += 80;

            // Цена
            var lblPrice = new Label();
            lblPrice.Text = "Цена:";
            lblPrice.Location = new Point(20, yPos);
            lblPrice.AutoSize = true;

            txtPrice = new TextBox();
            txtPrice.Location = new Point(150, yPos);
            txtPrice.Size = new Size(150, 25);
            if (isEditMode) txtPrice.Text = currentProduct.Price.ToString("F2");
            txtPrice.KeyPress += TxtPrice_KeyPress;

            mainPanel.Controls.AddRange(new Control[] { lblPrice, txtPrice });
            yPos += 40;

            // Единица измерения
            var lblUnit = new Label();
            lblUnit.Text = "Ед. измерения:";
            lblUnit.Location = new Point(20, yPos);
            lblUnit.AutoSize = true;

            txtUnit = new TextBox();
            txtUnit.Location = new Point(150, yPos);
            txtUnit.Size = new Size(150, 25);
            if (isEditMode) txtUnit.Text = currentProduct.Unit;
            else txtUnit.Text = "шт.";

            mainPanel.Controls.AddRange(new Control[] { lblUnit, txtUnit });
            yPos += 40;

            // Количество на складе
            var lblStockQuantity = new Label();
            lblStockQuantity.Text = "Количество:";
            lblStockQuantity.Location = new Point(20, yPos);
            lblStockQuantity.AutoSize = true;

            txtStockQuantity = new TextBox();
            txtStockQuantity.Location = new Point(150, yPos);
            txtStockQuantity.Size = new Size(150, 25);
            if (isEditMode) txtStockQuantity.Text = currentProduct.StockQuantity.ToString();
            txtStockQuantity.KeyPress += TxtStockQuantity_KeyPress;

            mainPanel.Controls.AddRange(new Control[] { lblStockQuantity, txtStockQuantity });
            yPos += 40;

            // Скидка
            var lblDiscount = new Label();
            lblDiscount.Text = "Скидка (%):";
            lblDiscount.Location = new Point(20, yPos);
            lblDiscount.AutoSize = true;

            txtDiscount = new TextBox();
            txtDiscount.Location = new Point(150, yPos);
            txtDiscount.Size = new Size(150, 25);
            if (isEditMode) txtDiscount.Text = currentProduct.Discount.ToString("F2");
            else txtDiscount.Text = "0";
            txtDiscount.KeyPress += TxtDiscount_KeyPress;

            mainPanel.Controls.AddRange(new Control[] { lblDiscount, txtDiscount });
            yPos += 40;

            // Изображение товара
            var lblImage = new Label();
            lblImage.Text = "Изображение:";
            lblImage.Location = new Point(20, yPos);
            lblImage.AutoSize = true;

            picProductImage = new PictureBox();
            picProductImage.Location = new Point(150, yPos);
            picProductImage.Size = new Size(100, 100);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            LoadProductImage();

            btnSelectImage = new Button();
            btnSelectImage.Text = "Выбрать изображение";
            btnSelectImage.Location = new Point(260, yPos);
            btnSelectImage.Size = new Size(150, 25);
            btnSelectImage.Click += BtnSelectImage_Click;

            mainPanel.Controls.AddRange(new Control[] { lblImage, picProductImage, btnSelectImage });
            yPos += 120;

            // Кнопки сохранения/отмены
            var buttonsPanel = new Panel();
            buttonsPanel.Location = new Point(150, yPos);
            buttonsPanel.Size = new Size(300, 40);

            btnSave = new Button();
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.Size = new Size(120, 35);
            btnSave.BackColor = Constants.Colors.Accent;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "ОТМЕНА";
            btnCancel.Location = new Point(130, 0);
            btnCancel.Size = new Size(120, 35);
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.Click += BtnCancel_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            mainPanel.Controls.Add(buttonsPanel);

            this.Controls.Add(mainPanel);
        }

        private void LoadCategories()
        {
            try
            {
                var categories = ProductService.GetAllCategories();
                cmbCategory.Items.Clear();
                foreach (var category in categories)
                {
                    cmbCategory.Items.Add(category.CategoryName);
                }

                if (isEditMode && cmbCategory.Items.Count > 0)
                {
                    cmbCategory.SelectedItem = currentProduct.CategoryName;
                }
                else if (cmbCategory.Items.Count > 0)
                {
                    cmbCategory.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadManufacturers()
        {
            try
            {
                var manufacturers = ProductService.GetAllManufacturers();
                cmbManufacturer.Items.Clear();
                foreach (var manufacturer in manufacturers)
                {
                    cmbManufacturer.Items.Add(manufacturer.ManufacturerName);
                }

                if (isEditMode && cmbManufacturer.Items.Count > 0)
                {
                    cmbManufacturer.SelectedItem = currentProduct.ManufacturerName;
                }
                else if (cmbManufacturer.Items.Count > 0)
                {
                    cmbManufacturer.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки производителей: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductImage()
        {
            try
            {
                if (isEditMode && !string.IsNullOrEmpty(currentProduct.ImagePath))
                {
                    string imagePath = Path.Combine(Application.StartupPath, currentProduct.ImagePath);
                    if (File.Exists(imagePath))
                    {
                        picProductImage.Image = Image.FromFile(imagePath);
                        return;
                    }
                }

                // Заглушка если изображение не найдено
                SetDefaultImage();
            }
            catch
            {
                SetDefaultImage();
            }
        }

        private void SetDefaultImage()
        {
            var defaultImage = new Bitmap(picProductImage.Width, picProductImage.Height);
            using (var g = Graphics.FromImage(defaultImage))
            {
                g.Clear(Color.LightGray);
                using (var font = new Font("Times New Roman", 8))
                using (var brush = new SolidBrush(Color.Black))
                {
                    g.DrawString("Нет изображения", font, brush, 10, 40);
                }
            }
            picProductImage.Image = defaultImage;
        }

        private void LoadFormData()
        {
            
        }

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Выберите изображение товара";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Просто загружаем изображение без масштабирования
                        picProductImage.Image = Image.FromFile(openFileDialog.FileName);
                        newImagePath = openFileDialog.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки изображения: " + ex.Message,
                                      "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private Image ResizeImage(Image image, int width, int height)
        {
            try
            {
                // Самый простой способ масштабирования
                return new Bitmap(image, new Size(width, height));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при масштабировании изображения: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return image; // Возвращаем оригинальное изображение
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                var product = isEditMode ? currentProduct : new Product();

                // Заполняем данные товара
                product.Name = txtName.Text.Trim();
                product.Description = txtDescription.Text.Trim();
                product.Supplier = txtSupplier.Text.Trim();
                product.Price = decimal.Parse(txtPrice.Text);
                product.Unit = txtUnit.Text.Trim();
                product.StockQuantity = int.Parse(txtStockQuantity.Text);
                product.Discount = decimal.Parse(txtDiscount.Text);

                // Получаем ID категории и производителя
                product.CategoryID = GetCategoryId(cmbCategory.SelectedItem.ToString());
                product.ManufacturerID = GetManufacturerId(cmbManufacturer.SelectedItem.ToString());

                // Обрабатываем изображение
                if (!string.IsNullOrEmpty(newImagePath))
                {
                    product.ImagePath = SaveProductImage(newImagePath, product.ProductID);
                }

                // Сохраняем в БД
                if (isEditMode)
                {
                    ProductService.UpdateProduct(product);
                    MessageBox.Show("Товар успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ProductService.AddProduct(product);
                    MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения товара: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateForm()
        {
            // Проверка наименования
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Проверка категории
            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            // Проверка производителя
            if (cmbManufacturer.SelectedItem == null)
            {
                MessageBox.Show("Выберите производителя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbManufacturer.Focus();
                return false;
            }

            // Проверка поставщика
            if (string.IsNullOrWhiteSpace(txtSupplier.Text))
            {
                MessageBox.Show("Введите поставщика", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplier.Focus();
                return false;
            }

            // Проверка цены
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену (неотрицательное число)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            // Проверка количества
            if (!int.TryParse(txtStockQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (неотрицательное целое число)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStockQuantity.Focus();
                return false;
            }

            // Проверка скидки
            if (!decimal.TryParse(txtDiscount.Text, out decimal discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Введите корректную скидку (число от 0 до 100)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscount.Focus();
                return false;
            }

            return true;
        }

        private int GetCategoryId(string categoryName)
        {
            // В реальном приложении нужно получать ID из БД
            // Здесь упрощенная реализация
            var categories = ProductService.GetAllCategories();
            var category = categories.Find(c => c.CategoryName == categoryName);
            return category?.CategoryID ?? 1;
        }

        private int GetManufacturerId(string manufacturerName)
        {
            // В реальном приложении нужно получать ID из БД
            // Здесь упрощенная реализация
            var manufacturers = ProductService.GetAllManufacturers();
            var manufacturer = manufacturers.Find(m => m.ManufacturerName == manufacturerName);
            return manufacturer?.ManufacturerID ?? 1;
        }

        private string SaveProductImage(string sourceImagePath, int productId)
        {
            try
            {
                string imagesDirectory = Path.Combine(Application.StartupPath, "ProductImages");
                if (!Directory.Exists(imagesDirectory))
                {
                    Directory.CreateDirectory(imagesDirectory);
                }

                // Генерируем имя файла на основе ProductID
                string extension = Path.GetExtension(sourceImagePath);
                string fileName = $"{productId}{extension}";
                string destinationPath = Path.Combine(imagesDirectory, fileName);

                // Копируем изображение
                File.Copy(sourceImagePath, destinationPath, true);

                return Path.Combine("ProductImages", fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения изображения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        private void TxtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, точку и управляющие символы
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Проверяем, что точка только одна
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void TxtStockQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры и управляющие символы
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, точку и управляющие символы
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Проверяем, что точка только одна
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }
    }
}
    
