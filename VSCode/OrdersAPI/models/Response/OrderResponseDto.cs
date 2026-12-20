using System;

namespace OrdersAPI.models.DTOs;

public class OrderResponseDto
{
  public int Id { get; set; }
  public decimal TotalPrice { get; set; }
}
