import { Component, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-cart',
  styleUrl: './cart.css',
  templateUrl: './cart.html',
})
export class Cart {

  cart = signal(0);
  stock = signal(10);
  isstocked = signal(false);

  addtocart() {
    if (this.stock() > 0) {
      this.cart.update((c) => c + 1);
      this.stock.update((s) => s - 1);
    } else {
      this.isstocked.set(true);
    }
  }

  isDisabled = () => this.stock() < 1;

}
