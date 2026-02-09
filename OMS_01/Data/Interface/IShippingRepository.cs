using OMS_01.Models;

namespace OMS_01.Data.Interface
{
    public interface IShippingRepository
    {
        void AddShipping(ShippingReference ship);
        IEnumerable<ShippingReference> GetByOrderId(int orderId);
        IEnumerable<ShippingReference> GetAllShipping();
    }
}
