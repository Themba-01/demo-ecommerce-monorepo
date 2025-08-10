import { Category } from "./category.types";

export interface Product {
  id: number;
  name: string;
  quantity: number;
  price: number;
  description?: string;
  image?: string;
  isFeatured: boolean;
  categoryId: number;
  category?: Category; // Added
  variants: ProductVariant[];
  images: ProductImage[];
  attributes: ProductAttribute[];
}

export interface ProductVariant {
  id: number;
  productId: number;
  size: string;
  color?: string;
  stockQuantity: number;
  price?: number;
}

export interface ProductImage {
  id: number;
  productId: number;
  imageUrl: string;
  isPrimary: boolean;
}

export interface ProductAttribute {
  id: number;
  productId: number;
  key: string;
  value: string;
}