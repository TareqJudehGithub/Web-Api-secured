using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrdersAPI.Filters;

public class ValidateModelFilter : IActionFilter
{
  // This class demonstrates IActionFilter validation
  public void OnActionExecuted(ActionExecutedContext context)
  {
  }

  public void OnActionExecuting(ActionExecutingContext context)
  {
    // Validate during model binding
    if (context.ModelState.IsValid == false)
    {
      context.Result = new BadRequestObjectResult(context.ModelState);
    }
  }
}
