export interface Order {
  id: number;
  productId: number;
  clientId: number;
  purchaseQuantity: number;
  orderedDate: string; // ISO string or Date
  productName?: string; // Enriched via ProductService
}