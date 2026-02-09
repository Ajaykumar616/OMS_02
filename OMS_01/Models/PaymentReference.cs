namespace OMS_01.Models
{
    public class PaymentReference
    {
        public long PaymentRefId { get; set; } 
         public long OrderId { get; set; } 
        public string? PaymentMode { get; set; } 
         public string? TransactionRef { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime PaidAt { get; set; } 
    }
}
