using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.models;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IValidator<CreateOrderRequest> _validator;
        //In-memory temp storage mean
        private static List<object> _orders = new List<object>();

        public OrdersController(IValidator<CreateOrderRequest> validator)
        {
            _validator = validator;
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Order Id");
            }

            var order = _orders.FirstOrDefault(q => ((dynamic)q).Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string status)
        {
            // To be implemented later
            return Ok(status);
        }

        [HttpPost]
        public IActionResult CreateOrder(
            [FromBody] CreateOrderRequest request)
        {
            var order = new
            {
                Id = _orders.Count() + 1,
                Items = request.Items
            };

            _orders.Add(order);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }



        // [HttpPost]
        // public async Task<IActionResult> CreateOrder(
        // [FromBody] CreateOrderRequest request)
        // {
        //     // var result = await _validator.ValidateAsync(request);

        //     // if (!result.IsValid)
        //     // {
        //     //     foreach (var error in result.Errors)
        //     //     {
        //     //         ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        //     //     }

        //     //     return ValidationProblem(ModelState);
        //     // }

        //     // Create order...
        //     var order = new
        //     {
        //         Id = _orders.Count() + 1,
        //         Items = request.Items
        //     };
        //     _orders.Add(order);

        //     return Ok(request);

        // }

    }
}