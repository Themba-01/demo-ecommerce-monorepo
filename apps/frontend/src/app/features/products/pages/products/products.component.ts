import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatDialog } from '@angular/material/dialog';
import { CategoryService } from '../../services/category.service';
import { ProductCardComponent } from '../../components/product-card/product-card.component';
import { ProductDetailsComponent } from '../product-details/product-details.component';
import { trigger, transition, style, animate } from '@angular/animations';
import { CurrencyPipe } from '@angular/common';
import { Product } from '~features/products/types/product.types';
import { Category } from '~features/products/types/category.types';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, RouterModule, MatPaginatorModule, ProductCardComponent, CurrencyPipe ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.scss'],
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('300ms ease-in', style({ opacity: 1 })),
      ]),
    ]),
  ],
})
export class ProductsComponent {
  categoryService = inject(CategoryService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  dialog = inject(MatDialog);
  categories = this.categoryService.categories;
  products = signal<Product[]>([]);
  totalItems = signal<number>(0);
  selectedCategory = signal<Category | null>(null);
  page = signal<number>(0);
  pageSize = signal<number>(20);
  pageSizeOptions = [10, 20, 50, 100];

  constructor() {
    this.categoryService.fetchCategories();
    this.route.queryParams.subscribe(params => {
      const categoryId = Number(params['category']) || null;
      if (this.categories().length && !this.selectedCategory()) {
        this.loadCategory(categoryId || this.categories()[0]?.id);
      }
    });
  }

  loadCategory(categoryId: number) {
    if (!categoryId) return;
    this.categoryService
      .fetchProductsByCategory(categoryId, this.pageSize(), this.page() + 1)
      .subscribe({
        next: products => this.products.set(products),
        error: () => this.products.set([]),
      });
    this.categoryService.fetchProductCountByCategory(categoryId).subscribe({
      next: count => this.totalItems.set(count),
      error: () => this.totalItems.set(0),
    });
    this.selectedCategory.set(this.categories().find(c => c.id === categoryId) || null);
    this.router.navigate([], { queryParams: { category: categoryId, page: this.page() + 1 } });
  }

  onPageChange(event: any) {
    this.page.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    if (this.selectedCategory()) this.loadCategory(this.selectedCategory()!.id);
  }

  openProductDetails(productId: number) {
    this.dialog.open(ProductDetailsComponent, {
      data: { id: productId },
      width: '80%',
      maxWidth: '800px',
    });
  }
}