using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepo;
        public PaymentController(IPaymentRepository paymentRepo)
        { 
            _paymentRepo = paymentRepo;
        }
        [HttpPost]
        public IActionResult AddPayment([FromBody] PaymentReference payment)
        {
            _paymentRepo.AddPayment(payment);
            return Ok("Payment added successfully");
        }
        [HttpGet("{orderId}")]
        public ActionResult<IEnumerable<PaymentReference>> GetByOrderId(int orderId)
        {
            var payments = _paymentRepo.GetByOrderId(orderId);
            if (payments == null)
                return NotFound($"No payments found for OrderId {orderId}");
            return Ok(payments);
        }
        [HttpGet]
        public ActionResult<IEnumerable<PaymentReference>> GetAllPayments()
        {
            var payments = _paymentRepo.GetAllPayments();
            return Ok(payments);
        }
        [HttpPut("{paymentRefId}")]
        public IActionResult UpdatePaymentStatus(int paymentRefId, [FromBody] string newStatus)
        {
            if (string.IsNullOrEmpty(newStatus))
                return BadRequest("Invalid status update.");
            _paymentRepo.UpdatePaymentStatus(paymentRefId, newStatus);
            return Ok("Payment status updated successfully");
        }
        [HttpDelete("{paymentRefId}")]
        public IActionResult DeletePayment(int paymentRefId) 
        {
            _paymentRepo.DeletePayment(paymentRefId);
            return Ok("Payment deleted successfully"); 
        }

    }
}
