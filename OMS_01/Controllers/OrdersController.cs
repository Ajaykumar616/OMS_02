using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS_01.Data.Interface;
using OMS_01.Models;
using OMS_01.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace OMS_01.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _repository;

        public OrdersController(IOrderRepository repository) 
        {
            _repository = repository;
        }
        [HttpGet]
        public IActionResult GetOrders()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userIdClaim = User.FindFirst("UserId")?.Value;
            long.TryParse(userIdClaim, out var userId);

            if (role == "Admin")
            {
                var orders = _repository.GetOrders();
                return Ok(orders);
            }
            else
            {
                var orders = _repository.GetOrdersByUser(userId);
                return Ok(orders);
            }
        }
        [HttpGet("{id}")]
        public IActionResult GetOrderById(long id)
        {
            var role = User.FindFirst("role")?.Value;
            var userIdClaim = User.FindFirst("sub")?.Value;
            long.TryParse(userIdClaim, out var userId);
            var order = _repository.GetOrderById(id);
            if (order == null)
                return NotFound();
            if (role != "Admin" && order.UserId != userId) 
                return Forbid();
            return Ok(order); }


        [HttpPost] 
        public IActionResult CreateOrder([FromBody] Orders order) 
        {
            _repository.CreateOrder(order);
            return Ok("Order created successfully");
        }
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")] 
        public IActionResult UpdateOrderStatus(long id, [FromBody] string status) 
        { 
            _repository.UpdateOrderStatus(id, status); 
            return Ok("Order status updated");
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] 
        public IActionResult DeleteOrder(long id) 
        {
            _repository.DeleteOrder(id); 
            return Ok("Order deleted"); 
        }
    }
}
