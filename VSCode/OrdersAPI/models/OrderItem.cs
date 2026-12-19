using System.ComponentModel.DataAnnotations;

namespace OrdersAPI.models;

public class OrderItem
{
  [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than 0")]
  public int ProductId { get; set; }

  [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
  public int Quantity { get; set; }
  public decimal Price { get; set; }
  public decimal TotalPrice { get; set; }

}
