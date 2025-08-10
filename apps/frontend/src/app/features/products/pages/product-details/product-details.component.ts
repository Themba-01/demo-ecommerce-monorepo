// import { Component, inject, signal } from '@angular/core';
// import { ActivatedRoute } from '@angular/router';
// import { NgOptimizedImage, CurrencyPipe, CommonModule } from '@angular/common';
// import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
// import { FormsModule } from '@angular/forms'; 
// import { ProductService } from '~features/products/services/product.service';
// import { Product, ProductVariant } from '~features/products/types/product.types';
// import { CartService } from '~features/cart/services/cart.service';

// @Component({
//   selector: 'app-product-details',
//   templateUrl: './product-details.component.html',
//   styleUrl: './product-details.component.scss',
//   standalone: true,
//   imports: [NgOptimizedImage, CurrencyPipe, CommonModule],
//   schemas: [CUSTOM_ELEMENTS_SCHEMA],
// })

// export class ProductDetailsComponent {
//   product = signal<Product | null>(null);
//   selectedVariant = signal<ProductVariant | null>(null);
//   selectedImage = signal<string | null>(null);
//   quantity = signal<number>(1);
//   productService: ProductService = inject(ProductService);
//   cartService = inject(CartService); 
//   route: ActivatedRoute = inject(ActivatedRoute);

//   constructor() {
//     const id = Number(this.route.snapshot.paramMap.get('id'));
//     if (isNaN(id)) {
//       console.error('Invalid product ID:', this.route.snapshot.paramMap.get('id'));
//       this.product.set(null);
//       return;
//     }
//     this.productService.fetchProduct(id).subscribe({
//       next: (product) => {
//         console.log('Fetched product:', product);
//         this.product.set(product);
//         if (product.variants && product.variants.length > 0) {
//           this.selectedVariant.set(product.variants[0]);
//         }
//         const primaryImage = product.images.find(img => img.isPrimary);
//         this.selectedImage.set(primaryImage ? primaryImage.imageUrl : product.image || 'https://picsum.photos/id/28/500/500');
//       },
//       error: (error) => {
//         console.error('Error fetching product:', error);
//         this.product.set(null);
//       },
//     });
//   }

//   selectVariant(variant: ProductVariant) {
//     this.selectedVariant.set(variant);
//   }

//   selectImage(imageUrl: string) {
//     this.selectedImage.set(imageUrl);
//   }

//   addToCart() {
//   const product = this.product();
//   const variant = this.selectedVariant();
//   if (product) {
//     this.cartService.addToCart(product.id, variant?.id).subscribe({
//       next: () => console.log('Item added to cart successfully'),
//       error: (err) => console.error('Failed to add item to cart:', err.message)
//     });
//   }
// }
// }

import { Component, inject, signal, Inject, CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { NgOptimizedImage, CurrencyPipe, CommonModule } from '@angular/common';
import { ProductService } from '../../services/product.service';
import { Product, ProductVariant } from '../../types/product.types';
import { CartService } from '~features/cart/services/cart.service';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-product-details',
  templateUrl: './product-details.component.html',
  styleUrls: ['./product-details.component.scss'],
  standalone: true,
  imports: [NgOptimizedImage, CurrencyPipe, CommonModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class ProductDetailsComponent {
  product = signal<Product | null>(null);
  selectedVariant = signal<ProductVariant | null>(null);
  selectedImage = signal<string | null>(null);
  quantity = signal<number>(1);
  productService = inject(ProductService);
  cartService = inject(CartService);
  dialogRef = inject(MatDialogRef<ProductDetailsComponent>);
  data = inject(MAT_DIALOG_DATA);

  constructor() {
    this.productService.fetchProduct(this.data.id).subscribe({
      next: (product) => {
        console.log('Fetched product:', product);
        this.product.set(product);
        if (product.variants && product.variants.length > 0) {
          this.selectedVariant.set(product.variants[0]);
        }
        const primaryImage = product.images.find(img => img.isPrimary);
        this.selectedImage.set(
          primaryImage ? primaryImage.imageUrl : product.image || 'https://picsum.photos/id/28/500/500'
        );
      },
      error: (error) => {
        console.error('Error fetching product:', error);
        this.product.set(null);
      },
    });
  }

  selectVariant(variant: ProductVariant) {
    this.selectedVariant.set(variant);
  }

  selectImage(imageUrl: string) {
    this.selectedImage.set(imageUrl);
  }

  addToCart() {
    const product = this.product();
    const variant = this.selectedVariant();
    if (product) {
      this.cartService.addToCart(product.id, variant?.id).subscribe({
        next: () => console.log('Item added to cart successfully'),
        error: (err) => console.error('Failed to add item to cart:', err.message),
      });
    }
  }

  close() {
    this.dialogRef.close();
  }
}