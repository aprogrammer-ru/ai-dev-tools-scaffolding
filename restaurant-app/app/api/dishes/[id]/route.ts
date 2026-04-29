import { NextRequest, NextResponse } from 'next/server';
import db from '@/lib/db';

interface Params {
  params: Promise<{ id: string }>;
}

// GET /api/dishes/[id] - Получить блюдо по ID
export async function GET(
  request: NextRequest,
  { params }: Params
) {
  try {
    const paramsData = await params;
    const dishId = paramsData.id;

    if (!dishId) {
      return NextResponse.json(
        { error: 'ID блюда не предоставлено' },
        { status: 400 }
      );
    }

    const dish = db.prepare('SELECT * FROM dishes WHERE id = ?').get(dishId);

    if (!dish) {
      return NextResponse.json(
        { error: 'Блюдо не найдено' },
        { status: 404 }
      );
    }

    return NextResponse.json(dish);
  } catch (error) {
    console.error('Error fetching dish:', error);
    return NextResponse.json(
      { error: 'Ошибка при получении блюда' },
      { status: 500 }
    );
  }
}

// PUT /api/dishes/[id] - Обновить блюдо
export async function PUT(
  request: NextRequest,
  { params }: Params
) {
  try {
    const body = await request.json();
    const { name, description, price, category, image } = body;

    if (!name || !description || !price || !category) {
      return NextResponse.json(
        { error: 'Не все поля обязательны' },
        { status: 400 }
      );
    }

    const paramsData = await params;
    const dishId = paramsData.id;

    if (!dishId) {
      return NextResponse.json(
        { error: 'ID блюда не предоставлено' },
        { status: 400 }
      );
    }

    const existingDish = db.prepare('SELECT * FROM dishes WHERE id = ?').get(dishId);

    if (!existingDish) {
      return NextResponse.json(
        { error: 'Блюдо не найдено' },
        { status: 404 }
      );
    }

    const result = db.prepare(`
      UPDATE dishes 
      SET name = ?, description = ?, price = ?, category = ?, image = ?, updated_at = CURRENT_TIMESTAMP
      WHERE id = ?
    `).run(name, description, price, category, image || null, dishId);

    if (result.changes === 0) {
      return NextResponse.json(
        { error: 'Блюдо не было обновлено' },
        { status: 404 }
      );
    }

    const updatedDish = db.prepare('SELECT * FROM dishes WHERE id = ?').get(dishId);

    return NextResponse.json(updatedDish);
  } catch (error) {
    console.error('Error updating dish:', error);
    return NextResponse.json(
      { error: 'Ошибка при обновлении блюда' },
      { status: 500 }
    );
  }
}

// DELETE /api/dishes/[id] - Удалить блюдо
export async function DELETE(
  request: NextRequest,
  { params }: Params
) {
  try {
    const paramsData = await params;
    const dishId = paramsData.id;

    if (!dishId) {
      return NextResponse.json(
        { error: 'ID блюда не предоставлено' },
        { status: 400 }
      );
    }

    const existingDish = db.prepare('SELECT * FROM dishes WHERE id = ?').get(dishId);

    if (!existingDish) {
      return NextResponse.json(
        { error: 'Блюдо не найдено' },
        { status: 404 }
      );
    }

    const result = db.prepare('DELETE FROM dishes WHERE id = ?').run(dishId);

    if (result.changes === 0) {
      return NextResponse.json(
        { error: 'Блюдо не было удалено' },
        { status: 500 }
      );
    }

    return NextResponse.json({ message: 'Блюдо успешно удалено' });
  } catch (error) {
    console.error('Error deleting dish:', error);
    return NextResponse.json(
      { error: 'Ошибка при удалении блюда' },
      { status: 500 }
    );
  }
}