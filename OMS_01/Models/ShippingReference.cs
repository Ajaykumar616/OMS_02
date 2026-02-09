namespace OMS_01.Models
{
    public class ShippingReference
    {
        public long ShippingId { get; set; }
        public long OrderId { get; set; }
        public string? Carrier { get; set; }
        public string? TrackingNumber { get; set; }
        public string? ShippingStatus { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
    }
}
