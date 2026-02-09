using Microsoft.Data.SqlClient;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Data
{
    public class OrderStatusRepository:IOrderStatusRepository
    {
        private readonly DbHelper _db;
        public OrderStatusRepository(DbHelper db)
        {
            _db = db;
        }
        public void AddStatus(OrderStatusHistory status)
        {
            string query = @"INSERT INTO OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedBy, ChangedAt, Reason) VALUES (@OrderId, @OldStatus, @NewStatus, @ChangedBy, @ChangedAt, @Reason)";
            var parameters = new[] 
            { 
                new SqlParameter("@OrderId", status.OrderId), 
                new SqlParameter("@OldStatus", (object?)status.OldStatus ?? DBNull.Value),
                new SqlParameter("@NewStatus", status.NewStatus), 
                new SqlParameter("@ChangedBy", status.ChangedBy),
                new SqlParameter("@ChangedAt", status.ChangedAt == default ? DateTime.UtcNow : status.ChangedAt),
                new SqlParameter("@Reason", (object?)status.Reason ?? DBNull.Value) 
            };
            _db.ExecuteNonQuery(query, parameters);
        }
        public IEnumerable<OrderStatusHistory> GetByOrderId(int orderId)
        {
            string query = @"SELECT HistoryId, OrderId, OldStatus, NewStatus, ChangedBy, ChangedAt, Reason 
                     FROM OrderStatusHistory WHERE OrderId = @OrderId ORDER BY ChangedAt ASC";

            var parameters = new[] { new SqlParameter("@OrderId", orderId) };

            return _db.ExecuteReader(query, parameters, reader => new OrderStatusHistory
            {
                HistoryId = reader.GetInt64(reader.GetOrdinal("HistoryId")),
                OrderId = reader.GetInt64(reader.GetOrdinal("OrderId")),
                OldStatus = reader["OldStatus"] as string,
                NewStatus = reader["NewStatus"] as string,
                ChangedBy = reader["ChangedBy"] as string,
                ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt")),
                Reason = reader["Reason"] as string
            });
        }

        public OrderStatusHistory GetLatestStatus(int orderId)
        {
            string query = @"SELECT TOP 1 HistoryId, OrderId, OldStatus, NewStatus, ChangedBy, ChangedAt, Reason 
                     FROM OrderStatusHistory WHERE OrderId = @OrderId ORDER BY ChangedAt DESC";

            var parameters = new[] { new SqlParameter("@OrderId", orderId) };

            return _db.ExecuteSingle(query, parameters, reader => new OrderStatusHistory
            {
                HistoryId = reader.GetInt32(reader.GetOrdinal("HistoryId")),
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                OldStatus = reader["OldStatus"] as string,
                NewStatus = reader["NewStatus"] as string,
                ChangedBy = reader["ChangedBy"] as string,
                ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt")),
                Reason = reader["Reason"] as string
            });
        }

        public void UpdateStatus(int historyId, string newStatus, string changedBy)
        {
            string query = @"UPDATE OrderStatusHistory SET NewStatus = @NewStatus, ChangedBy = @ChangedBy, ChangedAt = @ChangedAt WHERE HistoryId = @HistoryId"; 
            var parameters = new[] 
            { 
                new SqlParameter("@NewStatus", newStatus), 
                new SqlParameter("@ChangedBy", changedBy), 
                new SqlParameter("@ChangedAt", DateTime.UtcNow),
                new SqlParameter("@HistoryId", historyId) };
            _db.ExecuteNonQuery(query, parameters); }
        public void DeleteStatus(int historyId) 
        { 
            string query = @"DELETE FROM OrderStatusHistory WHERE HistoryId = @HistoryId"; 
            var parameters = new[] 
            { 
                new SqlParameter("@HistoryId", historyId) 
            };
            _db.ExecuteNonQuery(query, parameters); 
        }
        public IEnumerable<OrderStatusHistory> GetAllStatuses()
        { 
            string query = @"SELECT HistoryId, OrderId, OldStatus, NewStatus, ChangedBy, ChangedAt, Reason FROM OrderStatusHistory ORDER BY ChangedAt DESC";
            return _db.ExecuteReader(query, null, reader => new OrderStatusHistory 
            { 
                HistoryId = reader.GetInt32(reader.GetOrdinal("HistoryId")),
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                OldStatus = reader["OldStatus"] as string,
                NewStatus = reader["NewStatus"] as string,
                ChangedBy = reader["ChangedBy"] as string, 
                ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt")), 
                Reason = reader["Reason"] as string });
        }

    }
}
