import { Injectable, signal } from '@angular/core';
import { Product } from '../../../shared/models/Product/product.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly items = signal<Product[]>([
    { id: 1, title: 'Tennis', stock: 50, price: 3.000 },
    { id: 2, title: 'Football', stock: 30, price: 2.500 }
  ]);

  readonly cartitems = this.items.asReadonly();

  addToCart(product: Product): void {
    this.items.update(items => [...items, product]);
  }

}
