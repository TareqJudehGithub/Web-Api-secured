using System;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.models;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services;

public class OrderService : IOrderService
{

  private readonly IMapper _mapper;

  public OrderService(IMapper mapper)
  {
    _mapper = mapper;
  }
  //In-memory temp storage 
  private static List<Order> _orders = new List<Order>();
  private static List<Product> _products = new List<Product>
  {
    new Product {Id = 1, Name = "Laptop", Price = 500},
    new Product {Id = 2, Name = "Mouse", Price = 45},
    new Product {Id = 3, Name = "Keyboard", Price = 61}
  };
  public List<Order> GetOrders()
  {
    return _orders;
  }

  public Order GetOrderById(int id)
  {
    if (id <= 0)
    {
      throw new ArgumentException(message: $"Invalid order ID {id}");
    }
    var order = _orders.FirstOrDefault(q => q.Id == id);

    if (order is null)
    {
      throw new ArgumentException(message: $"ID: {id} does not exist.");
    }

    return order;
  }
  public Order CreateOrder([FromBody] CreateOrderRequest request)
  {
    var orderItems = new List<OrderItem>();
    if (request.Items.Count > 10)
    {
      throw new ArgumentException($"Cannot place more than 10 items.");
    }
    var product = _products
      .FirstOrDefault(product => request.Items
      .Any(item => item.ProductId == product.Id)
      );

    if (product is null)
    {
      throw new ArgumentException($"Invalid product Id");
    }
    var items = request.Items
    .FirstOrDefault(item => item.ProductId == product.Id);

    if (items is null)
    {
      throw new ArgumentException("Invalid product Id");
    }

    var quantity = request.Items
    .Sum(item => item.Quantity);

    if (quantity <= 0)
    {
      throw new ArgumentException("Quantity should be greater than 0");
    }
    var totalPrice = quantity * product.Price;

    orderItems.Add(_mapper.Map<OrderItem>(source: items));

    var order = new Order
    {
      Id = _orders.Count() + 1,
      Items = orderItems,
      TotalPrice = totalPrice
    };
    _orders.Add(order);

    return order;
  }
}
