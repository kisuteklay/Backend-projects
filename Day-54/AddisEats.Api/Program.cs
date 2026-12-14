using AddisEats.Api.Models;
using AddisEats.Api.Services;
using AddisEats.Api.Middleware;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
options.InvalidModelStateResponseFactory = context =>
{
var problem = new ValidationProblemDetails(context.ModelState)
{
Status = StatusCodes.Status400BadRequest,
Title = "One or more validation errors occurred."
};

problem.Extensions["code"] = "VALIDATION_FAILED";

return new BadRequestObjectResult(problem);
};
});

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<DeliveryOptions>(
builder.Configuration.GetSection("Delivery"));

builder.Services.AddScoped<IMenuService, MenuService>();

builder.Services.Configure<MenuOptions>(
builder.Configuration.GetSection("Menu"));

builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Register exception handling before other middleware.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
