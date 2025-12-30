using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PizzaDeliveryApi.Entities;

/// <summary>
/// Сущность пиццы
/// </summary>
public class Pizza
{
    /// <summary>
    /// Идентификатор пиццы
    /// </summary>
    [Key]
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    /// <summary>
    /// Название пиццы
    /// </summary>
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; set; }
    
    /// <summary>
    /// Описание пиццы
    /// </summary>
    [Required]
    [JsonPropertyName("description")]
    public required string Description { get; set; }
    
    /// <summary>
    /// Цена пиццы
    /// </summary>
    [Required]
    [JsonPropertyName("price")]
    public required decimal Price { get; set; }
    
    /// <summary>
    /// Размер пиццы
    /// </summary>
    [Required]
    [JsonPropertyName("size")]
    public required string Size { get; set; }
}
