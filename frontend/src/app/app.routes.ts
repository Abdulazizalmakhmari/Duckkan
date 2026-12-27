import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Categories } from './features/categories/categories';
import { ProductPage } from './pages/product-page/product-page';
import { Cart } from './pages/cart/cart';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'categories', component: Categories },
  { path: 'products', component: ProductPage },
  { path: 'cart', component: Cart },
  { path: '**', redirectTo: '' }
];
