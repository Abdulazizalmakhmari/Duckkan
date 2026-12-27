import { Component, inject, signal, OnInit } from '@angular/core';
import { CategoryService } from '../../core/services/category';
import { Category } from '../../core/models/category.model';

@Component({
  selector: 'app-categories',
  imports: [],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class Categories implements OnInit {

  private categoryService = inject(CategoryService);

  categories = signal<Category[]>([]);
  loading = signal(false);
  error = signal('');

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading.set(true);
    this.error.set('');

    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load categories');
        this.loading.set(false);
        console.error(err);
      }
    });
  }
}
