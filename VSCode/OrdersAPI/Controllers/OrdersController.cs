using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.models;
using OrdersAPI.Services;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        private readonly IOrderService _orderService;
        private readonly IValidator<CreateOrderRequest> _validator;
        public OrdersController(
            IOrderService orderService,
            IValidator<CreateOrderRequest> validator)
        {
            _orderService = orderService;
            _validator = validator;
        }

        [HttpGet]
        public IActionResult GetOrders()
        {

            return Ok(_orderService.GetOrders());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            try
            {
                var order = _orderService.GetOrderById(id);
                return Ok(order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);

            }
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
            try
            {
                var newOrder = _orderService.CreateOrder(request);

                return CreatedAtAction(
                    actionName: nameof(GetOrder),
                    routeValues: new { id = newOrder.ProductId },
                    value: newOrder
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}