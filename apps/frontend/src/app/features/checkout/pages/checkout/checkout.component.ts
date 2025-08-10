import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CartService } from '~features/cart/services/cart.service';
import { CheckoutService } from '~features/checkout/services/checkout.service';
import { ProductService } from '~features/products/services/product.service';
import { Address, PaymentDetails, CartItem } from '~features/checkout/types/checkout.types';
import { Product, ProductVariant } from '~features/products/types/product.types';
import { loadStripe, Stripe, StripeElements, StripeCardElement } from '@stripe/stripe-js';
import { environment } from '~environments/environment';
import { catchError, map, switchMap } from 'rxjs/operators';
import { forkJoin, Observable, of } from 'rxjs';

@Component({
  selector: 'app-checkout',
  templateUrl: './checkout.component.html',
  styleUrls: ['./checkout.component.scss'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, CurrencyPipe],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class CheckoutComponent {
  public cartService = inject(CartService);
  public checkoutService = inject(CheckoutService);
  public productService = inject(ProductService);
  public router = inject(Router);
  private fb = inject(FormBuilder);
  cartItems = signal<CartItem[]>([]);
  checkoutForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    street: ['', Validators.required],
    city: ['', Validators.required],
    state: ['', Validators.required],
    postalCode: ['', Validators.required],
    country: ['', Validators.required],
  });
  stripe: Stripe | null = null;
  elements: StripeElements | null = null;
  cardElement: StripeCardElement | null = null;
  paymentError = signal<string | null>(null);

  async ngOnInit() {
    this.stripe = await loadStripe(environment.stripePublishableKey);
    if (this.stripe) {
      this.elements = this.stripe.elements();
      this.cardElement = this.elements.create('card');
      this.cardElement.mount('#card-element');
    }
    this.cartService.fetchCart().subscribe({
      next: (cart) => {
        if (cart?.items) {
          this.enrichCartItems(cart.items).subscribe((enrichedItems: CartItem[]) => {
            this.cartItems.set(enrichedItems);
          });
        }
      },
    });
  }

  private enrichCartItems(items: any[]): Observable<CartItem[]> {
    const itemRequests = items.map((item) =>
      this.productService.fetchProduct(item.productId).pipe(
        map((product) => ({
          id: item.id,
          productId: item.productId,
          productVariantId: item.productVariantId,
          quantity: item.quantity,
          price: item.price,
          productName: product?.name || item.product?.name || `Product ID: ${item.productId}`,
          variantName: item.productVariantId && product?.variants
            ? product.variants.find((v: ProductVariant) => v.id === item.productVariantId)?.size || item.product?.variants?.find((v: ProductVariant) => v.id === item.productVariantId)?.size || `Variant ${item.productVariantId}`
            : 'N/A',
        })),
        catchError(() => of({
          id: item.id,
          productId: item.productId,
          productVariantId: item.productVariantId,
          quantity: item.quantity,
          price: item.price,
          productName: item.product?.name || `Product ID: ${item.productId}`,
          variantName: item.productVariantId && item.product?.variants
            ? item.product.variants.find((v: ProductVariant) => v.id === item.productVariantId)?.size || `Variant ${item.productVariantId}`
            : 'N/A',
        }))
      )
    );
    return forkJoin(itemRequests).pipe(
      catchError(() => of(items.map(item => ({
        id: item.id,
        productId: item.productId,
        productVariantId: item.productVariantId,
        quantity: item.quantity,
        price: item.price,
        productName: item.product?.name || `Product ID: ${item.productId}`,
        variantName: item.productVariantId && item.product?.variants
          ? item.product.variants.find((v: ProductVariant) => v.id === item.productVariantId)?.size || `Variant ${item.productVariantId}`
          : 'N/A',
      }))))
    );
  }

  getSubtotal(): number {
    return this.cartItems().reduce((sum, item) => sum + item.price * item.quantity, 0);
  }

  getTax(): number {
    return this.getSubtotal() * 0.1; // Fallback: matches backend if unchanged
  }

  getShipping(): number {
    return 5; // Fallback: matches backend if unchanged
  }

  getTotal(): number {
    return this.getSubtotal() + this.getTax() + this.getShipping();
  }

  async submitOrder() {
    if (this.checkoutForm.invalid) {
      this.checkoutService.error.set('Please fill out all required fields correctly');
      this.checkoutForm.markAllAsTouched();
      return;
    }
    if (!this.stripe || !this.elements || !this.cardElement) {
      this.paymentError.set('Payment system not initialized');
      return;
    }

    this.checkoutService.loading.set(true);
    const { token, error } = await this.stripe.createToken(this.cardElement);
    if (error) {
      this.paymentError.set(error.message || 'Payment error');
      this.checkoutService.loading.set(false);
      return;
    }

    const orderData = {
      email: this.checkoutForm.value.email!,
      shippingAddress: {
        street: this.checkoutForm.value.street!,
        city: this.checkoutForm.value.city!,
        state: this.checkoutForm.value.state!,
        postalCode: this.checkoutForm.value.postalCode!,
        country: this.checkoutForm.value.country!,
      },
      paymentDetails: { stripeToken: token!.id },
    };

    this.checkoutService.createOrder(orderData).subscribe({
      next: (order) => {
        this.router.navigate(['/checkout/order-confirmation', order.id]);
      },
      error: () => {
        this.checkoutService.loading.set(false);
      },
    });
  }
}