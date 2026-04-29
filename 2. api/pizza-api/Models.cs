using Microsoft.EntityFrameworkCore;

namespace PizzaApi;

// ============ Models ============

public class Pizza
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Size { get; set; } = "Medium";
}

public class Order
{
    public Guid OrderId { get; set; }
    public int PizzaId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public string Status { get; set; } = "Created";
    public DateTime CreatedAt { get; set; }
    public DateTime EstimatedDelivery { get; set; }
}

// ============ DTOs (Records) ============

public record PizzaDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string Size
);

public record CreateOrderRequest(
    int PizzaId,
    string Address,
    string Phone,
    string? Comment
);

public record OrderResponse(
    Guid OrderId,
    string Status,
    DateTime EstimatedDelivery
);

// ============ DbContext ============

public class PizzaDbContext : DbContext
{
    public PizzaDbContext(DbContextOptions<PizzaDbContext> options) : base(options) { }

    public DbSet<Pizza> Pizzas => Set<Pizza>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pizza>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.Address).IsRequired();
            entity.Property(e => e.Phone).IsRequired();
        });
    }
}

// ============ Data Seeder ============

public static class DataSeeder
{
    public static void SeedData(PizzaDbContext db)
    {
        if (db.Pizzas.Any()) return;

        var pizzas = new[]
        {
            new Pizza { Id = 1, Name = "Маргарита", Description = "Классическая пицца с томатами и моцареллой", Price = 599.00m, Size = "Medium" },
            new Pizza { Id = 2, Name = "Пепперони", Description = "Острая пицца с колбасой пепперони", Price = 699.00m, Size = "Medium" },
            new Pizza { Id = 3, Name = "Четыре сыра", Description = "Пицца с четырьмя видами сыра", Price = 799.00m, Size = "Medium" },
            new Pizza { Id = 4, Name = "Вегетарианская", Description = "Пицца с овощами и грибами", Price = 649.00m, Size = "Medium" },
            new Pizza { Id = 5, Name = "Мясная", Description = "Пицца с ветчиной, беконом и курицей", Price = 899.00m, Size = "Large" },
            new Pizza { Id = 6, Name = "Гавайская", Description = "Пицца с ананасами и ветчиной", Price = 749.00m, Size = "Medium" },
            new Pizza { Id = 7, Name = "Барбекю", Description = "Пицца с соусом барбекю и курицей", Price = 799.00m, Size = "Medium" },
            new Pizza { Id = 8, Name = "Домашняя", Description = "Пицца по-домашнему с колбасой и сыром", Price = 699.00m, Size = "Medium" }
        };

        db.Pizzas.AddRange(pizzas);

        var orders = new[]
        {
            new Order 
            { 
                OrderId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                PizzaId = 1, 
                Address = "ул. Пушкина, д. 10, кв. 5", 
                Phone = "+79001234567",
                Status = "Completed",
                CreatedAt = DateTime.Now.AddHours(-3),
                EstimatedDelivery = DateTime.Now.AddHours(-2)
            },
            new Order 
            { 
                OrderId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                PizzaId = 2, 
                Address = "пр. Мира, д. 25, офис 301", 
                Phone = "+79012345678",
                Comment = "Позвонить перед доставкой",
                Status = "Delivering",
                CreatedAt = DateTime.Now.AddMinutes(-30),
                EstimatedDelivery = DateTime.Now.AddMinutes(30)
            },
            new Order 
            { 
                OrderId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                PizzaId = 5, 
                Address = "ул. Ленина, д. 42", 
                Phone = "+79023456789",
                Status = "Cooking",
                CreatedAt = DateTime.Now.AddMinutes(-10),
                EstimatedDelivery = DateTime.Now.AddMinutes(50)
            }
        };

        db.Orders.AddRange(orders);
        db.SaveChanges();
    }
}