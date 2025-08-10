import { Injectable, inject, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, of, throwError, forkJoin } from 'rxjs';
import { catchError, tap, switchMap, retry, map } from 'rxjs/operators';
import { environment } from '~environments/environment';
import { Cart, CartItem } from '../types/cart.types';

@Injectable({ providedIn: 'root' })
export class CartService {
  cart = signal<Cart | null>(null);
  guestCartId = signal<string | undefined>(localStorage.getItem('guestCartId') ?? undefined);
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  cartItemCount = signal<number>(0);
  private http = inject(HttpClient);

  private getHeaders(): HttpHeaders {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client'
    });
    const token = localStorage.getItem('access-token');
    return token ? headers.set('Authorization', `Bearer ${token}`) : headers;
  }

  private initializeGuestCart(): Observable<Cart> {
    this.loading.set(true);
    return this.http.post<Cart>(`${environment.apiUrl}/api/cart/guest`, {}, { headers: this.getHeaders() }).pipe(
      retry(1),
      tap(cart => {
        if (!cart.sessionId) throw new Error('Missing sessionId');
        this.guestCartId.set(cart.sessionId);
        localStorage.setItem('guestCartId', cart.sessionId);
        this.cart.set(cart);
        this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
        this.loading.set(false);
      }),
      catchError(error => {
        this.error.set(error.error?.detail || 'Failed to initialize guest cart');
        const fallbackCart: Cart = {
          id: 0,
          userId: undefined,
          createdAt: new Date().toISOString(),
          updatedAt: new Date().toISOString(),
          items: [],
          sessionId: undefined
        };
        this.cart.set(fallbackCart);
        this.loading.set(false);
        return of(fallbackCart);
      })
    );
  }

  fetchCart(): Observable<Cart> {
    const isAuthenticated = !!localStorage.getItem('access-token');
    if (!isAuthenticated && !this.guestCartId()) return this.initializeGuestCart();

    this.loading.set(true);
    this.error.set(null);
    const userId = isAuthenticated ? this.getUserIdFromToken() : undefined;
    const url = isAuthenticated
      ? `${environment.apiUrl}/api/cart?userId=${userId}`
      : `${environment.apiUrl}/api/cart/guest?sessionId=${this.guestCartId()}`;
    
    return this.http.get<Cart>(url, { headers: this.getHeaders() }).pipe(
      retry(1),
      tap(cart => {
        this.cart.set(cart);
        this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
        if (cart.sessionId) {
          if (!isAuthenticated) {
            this.guestCartId.set(cart.sessionId);
            localStorage.setItem('guestCartId', cart.sessionId);
          } else {
            localStorage.setItem('sessionId', cart.sessionId); // Store for authenticated users
          }
        }
        this.loading.set(false);
      }),
      catchError(error => {
        this.error.set(error.error?.detail || 'Failed to fetch cart');
        this.loading.set(false);
        if (!isAuthenticated && (error.status === 401 || error.status === 404)) {
          localStorage.removeItem('guestCartId');
          this.guestCartId.set(undefined);
          return this.initializeGuestCart();
        }
        return throwError(() => new Error(this.error()!));
      })
    );
  }

  addToCart(productId: number, variantId?: number, quantity: number = 1): Observable<CartItem> {
    if (productId === 0) {
      this.error.set('Invalid productId');
      return throwError(() => new Error('Invalid productId'));
    }

    this.loading.set(true);
    this.error.set(null);
    const isAuthenticated = !!localStorage.getItem('access-token');
    const userId = isAuthenticated ? this.getUserIdFromToken() : undefined;
    const item = { productId, productVariantId: variantId, quantity };
    const url = isAuthenticated
      ? `${environment.apiUrl}/api/cart/items?userId=${userId}`
      : this.guestCartId()
        ? `${environment.apiUrl}/api/cart/guest/items?sessionId=${this.guestCartId()}`
        : `${environment.apiUrl}/api/cart/guest/items`;

    return this.http.post<CartItem>(url, item, { headers: this.getHeaders() }).pipe(
      retry(1),
      tap(item => {
        this.fetchCart().subscribe(cart => {
          this.cart.set(cart);
          this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
          if (!isAuthenticated && cart.sessionId) {
            this.guestCartId.set(cart.sessionId);
            localStorage.setItem('guestCartId', cart.sessionId);
          }
        });
        this.loading.set(false);
      }),
      catchError(error => {
        this.error.set(error.error?.detail || 'Failed to add item to cart');
        this.loading.set(false);
        if (!isAuthenticated && (error.status === 401 || error.status === 400 || error.error?.detail?.includes('Invalid'))) {
          localStorage.removeItem('guestCartId');
          this.guestCartId.set(undefined);
          return this.initializeGuestCart().pipe(
            switchMap(cart => this.http.post<CartItem>(
              `${environment.apiUrl}/api/cart/guest/items?sessionId=${cart.sessionId}`,
              item,
              { headers: this.getHeaders() }
            ).pipe(
              retry(1),
              tap(newItem => this.fetchCart().subscribe(cart => {
                this.cart.set(cart);
                this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
              }))
            ))
          );
        }
        return throwError(() => new Error(this.error()!));
      })
    );
  }

  mergeGuestCart(): Observable<void> {
    if (!localStorage.getItem('access-token') || !this.guestCartId()) return of(void 0);

    this.loading.set(true);
    this.error.set(null);
    return this.fetchCart().pipe(
      switchMap(guestCart => {
        if (!guestCart?.items?.length) {
          localStorage.removeItem('guestCartId');
          this.guestCartId.set(undefined);
          return of(void 0);
        }
        const userId = this.getUserIdFromToken();
        const addRequests = guestCart.items.map(item =>
          this.http.post<CartItem>(`${environment.apiUrl}/api/cart/items?userId=${userId}`, {
            productId: item.productId,
            productVariantId: item.productVariantId,
            quantity: item.quantity,
            price: 0,
            cartId: 0,
            id: 0
          }, { headers: this.getHeaders() })
        );
        return forkJoin(addRequests).pipe(
          tap(() => {
            localStorage.removeItem('guestCartId');
            this.guestCartId.set(undefined);
            this.fetchCart().subscribe(cart => {
              this.cart.set(cart);
              this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
            });
          }),
          map(() => void 0),
          catchError(error => {
            this.error.set(error.error?.detail || 'Failed to merge guest cart');
            this.loading.set(false);
            return of(void 0);
          })
        );
      }),
      map(() => void 0),
      catchError(() => {
        this.error.set('Failed to fetch guest cart for merge');
        this.loading.set(false);
        return of(void 0);
      })
    );
  }

  updateCartItem(cartItemId: number, quantity: number): Observable<void> {
    if (quantity < 1) return this.removeCartItem(cartItemId);

    this.loading.set(true);
    this.error.set(null);
    const item = this.cart()?.items.find(i => i.id === cartItemId);
    if (!item) {
      this.error.set('Item not found');
      this.loading.set(false);
      return throwError(() => new Error('Item not found'));
    }
    const userId = this.getUserIdFromToken();
    return this.http.put<void>(`${environment.apiUrl}/api/cart/items/${cartItemId}?userId=${userId}`, { ...item, quantity }, { headers: this.getHeaders() }).pipe(
      retry(1),
      tap(() => {
        this.fetchCart().subscribe(cart => {
          this.cart.set(cart);
          this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
        });
        this.loading.set(false);
      }),
      catchError(error => {
        this.error.set(error.error?.detail || 'Failed to update item');
        this.loading.set(false);
        return throwError(() => new Error(this.error()!));
      })
    );
  }

  removeCartItem(cartItemId: number): Observable<void> {
    this.loading.set(true);
    this.error.set(null);
    const userId = this.getUserIdFromToken();
    return this.http.delete<void>(`${environment.apiUrl}/api/cart/items/${cartItemId}?userId=${userId}`, { headers: this.getHeaders() }).pipe(
      retry(1),
      tap(() => {
        this.fetchCart().subscribe(cart => {
          this.cart.set(cart);
          this.cartItemCount.set(cart.items?.reduce((sum, item) => sum + item.quantity, 0) || 0);
        });
        this.loading.set(false);
      }),
      catchError(error => {
        this.error.set(error.error?.detail || 'Failed to remove item');
        this.loading.set(false);
        return throwError(() => new Error(this.error()!));
      })
    );
  }

  private getUserIdFromToken(): number | undefined {
    const token = localStorage.getItem('access-token');
    if (!token) return undefined;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return parseInt(payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'], 10);
    } catch {
      return undefined;
    }
  }
}