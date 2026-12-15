using System;

namespace OrdersAPI.Middleware;

public class RequestLoggingMiddleware
{
  private readonly RequestDelegate _next;
  public RequestLoggingMiddleware(RequestDelegate requestDelegate)
  {
    _next = requestDelegate;
  }
  public async Task InvokeAsync(HttpContext context)
  {
    // Some logic - Request
    System.Console.WriteLine("Before Request");
    // Call the next middleware 
    await _next(context);
    // Some logic - response
    System.Console.WriteLine("After Request");
  }
}
