import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Product } from '../../models/product';
import { ProductService } from '../../services/product';

@Component({
  selector: 'app-product-details',
  imports: [RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);

  product = signal<Product | null>(null);
  errorMessage = signal('');

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.errorMessage.set('Invalid product ID.');
      return;
    }

    this.productService.getById(id).subscribe({
      next: (data) => this.product.set(data),
      error: (err) => {
        if (err.status === 404) {
          this.errorMessage.set(`Product with ID ${id} was not found.`);
        } else {
          this.errorMessage.set('Failed to load product details.');
        }
      }
    });
  }
}