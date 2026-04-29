import Database from 'better-sqlite3';
import { fileURLToPath } from 'url';
import { dirname, join } from 'path';

const __filename = fileURLToPath(import.meta.url);
const __dirname = dirname(__filename);
const projectRoot = join(__dirname, '../..');

const db = Database(join(projectRoot, 'restaurant.db'));

// Создаем таблицу dishes если ещё не существует
db.exec(`
  CREATE TABLE IF NOT EXISTS dishes (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    description TEXT NOT NULL,
    price REAL NOT NULL,
    category TEXT NOT NULL,
    image TEXT,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME DEFAULT CURRENT_TIMESTAMP
  )
`);

// Вставляем тестовые данные
const testData = [
  {
    id: '1',
    name: 'Борщ',
    description: 'Традиционный русский борщ со свеклой, говядиной и сметаной',
    price: 299,
    category: 'Супы',
    image: null
  },
  {
    id: '2',
    name: 'Щи',
    description: 'Сытные щи из свежей капусты с говядиной',
    price: 249,
    category: 'Супы',
    image: null
  },
  {
    id: '3',
    name: 'Суп-лапша',
    description: 'Нежный сливочный суп с домашней лапшой и курицей',
    price: 279,
    category: 'Супы',
    image: null
  },
  {
    id: '4',
    name: 'Бургер "Чикен Классик"',
    description: 'Сочная курочка в панировке, салат, томаты в бургерной булке',
    price: 349,
    category: 'Бургеры',
    image: null
  },
  {
    id: '5',
    name: 'Бургер "ББКуин"',
    description: 'Картофельное филе с соусом BBQ, сыром чеддер и салатом',
    price: 399,
    category: 'Бургеры',
    image: null
  },
  {
    id: '6',
    name: 'Бургер "Чиз-Фьюжн"',
    description: 'Сочная курочка с плавленым сыром, огурцом и соусом',
    price: 379,
    category: 'Бургеры',
    image: null
  },
  {
    id: '7',
    name: 'Домашняя пицца "Мясная"',
    description: 'Пицца с куриным филе, сыром моцарелла, беконом, ананасом, помидорами и соусом барбекю',
    price: 499,
    category: 'Пицца',
    image: null
  },
  {
    id: '8',
    name: 'Пицца "Пепперони"',
    description: 'Классическая пицца с пепперони, моцареллой и томатным соусом',
    price: 449,
    category: 'Пицца',
    image: null
  },
  {
    id: '9',
    name: 'Пицца "Гавайская"',
    description: 'Сочетание курицы, ананасов, моцареллы и томатного соуса',
    price: 469,
    category: 'Пицца',
    image: null
  },
  {
    id: '10',
    name: 'Кремовая паста с креветками',
    description: 'Нежная кремовая паста с сытными морепродуктами',
    price: 459,
    category: 'Горячее',
    image: null
  },
  {
    id: '11',
    name: 'Том Ям',
    description: 'Таиландский суп с креветками, курицей и грибами',
    price: 399,
    category: 'Супы',
    image: null
  },
  {
    id: '12',
    name: 'Гарнир "Фри"',
    description: 'Классические соленые картофельные чипсы',
    price: 159,
    category: 'Гарниры',
    image: null
  },
  {
    id: '13',
    name: 'Гарнир "Салат"',
    description: 'Овощной салат с греческими оливками, грецкими орехами, сыром моцарелла',
    price: 219,
    category: 'Гарниры',
    image: null
  },
  {
    id: '14',
    name: 'Гарнир "Пюре"',
    description: 'Нежное картофельное пюре со сливочным маслом и молоком',
    price: 199,
    category: 'Гарниры',
    image: null
  }
];

// Вставляем тестовые данные только если таблица пуста
const countResult = db.prepare('SELECT COUNT(*) as count FROM dishes').get() as { count: number } | undefined;

if (!countResult || countResult.count === 0) {
  testData.forEach(dish => {
    db.prepare('INSERT INTO dishes (id, name, description, price, category, image, created_at, updated_at) VALUES (?, ?, ?, ?, ?, ?, ?, ?)').run(
      dish.id,
      dish.name,
      dish.description,
      dish.price,
      dish.category,
      dish.image,
      new Date().toISOString(),
      new Date().toISOString()
    );
  });
}

export default db;
