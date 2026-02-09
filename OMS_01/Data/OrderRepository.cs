using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Data
{
    public class OrderRepository: IOrderRepository
    {
        private readonly DbHelper _db;
        public OrderRepository(DbHelper db)
        {
            _db = db;
        }
        public List<Orders> GetOrdersByUser(long userId)
        {
            var orders = new List<Orders>();
            string query = "SELECT OrderId, UserId, OrderStatus, TotalAmount, CreatedAt, UpdatedAt FROM Orders WHERE UserId = @UserId";

            var parameter = new[] { new SqlParameter("@UserId", userId) };
            using var reader = _db.ExecuteReader(query, parameter);
            while (reader.Read())
            {
                orders.Add(new Orders
                {
                    OrderId = reader.GetInt64(0),
                    UserId = reader.GetInt64(1),
                    OrderStatus = reader.GetString(2),
                    TotalAmount = reader.GetDecimal(3),
                    CreatedAt = reader.GetDateTime(4),
                    UpdatedAt = reader.GetDateTime(5)
                });
            }
            return orders;
        }
        public Orders GetOrderById(long orderId) 
        { 
            string query = "SELECT OrderId, UserId, OrderStatus, TotalAmount, CreatedAt, UpdatedAt FROM Orders WHERE OrderId = @OrderId";
            var parameter = new[] 
            { 
                new SqlParameter("@OrderId", orderId) };
            using var reader = _db.ExecuteReader(query, parameter);
            if (reader.Read()) 
            {
                return new Orders 
                { 
                    OrderId = reader.GetInt64(0),
                    UserId = reader.GetInt64(1),
                    OrderStatus = reader.GetString(2),
                    TotalAmount = reader.GetDecimal(3),
                    CreatedAt = reader.GetDateTime(4), UpdatedAt = reader.GetDateTime(5) };
            } 
            return null;
        }

        [HttpGet]
        public List<Orders> GetOrders()
        {
            var orders = new List<Orders>();
            string query = "SELECT OrderId, UserId, OrderStatus, TotalAmount, CreatedAt, UpdatedAt FROM Orders";

            using var reader = _db.ExecuteReader(query);
            while (reader.Read())
            {
                orders.Add(new Orders
                {
                    OrderId = reader.GetInt64(0),
                    UserId = reader.GetInt64(1),
                    OrderStatus = reader.GetString(2), 
                    TotalAmount = reader.GetDecimal(3),
                     CreatedAt = reader.GetDateTime(4),
                    UpdatedAt = reader.GetDateTime(5)
                });
            }
            return orders;
        }

        public void CreateOrder(Orders orders)
        {
            string query = @"Insert Into Orders(UserId,OrderDate,TotalAmount) values (@UserId,@OrderDate,@TotalAmount)";
            var parameter = new[]
            {
                    new SqlParameter("@UserId",orders.UserId),
                    new SqlParameter("@OrderDate",orders.OrderDate),
                    new SqlParameter("@TotalAmount",orders.TotalAmount)
                
            };
            _db.ExecuteNonQuery(query, parameter);
        }

        public void UpdateOrderStatus(long orderId, string status)
        {
            string query = "UPDATE Orders SET OrderStatus = @Status, UpdatedAt = GETDATE() WHERE OrderId = @OrderId"; var parameter = new[] { new SqlParameter("@Status", status), new SqlParameter("@OrderId", orderId) }; _db.ExecuteNonQuery(query, parameter);
        }

        public void DeleteOrder(long orderId)
        {
            string query = "DELETE FROM Orders WHERE OrderId = @OrderId";
            var parameter = new[]
            {
                new SqlParameter("@OrderId", orderId) 
            };
            _db.ExecuteNonQuery(query, parameter);
        }
    }
}
