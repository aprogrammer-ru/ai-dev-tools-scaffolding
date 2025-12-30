using Microsoft.EntityFrameworkCore;
using PizzaDeliveryApi.Data;
using PizzaDeliveryApi.Entities;
using PizzaDeliveryApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Pizza Delivery API",
        Version = "v1",
        Description = "API для заказа пиццы и отслеживания статуса доставки"
    });
});

// Add InMemory Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("PizzaDeliveryDb"));

var app = builder.Build();

// Initialize database with test data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Menu endpoint - получить список доступных пицц
app.MapGet("/menu", async (ApplicationDbContext context) =>
{
    var pizzas = await context.Pizzas
        .Select(p => new PizzaDto(p.Id, p.Name, p.Description, p.Price, p.Size))
        .ToListAsync();
    
    return Results.Ok(pizzas);
})
.WithName("GetMenu");

// Create order endpoint - создать новый заказ
app.MapPost("/orders", async (OrderRequestDto request, ApplicationDbContext context) =>
{
    // Проверяем, существует ли пицца
    var pizza = await context.Pizzas.FindAsync(request.PizzaId);
    if (pizza == null)
    {
        return Results.BadRequest("Pizza not found");
    }

    // Создаем заказ
    var order = new Order
    {
        OrderId = Guid.NewGuid().ToString(),
        Status = "Created",
        EstimatedDelivery = DateTime.Now.AddMinutes(30),
        PizzaId = request.PizzaId,
        Address = request.Address,
        Phone = request.Phone,
        Comment = request.Comment
    };

    context.Orders.Add(order);
    await context.SaveChangesAsync();

    var response = new OrderResponseDto(order.OrderId, order.Status, order.EstimatedDelivery);
    return Results.Created($"/orders/{order.OrderId}", response);
})
.WithName("CreateOrder");

// Get order status endpoint - проверить статус заказа
app.MapGet("/orders/{orderId}", async (string orderId, ApplicationDbContext context) =>
{
    var order = await context.Orders.FindAsync(orderId);
    if (order == null)
    {
        return Results.NotFound("Order not found");
    }

    var response = new OrderResponseDto(order.OrderId, order.Status, order.EstimatedDelivery);
    return Results.Ok(response);
})
.WithName("GetOrderStatus");

app.Run();
