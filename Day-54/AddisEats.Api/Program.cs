using AddisEats.Api.Models;
using AddisEats.Api.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<DeliveryOptions>(
    builder.Configuration.GetSection("Delivery"));
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.Configure<MenuOptions>(
    builder.Configuration.GetSection("Menu"));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();