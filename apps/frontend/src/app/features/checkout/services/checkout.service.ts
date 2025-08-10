import { Injectable, inject, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, throwError, forkJoin, of } from 'rxjs';
import { catchError, tap, map, switchMap } from 'rxjs/operators';
import { environment } from '~environments/environment';
import { Order, Address, PaymentDetails, CartItem } from '../types/checkout.types';
import { CartService } from '~features/cart/services/cart.service';
import { ProductService } from '~features/products/services/product.service';
import { Product, ProductVariant } from '~features/products/types/product.types';

@Injectable({ providedIn: 'root' })
export class CheckoutService {
  private http = inject(HttpClient);
  private cartService = inject(CartService);
  private productService = inject(ProductService);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);

  private getHeaders(): HttpHeaders {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client',
    });
    const token = localStorage.getItem('access-token');
    return token ? headers.set('Authorization', `Bearer ${token}`) : headers;
  }

  createOrder(orderData: {
    email: string;
    shippingAddress: Address;
    paymentDetails: PaymentDetails;
  }): Observable<Order> {
    this.loading.set(true);
    this.error.set(null);
    const isAuthenticated = !!localStorage.getItem('access-token');
    const url = isAuthenticated
      ? `${environment.apiUrl}/api/checkout`
      : `${environment.apiUrl}/api/checkout/guest?sessionId=${this.cartService.guestCartId()}`;

    return this.http
      .post<Order>(url, orderData, { headers: this.getHeaders() })
      .pipe(
        switchMap((order) =>
          this.enrichOrderWithProductDetails(order).pipe(
            map((enrichedOrder) => {
              this.cartService.fetchCart().subscribe(); // Refresh cart (should be empty)
              this.loading.set(false);
              return enrichedOrder;
            })
          )
        ),
        catchError((error) => {
          this.error.set(error.error?.detail || 'Failed to create order. Please try again.');
          this.loading.set(false);
          return throwError(() => new Error(this.error()!));
        })
      );
  }

  getOrder(orderId: number): Observable<Order> {
    this.loading.set(true);
    this.error.set(null);
    const url = `${environment.apiUrl}/api/checkout/${orderId}`;
    return this.http.get<Order>(url, { headers: this.getHeaders() }).pipe(
      switchMap((order) => this.enrichOrderWithProductDetails(order)),
      tap(() => this.loading.set(false)),
      catchError((error) => {
        this.error.set(error.error?.detail || 'Failed to fetch order details');
        this.loading.set(false);
        return throwError(() => new Error(this.error()!));
      })
    );
  }

  private enrichOrderWithProductDetails(order: Order): Observable<Order> {
    if (!order.items || order.items.length === 0) {
      return of(order);
    }

    const productRequests = order.items.map((item) =>
      this.productService.fetchProduct(item.productId).pipe(
        map((product) => ({
          ...item,
          productName: product?.name || `Product ID: ${item.productId}`,
          variantName: item.productVariantId && product?.variants
            ? product.variants.find((v: ProductVariant) => v.id === item.productVariantId)?.size || `Variant ${item.productVariantId}`
            : 'N/A',
        })),
        catchError(() => of({
          ...item,
          productName: `Product ID: ${item.productId}`,
          variantName: item.productVariantId ? `Variant ${item.productVariantId}` : 'N/A',
        }))
      )
    );

    return forkJoin(productRequests).pipe(
      map((enrichedItems) => ({
        ...order,
        items: enrichedItems,
      })),
      catchError(() => of(order)) // Fallback to original order
    );
  }
}