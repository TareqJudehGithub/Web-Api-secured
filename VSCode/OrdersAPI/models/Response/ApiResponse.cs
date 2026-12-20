using System;

namespace OrdersAPI.models.DTOs;

public class ApiResponse<T>
{
  public required T Data { get; set; }
  public string message { get; set; } = string.Empty;
}
