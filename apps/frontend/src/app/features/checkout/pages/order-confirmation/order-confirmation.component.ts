import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { CheckoutService } from '~features/checkout/services/checkout.service';
import { Order } from '~features/checkout/types/checkout.types';

@Component({
  selector: 'app-order-confirmation',
  templateUrl: './order-confirmation.component.html',
  styleUrls: ['./order-confirmation.component.scss'],
  standalone: true,
  imports: [CommonModule, CurrencyPipe, DatePipe],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class OrderConfirmationComponent {
  private route = inject(ActivatedRoute);
  private checkoutService = inject(CheckoutService);
  order = signal<Order | null>(null);
  error = signal<string | null>(null);
  loading = signal<boolean>(false);

  ngOnInit() {
    const orderId = this.route.snapshot.paramMap.get('id');
    if (orderId) {
      this.loading.set(true);
      this.checkoutService.getOrder(+orderId).subscribe({
        next: (order) => {
          this.order.set(order);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Failed to fetch order details');
          this.loading.set(false);
        },
      });
    } else {
      this.error.set('Invalid order ID');
    }
  }
}