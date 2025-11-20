using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ShoeStoreManagement.Models;

namespace ShoeStoreManagement.Services
{
    public class OrderService
    {
        public static List<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT o.OrderID, o.OrderCode, o.StatusID, s.StatusName, 
                           o.PickupPointID, p.Address, o.OrderDate, o.DeliveryDate,
                           o.UserID, u.FirstName + ' ' + u.LastName + ' ' + ISNULL(u.Patronymic, '') as CustomerName,
                           o.PickupCode
                    FROM Orders o
                    INNER JOIN OrderStatuses s ON o.StatusID = s.StatusID
                    INNER JOIN PickupPoints p ON o.PickupPointID = p.PointID
                    INNER JOIN Users u ON o.UserID = u.UserID
                    ORDER BY o.OrderDate DESC";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderID = reader.GetInt32(0),
                            OrderCode = reader.GetString(1),
                            StatusID = reader.GetInt32(2),
                            StatusName = reader.GetString(3),
                            PickupPointID = reader.GetInt32(4),
                            PickupAddress = reader.GetString(5),
                            OrderDate = reader.GetDateTime(6),
                            DeliveryDate = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                            UserID = reader.GetInt32(8),
                            CustomerName = reader.GetString(9),
                            PickupCode = reader.IsDBNull(10) ? "" : reader.GetString(10)
                        });
                    }
                }
            }

            return orders;
        }

        public static List<OrderDetail> GetOrderDetails(int orderId)
        {
            var orderDetails = new List<OrderDetail>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT od.OrderDetailID, od.OrderID, od.ProductID, p.Name as ProductName, 
                           p.Article as ProductArticle, od.Quantity, p.Price
                    FROM OrderDetails od
                    INNER JOIN Products p ON od.ProductID = p.ProductID
                    WHERE od.OrderID = @OrderID";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orderDetails.Add(new OrderDetail
                            {
                                OrderDetailID = reader.GetInt32(0),
                                OrderID = reader.GetInt32(1),
                                ProductID = reader.GetInt32(2),
                                ProductName = reader.GetString(3),
                                ProductArticle = reader.GetString(4),
                                Quantity = reader.GetInt32(5),
                                Price = reader.GetDecimal(6)
                            });
                        }
                    }
                }
            }

            return orderDetails;
        }

        public static void DeleteOrder(int orderId)
        {
            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();

                // Удаляем сначала детали заказа (из-за внешнего ключа)
                string deleteDetailsQuery = "DELETE FROM OrderDetails WHERE OrderID = @OrderID";
                using (var command = new SqlCommand(deleteDetailsQuery, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);
                    command.ExecuteNonQuery();
                }

                // Затем удаляем сам заказ
                string deleteOrderQuery = "DELETE FROM Orders WHERE OrderID = @OrderID";
                using (var command = new SqlCommand(deleteOrderQuery, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<PickupPoint> GetAllPickupPoints()
        {
            var pickupPoints = new List<PickupPoint>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = "SELECT PointID, Address FROM PickupPoints ORDER BY Address";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        pickupPoints.Add(new PickupPoint
                        {
                            PointID = reader.GetInt32(0),
                            Address = reader.GetString(1)
                        });
                    }
                }
            }

            return pickupPoints;
        }

        public static List<User> GetAllClients()
        {
            var clients = new List<User>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT UserID, Login, FirstName, LastName, Patronymic 
                    FROM Users 
                    WHERE RoleID = 3  -- Авторизированные клиенты
                    ORDER BY LastName, FirstName";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(new User
                        {
                            UserID = reader.GetInt32(0),
                            Login = reader.GetString(1),
                            FirstName = reader.GetString(2),
                            LastName = reader.GetString(3),
                            Patronymic = reader.IsDBNull(4) ? "" : reader.GetString(4)
                        });
                    }
                }
            }

            return clients;
        }

        public static List<string> GetAllStatuses()
        {
            var statuses = new List<string>();

            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = "SELECT StatusName FROM OrderStatuses ORDER BY StatusID";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        statuses.Add(reader.GetString(0));
                    }
                }
            }

            return statuses;
        }
    }
}