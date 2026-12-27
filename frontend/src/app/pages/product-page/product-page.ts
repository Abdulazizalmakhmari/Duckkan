import { Component } from '@angular/core';
import { ProductCardComponent } from '../../Components/product-card/product-card.component';

@Component({
  selector: 'app-product-page',
  imports: [ProductCardComponent],
  templateUrl: './product-page.html',
  styleUrl: './product-page.css'
})
export class ProductPage {}
