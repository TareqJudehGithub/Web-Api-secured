using System;
using System.ComponentModel.DataAnnotations;

namespace OrdersAPI.models;

public class CreateOrderRequest
{
  [Required]
  [MinLength(1, ErrorMessage = "Items cannot be empty")]
  public required List<OrderItem> Items { get; set; }

}
