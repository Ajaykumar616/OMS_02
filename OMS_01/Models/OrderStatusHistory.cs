namespace OMS_01.Models
{
    public class OrderStatusHistory
    {
        public long HistoryId { get; set; }
        public long OrderId { get; set; }
        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? Reason { get; set; }
    }
}
