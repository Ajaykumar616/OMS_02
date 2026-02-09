using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IOrderItemsRepository
    {
        void AddItem(OrderItems item);
        List<OrderItems> GetItemsByOrder(long orderId);
    }
}
