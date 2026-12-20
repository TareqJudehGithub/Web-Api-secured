using System;
using System.Collections.Generic;

namespace OrdersAPI.models;

public class Order
{
  public int Id { get; set; }
  public List<OrderItem> Items { get; set; } = new();
  public decimal TotalPrice { get; set; }
}
