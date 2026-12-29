import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Product } from '../../models/product';
import { ProductService } from '../../services/product';

@Component({
  selector: 'app-products',
  imports: [RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {
  private productService = inject(ProductService);
  products = signal<Product[]>([]);
  errorMessage = signal('');

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.errorMessage.set('');
    this.productService.getAll().subscribe({
      next: (data) => this.products.set(data),
      error: () => this.errorMessage.set('Failed to load products. Ensure ProductAPI is running.')
    });
  }

  deleteProduct(id: number | undefined): void {
    if (!id || !confirm('Delete this product?')) return;
    this.productService.delete(id).subscribe({
      next: () => this.loadProducts(),
      error: () => this.errorMessage.set('Failed to delete product.')
    });
  }
}