using System;
using System.Windows.Forms;
using ShoeStoreManagement.Forms;
using ShoeStoreManagement.Services;

namespace ShoeStoreManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Установка иконки приложения для всех форм
            SetApplicationIcon();

            Console.WriteLine("=== Запуск приложения Обувной магазин ===");
            Console.WriteLine(DatabaseService.GetConnectionInfo());
            Console.WriteLine("Проверка подключения к базе данных...");

            if (!DatabaseService.TestConnection())
            {
                return;
            }

            Console.WriteLine("Проверка структуры базы данных...");

            if (!DatabaseService.CheckDatabaseStructure())
            {
                return;
            }

            Console.WriteLine("Все проверки пройдены успешно!");
            Console.WriteLine("Запуск формы авторизации...");

            Application.Run(new LoginForm());
        }

        private static void SetApplicationIcon()
        {
            try
            {
                string iconPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "app_icon.ico");
                if (System.IO.File.Exists(iconPath))
                {
                    // Устанавливаем иконку для всех форм
                    var icon = new System.Drawing.Icon(iconPath);
                    // Эта иконка будет использоваться по умолчанию для всех форм
                }
                else
                {
                    Console.WriteLine("Иконка приложения не найдена: " + iconPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки иконки: " + ex.Message);
            }
        }
    }
}