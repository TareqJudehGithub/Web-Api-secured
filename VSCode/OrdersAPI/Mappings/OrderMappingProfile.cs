using System;
using AutoMapper;
using OrdersAPI.models;
using OrdersAPI.models.DTOs;

namespace OrdersAPI.Mappings;

public class OrderMappingProfile : Profile
{

  public OrderMappingProfile()
  {
    // Map OrderItemDto to OrderItem
    CreateMap<OrderItemDto, OrderItem>();

    // Map OrderDto to Order
    CreateMap<Order, OrderResponseDto>();
  }
}
