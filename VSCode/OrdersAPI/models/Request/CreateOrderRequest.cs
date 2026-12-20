using System;
using System.ComponentModel.DataAnnotations;
using OrdersAPI.models.DTOs;

namespace OrdersAPI.models;

public class CreateOrderRequest
{
  [Required]
  [MinLength(1, ErrorMessage = "Items cannot be empty")]
  public required List<OrderItemDto> Items { get; set; }

}
