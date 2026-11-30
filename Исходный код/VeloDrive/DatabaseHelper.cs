using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace VeloDrive
{
    public class DatabaseHelper
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public DataRow GetUser(string login, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT u.Id, u.FullName, r.RoleName FROM Users u " +
                    "JOIN Roles r ON u.RoleId = r.Id " +
                    "WHERE u.Login = @login AND u.Password = @password", conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public DataTable GetProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT p.Id, p.Article AS [Артикул], p.ProductName AS [Наименование],
                    c.CategoryName AS [Категория], m.ManufacturerName AS [Производитель],
                    s.SupplierName AS [Поставщик], p.Unit AS [Ед.изм],
                    p.Price AS [Цена], p.Discount AS [Скидка], p.StockQty AS [Кол-во],
                    p.Description AS [Описание], p.PhotoPath AS [Фото]
                    FROM Products p
                    JOIN Categories c ON p.CategoryId = c.Id
                    LEFT JOIN Manufacturers m ON p.ManufacturerId = m.Id
                    JOIN Suppliers s ON p.SupplierId = s.Id";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCategories()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, CategoryName FROM Categories", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetSuppliers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, SupplierName FROM Suppliers", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetManufacturers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, ManufacturerName FROM Manufacturers", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataRow GetProductById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Products WHERE Id = @id", conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public void SaveProduct(string article, string name, string unit, decimal price,
            int supplierId, int? manufacturerId, int categoryId, int discount, int stockQty,
            string description, string photoPath)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Products
                    (Article, ProductName, Unit, Price, SupplierId, ManufacturerId, CategoryId,
                     Discount, StockQty, Description, PhotoPath)
                    VALUES (@article, @name, @unit, @price, @supplierId, @manufacturerId, @categoryId,
                            @discount, @stockQty, @description, @photoPath)", conn);
                cmd.Parameters.AddWithValue("@article", article);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@unit", unit);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@supplierId", supplierId);
                cmd.Parameters.AddWithValue("@manufacturerId", (object)manufacturerId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@categoryId", categoryId);
                cmd.Parameters.AddWithValue("@discount", discount);
                cmd.Parameters.AddWithValue("@stockQty", stockQty);
                cmd.Parameters.AddWithValue("@description", (object)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@photoPath", (object)photoPath ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(int id, string article, string name, string unit, decimal price,
            int supplierId, int? manufacturerId, int categoryId, int discount, int stockQty,
            string description, string photoPath)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Products SET
                    Article=@article, ProductName=@name, Unit=@unit, Price=@price,
                    SupplierId=@supplierId, ManufacturerId=@manufacturerId, CategoryId=@categoryId,
                    Discount=@discount, StockQty=@stockQty, Description=@description, PhotoPath=@photoPath
                    WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@article", article);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@unit", unit);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@supplierId", supplierId);
                cmd.Parameters.AddWithValue("@manufacturerId", (object)manufacturerId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@categoryId", categoryId);
                cmd.Parameters.AddWithValue("@discount", discount);
                cmd.Parameters.AddWithValue("@stockQty", stockQty);
                cmd.Parameters.AddWithValue("@description", (object)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@photoPath", (object)photoPath ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Сначала удаляем позиции заказов, связанные с товаром
                SqlCommand cmd1 = new SqlCommand("DELETE FROM OrderItems WHERE ProductId = @id", conn);
                cmd1.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand("DELETE FROM Products WHERE Id = @id", conn);
                cmd2.Parameters.AddWithValue("@id", id);
                cmd2.ExecuteNonQuery();
            }
        }

        // ===== ЗАКАЗЫ =====

        public DataTable GetOrders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT o.Id, o.OrderNumber AS [Номер],
                    CONVERT(varchar, o.OrderDate, 104) AS [Дата заказа],
                    CONVERT(varchar, o.DeliveryDate, 104) AS [Дата доставки],
                    pp.Address AS [Пункт выдачи], u.FullName AS [Клиент],
                    o.PickupCode AS [Код], o.Status AS [Статус]
                    FROM Orders o
                    JOIN PickupPoints pp ON o.PickupPointId = pp.Id
                    JOIN Users u ON o.ClientId = u.Id
                    ORDER BY o.OrderNumber";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetPickupPoints()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Address FROM PickupPoints", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetClients()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT Id, FullName FROM Users WHERE RoleId = (SELECT Id FROM Roles WHERE RoleName = N'Авторизированный клиент')", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataRow GetOrderById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Orders WHERE Id = @id", conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public DataTable GetOrderItems(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"SELECT p.Article AS [Артикул], p.ProductName AS [Наименование],
                    oi.Quantity AS [Количество], p.Price AS [Цена]
                    FROM OrderItems oi JOIN Products p ON oi.ProductId = p.Id
                    WHERE oi.OrderId = @orderId", conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public int SaveOrder(int orderNumber, DateTime? orderDate, DateTime? deliveryDate,
            int pickupPointId, int clientId, string pickupCode, string status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Orders
                    (OrderNumber, OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, Status)
                    OUTPUT INSERTED.Id
                    VALUES (@orderNumber, @orderDate, @deliveryDate, @pickupPointId, @clientId, @pickupCode, @status)", conn);
                cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                cmd.Parameters.AddWithValue("@orderDate", (object)orderDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@deliveryDate", (object)deliveryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pickupPointId", pickupPointId);
                cmd.Parameters.AddWithValue("@clientId", clientId);
                cmd.Parameters.AddWithValue("@pickupCode", pickupCode);
                cmd.Parameters.AddWithValue("@status", status);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdateOrder(int id, int orderNumber, DateTime? orderDate, DateTime? deliveryDate,
            int pickupPointId, int clientId, string pickupCode, string status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Orders SET
                    OrderNumber=@orderNumber, OrderDate=@orderDate, DeliveryDate=@deliveryDate,
                    PickupPointId=@pickupPointId, ClientId=@clientId, PickupCode=@pickupCode, Status=@status
                    WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                cmd.Parameters.AddWithValue("@orderDate", (object)orderDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@deliveryDate", (object)deliveryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pickupPointId", pickupPointId);
                cmd.Parameters.AddWithValue("@clientId", clientId);
                cmd.Parameters.AddWithValue("@pickupCode", pickupCode);
                cmd.Parameters.AddWithValue("@status", status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteOrder(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd1 = new SqlCommand("DELETE FROM OrderItems WHERE OrderId = @id", conn);
                cmd1.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand("DELETE FROM Orders WHERE Id = @id", conn);
                cmd2.Parameters.AddWithValue("@id", id);
                cmd2.ExecuteNonQuery();
            }
        }

        public void AddOrderItem(int orderId, int productId, int quantity)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO OrderItems (OrderId, ProductId, Quantity) VALUES (@orderId, @productId, @quantity)", conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteOrderItem(int orderItemId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM OrderItems WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", orderItemId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAllProductsForOrder()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Article, ProductName, Price FROM Products", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}