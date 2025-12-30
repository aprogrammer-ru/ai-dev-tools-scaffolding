using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PizzaDeliveryApi.Entities;

/// <summary>
/// Сущность заказа
/// </summary>
public class Order
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    [Key]
    [JsonPropertyName("orderId")]
    public required string OrderId { get; set; }
    
    /// <summary>
    /// Статус заказа
    /// </summary>
    [Required]
    [JsonPropertyName("status")]
    public required string Status { get; set; }
    
    /// <summary>
    /// Предполагаемое время доставки
    /// </summary>
    [Required]
    [JsonPropertyName("estimatedDelivery")]
    public required DateTime EstimatedDelivery { get; set; }
    
    /// <summary>
    /// Идентификатор пиццы
    /// </summary>
    [Required]
    [JsonPropertyName("pizzaId")]
    public required int PizzaId { get; set; }
    
    /// <summary>
    /// Адрес доставки
    /// </summary>
    [Required]
    [JsonPropertyName("address")]
    public required string Address { get; set; }
    
    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    [Required]
    [JsonPropertyName("phone")]
    public required string Phone { get; set; }
    
    /// <summary>
    /// Комментарий к заказу
    /// </summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; set; }
}
