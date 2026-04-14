using Microsoft.AspNetCore.Mvc;
using PaymentService.Models;
using PaymentService.Services;
using PaymentService.Data;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly RazorpayService _razorpayService;
        private readonly AppDbContext _context;

        public PaymentController(RazorpayService razorpayService, AppDbContext context)
        {
            _razorpayService = razorpayService;
            _context = context;
        }

        // ✅ Create Order
        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] PaymentRequest request)
        {
            var orderId = _razorpayService.CreateOrder(request.Amount, request.Receipt);

            var payment = new Payment
            {
                OrderId = orderId,
                Amount = request.Amount,
                Status = "Created"
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();

            return Ok(new
            {
                orderId = orderId,
                amount = request.Amount
            });
        }

        // 🔥 Verify Payment (NEW)
        [HttpPost("verify-payment")]
        public IActionResult VerifyPayment([FromBody] PaymentVerifyRequest request)
        {
            var payment = _context.Payments
                .FirstOrDefault(p => p.OrderId == request.razorpay_order_id);

            if (payment == null)
            {
                return NotFound("Payment not found");
            }

            // 👉 (Later: add signature verification)

            payment.PaymentId = request.razorpay_payment_id;
            payment.Status = "Paid";

            _context.SaveChanges();

            return Ok(new
            {
                message = "Payment successful and saved"
            });
        }
    }
}