using Microsoft.Data.SqlClient;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Data
{
    public class OrderItemsRepository:IOrderItemsRepository
    {
        private readonly DbHelper _db;
        public OrderItemsRepository(DbHelper db)
        {
            _db = db;

        }
        public void AddItem(OrderItems item)
        { 
            string query = @"INSERT INTO OrderItems (OrderId, ProductId,ProductName, Quantity, UnitPrice,TotalPrice) VALUES (@OrderId, @ProductId,@ProductName,
            @Quantity, @UnitPrice,@TotalPrice)";
            var parameters = new[] 
            {
                new SqlParameter("@OrderId",  item.OrderId),
                new SqlParameter("@ProductId", item.ProductId),
                new SqlParameter("@ProductName",item.ProductName),
                new SqlParameter("@Quantity", item.Quantity),
                new SqlParameter("@UnitPrice", item.UnitPrice),
                new SqlParameter("@TotalPrice",item.TotalPrice)
            };
            _db.ExecuteNonQuery(query, parameters); }
        public List<OrderItems> GetItemsByOrder(long orderId) 
        { 
            var items = new List<OrderItems>(); 
            string query = "SELECT OrderItemId, OrderId, ProductId,ProductName, Quantity, UnitPrice,TotalPrice FROM OrderItems WHERE OrderId=@OrderId"; 
            var parameters = new[] 
            { 
                new SqlParameter("@OrderId", orderId) 
            };
            using var reader = _db.ExecuteReader(query, parameters);
            while (reader.Read())
            {
                items.Add(new OrderItems {
                    OrderItemId = reader.GetInt64(0),
                    OrderId = reader.GetInt64(1),
                    ProductId = reader.GetInt64(2),
                    ProductName = reader.GetString(3), // ProductName
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDecimal(5),
                    TotalPrice = reader.GetDecimal(6)
                });
            } 
            return items;
        }
    }
}
