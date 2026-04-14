using Razorpay.Api;

namespace PaymentService.Services
{
    public class RazorpayService
    {
        private readonly string _key;
        private readonly string _secret;

        public RazorpayService(IConfiguration config)
        {
            _key = config["Razorpay:Key"];
            _secret = config["Razorpay:Secret"];
        }

        public string CreateOrder(int amount, string receipt)
        {
            RazorpayClient client = new RazorpayClient(_key, _secret);

            Dictionary<string, object> options = new Dictionary<string, object>();

            options.Add("amount", amount * 100); // convert to paise
            options.Add("currency", "INR");
            options.Add("receipt", receipt);

            Order order = client.Order.Create(options);

            return order["id"].ToString();
        }
    }
}