using System.Reflection;
using AddisEats.Api.Data;
using AddisEats.Api.Services;
using AddisEats.Api.Filters;
using AddisEats.Api.Middleware;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging.Console;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddSimpleConsole(options => options.IncludeScopes = true);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;

        options.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;

        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    })
    .AddMvcOptions(options =>
    {
        options.Filters.AddService<AuditActionFilter>();
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "Ordering and delivery for restaurants in Addis Ababa."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<AddisEatsData>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddSingleton<IOrderService, OrderService>();

builder.Services.AddScoped<AuditActionFilter>();

var app = builder.Build();

// 1. Exception handling: outermost middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Correlation ID: identify every request
app.UseMiddleware<CorrelationIdMiddleware>();

// 3. Request timing: measure downstream processing
app.UseMiddleware<RequestTimingMiddleware>();

// 4. HTTPS redirection
app.UseHttpsRedirection();

// 5. Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 6. CORS
app.UseCors("frontend");

// 7. Routing
app.UseRouting();

// 8. Rate limiting: Day 63
// builder.Services.AddRateLimiter(...);
// app.UseRateLimiter();

// 9. Authentication: Day 61
// app.UseAuthentication();

// 10. Authorization: Day 62
// app.UseAuthorization();

// Admin branch: API key middleware protects /admin only
app.Map("/admin", admin =>
{
    admin.UseMiddleware<ApiKeyMiddleware>();

    admin.Run(async context =>
    {
        await context.Response.WriteAsync("Admin branch reached successfully.");
    });
});

// 11. Endpoint execution
app.MapControllers();

app.Run();


