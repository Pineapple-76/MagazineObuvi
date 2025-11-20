using System.Data.SqlClient;
using System.Windows.Forms;
using ShoeStoreManagement.Models;
using ShoeStoreManagement.Utilities;

namespace ShoeStoreManagement.Services
{
    public class AuthService
    {
        public static User Authenticate(string login, string password)
        {
            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT u.UserID, u.Login, u.Password, u.FirstName, u.LastName, u.Patronymic, 
                           u.RoleID, r.RoleName
                    FROM Users u
                    INNER JOIN Roles r ON u.RoleID = r.RoleID
                    WHERE u.Login = @Login AND u.Password = @Password";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Login", login);
                    command.Parameters.AddWithValue("@Password", password); // В реальном приложении пароль должен быть хэширован

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                Password = reader.GetString(2),
                                FirstName = reader.GetString(3),
                                LastName = reader.GetString(4),
                                Patronymic = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                RoleID = reader.GetInt32(6),
                                RoleName = reader.GetString(7)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}