using System;
using System.Linq.Expressions;
using Domain.Entities;
using MediatR;

namespace Application;

// Interface for Order repository
public interface IOrderRepository
{
    Task<Order> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<IEnumerable<Order>> FindAsync(Expression<Func<Order, bool>> predicate);
    Task AddAsync(Order entity);
    Task UpdateAsync(Order entity);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}

// DTOs for API requests and responses
public record CreateOrderRequest
{
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public List<CreateOrderItemRequest> Items { get; init; } = new();
}

public record CreateOrderItemRequest
{
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public record OrderResponse
{
    public Guid Id { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public OrderStatus Status { get; init; }
    public DateTime CreatedDate { get; init; }
    public List<OrderItemResponse> Items { get; init; } = new();
}

public record OrderItemResponse
{
    public Guid Id { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal LineTotal => Quantity * UnitPrice;
}

// Commands for CQRS pattern
public record CreateOrderCommand : IRequest<Guid>
{
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public List<CreateOrderItemCommand> Items { get; init; } = new();
}

public record CreateOrderItemCommand
{
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

// Order service interface
public interface IOrderService
{
    Task<Guid> CreateOrderAsync(CreateOrderCommand command);
    Task<OrderResponse?> GetOrderByIdAsync(Guid id);
    Task<IEnumerable<OrderResponse>> GetAllOrdersAsync();
    Task UpdateOrderStatusAsync(Guid id, OrderStatus status);
}

// Order service implementation
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Guid> CreateOrderAsync(CreateOrderCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.CustomerName))
            throw new ArgumentException("Customer name is required");
            
        if (string.IsNullOrWhiteSpace(command.CustomerEmail))
            throw new ArgumentException("Customer email is required");
            
        if (!command.Items.Any())
            throw new ArgumentException("Order must contain at least one item");

        // Calculate total amount
        var totalAmount = command.Items.Sum(item => item.Quantity * item.UnitPrice);
        
        // Create order
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = command.CustomerName,
            CustomerEmail = command.CustomerEmail,
            TotalAmount = totalAmount,
            Status = OrderStatus.Pending,
            Items = command.Items.Select(item => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        await _orderRepository.AddAsync(order);
        return order.Id;
    }

    public async Task<OrderResponse?> GetOrderByIdAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return null;

        return new OrderResponse
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerEmail = order.CustomerEmail,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedDate = order.CreatedDate,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                Id = item.Id,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
    }

    public async Task<IEnumerable<OrderResponse>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        
        return orders.Select(order => new OrderResponse
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerEmail = order.CustomerEmail,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedDate = order.CreatedDate,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                Id = item.Id,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        });
    }

    public async Task UpdateOrderStatusAsync(Guid id, OrderStatus status)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
            throw new ArgumentException($"Order with id {id} not found");

        order.Status = status;
        await _orderRepository.UpdateAsync(order);
    }
}
