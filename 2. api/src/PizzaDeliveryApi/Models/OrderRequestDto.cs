using System.Text.Json.Serialization;

namespace PizzaDeliveryApi.Models;

/// <summary>
/// Модель запроса на создание заказа
/// </summary>
public record OrderRequestDto(
    [property: JsonPropertyName("pizzaId")] int PizzaId,
    [property: JsonPropertyName("address")] string Address,
    [property: JsonPropertyName("phone")] string Phone,
    [property: JsonPropertyName("comment")] string? Comment = null
);
