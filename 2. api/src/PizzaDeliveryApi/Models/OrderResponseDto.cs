using System.Text.Json.Serialization;

namespace PizzaDeliveryApi.Models;

/// <summary>
/// Модель ответа о заказе
/// </summary>
public record OrderResponseDto(
    [property: JsonPropertyName("orderId")] string OrderId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("estimatedDelivery")] DateTime EstimatedDelivery
);
