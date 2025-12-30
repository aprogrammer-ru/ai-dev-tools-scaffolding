# Примеры использования Pizza Delivery API

## 1. Получение меню

### Запрос
```http
GET https://localhost:7012/menu
```

### Ответ
```json
[
  {
    "id": 1,
    "name": "Маргарита",
    "description": "Классическая пицца с томатами и моцареллой",
    "price": 599.00,
    "size": "Small"
  },
  {
    "id": 2,
    "name": "Пепперони",
    "description": "Пицца с пепперони и моцареллой",
    "price": 699.00,
    "size": "Medium"
  },
  {
    "id": 3,
    "name": "Гавайская",
    "description": "Пицца с ветчиной и ананасами",
    "price": 749.00,
    "size": "Large"
  },
  {
    "id": 4,
    "name": "Вегетарианская",
    "description": "Пицца с овощами",
    "price": 649.00,
    "size": "Medium"
  },
  {
    "id": 5,
    "name": "Четыре сыра",
    "description": "Пицца с четырьмя видами сыра",
    "price": 799.00,
    "size": "Large"
  }
]
```

## 2. Создание заказа

### Запрос
```http
POST https://localhost:7012/orders
Content-Type: application/json

{
  "pizzaId": 1,
  "address": "ул. Пушкина, д. 10, кв. 5",
  "phone": "+79001234567",
  "comment": "Пожалуйста, поскорее"
}
```

### Успешный ответ (201 Created)
```json
{
  "orderId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "status": "Created",
  "estimatedDelivery": "2025-12-29T21:30:00"
}
```

### Ошибка (400 Bad Request)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "traceId": "00-1234567890abcdef-1234567890abcdef-00",
  "errors": {
    "PizzaId": [
      "Pizza not found"
    ]
  }
}
```

## 3. Проверка статуса заказа

### Запрос
```http
GET https://localhost:7012/orders/a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

### Успешный ответ (200 OK)
```json
{
  "orderId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "status": "Created",
  "estimatedDelivery": "2025-12-29T21:30:00"
}
```

### Ошибка (404 Not Found)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "traceId": "00-1234567890abcdef-1234567890abcdef-00"
}
```

## 4. Примеры на разных языках

### JavaScript (Fetch API)
```javascript
// Получение меню
async function getMenu() {
  const response = await fetch('https://localhost:7012/menu');
  const pizzas = await response.json();
  console.log(pizzas);
}

// Создание заказа
async function createOrder() {
  const orderData = {
    pizzaId: 1,
    address: "ул. Пушкина, д. 10, кв. 5",
    phone: "+79001234567",
    comment: "Пожалуйста, поскорее"
  };
  
  const response = await fetch('https://localhost:7012/orders', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(orderData)
  });
  
  const result = await response.json();
  console.log(result);
}

// Проверка статуса заказа
async function getOrderStatus(orderId) {
  const response = await fetch(`https://localhost:7012/orders/${orderId}`);
  const order = await response.json();
  console.log(order);
}
```

### Python (requests)
```python
import requests
import json

# Получение меню
def get_menu():
    response = requests.get('https://localhost:7012/menu')
    pizzas = response.json()
    print(pizzas)

# Создание заказа
def create_order():
    order_data = {
        "pizzaId": 1,
        "address": "ул. Пушкина, д. 10, кв. 5",
        "phone": "+79001234567",
        "comment": "Пожалуйста, поскорее"
    }
    
    response = requests.post(
        'https://localhost:7012/orders',
        json=order_data,
        headers={'Content-Type': 'application/json'}
    )
    
    result = response.json()
    print(result)
    return result['orderId']

# Проверка статуса заказа
def get_order_status(order_id):
    response = requests.get(f'https://localhost:7012/orders/{order_id}')
    order = response.json()
    print(order)
```

### cURL
```bash
# Получение меню
curl -X GET "https://localhost:7012/menu"

# Создание заказа
curl -X POST "https://localhost:7012/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "pizzaId": 1,
    "address": "ул. Пушкина, д. 10, кв. 5",
    "phone": "+79001234567",
    "comment": "Пожалуйста, поскорее"
  }'

# Проверка статуса заказа
curl -X GET "https://localhost:7012/orders/a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

## 5. Тестовые данные

### Доступные пиццы
1. **Маргарита** (Small) - 599.00 руб
2. **Пепперони** (Medium) - 699.00 руб
3. **Гавайская** (Large) - 749.00 руб
4. **Вегетарианская** (Medium) - 649.00 руб
5. **Четыре сыра** (Large) - 799.00 руб

### Возможные статусы заказов
- `Created` - Заказ создан
- `Cooking` - Пицца готовится
- `Delivering` - Пицца в пути
- `Completed` - Заказ выполнен

## 6. Swagger UI

Для удобного тестирования API используйте Swagger UI по адресу:
`https://localhost:7012/swagger`

Там вы можете:
- Просмотреть все доступные endpoints
- Протестировать API прямо в браузере
- Увидеть примеры запросов и ответов
- Проверить валидацию входных данных
