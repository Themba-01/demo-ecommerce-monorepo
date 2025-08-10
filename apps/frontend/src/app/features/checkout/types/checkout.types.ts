export interface Address {
  id?: number;
  street: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
}

export interface PaymentDetails {
  stripeToken: string;
}

export interface CartItem {
  id: number;
  productId: number;
  productVariantId?: number;
  quantity: number;
  price: number;
  productName?: string; // Enriched from ProductService
  variantName?: string; // Enriched from ProductService
  
}

export interface Order {
  id: number;
  userId?: number;
  sessionId?: string;
  email: string;
  subtotal: number;
  tax: number;
  shippingCost: number;
  total: number;
  status: string;
  paymentStatus: string;
  createdAt: string;
  shippingAddress: Address;
  items: CartItem[];
}