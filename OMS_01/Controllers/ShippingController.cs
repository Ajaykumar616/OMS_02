using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingRepository _shippingRepo;
        public ShippingController(IShippingRepository shippingRepo)
        {
            _shippingRepo = shippingRepo;
        }
        [HttpPost]
        public IActionResult AddShipping([FromBody] ShippingReference ship)
        {
            _shippingRepo.AddShipping(ship);
            return Ok("Shipping reference added successfully");
        }


    }
}
