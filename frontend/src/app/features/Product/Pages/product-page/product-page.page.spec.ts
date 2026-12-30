import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductPagePage } from './product-page.page';

describe('ProductPagePage', () => {
  let component: ProductPagePage;
  let fixture: ComponentFixture<ProductPagePage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductPagePage],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductPagePage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
