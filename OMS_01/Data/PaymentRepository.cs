using Microsoft.Data.SqlClient;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Data
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly DbHelper _db;

        public PaymentRepository(DbHelper db)
        {
            _db = db;
        }

        public void AddPayment(PaymentReference payment)
        {
            string query = @"INSERT INTO PaymentReference (OrderId, PaymentStatus, PaymentMode, TransactionRef, PaidAt) VALUES (@OrderId, @PaymentStatus, @PaymentMode, @TransactionRef, @PaidAt)";
            var parameters = new[]
            {
                new SqlParameter("@OrderId", payment.OrderId),
                new SqlParameter("@PaymentStatus", payment.PaymentStatus),
                new SqlParameter("@PaymentMode", payment.PaymentMode),
                new SqlParameter("@TransactionRef", payment.TransactionRef),
                new SqlParameter("@PaidAt", payment.PaidAt == default ? DateTime.UtcNow : payment.PaidAt) };
            _db.ExecuteNonQuery(query, parameters);
        }
        public IEnumerable<PaymentReference> GetByOrderId(int orderId)
        {
            string query = @"SELECT PaymentRefId, OrderId, PaymentStatus, PaymentMode, TransactionRef, PaidAt FROM PaymentReference WHERE OrderId = @OrderId ORDER BY PaidAt DESC"; 
            var parameters = new[] 
            {
                new SqlParameter("@OrderId", orderId) 
            };
            return _db.ExecuteReader(query, parameters, reader => new PaymentReference 
            {
                PaymentRefId = Convert.ToInt32(reader["PaymentRefId"]),
                OrderId = Convert.ToInt32(reader["OrderId"]),
                PaymentStatus = reader["PaymentStatus"] as string,
                PaymentMode = reader["PaymentMode"] as string,
                TransactionRef = reader["TransactionRef"] as string,
                PaidAt = reader.GetDateTime(reader.GetOrdinal("PaidAt")) 
            });
        }
        public IEnumerable<PaymentReference> GetAllPayments() 
        {
            string query = @"SELECT PaymentRefId, OrderId, PaymentStatus, PaymentMode, TransactionRef, PaidAt FROM PaymentReference ORDER BY PaidAt DESC";
            return _db.ExecuteReader(query, null, reader => new PaymentReference 
            {
                PaymentRefId = Convert.ToInt32(reader["PaymentRefId"]),
                OrderId = Convert.ToInt32(reader["OrderId"]),
                PaymentStatus = reader["PaymentStatus"] as string,
                PaymentMode = reader["PaymentMode"] as string,
                TransactionRef = reader["TransactionRef"] as string,
                PaidAt = reader.GetDateTime(reader.GetOrdinal("PaidAt")) 
            });
        }
        public void UpdatePaymentStatus(int paymentRefId, string newStatus)
        {
            string query = @"UPDATE PaymentReference SET PaymentStatus = @PaymentStatus WHERE PaymentRefId = @PaymentRefId";
            var parameters = new[]
            {
                new SqlParameter("@PaymentStatus", newStatus),
                new SqlParameter("@PaymentRefId", paymentRefId)
            };
            _db.ExecuteNonQuery(query, parameters);
        }
        public void DeletePayment(int paymentRefId) 
        {
            string query = @"DELETE FROM PaymentReference WHERE PaymentRefId = @PaymentRefId";
            var parameters = new[] 
            {
                new SqlParameter("@PaymentRefId", paymentRefId) 
            };
            _db.ExecuteNonQuery(query, parameters);
        }


    }
}
