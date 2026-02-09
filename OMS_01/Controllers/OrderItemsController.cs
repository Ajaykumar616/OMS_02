using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemsRepository _itemsRepo;
        public OrderItemsController(IOrderItemsRepository itemsRepo)
        {
            _itemsRepo = itemsRepo;
        }

        [HttpGet("{orderId}")]
        public IActionResult GetItemsByOrder(long orderId) 
        {
            var items = _itemsRepo.GetItemsByOrder(orderId);
            return Ok(items); 
        }
        [HttpPost]
        public IActionResult AddItem([FromBody] OrderItems item)
        {
            _itemsRepo.AddItem(item);
            return Ok("Order item added successfully"); }
    }
}
