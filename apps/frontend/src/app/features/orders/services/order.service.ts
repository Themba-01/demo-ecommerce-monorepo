import { Injectable, inject, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { environment } from '~environments/environment';
import { Order } from '../types/order.types';

/**
 * Service for managing order-related operations via OrderAPI.
 */
@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient);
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

  /**
   * Fetches orders for a client from OrderAPI via Ocelot gateway.
   * @param clientId The ID of the authenticated user.
   * @returns Observable of Order array.
   */
  getClientOrders(clientId: number): Observable<Order[]> {
    this.loading.set(true);
    this.error.set(null);
    const url = `${environment.apiUrl}/api/orders/client/${clientId}`;
    return this.http.get<Order[]>(url, { headers: this.getHeaders() }).pipe(
      tap(() => this.loading.set(false)),
      catchError((error) => {
        this.error.set(error.error?.detail || 'Failed to fetch client orders');
        this.loading.set(false);
        return throwError(() => new Error(this.error()!));
      })
    );
  }
}