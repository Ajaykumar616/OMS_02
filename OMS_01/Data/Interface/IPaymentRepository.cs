using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IPaymentRepository
    {
        void AddPayment(PaymentReference payment);
        IEnumerable<PaymentReference> GetByOrderId(int orderId); IEnumerable<PaymentReference> GetAllPayments();
        void UpdatePaymentStatus(int paymentRefId, string newStatus);
        void DeletePayment(int paymentRefId);
    }
}
