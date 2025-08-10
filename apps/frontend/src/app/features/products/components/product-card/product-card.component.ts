// import { Component, Input } from '@angular/core';
// import { RouterModule } from '@angular/router';
// import { NgOptimizedImage, CurrencyPipe, CommonModule } from '@angular/common';
// import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
// import { Product } from '~features/products/types/product.types';

// @Component({
//   selector: 'app-product-card',
//   templateUrl: './product-card.component.html',
//   styleUrl: './product-card.component.scss',
//   standalone: true,
//   imports: [RouterModule, NgOptimizedImage, CurrencyPipe, CommonModule],
//   schemas: [CUSTOM_ELEMENTS_SCHEMA],
// })
// export class ProductCardComponent {
//   @Input() product!: Product;
// }

import { Component, Input, Output, EventEmitter, CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { RouterModule } from '@angular/router';
import { NgOptimizedImage, CurrencyPipe, CommonModule } from '@angular/common';
import { Product } from '../../types/product.types';

@Component({
  selector: 'app-product-card',
  templateUrl: './product-card.component.html',
  styleUrls: ['./product-card.component.scss'],
  standalone: true,
  imports: [RouterModule, NgOptimizedImage, CurrencyPipe, CommonModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class ProductCardComponent {
  @Input() product!: Product;
  @Output() viewDetails = new EventEmitter<number>();

  onViewDetails() {
    this.viewDetails.emit(this.product.id);
  }
}