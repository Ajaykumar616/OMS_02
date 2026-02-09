using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IOrderStatusRepository
    {
        void AddStatus(OrderStatusHistory status);
        IEnumerable<OrderStatusHistory> GetByOrderId(int orderId);
        OrderStatusHistory GetLatestStatus(int orderId); void UpdateStatus(int historyId, string newStatus, string changedBy);
        void DeleteStatus(int historyId);
        IEnumerable<OrderStatusHistory> GetAllStatuses();
    }
}
