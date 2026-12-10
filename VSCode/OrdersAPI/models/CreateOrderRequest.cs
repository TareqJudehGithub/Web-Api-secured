using System;

namespace OrdersAPI.models;

public class CreateOrderRequest
{
  public List<OrderItem> Items { get; set; }

}
