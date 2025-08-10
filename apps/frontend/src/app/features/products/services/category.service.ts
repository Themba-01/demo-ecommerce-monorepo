import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';
import { Category } from '../types/category.types';
import { Product } from '../types/product.types';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  categories = signal<Category[]>([]);
  error = signal<string | null>(null);
  loading = signal<boolean>(false);

  constructor(private http: HttpClient) {}

  fetchCategories() {
    this.loading.set(true);
    this.error.set(null);

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client',
    });

    this.http
      .get<Category[]>(`${environment.apiUrl}/api/categories`, { headers })
      .pipe(
        map(response => {
          console.log('Categories response:', response);
          return response;
        }),
        catchError(error => {
          console.error('Error fetching categories:', {
            status: error.status,
            statusText: error.statusText,
            url: error.url,
            message: error.message,
          });
          const errorMessage = error.error?.detail || error.message || 'Failed to fetch categories';
          this.error.set(errorMessage);
          this.categories.set([]);
          this.loading.set(false);
          return throwError(() => new Error(errorMessage));
        })
      )
      .subscribe({
        next: categories => {
          console.log('Setting categories:', categories);
          this.categories.set(categories);
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
        },
      });
  }

  fetchProductsByCategory(categoryId: number, limit: number = 20, page: number = 1): Observable<Product[]> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client',
    });

    return this.http
      .get<Product[]>(`${environment.apiUrl}/api/categories/${categoryId}/products?limit=${limit}&page=${page}`, { headers })
      .pipe(
        map(response => response.map(p => ({
          ...p,
          description: p.category?.description || '' // Map Category.description to Product.description
        }))),
        map(response => {
          console.log(`Products for category ${categoryId} response:`, response);
          return response;
        }),
        catchError(error => {
          console.error(`Error fetching products for category ${categoryId}:`, {
            status: error.status,
            statusText: error.statusText,
            url: error.url,
            message: error.message,
          });
          const errorMessage = error.error?.detail || error.message || `Failed to fetch products for category ${categoryId}`;
          return throwError(() => new Error(errorMessage));
        })
      );
  }

  fetchProductCountByCategory(categoryId: number): Observable<number> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client',
    });

    return this.http
      .get<number>(`${environment.apiUrl}/api/categories/${categoryId}/product-count`, { headers })
      .pipe(
        map(response => {
          console.log(`Product count for category ${categoryId}:`, response);
          return response;
        }),
        catchError(error => {
          console.error(`Error fetching product count for category ${categoryId}:`, {
            status: error.status,
            statusText: error.statusText,
            url: error.url,
            message: error.message,
          });
          const errorMessage = error.error?.detail || error.message || `Failed to fetch product count for category ${categoryId}`;
          return throwError(() => new Error(errorMessage));
        })
      );
  }
}