// apps/frontend/src/app/features/orders/pages/order-history/order-history.component.ts
import { Component, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { OrderService } from '~features/orders/services/order.service';
import { ProductService } from '~features/products/services/product.service';
import { AuthenticationService } from '~features/authentication/services/authentication.service';
import { Order } from '~features/orders/types/order.types';
import { Product } from '~features/products/types/product.types';
import { catchError, forkJoin, map, Observable, of } from 'rxjs';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-order-history',
  templateUrl: './order-history.component.html',
  styleUrls: ['./order-history.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, CurrencyPipe, DatePipe],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class OrderHistoryComponent {
  private orderService = inject(OrderService);
  private productService = inject(ProductService);
  private authService = inject(AuthenticationService);
  orders = signal<Order[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit() {
    const authState = this.authService.authState();
    console.log('Auth state:', authState); // Debug log
    if (!authState.isLoggedIn) {
      this.error.set('Please log in to view your order history');
      return;
    }
    if (!authState.userId) {
      this.error.set('User ID not found. Please re-authenticate.');
      return;
    }
    this.fetchOrders(authState.userId);
  }

  private fetchOrders(clientId: number) {
    console.log('Fetching orders for clientId:', clientId); // Debug log
    this.loading.set(true);
    this.error.set(null);
    this.orderService.getClientOrders(clientId).subscribe({
      next: (orders) => {
        console.log('Orders received:', orders); // Debug log
        if (!orders || orders.length === 0) {
          this.orders.set([]);
          this.error.set('No orders found for this user');
          this.loading.set(false);
          return;
        }
        this.enrichOrders(orders).subscribe({
          next: (enrichedOrders) => {
            console.log('Enriched orders:', enrichedOrders); // Debug log
            this.orders.set(enrichedOrders);
            this.loading.set(false);
          },
          error: (err) => {
            console.error('Enrich orders error:', err); // Debug log
            this.error.set('Failed to enrich order details');
            this.orders.set(orders);
            this.loading.set(false);
          }
        });
      },
      error: (err) => {
        console.error('Fetch orders error:', err); // Debug log
        const message = err.status === 404 ? 'No orders found for this user' : (err.error?.message || err.message || 'Failed to fetch orders');
        this.error.set(message);
        this.loading.set(false);
      },
    });
  }

  private enrichOrders(orders: Order[]): Observable<Order[]> {
    const orderRequests = orders.map((order) =>
      this.productService.fetchProduct(order.productId).pipe(
        map((product: Product | null) => ({
          ...order,
          productName: product?.name || `Product ID: ${order.productId}`,
        })),
        catchError(() =>
          of({
            ...order,
            productName: `Product ID: ${order.productId}`,
          })
        )
      )
    );
    return forkJoin(orderRequests).pipe(catchError(() => of(orders)));
  }
}