using Newtonsoft.Json;

namespace OMS_01.Models
{
    public class Orders
    {
       
        public long OrderId { get; set; }
        public long UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        //public List<OrderItems> Items { get; set; } = new(); public List<OrderStatusHistory> StatusHistory { get; set; } = new(); 
        //public PaymentReference Payment { get; set; }
        //public List<ShippingReference> ShippingReferences { get; set; } = new();
    }
}
