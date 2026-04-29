export interface Dish {
  id: string;
  name: string;
  description: string;
  price: number;
  category: string;
  image?: string;
  createdAt: Date;
  updatedAt: Date;
}

export type NewDish = Omit<Dish, 'id' | 'createdAt' | 'updatedAt'>;