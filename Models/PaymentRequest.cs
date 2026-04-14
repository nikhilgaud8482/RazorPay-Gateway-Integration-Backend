namespace PaymentService.Models
{
    public class PaymentRequest
    {
        public int Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Receipt { get; set; }
    }
}