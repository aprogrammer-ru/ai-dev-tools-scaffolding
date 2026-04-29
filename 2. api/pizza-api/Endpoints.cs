using Microsoft.EntityFrameworkCore;

namespace PizzaApi;

public static class PizzaEndpoints
{
    public static void MapEndpoints(WebApplication app)
    {
        // GET /menu - получить список пицц (по спецификации)
        app.MapGet("/menu", async (PizzaDbContext db) =>
        {
            var pizzas = await db.Pizzas.ToListAsync();
            return Results.Ok(pizzas.Select(p => new PizzaDto(p.Id, p.Name, p.Description, p.Price, p.Size)));
        });

        // POST /orders - создать заказ (по спецификации возвращает 201)
        app.MapPost("/orders", async (CreateOrderRequest request, PizzaDbContext db) =>
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(request.Address))
                return Results.BadRequest(new { message = "Адрес обязателен" });
            
            if (string.IsNullOrWhiteSpace(request.Phone))
                return Results.BadRequest(new { message = "Телефон обязателен" });

            var pizza = await db.Pizzas.FindAsync(request.PizzaId);
            if (pizza is null)
                return Results.BadRequest(new { message = $"Пицца с ID {request.PizzaId} не найдена" });

            var order = new Order
            {
                OrderId = Guid.NewGuid(),
                PizzaId = request.PizzaId,
                Address = request.Address,
                Phone = request.Phone,
                Comment = request.Comment ?? string.Empty,
                Status = "Created",
                CreatedAt = DateTime.UtcNow,
                EstimatedDelivery = DateTime.UtcNow.AddMinutes(45)
            };

            db.Orders.Add(order);
            await db.SaveChangesAsync();

            return Results.Created($"/orders/{order.OrderId}", new OrderResponse(order.OrderId, order.Status, order.EstimatedDelivery));
        });

        // GET /orders/{orderId} - получить статус заказа (по спецификации)
        app.MapGet("/orders/{orderId}", async (Guid orderId, PizzaDbContext db) =>
        {
            var order = await db.Orders.FindAsync(orderId);
            if (order is null)
                return Results.NotFound(new { message = $"Заказ с ID {orderId} не найден" });

            return Results.Ok(new OrderResponse(order.OrderId, order.Status, order.EstimatedDelivery));
        });
    }
}
