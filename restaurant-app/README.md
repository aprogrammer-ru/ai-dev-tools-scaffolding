# REST API Ресторанное приложение

Стек технологий:
- Next.js 16
- TypeScript
- SQLite (через better-sqlite3)

## Установка

```bash
npm install
```

## Запуск

```bash
npm run dev
```

API эндпоинты:

- `GET /api/dishes` - Получить список всех блюд
- `POST /api/dishes` - Создать новое блюдо
- `GET /api/dishes/[id]` - Получить блюдо по ID
- `PUT /api/dishes/[id]` - Обновить блюдо
- `DELETE /api/dishes/[id]` - Удалить блюдо

## Модель данных

Блюдо (Dish):
- id (string) - UUID
- name (string) - Название блюда
- description (string) - Описание блюда
- price (number) - Цена
- category (string) - Категория
- image (string) - URL изображения (опционально)
- createdAt (Date)
- updatedAt (Date)