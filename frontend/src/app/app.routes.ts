import { Routes } from '@angular/router';
import { ProductList } from './pages/product-list/product-list';
import { CartPage } from './features/Cart/Pages/cart/cart.page';
import { NotFoundComponent } from './shared/common/not-found/not-found.component';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: ProductList },
  { path: 'cart', component: CartPage },
  { path: '**', component: NotFoundComponent }
];
