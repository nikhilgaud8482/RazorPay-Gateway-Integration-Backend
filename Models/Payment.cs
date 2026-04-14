namespace PaymentService.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public string OrderId { get; set; }

        public string? PaymentId { get; set; }  // ✅ NEW

        public int Amount { get; set; }

        public string Status { get; set; } = "Created";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}