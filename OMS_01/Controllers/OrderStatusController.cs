using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusController : ControllerBase
    {
        private readonly IOrderStatusRepository _statusRepo;
        public OrderStatusController(IOrderStatusRepository statusRepo) 
        {
            _statusRepo = statusRepo; 
        }
        [HttpPost]
        public IActionResult AddStatus([FromBody] OrderStatusHistory status)
        {
            _statusRepo.AddStatus(status);
            return Ok("Order status added successfully");
        }
      
        [HttpGet("{orderId}")]
        public ActionResult<IEnumerable<OrderStatusHistory>> GetByOrderId(int orderId)
        {
            var history = _statusRepo.GetByOrderId(orderId);
            if (history == null)
                return NotFound($"No status history found for OrderId {orderId}");
            return Ok(history);
        }
        [HttpGet("latest/{orderId}")] 
        public ActionResult<OrderStatusHistory> GetLatestStatus(int orderId) 
        { 
            var latest = _statusRepo.GetLatestStatus(orderId);
            if (latest == null) 
                return NotFound($"No status found for OrderId {orderId}");
            return Ok(latest); 
        }
        [HttpPut("{historyId}")] 
        public IActionResult UpdateStatus(int historyId, [FromBody] OrderStatusHistory status) 
        {
            if (status == null || string.IsNullOrEmpty(status.NewStatus)) 
                return BadRequest("Invalid status update.");
            _statusRepo.UpdateStatus(historyId, status.NewStatus, status.ChangedBy); 
            return Ok("Order status updated successfully");
        }
       
        [HttpDelete("{historyId}")] 
        public IActionResult DeleteStatus(int historyId) 
        { 
            _statusRepo.DeleteStatus(historyId); 
            return Ok("Order status deleted successfully");
        } 
      
        [HttpGet] 
        public ActionResult<IEnumerable<OrderStatusHistory>> GetAllStatuses() 
        {
            var statuses = _statusRepo.GetAllStatuses();
            return Ok(statuses); 
        }
    }
}
