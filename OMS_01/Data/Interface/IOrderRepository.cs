using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IOrderRepository
    {
        List<Orders> GetOrders(); 
        void CreateOrder(Orders order);
        List<Orders> GetOrdersByUser(long userId);
        void UpdateOrderStatus(long orderId, string status);
        void DeleteOrder(long orderId);
        Orders GetOrderById(long orderId);
    }
}
