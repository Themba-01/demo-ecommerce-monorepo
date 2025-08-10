import { Component, effect, inject, OnInit, OnDestroy } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Subject } from 'rxjs';
import { CartService } from '../../services/cart.service';
import { AuthenticationService as AuthService } from '~features/authentication/services/authentication.service';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';

@Component({
  selector: 'app-cart-icon',
  templateUrl: './cart-icon.component.html',
  styleUrls: ['./cart-icon.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class CartIconComponent implements OnInit, OnDestroy {
  cartService = inject(CartService);
  authService = inject(AuthService);
  private destroy$ = new Subject<void>();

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
}