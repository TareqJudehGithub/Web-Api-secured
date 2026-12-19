using System;
using OrdersAPI.models;

namespace OrdersAPI.Services.Contracts;

public interface IOrderService
{
  List<OrderItem> GetOrders();
  OrderItem GetOrderById(int id);
  OrderItem CreateOrder(CreateOrderRequest request);
}
