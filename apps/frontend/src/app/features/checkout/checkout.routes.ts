import { Routes } from "@angular/router";
import { OrderConfirmationComponent } from "./pages/order-confirmation/order-confirmation.component";
import { CheckoutComponent } from "./pages/checkout/checkout.component";


export const CHECKOUT_ROUTES: Routes = [
  { path: '', component: CheckoutComponent },
  { path: 'order-confirmation/:id', component: OrderConfirmationComponent },
];