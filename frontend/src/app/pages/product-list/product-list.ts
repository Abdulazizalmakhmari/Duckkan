import { Component } from '@angular/core';
import { Product } from '../../Models/product.model';
import { ProductCardComponent } from '../../Components/product-card/product-card.component';

@Component({
  imports: [ProductCardComponent],
  selector: 'app-product-list',
  styleUrl: './product-list.css',
  templateUrl: './product-list.html'
})
export class ProductList {

  // Api call will return a list
  cartcount = 0;

  coffee: Product = {
    id: 1,
    title: 'Cardamom coffee',
    price: 4.5,
    stock: 3
  };

  dates: Product = {
    id: 2,
    title: 'Omani dates',
    price: 2.75,
    stock: 0
  };

  onAdded(product: Product) {
    this.cartcount += 1;
    console.log("added" + product.title);
  }
}

