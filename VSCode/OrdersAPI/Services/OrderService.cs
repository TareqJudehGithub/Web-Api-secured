using System;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.models;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services;

public class OrderService : IOrderService
{
  //In-memory temp storage 
  private static List<OrderItem> _orders = new List<OrderItem>();
  public List<OrderItem> GetOrders()
  {
    return _orders;
  }
  public OrderItem GetOrderById(int id)
  {
    if (id <= 0)
    {
      throw new ArgumentException(message: "Invalid order ID");
    }
    var order = _orders.FirstOrDefault(q => q.ProductId == id);

    if (order is null)
    {
      throw new ArgumentException(message: $"ID: {id} does not exist.");
    }

    return order;
  }
  public OrderItem CreateOrder([FromBody] CreateOrderRequest request)
  {

    if (request.Items.Count > 10)
    {
      throw new ArgumentException($"Cannot place more than 10 items.");
    }

    var totalPrice = request.Items.Sum(q => q.Price * q.Quantity);

    var order = new OrderItem
    {
      ProductId = _orders.Count() + 1,
      Price = request.Items.Sum(item => item.Price),
      Quantity = request.Items.Sum(item => item.Quantity),
      TotalPrice = totalPrice
    };
    _orders.Add(order);

    return order;
  }
}
