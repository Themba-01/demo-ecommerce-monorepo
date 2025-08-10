import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, signal, ViewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { ProductCardComponent } from '~features/products/components/product-card/product-card.component';
import { CategoryService } from '~features/products/services/category.service';
import { Product } from '~features/products/types/product.types';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-category-products',
  templateUrl: './category-products.component.html',
  styleUrl: './category-products.component.scss',
  standalone: true,
  imports: [CommonModule, ProductCardComponent, MatPaginatorModule, CurrencyPipe],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class CategoryProductsComponent {
  products = signal<Product[]>([]);
  totalItems = signal<number>(0);
  categoryService: CategoryService = inject(CategoryService);
  route: ActivatedRoute = inject(ActivatedRoute);
  page = signal<number>(0); // MatPaginator uses 0-based indexing
  pageSize = signal<number>(20);
  pageSizeOptions = [10, 20, 50, 100];

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor() {
    const categoryId = Number(this.route.snapshot.paramMap.get('id'));
    if (isNaN(categoryId)) {
      console.error('Invalid category ID:', this.route.snapshot.paramMap.get('id'));
      return;
    }
    this.loadProducts(categoryId);
    this.loadProductCount(categoryId);
  }

  loadProducts(categoryId: number) {
    this.categoryService
      .fetchProductsByCategory(categoryId, this.pageSize(), this.page() + 1) // Adjust for 1-based API
      .subscribe({
        next: (products) => {
          console.log(`Fetched products for category ${categoryId}:`, products);
          this.products.set(products);
        },
        error: (error) => {
          console.error('Error fetching category products:', error);
          this.products.set([]);
        },
      });
  }

  loadProductCount(categoryId: number) {
    this.categoryService.fetchProductCountByCategory(categoryId).subscribe({
      next: (count) => {
        console.log(`Product count for category ${categoryId}:`, count);
        this.totalItems.set(count);
      },
      error: (error) => {
        console.error('Error fetching product count:', error);
        this.totalItems.set(0);
      },
    });
  }

  onPageChange(event: any) {
    this.page.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    const categoryId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadProducts(categoryId);
  }
}