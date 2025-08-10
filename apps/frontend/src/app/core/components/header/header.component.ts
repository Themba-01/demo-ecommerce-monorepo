import type { ElementRef, Signal } from '@angular/core';
import {
  ChangeDetectionStrategy,
  Component,
  CUSTOM_ELEMENTS_SCHEMA,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { AUTH_URLS, ROOT_URLS } from '~core/constants/urls.constants';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { NgOptimizedImage, NgTemplateOutlet } from '@angular/common';
import { AuthenticationService } from '~features/authentication/services/authentication.service';
import { LanguageSelectorComponent } from '~core/components/language-selector/language-selector.component';
import { ThemeButtonComponent } from '~core/components/theme-button/theme-button.component';
import { ROOT_PATHS } from '~core/constants/paths.constants';
import { translations } from '../../../../locale/translations';
import type { SlDropdown } from '@shoelace-style/shoelace';
import { PokemonSearchInputComponent } from '~features/pokemon/components/pokemon-search-input/pokemon-search-input.component';

import '@shoelace-style/shoelace/dist/components/button/button.js';
import '@shoelace-style/shoelace/dist/components/icon/icon.js';
import '@shoelace-style/shoelace/dist/components/dropdown/dropdown.js';
import { SearchBarComponent } from '~features/products/components/search-bar/search-bar.component';
import { CartIconComponent } from '~features/cart/components/cart-icon/cart-icon.component';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    RouterLinkActive,
    NgOptimizedImage,
    LanguageSelectorComponent,
    NgTemplateOutlet,
    ThemeButtonComponent,
    PokemonSearchInputComponent,
    SearchBarComponent,
    CartIconComponent
    
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class HeaderComponent {
  private readonly authenticationService = inject(AuthenticationService);
  private readonly router = inject(Router);

  readonly ROOT_PATHS = ROOT_PATHS;
  readonly ROOT_URLS = ROOT_URLS;
  readonly AUTH_URLS = AUTH_URLS;
  readonly translations = {
    ...translations,
    products: 'Products',
    cart: 'Cart',
    orders: 'Orders',
    checkout: 'Checkout',
  };
  readonly avatarDropdown: Signal<ElementRef<SlDropdown> | undefined> = viewChild('avatarDropdown');
  readonly isUserLoggedIn = () => this.authenticationService.authState().isLoggedIn;
  readonly menuOpen = signal(false);

  logOutUser() {
    this.closeMenu();
    this.authenticationService.logOut();
    void this.router.navigate([ROOT_URLS.home]);
  }

  toggleMenu() {
    this.menuOpen.set(!this.menuOpen());
  }

  closeMenu() {
    void this.avatarDropdown()?.nativeElement.hide();
    this.menuOpen.set(false);
  }
}