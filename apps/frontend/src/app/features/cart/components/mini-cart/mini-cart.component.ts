import { Component, inject, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { NgOptimizedImage } from '@angular/common'; // Add NgOptimizedImage
import { CartService } from '../../services/cart.service';
import { CartItem } from '../../types/cart.types';
import { animate, style, transition, trigger } from '@angular/animations';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-mini-cart',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, RouterModule, NgOptimizedImage], // Add NgOptimizedImage
  templateUrl: './mini-cart.component.html',
  styleUrls: ['./mini-cart.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  animations: [
    trigger('fadeInOut', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(-10px)' }),
        animate('200ms ease-in', style({ opacity: 1, transform: 'translateY(0)' })),
      ]),
      transition(':leave', [
        animate('200ms ease-out', style({ opacity: 0, transform: 'translateY(-10px)' })),
      ]),
    ]),
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class MiniCartComponent {
  cartService = inject(CartService);
  router = inject(Router);
  isOpen = signal<boolean>(false);
  cartItems = this.cartService.cart;

  open() {
    this.isOpen.set(true);
    setTimeout(() => this.isOpen.set(false), 5000); // Auto-close after 5 seconds
  }

  close() {
    this.isOpen.set(false);
  }

  navigateToCart() {
    this.close();
    this.router.navigate(['/cart']);
  }

  navigateToCheckout() {
    this.close();
    this.router.navigate(['/checkout']);
  }

  getSubtotal(): number {
    return this.cartItems()?.items?.reduce((sum, item) => sum + item.price * item.quantity, 0) || 0;
  }

  getVariantSize(item: CartItem): string {
    if (!item.productVariantId || !item.product?.variants) {
      return 'N/A';
    }
    const variant = item.product.variants.find(v => v.id === item.productVariantId);
    return variant?.size || 'N/A';
  }
}