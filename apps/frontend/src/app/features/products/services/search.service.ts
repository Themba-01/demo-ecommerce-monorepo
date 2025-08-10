import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, signal, inject } from '@angular/core';
import { Observable, throwError, Subject } from 'rxjs';
import { catchError, map, debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';
import { Product } from '../types/product.types';
import { Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class SearchService {
  results = signal<Product[]>([]);
  totalItems = signal<number>(0);
  error = signal<string | null>(null);
  loading = signal<boolean>(false);
  private searchSubject = new Subject<{ query: string, page: number, limit: number, sort: string }>();
  private router = inject(Router);

  constructor(private http: HttpClient) {
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged((prev, curr) => prev.query === curr.query && prev.page === curr.page && prev.limit === curr.limit && prev.sort === curr.sort),
      switchMap(({ query, page, limit, sort }) => this.searchProducts(query, page, limit, sort))
    ).subscribe({
      next: (results) => {
        this.results.set(results.map(p => ({
          ...p,
          description: p.category?.description || '' // Map Category.Description to Product.description
        })));
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  search(query: string, page: number = 1, limit: number = 20, sort: string = 'name_asc') {
    if (!query.trim()) {
      this.results.set([]);
      this.totalItems.set(0);
      this.error.set('Search query cannot be empty');
      return;
    }
    this.loading.set(true);
    this.error.set(null);
    this.searchSubject.next({ query, page, limit, sort });
    this.router.navigate(['/products/search'], { queryParams: { query, sort, page } });
  }

  private searchProducts(query: string, page: number, limit: number, sort: string): Observable<Product[]> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client'
    });

    return this.http.get<Product[]>(`${environment.apiUrl}/api/products/search`, {
      headers,
      params: { query, page: page.toString(), limit: limit.toString(), sort }
    }).pipe(
      map(response => {
        console.log('Search results:', response);
        return response;
      }),
      catchError(error => {
        console.error('Error searching products:', {
          status: error.status,
          statusText: error.statusText,
          url: error.url,
          message: error.message
        });
        const errorMessage = error.error?.detail || error.message || 'Failed to search products';
        this.error.set(errorMessage);
        this.results.set([]);
        this.loading.set(false);
        return throwError(() => new Error(errorMessage));
      })
    );
  }

  fetchSearchCount(query: string): Observable<number> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Api-Gateway': 'ecommerce-client'
    });

    return this.http.get<number>(`${environment.apiUrl}/api/products/search/count`, {
      headers,
      params: { query }
    }).pipe(
      map(response => {
        console.log('Search count:', response);
        return response;
      }),
      catchError(error => {
        console.error('Error fetching search count:', {
          status: error.status,
          statusText: error.statusText,
          url: error.url,
          message: error.message
        });
        const errorMessage = error.error?.detail || error.message || 'Failed to fetch search count';
        this.error.set(errorMessage);
        this.totalItems.set(0);
        return throwError(() => new Error(errorMessage));
      })
    );
  }
}