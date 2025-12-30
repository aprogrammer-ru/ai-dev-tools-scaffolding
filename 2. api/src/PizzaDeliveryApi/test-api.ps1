# Тестовый скрипт для проверки API

Write-Host "Тестирование Pizza Delivery API" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green

# Функция для отправки GET запроса
function Test-GetRequest {
    param(
        [string]$Url,
        [string]$Description
    )
    
    Write-Host "`nТест: $Description" -ForegroundColor Yellow
    Write-Host "URL: $Url" -ForegroundColor Yellow
    
    try {
        $response = Invoke-RestMethod -Uri $Url -Method Get -UseBasicParsing
        Write-Host "Статус: Успешно" -ForegroundColor Green
        Write-Host "Ответ: $($response | ConvertTo-Json -Depth 5)" -ForegroundColor Cyan
        return $true
    }
    catch {
        Write-Host "Статус: Ошибка" -ForegroundColor Red
        Write-Host "Ошибка: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Функция для отправки POST запроса
function Test-PostRequest {
    param(
        [string]$Url,
        [string]$Body,
        [string]$Description
    )
    
    Write-Host "`nТест: $Description" -ForegroundColor Yellow
    Write-Host "URL: $Url" -ForegroundColor Yellow
    Write-Host "Тело запроса: $Body" -ForegroundColor Yellow
    
    try {
        $response = Invoke-RestMethod -Uri $Url -Method Post -Body $Body -ContentType "application/json" -UseBasicParsing
        Write-Host "Статус: Успешно" -ForegroundColor Green
        Write-Host "Ответ: $($response | ConvertTo-Json -Depth 5)" -ForegroundColor Cyan
        return $true
    }
    catch {
        Write-Host "Статус: Ошибка" -ForegroundColor Red
        Write-Host "Ошибка: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Основной тест
$baseUrl = "https://localhost:7012"

Write-Host "Базовый URL: $baseUrl" -ForegroundColor Cyan

# Тест 1: Получение меню
Test-GetRequest -Url "$baseUrl/menu" -Description "Получение списка пицц"

# Тест 2: Создание заказа
$orderBody = @{
    pizzaId = 1
    address = "ул. Пушкина, д. 10, кв. 5"
    phone = "+79001234567"
    comment = "Пожалуйста, поскорее"
} | ConvertTo-Json

Test-PostRequest -Url "$baseUrl/orders" -Body $orderBody -Description "Создание заказа"

# Тест 3: Проверка статуса заказа (если заказ был создан)
# Для этого нужно будет использовать реальный OrderId из предыдущего ответа
# Пока пропустим этот тест

Write-Host "`nТестирование завершено!" -ForegroundColor Green
