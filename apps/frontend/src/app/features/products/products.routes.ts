import type { Routes } from '@angular/router';
import { ProductDetailsComponent } from './pages/product-details/product-details.component';
//import { CategoryProductsComponent } from './pages/category-products/category-products.component';
//import { CategoryListComponent } from './pages/category-list/category-list.component';
import { SearchResultsComponent } from './pages/search-results/search-results.component';
import { ProductsComponent } from './pages/products/products.component';

export const PRODUCT_ROUTES: Routes = [
  { path: '', component: ProductsComponent }, 
  //{ path: 'category/:id', component: CategoryProductsComponent },
  { path: 'search', component: SearchResultsComponent },
  { path: ':id', component: ProductDetailsComponent }
];