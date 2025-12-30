using System;
using NSubstitute;
using Application;
using Domain.Entities;

namespace OrderServiceTests
{
    /// <summary>
    /// Base test fixture class providing common setup and utilities for OrderService tests
    /// </summary>
    public abstract class TestBase
    {
        protected IOrderRepository OrderRepository { get; private set; }
        protected OrderService OrderService { get; private set; }

        protected virtual void Setup()
        {
            // Create substitute for the repository
            OrderRepository = Substitute.For<IOrderRepository>();
            
            // Create the service under test
            OrderService = new OrderService(OrderRepository);
        }

        protected void ResetSubstitutes()
        {
            OrderRepository.ClearReceivedCalls();
        }

        protected CreateOrderCommand CreateValidOrderCommand()
        {
            return new CreateOrderCommand
            {
                CustomerName = "John Doe",
                CustomerEmail = "john.doe@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Laptop",
                        Quantity = 1,
                        UnitPrice = 999.99m
                    },
                    new CreateOrderItemCommand
                    {
                        ProductName = "Mouse",
                        Quantity = 2,
                        UnitPrice = 25.50m
                    }
                }
            };
        }

        protected Order CreateValidOrder()
        {
            return new Order
            {
                Id = Guid.NewGuid(),
                CustomerName = "Jane Smith",
                CustomerEmail = "jane.smith@example.com",
                TotalAmount = 150.75m,
                Status = OrderStatus.Pending,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductName = "Keyboard",
                        Quantity = 1,
                        UnitPrice = 150.75m
                    }
                }
            };
        }
    }
}