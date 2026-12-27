import { Component, signal } from '@angular/core';
import { Product } from '../../Models/product';

@Component({
  imports: [],
  selector: 'app-product-card',
  styleUrl: './product-card.component.css',
  templateUrl: './product-card.component.html',
})
export class ProductCardComponent {

  cart = signal(0);

  products = signal<Product[]>([
    { id: 2, name: 'Omani dates', price: 2.75, stock: 0 },
    { id: 1, name: 'Cardamom coffee', price: 4.5, stock: 15 },
    { id: 3, name: 'Saffron tea', price: 3.2, stock: 10 }
  ]);

  addtocart() {
    this.cart.update((c) => c + 1);
  }

}
