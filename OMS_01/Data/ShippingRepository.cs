using Microsoft.Data.SqlClient;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Data
{
    public class ShippingRepository : IShippingRepository
    {
        private readonly DbHelper _db;

        public ShippingRepository(DbHelper db)
        {
            _db = db;
        }

        public void AddShipping(ShippingReference ship)
        {
            string query = @"INSERT INTO ShippingReference (OrderId, Carrier, TrackingNumber, ShippingStatus, ShippedDate, DeliveredDate) VALUES (@OrderId, @Carrier, @TrackingNumber, @ShippingStatus, @ShippedDate, @DeliveredDate)";
            var parameters = new[]
            {
                new SqlParameter("@OrderId", ship.OrderId),
                new SqlParameter("@Carrier", ship.Carrier),
                new SqlParameter("@TrackingNumber", ship.TrackingNumber),
                new SqlParameter("@ShippingStatus", ship.ShippingStatus),
                new SqlParameter("@ShippedDate", ship.ShippedDate ?? (object)DBNull.Value),
                new SqlParameter("@DeliveredDate", ship.DeliveredDate ?? (object)DBNull.Value) };
            _db.ExecuteNonQuery(query, parameters);
        }
        public IEnumerable<ShippingReference> GetByOrderId(int orderId) 
        {
            string query = @"SELECT ShippingId, OrderId, Carrier, TrackingNumber, ShippingStatus, ShippedDate, DeliveredDate FROM ShippingReference WHERE OrderId = @OrderId ORDER BY ShippedDate DESC";
            var parameters = new[] 
            {
                new SqlParameter("@OrderId", orderId) }; 
            return _db.ExecuteReader(query, parameters, reader => new ShippingReference 
            {
                ShippingId = Convert.ToInt32(reader["ShippingId"]),
                OrderId = Convert.ToInt32(reader["OrderId"]),
                Carrier = reader["Carrier"] as string,
                TrackingNumber = reader["TrackingNumber"] as string,
                ShippingStatus = reader["ShippingStatus"] as string,
                ShippedDate = reader["ShippedDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ShippedDate"]),
                DeliveredDate = reader["DeliveredDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DeliveredDate"]) 
            });
        }
        public IEnumerable<ShippingReference> GetAllShipping() 
        {
            string query = @"SELECT ShippingId, OrderId, Carrier, TrackingNumber, ShippingStatus, ShippedDate, DeliveredDate FROM ShippingReference ORDER BY ShippedDate DESC";
            return _db.ExecuteReader(query, null, reader => new ShippingReference 
            {
                ShippingId = Convert.ToInt32(reader["ShippingId"]), 
                OrderId = Convert.ToInt32(reader["OrderId"]),
                Carrier = reader["Carrier"] as string,
                TrackingNumber = reader["TrackingNumber"] as string,
                ShippingStatus = reader["ShippingStatus"] as string,
                ShippedDate = reader["ShippedDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ShippedDate"]),
                DeliveredDate = reader["DeliveredDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DeliveredDate"])
            });
        }

    }
}
