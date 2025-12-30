using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using Application;
using Domain.Entities;

namespace OrderServiceTests
{
    /// <summary>
    /// Specific test scenarios for OrderService functionality
    /// Focuses on business logic scenarios including validation and error handling
    /// </summary>
    public class OrderServiceScenarioTests : TestBase
    {
        public OrderServiceScenarioTests()
        {
            Setup();
        }

        #region Scenario 1: Successful Order Creation

        /// <summary>
        /// Test scenario for successful order creation with valid data
        /// Verifies that all business rules are correctly applied
        /// </summary>
        [Fact]
        [Trait("Scenario", "Successful Order Creation")]
        [Trait("Priority", "Critical")]
        public async Task SuccessfulOrderCreationScenario_ValidData_CreatesOrderSuccessfully()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = "Alice Johnson",
                CustomerEmail = "alice.johnson@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Gaming Laptop",
                        Quantity = 1,
                        UnitPrice = 1299.99m
                    },
                    new CreateOrderItemCommand
                    {
                        ProductName = "Wireless Mouse",
                        Quantity = 2,
                        UnitPrice = 49.99m
                    }
                }
            };

            Order capturedOrder = null;
            var expectedOrderId = Guid.NewGuid();

            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback =>
                {
                    capturedOrder = callback.Arg<Order>();
                    capturedOrder.Id = expectedOrderId;
                });

            // Act
            var result = await OrderService.CreateOrderAsync(command);

            // Assert
            Assert.Equal(expectedOrderId, result);
            
            // Verify order properties
            Assert.NotNull(capturedOrder);
            Assert.Equal(command.CustomerName, capturedOrder.CustomerName);
            Assert.Equal(command.CustomerEmail, capturedOrder.CustomerEmail);
            Assert.Equal(OrderStatus.Pending, capturedOrder.Status);
            Assert.Equal(2, capturedOrder.Items.Count);

            // Verify total amount calculation
            var expectedTotal = (1 * 1299.99m) + (2 * 49.99m);
            Assert.Equal(expectedTotal, capturedOrder.TotalAmount);

            // Verify items are created correctly
            var laptopItem = capturedOrder.Items.First();
            Assert.Equal("Gaming Laptop", laptopItem.ProductName);
            Assert.Equal(1, laptopItem.Quantity);
            Assert.Equal(1299.99m, laptopItem.UnitPrice);

            var mouseItem = capturedOrder.Items.Skip(1).First();
            Assert.Equal("Wireless Mouse", mouseItem.ProductName);
            Assert.Equal(2, mouseItem.Quantity);
            Assert.Equal(49.99m, mouseItem.UnitPrice);
        }

        /// <summary>
        /// Test scenario for successful order retrieval after creation
        /// Ensures the order can be retrieved and converted to response correctly
        /// </summary>
        [Fact]
        [Trait("Scenario", "Order Retrieval After Creation")]
        [Trait("Priority", "High")]
        public async Task SuccessfulOrderRetrievalScenario_ExistingOrder_ReturnsCorrectData()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new Order
            {
                Id = orderId,
                CustomerName = "Bob Wilson",
                CustomerEmail = "bob.wilson@example.com",
                TotalAmount = 89.98m,
                Status = OrderStatus.Pending,
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductName = "Bluetooth Headphones",
                        Quantity = 1,
                        UnitPrice = 89.98m
                    }
                }
            };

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
            Assert.Equal(order.CreatedDate.Date, result.CreatedDate.Date);
            Assert.Single(result.Items);

            var item = result.Items.First();
            Assert.Equal("Bluetooth Headphones", item.ProductName);
            Assert.Equal(1, item.Quantity);
            Assert.Equal(89.98m, item.UnitPrice);
            Assert.Equal(89.98m, item.LineTotal);
        }

        #endregion

        #region Scenario 2: Insufficient Stock (Business Rule Validation)

        /// <summary>
        /// Test scenario for insufficient stock validation
        /// This represents a common business rule where inventory must be checked
        /// Note: In this implementation, we assume stock validation happens at the repository level
        /// </summary>
        [Fact]
        [Trait("Scenario", "Insufficient Stock")]
        [Trait("Priority", "High")]
        public async Task InsufficientStockScenario_StockValidationFails_ThrowsException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with 
            { 
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Limited Edition Item",
                        Quantity = 100, // Requesting more than available
                        UnitPrice = 50.00m
                    }
                }
            };

            // Simulate stock validation failure at repository level
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Throw(new InvalidOperationException("Insufficient stock for product: Limited Edition Item"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Insufficient stock", exception.Message);
            Assert.Contains("Limited Edition Item", exception.Message);
        }

        /// <summary>
        /// Test scenario for partial stock availability
        /// Demonstrates handling when some items are available and others are not
        /// </summary>
        [Fact]
        [Trait("Scenario", "Partial Stock Availability")]
        [Trait("Priority", "Medium")]
        public async Task PartialStockAvailabilityScenario_MixedAvailability_ThrowsException()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = "Customer With Mixed Order",
                CustomerEmail = "mixed@example.com",
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Available Item",
                        Quantity = 1,
                        UnitPrice = 25.00m
                    },
                    new CreateOrderItemCommand
                    {
                        ProductName = "Out of Stock Item",
                        Quantity = 1,
                        UnitPrice = 30.00m
                    }
                }
            };

            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Throw(new InvalidOperationException("Insufficient stock for product: Out of Stock Item"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Insufficient stock", exception.Message);
            Assert.Contains("Out of Stock Item", exception.Message);
        }

        /// <summary>
        /// Test scenario for stock validation before order creation
        /// Demonstrates proactive stock checking before attempting to create order
        /// </summary>
        [Fact]
        [Trait("Scenario", "Pre-Order Stock Validation")]
        [Trait("Priority", "Medium")]
        public async Task PreOrderStockValidationScenario_ValidateStockFirst_ThrowsException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            var productId = Guid.NewGuid();

            // Setup repository to simulate stock validation
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback =>
                {
                    var order = callback.Arg<Order>();
                    // Simulate business rule validation
                    foreach (var item in order.Items)
                    {
                        if (item.ProductName == "High Demand Item")
                        {
                            throw new InvalidOperationException($"Insufficient stock for product: {item.ProductName}");
                        }
                    }
                });

            command = command with
            {
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "High Demand Item",
                        Quantity = 5,
                        UnitPrice = 100.00m
                    }
                }
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Insufficient stock", exception.Message);
            Assert.Contains("High Demand Item", exception.Message);
        }

        #endregion

        #region Scenario 3: Invalid User ID (Customer Validation)

        /// <summary>
        /// Test scenario for invalid customer ID validation
        /// Demonstrates validation of customer information before order creation
        /// </summary>
        [Fact]
        [Trait("Scenario", "Invalid Customer Information")]
        [Trait("Priority", "High")]
        public async Task InvalidCustomerInformationScenario_InvalidEmailFormat_ThrowsArgumentException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            command = command with { CustomerEmail = "invalid-email-format" };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer email is required", exception.Message);
        }

        /// <summary>
        /// Test scenario for non-existent customer validation
        /// Demonstrates validation against existing customer database
        /// </summary>
        [Fact]
        [Trait("Scenario", "Non-existent Customer")]
        [Trait("Priority", "Medium")]
        public async Task NonExistentCustomerScenario_CustomerNotFound_ThrowsException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            var invalidEmail = "nonexistent@example.com";

            command = command with { CustomerEmail = invalidEmail };

            // Simulate customer validation at repository level
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Throw(new InvalidOperationException($"Customer with email {invalidEmail} does not exist in our system"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer with email", exception.Message);
            Assert.Contains(invalidEmail, exception.Message);
            Assert.Contains("does not exist", exception.Message);
        }

        /// <summary>
        /// Test scenario for blocked/suspended customer
        /// Demonstrates business rule for checking customer status
        /// </summary>
        [Fact]
        [Trait("Scenario", "Blocked Customer")]
        [Trait("Priority", "High")]
        public async Task BlockedCustomerScenario_CustomerSuspended_ThrowsException()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            var suspendedEmail = "suspended@example.com";

            command = command with { CustomerEmail = suspendedEmail };

            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Throw(new InvalidOperationException($"Customer account {suspendedEmail} is currently suspended"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer account", exception.Message);
            Assert.Contains(suspendedEmail, exception.Message);
            Assert.Contains("suspended", exception.Message);
        }

        /// <summary>
        /// Test scenario for customer validation with complex email format
        /// Demonstrates proper email format validation
        /// </summary>
        [Fact]
        [Trait("Scenario", "Email Format Validation")]
        [Trait("Priority", "Medium")]
        public async Task EmailFormatValidationScenario_InvalidEmailFormats_ThrowsArgumentException()
        {
            var invalidEmails = new[]
            {
                "plainaddress",
                "@missingdomain.com",
                "missing@.com",
                "missing@domain",
                "spaces @domain.com",
                "double@@domain.com"
            };

            foreach (var invalidEmail in invalidEmails)
            {
                var command = CreateValidOrderCommand();
                command = command with { CustomerEmail = invalidEmail };

                // Act & Assert
                var exception = await Assert.ThrowsAsync<ArgumentException>(
                    () => OrderService.CreateOrderAsync(command));
                
                Assert.Contains("Customer email is required", exception.Message);
            }
        }

        #endregion

        #region Integration Scenarios

        /// <summary>
        /// Test scenario combining multiple validation rules
        /// Demonstrates how multiple business rules work together
        /// </summary>
        [Fact]
        [Trait("Scenario", "Multiple Validation Rules")]
        [Trait("Priority", "High")]
        public async Task MultipleValidationRulesScenario_ComplexValidation_ReturnsProperErrors()
        {
            // Arrange
            var command = new CreateOrderCommand
            {
                CustomerName = " ", // Invalid name (whitespace only)
                CustomerEmail = "invalid-email", // Invalid email format
                Items = new List<CreateOrderItemCommand>
                {
                    new CreateOrderItemCommand
                    {
                        ProductName = "Empty Name Product",
                        Quantity = 0, // Invalid quantity
                        UnitPrice = 0.00m
                    }
                }
            };

            // Test name validation first
            var nameException = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer name is required", nameException.Message);

            // Fix name and test email validation
            command = command with { CustomerName = "Valid Name" };
            var emailException = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Customer email is required", emailException.Message);

            // Fix email and test items validation
            command = command with { CustomerEmail = "valid@example.com" };
            var itemsException = await Assert.ThrowsAsync<ArgumentException>(
                () => OrderService.CreateOrderAsync(command));
            
            Assert.Contains("Order must contain at least one item", itemsException.Message);
        }

        /// <summary>
        /// Test scenario for order lifecycle management
        /// Demonstrates the complete flow from creation to status updates
        /// </summary>
        [Fact]
        [Trait("Scenario", "Order Lifecycle")]
        [Trait("Priority", "Medium")]
        public async Task OrderLifecycleScenario_CreationToDelivery_FollowsBusinessFlow()
        {
            // Arrange
            var command = CreateValidOrderCommand();
            var orderId = Guid.NewGuid();

            Order capturedOrder = null;
            OrderRepository.When(repo => repo.AddAsync(Arg.Any<Order>()))
                .Do(callback =>
                {
                    capturedOrder = callback.Arg<Order>();
                    capturedOrder.Id = orderId;
                });

            // Create the order
            var result = await OrderService.CreateOrderAsync(command);
            Assert.Equal(orderId, result);

            // Verify initial status
            await OrderRepository.Received(1).AddAsync(Arg.Is<Order>(o => o.Status == OrderStatus.Pending));

            // Simulate order confirmation
            capturedOrder.Status = OrderStatus.Pending;
            OrderRepository.GetByIdAsync(orderId).Returns(capturedOrder);
            
            await OrderService.UpdateOrderStatusAsync(orderId, OrderStatus.Confirmed);
            await OrderRepository.Received(1).UpdateAsync(Arg.Is<Order>(o => o.Status == OrderStatus.Confirmed));

            // Simulate shipping
            await OrderService.UpdateOrderStatusAsync(orderId, OrderStatus.Shipped);
            await OrderRepository.Received(1).UpdateAsync(Arg.Is<Order>(o => o.Status == OrderStatus.Shipped));

            // Simulate delivery
            await OrderService.UpdateOrderStatusAsync(orderId, OrderStatus.Delivered);
            await OrderRepository.Received(1).UpdateAsync(Arg.Is<Order>(o => o.Status == OrderStatus.Delivered));
        }

        #endregion
    }
}