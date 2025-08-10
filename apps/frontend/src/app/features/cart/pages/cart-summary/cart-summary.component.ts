import { Component, computed, effect, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { CartService } from '../../services/cart.service';
import { AuthenticationService as AuthService } from '~features/authentication/services/authentication.service';
import { CartItem } from '../../types/cart.types';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-cart-summary',
  templateUrl: './cart-summary.component.html',
  styleUrls: ['./cart-summary.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, CurrencyPipe, FormsModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class CartSummaryComponent implements OnInit, OnDestroy {
  cartService = inject(CartService);
  authService = inject(AuthService);
  private destroy$ = new Subject<void>();
  cartItems = computed<CartItem[]>(() => this.cartService.cart()?.items || []);

  constructor() {
    effect(() => {
      const authState = this.authService.authState();
      if (authState.isLoggedIn && this.cartService.guestCartId()) {
        this.cartService.mergeGuestCart().subscribe({
          next: () => console.log('Guest cart merged successfully'),
          error: (err) => console.error('Failed to merge guest cart:', err)
        });
      }
    }, { allowSignalWrites: true });
  }

  getVariantSize(item: CartItem): string {
    if (!item.productVariantId || !item.product?.variants) {
      return 'N/A';
    }
    const variant = item.product.variants.find(v => v.id === item.productVariantId);
    return variant?.size || 'N/A';
  }

  ngOnInit() {
    if (localStorage.getItem('access-token') || this.cartService.guestCartId()) {
      this.cartService.fetchCart().subscribe({
        next: () => console.log('Cart fetched successfully'),
        error: (err) => console.error('Failed to fetch cart:', err)
      });
    }
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  updateQuantity(item: CartItem, event: Event) {
    const quantity = (event as CustomEvent<{ valueAsNumber: number }>).detail.valueAsNumber;
    if (isNaN(quantity) || quantity < 1) {
      console.error('Quantity must be at least 1');
      return;
    }
    this.cartService.updateCartItem(item.id, quantity).subscribe({
      next: () => console.log('Cart item updated successfully'),
      error: (err) => console.error('Failed to update cart item:', err)
    });
  }

  removeItem(itemId: number) {
    this.cartService.removeCartItem(itemId).subscribe({
      next: () => console.log('Cart item removed successfully'),
      error: (err) => console.error('Failed to remove cart item:', err)
    });
  }

  getTotal(): number {
    return this.cartItems().reduce((sum, item) => sum + item.price * item.quantity, 0);
  }
}