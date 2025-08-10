import { Component, inject, signal, ViewChild } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { FormsModule } from '@angular/forms';
import { ProductCardComponent } from '../../components/product-card/product-card.component';
import { SearchService } from '../../services/search.service';
import { Product } from '../../types/product.types';
import { CurrencyPipe } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-search-results',
  templateUrl: './search-results.component.html',
  styleUrl: './search-results.component.scss',
  standalone: true,
  imports: [CommonModule, ProductCardComponent, MatPaginatorModule, FormsModule, CurrencyPipe],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class SearchResultsComponent {
  searchService: SearchService = inject(SearchService);
  route: ActivatedRoute = inject(ActivatedRoute);
  router: Router = inject(Router);
  query = signal<string>('');
  sort = signal<string>('name_asc');
  page = signal<number>(0);
  pageSize = signal<number>(20);
  pageSizeOptions = [10, 20, 50, 100];
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor() {
    this.route.queryParams.subscribe(params => {
      const query = params['query'] || '';
      const sort = params['sort'] || 'name_asc';
      const page = Number(params['page']) || 1;
      this.query.set(query);
      this.sort.set(sort);
      this.page.set(page - 1); // MatPaginator uses 0-based indexing
      if (query) {
        this.searchService.search(query, page, this.pageSize(), sort);
        this.searchService.fetchSearchCount(query).subscribe({
          next: count => this.searchService.totalItems.set(count),
          error: () => this.searchService.totalItems.set(0)
        });
      }
    });
  }

  onSortChange(event: Event) {
    const sort = (event.target as HTMLSelectElement).value;
    this.sort.set(sort);
    this.page.set(0);
    this.updateSearch();
  }

  onPageChange(event: any) {
    this.page.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.updateSearch();
  }

  private updateSearch() {
    if (this.query()) {
      this.searchService.search(this.query(), this.page() + 1, this.pageSize(), this.sort());
      this.router.navigate([], {
        relativeTo: this.route,
        queryParams: { query: this.query(), sort: this.sort(), page: this.page() + 1 },
        queryParamsHandling: 'merge'
      });
    }
  }
}