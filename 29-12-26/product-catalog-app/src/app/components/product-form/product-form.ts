import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductService } from '../../services/product';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css'
})
export class ProductForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);

  productId = signal<number | null>(null);
  errorMessage = signal('');

  form = this.fb.nonNullable.group({
    title: ['', Validators.required],
    description: [''],
    category: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    thumbnail: ['', [Validators.required, Validators.pattern(/^https?:\/\/.+/)]]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = Number(idParam);
      this.productId.set(id);
      this.productService.getById(id).subscribe({
        next: (p) => this.form.patchValue(p),
        error: () => this.errorMessage.set(`Product with ID ${id} was not found.`)
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload = this.form.getRawValue();
    const id = this.productId();

    if (id !== null) {
      this.productService.update(id, { ...payload, id }).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => this.errorMessage.set('Failed to update product.')
      });
    } else {
      this.productService.create(payload).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => this.errorMessage.set('Failed to create product.')
      });
    }
  }
}