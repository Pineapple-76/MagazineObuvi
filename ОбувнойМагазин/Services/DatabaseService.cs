using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ShoeStoreManagement.Services
{
    public class DatabaseService
    {
        private static string connectionString = @"Data Source=ADCLG1;Initial Catalog=ОбувнойМагазин;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (SqlException sqlEx)
            {
                string errorMessage;

                if (sqlEx.Number == 53)
                {
                    errorMessage = "Не удалось подключиться к SQL Server. Убедитесь, что сервер 'ADCLG1' запущен и доступен.";
                }
                else if (sqlEx.Number == 18456)
                {
                    errorMessage = "Ошибка авторизации. Проверьте учетные данные Windows.";
                }
                else if (sqlEx.Number == 4060)
                {
                    errorMessage = "База данных 'ОбувнойМагазин' не найдена на сервере 'ADCLG1'. Убедитесь, что база данных существует.";
                }
                else
                {
                    errorMessage = "Ошибка SQL Server: " + sqlEx.Message;
                }

                MessageBox.Show(errorMessage + "\n\nКод ошибки: " + sqlEx.Number,
                              "Ошибка подключения к базе данных",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Общая ошибка подключения: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static string GetConnectionInfo()
        {
            return "Сервер: ADCLG1\nБаза данных: ОбувнойМагазин";
        }

        public static bool CheckDatabaseStructure()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();

                    string[] tables = { "Users", "Products", "Orders", "OrderDetails", "Categories", "Manufacturers", "Roles", "OrderStatuses", "PickupPoints" };

                    foreach (var table in tables)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '" + table + "'";
                        using (var command = new SqlCommand(checkQuery, connection))
                        {
                            var count = (int)command.ExecuteScalar();
                            if (count == 0)
                            {
                                MessageBox.Show("Таблица '" + table + "' не найдена в базе данных. Убедитесь, что база данных создана корректно.",
                                              "Ошибка структуры БД",
                                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return false;
                            }
                        }
                    }

                    Console.WriteLine("Все необходимые таблицы присутствуют в базе данных.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при проверке структуры базы данных: " + ex.Message,
                              "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}