import { Product } from '~features/products/types/product.types';

export interface Cart {
  id: number;
  userId?: number;
  sessionId?: string; 
  createdAt: string;
  updatedAt: string;
  items: CartItem[];
}

export interface CartItem {
  id: number;
  cartId: number;
  productId: number;
  productVariantId?: number;
  quantity: number;
  price: number;
  product?: Product;
}