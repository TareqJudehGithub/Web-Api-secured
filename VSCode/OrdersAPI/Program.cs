
using FluentValidation;
using OrdersAPI.Filters;
using OrdersAPI.Middleware;
using OrdersAPI.models;
using OrdersAPI.Services;
using OrdersAPI.Services.Contracts;
using OrdersAPI.Validators;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the Dependency Injection (DI) container.

// OpenApi
builder.Services.AddOpenApi();
// IActionFilter
builder.Services.AddControllers(options =>
    options.Filters.Add<ValidateModelFilter>()
);

builder.Services.AddEndpointsApiExplorer();

// Register application services
builder.Services.AddScoped<IOrderService, OrderService>();


// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

//CORS services - rule
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader())
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseHttpsRedirection();
// CORS middleware
app.UseCors("AllowAll");
app.UseAuthorization();

// Register our custom middleware
//app.UseMiddleware<RequestLoggingMiddleware>();
app.MapControllers();

app.Run();
