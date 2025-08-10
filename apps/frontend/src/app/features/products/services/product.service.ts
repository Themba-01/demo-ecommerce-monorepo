import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';
import { Product } from '../types/product.types';

@Injectable({ providedIn: 'root' })
export class ProductService {
  products = signal<Product[]>([]);
  error = signal<string | null>(null);
  loading = signal<boolean>(false);

  constructor(private http: HttpClient) {}

  fetchFeaturedProducts() {
    this.loading.set(true);
    this.error.set(null);

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client',
    });
  
    this.http
      .get<Product[]>(`${environment.apiUrl}/api/products?featured=true&limit=20`, { headers })
      .pipe(
        map(response => response.map(p => ({
          ...p,
          description: p.category?.description || '' // Map Category.description to Product.description
        }))),
        map(response => {
          console.log('Featured products response:', response);
          return response;
        }),
        catchError(error => {
          console.error('Error fetching featured products:', {
            status: error.status,
            statusText: error.statusText,
            url: error.url,
            message: error.message,
          });
          const errorMessage = error.error?.detail || error.message || 'Failed to fetch featured products';
          this.error.set(errorMessage);
          this.products.set([]);
          this.loading.set(false);
          return throwError(() => new Error(errorMessage));
        })
      )
      .subscribe({
        next: products => {
          console.log('Setting featured products:', products);
          this.products.set(products);
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
        },
      });
  }

  fetchProduct(id: number): Observable<Product> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client',
    });

    return this.http
      .get<Product>(`${environment.apiUrl}/api/products/${id}`, { headers })
      .pipe(
        map(response => ({
          ...response,
          description: response.category?.description || '' // Map Category.description to Product.description
        })),
        map(response => {
          console.log(`Product ${id} response:`, response);
          return response;
        }),
        catchError(error => {
          console.error(`Error fetching product ${id}:`, {
            status: error.status,
            statusText: error.statusText,
            url: error.url,
            message: error.message,
          });
          const errorMessage = error.error?.detail || error.message || `Failed to fetch product ${id}`;
          return throwError(() => new Error(errorMessage));
        })
      );
  }
}