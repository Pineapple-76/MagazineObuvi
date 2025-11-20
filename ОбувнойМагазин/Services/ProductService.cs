using ShoeStoreManagement.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ShoeStoreManagement.Services
{
    public class ProductService
    {
        public static List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
            SELECT p.ProductID, p.Article, p.Name, p.CategoryID, c.CategoryName,
                   p.Description, p.ManufacturerID, m.ManufacturerName, p.Supplier,
                   p.Price, p.Unit, p.StockQuantity, p.Discount, p.ImagePath
            FROM Products p
            INNER JOIN Categories c ON p.CategoryID = c.CategoryID
            INNER JOIN Manufacturers m ON p.ManufacturerID = m.ManufacturerID
            ORDER BY p.Name";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new Product
                        {
                            ProductID = reader.GetInt32(0),
                            Article = reader.GetString(1),
                            Name = reader.GetString(2),
                            CategoryID = reader.GetInt32(3),
                            CategoryName = reader.GetString(4),
                            Description = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            ManufacturerID = reader.GetInt32(6),
                            ManufacturerName = reader.GetString(7),
                            Supplier = reader.GetString(8),
                            Price = reader.GetDecimal(9),
                            Unit = reader.GetString(10),
                            StockQuantity = reader.GetInt32(11),
                            Discount = reader.GetDecimal(12),
                            ImagePath = reader.IsDBNull(13) ? null : reader.GetString(13)
                        };

                        // Автоматически связываем изображения с товарами по ProductID
                     //   if (string.IsNullOrEmpty(product.ImagePath))
                //        {
                //            product.ImagePath = GetImagePathByProductId(product.ProductID);
                 //       }

                        products.Add(product);
                    }
                }
            }

            return products;
        }

        private static string GetImagePathByProductId(int productId)
        {
            // Связываем ProductID с файлами изображений в ProductImages\
            // Путь будет: ProductImages\1.jpg, ProductImages\2.jpg, и т.д.
            if (productId >= 1 && productId <= 10)
            {
                return System.IO.Path.Combine("ProductImages", productId + ".jpg");
            }
            return null;
        }
        public static List<string> GetAllSuppliers()
        {
            var suppliers = new List<string>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = "SELECT DISTINCT Supplier FROM Products ORDER BY Supplier";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(reader.GetString(0));
                    }
                }
            }

            return suppliers;
        }
        public static void UpdateProductImagePaths()
        {
            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();

                // Обновляем пути к изображениям для товаров с 1 по 10
                for (int i = 1; i <= 10; i++)
                {
                    string updateQuery = "UPDATE Products SET ImagePath = @ImagePath WHERE ProductID = @ProductID";
                    using (var command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ImagePath", "ProductImages/" + i + ".jpg");
                        command.Parameters.AddWithValue("@ProductID", i);
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
        public static List<Category> GetAllCategories()
        {
            var categories = new List<Category>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = reader.GetInt32(0),
                            CategoryName = reader.GetString(1)
                        });
                    }
                }
            }

            return categories;
        }

        public static List<Manufacturer> GetAllManufacturers()
        {
            var manufacturers = new List<Manufacturer>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = "SELECT ManufacturerID, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        manufacturers.Add(new Manufacturer
                        {
                            ManufacturerID = reader.GetInt32(0),
                            ManufacturerName = reader.GetString(1)
                        });
                    }
                }
            }

            return manufacturers;
        }

        public static void UpdateProduct(Product product)
        {
            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
            UPDATE Products 
            SET Name = @Name, CategoryID = @CategoryID, Description = @Description,
                ManufacturerID = @ManufacturerID, Supplier = @Supplier, Price = @Price,
                Unit = @Unit, StockQuantity = @StockQuantity, Discount = @Discount,
                ImagePath = @ImagePath
            WHERE ProductID = @ProductID";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    command.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ManufacturerID", product.ManufacturerID);
                    command.Parameters.AddWithValue("@Supplier", product.Supplier);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Unit", product.Unit);
                    command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                    command.Parameters.AddWithValue("@Discount", product.Discount);
                    command.Parameters.AddWithValue("@ImagePath", (object)product.ImagePath ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ProductID", product.ProductID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AddProduct(Product product)
        {
            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
            INSERT INTO Products (Article, Name, CategoryID, Description, ManufacturerID, 
                                 Supplier, Price, Unit, StockQuantity, Discount, ImagePath)
            VALUES (@Article, @Name, @CategoryID, @Description, @ManufacturerID,
                    @Supplier, @Price, @Unit, @StockQuantity, @Discount, @ImagePath)";

                using (var command = new SqlCommand(query, connection))
                {
                    // Генерируем артикул
                    string article = "ART" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    command.Parameters.AddWithValue("@Article", article);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    command.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ManufacturerID", product.ManufacturerID);
                    command.Parameters.AddWithValue("@Supplier", product.Supplier);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Unit", product.Unit);
                    command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                    command.Parameters.AddWithValue("@Discount", product.Discount);
                    command.Parameters.AddWithValue("@ImagePath", (object)product.ImagePath ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

    }
}