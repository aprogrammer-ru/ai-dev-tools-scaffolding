using System;
using System.Collections.Generic;
using Application;
using Domain.Entities;

namespace OrderServiceTests
{
    /// <summary>
    /// Factory class for creating test data used across OrderService tests
    /// Provides consistent test data generation and common test scenarios
    /// </summary>
    public static class TestDataFactory
    {
        #region CreateOrderCommand Factories

        /// <summary>
        /// Creates a valid CreateOrderCommand with default test data
        /// </summary>
        public static CreateOrderCommand CreateValidOrderCommand()
        {
            return new CreateOrderCommand
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test.customer@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Test Product",
                        Quantity = 1,
                        UnitPrice = 99.99m
                    }
                }
            };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with multiple items for testing total calculation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithMultipleItems()
        {
            return new CreateOrderCommand
            {
                CustomerName = "Multi Item Customer",
                CustomerEmail = "multi.customer@example.com",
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
                    },
                    new CreateOrderItemCommand
                    {
                        ProductName = "Keyboard",
                        Quantity = 1,
                        UnitPrice = 75.00m
                    }
                }
            };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with empty customer name for testing validation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithEmptyCustomerName()
        {
            var command = CreateValidOrderCommand();
            return command with { CustomerName = "" };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with null customer name for testing validation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithNullCustomerName()
        {
            var command = CreateValidOrderCommand();
            return command with { CustomerName = null };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with empty customer email for testing validation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithEmptyCustomerEmail()
        {
            var command = CreateValidOrderCommand();
            return command with { CustomerEmail = "" };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with null customer email for testing validation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithNullCustomerEmail()
        {
            var command = CreateValidOrderCommand();
            return command with { CustomerEmail = null };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with empty items list for testing validation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithEmptyItems()
        {
            var command = CreateValidOrderCommand();
            return command with { Items = new List<CreateOrderItemCommand>() };
        }

        /// <summary>
        /// Creates a CreateOrderCommand with null items for testing validation
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithNullItems()
        {
            var command = CreateValidOrderCommand();
            return command with { Items = null };
        }

        #endregion

        #region Order Entity Factories

        /// <summary>
        /// Creates a valid Order entity with default test data
        /// </summary>
        public static Order CreateValidOrder()
        {
            return new Order
            {
                Id = Guid.NewGuid(),
                CustomerName = "Jane Doe",
                CustomerEmail = "jane.doe@example.com",
                TotalAmount = 150.75m,
                Status = OrderStatus.Pending,
                CreatedDate = DateTime.UtcNow,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductName = "Test Item",
                        Quantity = 1,
                        UnitPrice = 150.75m
                    }
                }
            };
        }

        /// <summary>
        /// Creates an Order entity with confirmed status
        /// </summary>
        public static Order CreateConfirmedOrder()
        {
            var order = CreateValidOrder();
            order.Status = OrderStatus.Confirmed;
            return order;
        }

        /// <summary>
        /// Creates an Order entity with shipped status
        /// </summary>
        public static Order CreateShippedOrder()
        {
            var order = CreateValidOrder();
            order.Status = OrderStatus.Shipped;
            return order;
        }

        /// <summary>
        /// Creates an Order entity with delivered status
        /// </summary>
        public static Order CreateDeliveredOrder()
        {
            var order = CreateValidOrder();
            order.Status = OrderStatus.Delivered;
            return order;
        }

        /// <summary>
        /// Creates an Order entity with cancelled status
        /// </summary>
        public static Order CreateCancelledOrder()
        {
            var order = CreateValidOrder();
            order.Status = OrderStatus.Cancelled;
            return order;
        }

        /// <summary>
        /// Creates a list of orders with different statuses for testing GetAllOrders
        /// </summary>
        public static List<Order> CreateOrdersWithDifferentStatuses()
        {
            return new List<Order>
            {
                CreateValidOrder(),
                CreateConfirmedOrder(),
                CreateShippedOrder(),
                CreateDeliveredOrder(),
                CreateCancelledOrder()
            };
        }

        #endregion

        #region CreateOrderItemCommand Factories

        /// <summary>
        /// Creates a CreateOrderItemCommand with valid data
        /// </summary>
        public static CreateOrderItemCommand CreateValidOrderItemCommand()
        {
            return new CreateOrderItemCommand
            {
                ProductName = "Sample Product",
                Quantity = 1,
                UnitPrice = 50.00m
            };
        }

        /// <summary>
        /// Creates a CreateOrderItemCommand with zero quantity
        /// </summary>
        public static CreateOrderItemCommand CreateOrderItemCommandWithZeroQuantity()
        {
            return new CreateOrderItemCommand
            {
                ProductName = "Zero Quantity Product",
                Quantity = 0,
                UnitPrice = 25.00m
            };
        }

        /// <summary>
        /// Creates a CreateOrderItemCommand with negative quantity
        /// </summary>
        public static CreateOrderItemCommand CreateOrderItemCommandWithNegativeQuantity()
        {
            return new CreateOrderItemCommand
            {
                ProductName = "Negative Quantity Product",
                Quantity = -1,
                UnitPrice = 25.00m
            };
        }

        /// <summary>
        /// Creates a CreateOrderItemCommand with zero unit price
        /// </summary>
        public static CreateOrderItemCommand CreateOrderItemCommandWithZeroUnitPrice()
        {
            return new CreateOrderItemCommand
            {
                ProductName = "Free Product",
                Quantity = 1,
                UnitPrice = 0.00m
            };
        }

        /// <summary>
        /// Creates a CreateOrderItemCommand with negative unit price
        /// </summary>
        public static CreateOrderItemCommand CreateOrderItemCommandWithNegativeUnitPrice()
        {
            return new CreateOrderItemCommand
            {
                ProductName = "Negative Price Product",
                Quantity = 1,
                UnitPrice = -10.00m
            };
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Generates a list of CreateOrderItemCommand with specified count
        /// </summary>
        public static List<CreateOrderItemCommand> CreateOrderItemCommands(int count)
        {
            var items = new List<CreateOrderItemCommand>();
            for (int i = 1; i <= count; i++)
            {
                items.Add(new CreateOrderItemCommand
                {
                    ProductName = $"Product {i}",
                    Quantity = i,
                    UnitPrice = 10.00m * i
                });
            }
            return items;
        }

        /// <summary>
        /// Calculates expected total amount for a list of CreateOrderItemCommand
        /// </summary>
        public static decimal CalculateExpectedTotalAmount(List<CreateOrderItemCommand> items)
        {
            return items.Sum(item => item.Quantity * item.UnitPrice);
        }

        /// <summary>
        /// Creates a CreateOrderCommand with custom customer details
        /// </summary>
        public static CreateOrderCommand CreateOrderCommandWithCustomCustomer(string name, string email)
        {
            return new CreateOrderCommand
            {
                CustomerName = name,
                CustomerEmail = email,
                Items = CreateOrderItemCommands(1)
            };
        }

        /// <summary>
        /// Creates a list of valid email addresses for testing
        /// </summary>
        public static List<string> GetValidEmailAddresses()
        {
            return new List<string>
            {
                "user@example.com",
                "test.email@domain.org",
                "firstname.lastname@company.co.uk",
                "user+tag@example.com",
                "user123@subdomain.example.com"
            };
        }

        /// <summary>
        /// Creates a list of invalid email addresses for testing
        /// </summary>
        public static List<string> GetInvalidEmailAddresses()
        {
            return new List<string>
            {
                "plainaddress",
                "@missingdomain.com",
                "missing@.com",
                "missing@domain",
                "spaces @domain.com",
                "double@@domain.com",
                "missing@domain.",
                "@domain.com",
                "user@",
                "user@domain"
            };
        }

        #endregion
    }
}