using System.Text.Json.Serialization;

namespace PizzaDeliveryApi.Models;

/// <summary>
/// Модель пиццы для API
/// </summary>
public record PizzaDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("size")] string Size
);
