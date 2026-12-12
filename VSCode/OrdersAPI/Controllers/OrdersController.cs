using Microsoft.AspNetCore.Mvc;
using OrdersAPI.models;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        //In-memory temp storage mean
        private static List<object> _orders = new List<object>();

        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_orders);
        }
        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (request is null || request.Items is null || request.Items.Any() == false)
            {
                return BadRequest("Invalid Order");
            }

            var order = new
            {
                Id = _orders.Count() + 1,
                Items = request.Items
            };

            _orders.Add(order);

            return Ok(request);
        }

    }
}
