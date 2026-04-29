using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PizzaApi;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("1.0.0", new OpenApiInfo
    {
        Title = "Pizza Delivery API",
        Description = "API для заказа пиццы и отслеживания статуса доставки (2025 Edition).",
        Version = "1.0.0"
    });
});

builder.Services.AddDbContext<PizzaDbContext>(options =>
    options.UseInMemoryDatabase("PizzaDb"));

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/1.0.0/swagger.json", "Pizza Delivery API v1.0.0");
    c.RoutePrefix = string.Empty;
});

// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PizzaDbContext>();
    DataSeeder.SeedData(db);
}

// Map endpoints
PizzaEndpoints.MapEndpoints(app);

app.Run();