import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Product } from '../../Models/product.model';

@Component({
  imports: [],
  selector: 'app-product-card',
  styleUrl: './product-card.component.css',
  templateUrl: './product-card.component.html'
})
export class ProductCardComponent {

  // Normal way
  @Input({ required: true }) product!: Product;

  @Output() added = new EventEmitter<Product>();

  // Signal way
  // product = input.required<Product>();

  addToCart() {
    this.added.emit(this.product);
  }
}
