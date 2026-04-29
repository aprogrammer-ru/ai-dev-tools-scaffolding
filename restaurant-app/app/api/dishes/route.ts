import { NextRequest, NextResponse } from 'next/server';
import db from '@/lib/db';

// GET /api/dishes - Получить список всех блюд
export async function GET() {
  try {
    const dishes = db.prepare('SELECT * FROM dishes').all();
    return NextResponse.json(dishes);
  } catch (error) {
    console.error('Error fetching dishes:', error);
    return NextResponse.json(
      { error: 'Ошибка при получении списка блюд' },
      { status: 500 }
    );
  }
}

// POST /api/dishes - Создать новое блюдо
export async function POST(request: NextRequest) {
  try {
    const body = await request.json();
    const { name, description, price, category, image } = body;

    if (!name || !description || !price || !category) {
      return NextResponse.json(
        { error: 'Не все поля обязательны' },
        { status: 400 }
      );
    }

    // Генерируем UUID для ID
    const id = crypto.randomUUID();

    const dish = db.prepare(`
      INSERT INTO dishes (id, name, description, price, category, image)
      VALUES (?, ?, ?, ?, ?, ?)
    `).run(id, name, description, price, category, image || null);

    const createdDish = db.prepare('SELECT * FROM dishes WHERE id = ?').get(id);

    return NextResponse.json(createdDish, { status: 201 });
  } catch (error) {
    console.error('Error creating dish:', error);
    return NextResponse.json(
      { error: 'Ошибка при создании блюда' },
      { status: 500 }
    );
  }
}