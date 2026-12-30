import { Component, inject } from '@angular/core';
import { CartService } from '../../../../core/services/cart/cart.service';

@Component({
  imports: [],
  selector: 'app-cart',
  styleUrl: './cart.page.scss',
  templateUrl: './cart.page.html',
})
export class CartPage {

  private readonly cartService = inject(CartService);

  readonly cartitems = this.cartService.cartitems;

}
