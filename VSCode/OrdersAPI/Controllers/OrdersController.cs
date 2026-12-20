using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.models;
using OrdersAPI.models.DTOs;
using OrdersAPI.Services;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IOrderService _orderService;
        private readonly IValidator<CreateOrderRequest> _validator;
        public OrdersController(
            IMapper mapper,
            IOrderService orderService,
            IValidator<CreateOrderRequest> validator)
        {
            _mapper = mapper;
            _orderService = orderService;
            _validator = validator;
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _orderService.GetOrders();
            var response = _mapper.Map<List<OrderResponseDto>>(source: orders);

            var finalResponse = new ApiResponse<IEnumerable<OrderResponseDto>>
            {
                Data = response,
                message = "Orders retrieved successfully."
            };

            return Ok(finalResponse);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            try
            {
                var order = _orderService.GetOrderById(id);
                var response = _mapper.Map<OrderResponseDto>(source: order);

                var finalResponse = new ApiResponse<OrderResponseDto>
                {
                    Data = response,
                    message = "Order retrieved successfully"
                };
                return Ok(finalResponse);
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
                var order = _orderService.CreateOrder(request);

                var response = _mapper.Map<OrderResponseDto>(order);

                // var response = new OrderResponseDto
                // {
                //     Id = order.Id,
                //     TotalPrice = order.TotalPrice
                // };
                var finalResponse = new ApiResponse<OrderResponseDto>
                {
                    Data = response,
                    message = "Order created successfully"
                };
                // return CreatedAtAction(
                //     actionName: nameof(GetOrder),
                //     routeValues: new { id = response.Id },
                //     value: order
                // );
                return Ok(finalResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}