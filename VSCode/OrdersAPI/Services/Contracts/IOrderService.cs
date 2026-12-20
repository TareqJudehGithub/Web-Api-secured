using System;
using OrdersAPI.models;

namespace OrdersAPI.Services.Contracts;

public interface IOrderService
{
  List<Order> GetOrders();
  Order GetOrderById(int id);
  Order CreateOrder(CreateOrderRequest request);
}
