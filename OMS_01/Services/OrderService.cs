using OMS_01.Data;
using OMS_01.Models;

namespace OMS_01.Services
{
    public class OrderService
    {
        private readonly OrderRepository _repo;

        public OrderService(OrderRepository repo)
        {
                _repo = repo;
        }
        public List<Orders> GetOrders()
        {
            return _repo.GetOrders();
        }
        public void CreateOrder(Orders order)
        { // Business rule: prevent invalid orders
          if (order.TotalAmount <= 0)
                throw new Exception("Order amount must be positive"); 
            _repo.CreateOrder(order); }

        }
}
