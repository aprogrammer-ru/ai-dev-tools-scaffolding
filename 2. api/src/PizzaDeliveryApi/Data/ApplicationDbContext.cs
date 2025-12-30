using Microsoft.EntityFrameworkCore;
using PizzaDeliveryApi.Entities;

namespace PizzaDeliveryApi.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Pizza> Pizzas { get; set; }
    public DbSet<Order> Orders { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed data for Pizzas
        modelBuilder.Entity<Pizza>().HasData(
            new Pizza { Id = 1, Name = "Маргарита", Description = "Классическая пицца с томатами и моцареллой", Price = 599.00m, Size = "Small" },
            new Pizza { Id = 2, Name = "Пепперони", Description = "Пицца с пепперони и моцареллой", Price = 699.00m, Size = "Medium" },
            new Pizza { Id = 3, Name = "Гавайская", Description = "Пицца с ветчиной и ананасами", Price = 749.00m, Size = "Large" },
            new Pizza { Id = 4, Name = "Вегетарианская", Description = "Пицца с овощами", Price = 649.00m, Size = "Medium" },
            new Pizza { Id = 5, Name = "Четыре сыра", Description = "Пицца с четырьмя видами сыра", Price = 799.00m, Size = "Large" }
        );

        base.OnModelCreating(modelBuilder);
    }
}
