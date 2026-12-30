import { Component } from '@angular/core';
import { ProductList } from '../product-list/product-list';

@Component({
  selector: 'app-product-page',
  imports: [ProductList],
  templateUrl: './product-page.html',
  styleUrl: './product-page.css'
})
export class ProductPage {}
