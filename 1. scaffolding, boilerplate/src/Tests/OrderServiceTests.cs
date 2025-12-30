using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using Application;
using Domain.Entities;

namespace OrderServiceTests
{
    /// <summary>
    /// Comprehensive test suite for OrderService
    /// Contains tests for successful creation, validation errors, and edge cases
    /// </summary>
    public class OrderServiceTests : TestBase
    {
        public OrderServiceTests()
        {
            Setup();
        }

        #region Successful Order Creation Tests

        [Fact]
        [Trait("Category", "Order Creation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_ValidCommand_ReturnsOrderId()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            var expectedId = Guid.NewGuid();
            
            // Mock the repository to return the expected ID
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback =>
                {
                    var order = callback.Arg<Order>();
                    order.Id = expectedId;
                });

            // Act
            var result = await OrderService.CreateOrderAsync(command);

            // Assert
            Assert.Equal(expectedId, result);
            await OrderRepository.Received(1).AddAsync(Arg.Any<Order>());
        }

        [Fact]
        [Trait("Category", "Order Creation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_ValidCommand_CreatesOrderWithCorrectData()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            Order capturedOrder = null;

            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback =>
                {
                    capturedOrder = callback.Arg<Order>();
                });

            // Act
            await OrderService.CreateOrderAsync(command);

            // Assert
            Assert.NotNull(capturedOrder);
            Assert.Equal(command.CustomerName, capturedOrder.CustomerName);
            Assert.Equal(command.CustomerEmail, capturedOrder.CustomerEmail);
            Assert.Equal(OrderStatus.Pending, capturedOrder.Status);
            Assert.NotEqual(Guid.Empty, capturedOrder.Id);
            Assert.Equal(DateTime.UtcNow.Date, capturedOrder.CreatedDate.Date);

            // Verify total amount calculation
            var expectedTotal = command.Items.Sum(item => item.Quantity * item.UnitPrice);
            Assert.Equal(expectedTotal, capturedOrder.TotalAmount);

            // Verify items
            Assert.Equal(command.Items.Count, capturedOrder.Items.Count);
            for (int i = 0; i < command.Items.Count; i++)
            {
                var commandItem = command.Items[i];
                var orderItem = capturedOrder.Items.ElementAt(i);
                Assert.Equal(commandItem.ProductName, orderItem.ProductName);
                Assert.Equal(commandItem.Quantity, orderItem.Quantity);
                Assert.Equal(commandItem.UnitPrice, orderItem.UnitPrice);
                Assert.NotEqual(Guid.Empty, orderItem.Id);
            }
        }

        [Fact]
        [Trait("Category", "Order Creation")]
        [Trait("Priority", "Medium")]
        public async Task CreateOrderAsync_MultipleItems_CalculatesTotalCorrectly()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand { ProductName = "Item 1", Quantity = 2, UnitPrice = 10.00m },
                    new CreateOrderItemCommand { ProductName = "Item 2", Quantity = 1, UnitPrice = 15.50m },
                    new CreateOrderItemCommand { ProductName = "Item 3", Quantity = 3, UnitPrice = 7.25m }
                }
            };

            Order capturedOrder = null;
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback => capturedOrder = callback.Arg<Order>());

            // Act
            await OrderService.CreateOrderAsync(command);

            // Assert
            var expectedTotal = (2 * 10.00m) + (1 * 15.50m) + (3 * 7.25m);
            Assert.Equal(expectedTotal, capturedOrder.TotalAmount);
        }

        #endregion

        #region Validation Error Tests

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_EmptyCustomerName_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { CustomerName = "" };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer name is required", exception.Message);
        }

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_NullCustomerName_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { CustomerName = null };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer name is required", exception.Message);
        }

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_WhitespaceCustomerName_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { CustomerName = "   " };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer name is required", exception.Message);
        }

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_EmptyCustomerEmail_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { CustomerEmail = "" };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer email is required", exception.Message);
        }

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_NullCustomerEmail_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { CustomerEmail = null };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer email is required", exception.Message);
        }

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_EmptyItems_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { Items = new List<CreateOrderItemCommand>() };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Order must contain at least one item", exception.Message);
        }

        [Fact]
        [Trait("Category", "Validation")]
        [Trait("Priority", "High")]
        public async Task CreateOrderAsync_NullItems_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { Items = null };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Order must contain at least one item", exception.Message);
        }

        #endregion

        #region Get Order Tests

        [Fact]
        [Trait("Category", "Order Retrieval")]
        [Trait("Priority", "Medium")]
        public async Task GetOrderByIdAsync_ValidId_ReturnsOrderResponse()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = CreateValidOrder();
            order.Id = orderId;

            OrderRepository.GetByIdAsync(orderId).Returns(order);

            // Act
            var result = await OrderService.GetOrderByIdAsync(orderId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(order.Id, result.Id);
            Assert.Equal(order.CustomerName, result.CustomerName);
            Assert.Equal(order.CustomerEmail, result.CustomerEmail);
            Assert.Equal(order.TotalAmount, result.TotalAmount);
            Assert.Equal(order.Status, result.Status);
            Assert.Equal(order.CreatedDate, result.CreatedDate);
            Assert.Equal(order.Items.Count, result.Items.Count);
        }

        [Fact]
        [Trait("Category", "Order Retrieval")]
        [Trait("Priority", "Medium")]
        public async Task GetOrderByIdAsync_NonExistentId_ReturnsNull()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            OrderRepository.GetByIdAsync(orderId).Returns((Order)null);

            // Act
            var result = await OrderService.GetOrderByIdAsync(orderId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        [Trait("Category", "Order Retrieval")]
        [Trait("Priority", "Low")]
        public async Task GetOrderByIdAsync_OrderWithItems_ReturnsItemsCorrectly()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new Order
            {
                Id = orderId,
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                TotalAmount = 100.00m,
                Status = OrderStatus.Pending,
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductName = "Product 1",
                        Quantity = 2,
                        UnitPrice = 25.00m
                    },
                    new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductName = "Product 2",
                        Quantity = 1,
                        UnitPrice = 50.00m
                    }
                }
            };

            OrderRepository.GetByIdAsync(orderId).Returns(order);

            // Act
            var result = await OrderService.GetOrderByIdAsync(orderId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
            
            var firstItem = result.Items.First();
            Assert.Equal("Product 1", firstItem.ProductName);
            Assert.Equal(2, firstItem.Quantity);
            Assert.Equal(25.00m, firstItem.UnitPrice);
            Assert.Equal(50.00m, firstItem.LineTotal);
            
            var secondItem = result.Items.Skip(1).First();
            Assert.Equal("Product 2", secondItem.ProductName);
            Assert.Equal(1, secondItem.Quantity);
            Assert.Equal(50.00m, secondItem.UnitPrice);
            Assert.Equal(50.00m, secondItem.LineTotal);
        }

        #endregion

        #region Get All Orders Tests

        [Fact]
        [Trait("Category", "Order Retrieval")]
        [Trait("Priority", "Medium")]
        public async Task GetAllOrdersAsync_ReturnsAllOrders()
        {
            // Arrange
            var orders = new List<Order>
            {
                CreateValidOrder(),
                CreateValidOrder(),
                CreateValidOrder()
            };

            OrderRepository.GetAllAsync().Returns(orders);

            // Act
            var result = await OrderService.GetAllOrdersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
        }

        [Fact]
        [Trait("Category", "Order Retrieval")]
        [Trait("Priority", "Low")]
        public async Task GetAllOrdersAsync_EmptyRepository_ReturnsEmptyCollection()
        {
            // Arrange
            OrderRepository.GetAllAsync().Returns(new List<Order>());

            // Act
            var result = await OrderService.GetAllOrdersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region Update Order Status Tests

        [Fact]
        [Trait("Category", "Order Update")]
        [Trait("Priority", "Medium")]
        public async Task UpdateOrderStatusAsync_ValidIdAndStatus_UpdatesOrder()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = CreateValidOrder();
            order.Id = orderId;

            OrderRepository.GetByIdAsync(orderId).Returns(order);

            // Act
            await OrderService.UpdateOrderStatusAsync(orderId, OrderStatus.Confirmed);

            // Assert
            await OrderRepository.Received(1).UpdateAsync(Arg.Is<Order>(o => o.Id == orderId && o.Status == OrderStatus.Confirmed));
        }

        [Fact]
        [Trait("Category", "Order Update")]
        [Trait("Priority", "Medium")]
        public async Task UpdateOrderStatusAsync_NonExistentId_ThrowsArgumentException()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            OrderRepository.GetByIdAsync(orderId).Returns((Order)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.UpdateOrderStatusAsync(orderId, OrderStatus.Confirmed));
            
            Assert.Contains("Order with id", exception.Message);
            Assert.Contains("not found", exception.Message);
        }

        [Fact]
        [Trait("Category", "Order Update")]
        [Trait("Priority", "Low")]
        public async Task UpdateOrderStatusAsync_ValidId_ChangesStatusToShipped()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = CreateValidOrder();
            order.Id = orderId;

            OrderRepository.GetByIdAsync(orderId).Returns(order);

            // Act
            await OrderService.UpdateOrderStatusAsync(orderId, OrderStatus.Shipped);

            // Assert
            await OrderRepository.Received(1).UpdateAsync(Arg.Is<Order>(o => o.Status == OrderStatus.Shipped));
        }

        #endregion

        #region Edge Cases and Integration Tests

        [Fact]
        [Trait("Category", "Edge Cases")]
        [Trait("Priority", "Low")]
        public async Task CreateOrderAsync_SingleItem_CreatesOrderCorrectly()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = "Single Item Customer",
                CustomerEmail = "single@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Single Item",
                        Quantity = 1,
                        UnitPrice = 99.99m
                    }
                }
            };

            Order capturedOrder = null;
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback => capturedOrder = callback.Arg<Order>());

            // Act
            await OrderService.CreateOrderAsync(command);

            // Assert
            Assert.NotNull(capturedOrder);
            Assert.Equal(1, capturedOrder.Items.Count);
            Assert.Equal(99.99m, capturedOrder.TotalAmount);
        }

        [Fact]
        [Trait("Category", "Edge Cases")]
        [Trait("Priority", "Low")]
        public async Task CreateOrderAsync_LargeQuantity_CalculatesTotalCorrectly()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = "Bulk Customer",
                CustomerEmail = "bulk@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Bulk Item",
                        Quantity = 1000,
                        UnitPrice = 0.50m
                    }
                }
            };

            Order capturedOrder = null;
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback => capturedOrder = callback.Arg<Order>());

            // Act
            await OrderService.CreateOrderAsync(command);

            // Assert
            Assert.NotNull(capturedOrder);
            Assert.Equal(500.00m, capturedOrder.TotalAmount);
        }

        [Fact]
        [Trait("Category", "Edge Cases")]
        [Trait("Priority", "Low")]
        public async Task CreateOrderAsync_ZeroUnitPrice_AllowsCreation()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = "Free Customer",
                CustomerEmail = "free@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Free Item",
                        Quantity = 1,
                        UnitPrice = 0.00m
                    }
                }
            };

            Order capturedOrder = null;
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback => capturedOrder = callback.Arg<Order>());

            // Act
            await OrderService.CreateOrderAsync(command);

            // Assert
            Assert.NotNull(capturedOrder);
            Assert.Equal(0.00m, capturedOrder.TotalAmount);
        }

        #endregion
    }
}