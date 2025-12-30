# Исправление Swagger JSON

## Проблема

В исходном Swagger JSON отсутствовали описания схем для `PizzaDto` и `OrderResponseDto`, что приводило к неполной документации API.

## Решение

### 1. Добавление конфигурации Swagger в Program.cs

```csharp
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Pizza Delivery API",
        Version = "v1",
        Description = "API для заказа пиццы и отслеживания статуса доставки"
    });
});
```

### 2. Добавление атрибутов к DTO моделям

#### PizzaDto.cs
```csharp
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
```

#### OrderResponseDto.cs
```csharp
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
```

#### OrderRequestDto.cs
```csharp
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
```

### 3. Добавление атрибутов к сущностям

#### Pizza.cs
```csharp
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
```

#### Order.cs
```csharp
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
```

## Результат

После внесения изменений Swagger JSON будет содержать полные описания всех схем:

- `PizzaDto` - для представления пиццы в API
- `OrderRequestDto` - для создания заказа
- `OrderResponseDto` - для ответа о заказе
- `Pizza` - сущность пиццы
- `Order` - сущность заказа

## Преимущества изменений

1. **Полная документация**: Все схемы теперь описаны в Swagger JSON
2. **Типизация**: Использование атрибутов обеспечивает правильную типизацию
3. **Описание полей**: Добавлены XML комментарии для лучшего понимания назначения полей
4. **Соответствие стандартам**: Использование JsonPropertyName обеспечивает соответствие JSON соглашениям
5. **Валидация**: Атрибуты Required обеспечивают валидацию данных

## Тестирование

Для проверки изменений:
1. Запустите приложение: `dotnet run`
2. Перейдите по адресу: `https://localhost:7012/swagger`
3. Проверьте, что все схемы теперь отображаются в документации
4. Проверьте Swagger JSON по адресу: `https://localhost:7012/swagger/v1/swagger.json`
