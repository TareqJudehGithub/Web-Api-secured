using FluentValidation;
using OrdersAPI.models;

namespace OrdersAPI.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
  // This class demonstrates FluentValidation validation
  public CreateOrderRequestValidator()
  {
    // Rules
    RuleFor(order => order.Items)
    .NotNull()
    .Must(items => items != null && items.Count() > 0)
    .WithMessage("Items cannot be empty");

    // Validate both ProductId and Quantity
    RuleForEach(order => order.Items)
    .ChildRules(item =>
    {
      item.RuleFor(orderItem => orderItem.ProductId)
        .GreaterThan(0)
        .WithMessage("ProductId is required");
      item.RuleFor(orderItem => orderItem.Quantity)
        .GreaterThan(0)
        .WithMessage("Quantity is required");
    });
  }

}