import { Component } from '@angular/core';

@Component({
  selector: 'app-product-list',
  imports: [],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList {
  showProducts = true;
  selectedCategory = 'Electronics';


  
  products = [
    { id: 101, name: 'Laptop', price: 55000, stock: 10 },
    { id: 102, name: 'Smartphone', price: 25000, stock: 3 },
    { id: 103, name: 'Keyboard', price: 1500, stock: 0 },
    { id: 104, name: 'Monitor', price: 12000, stock: 15 },
    { id: 105, name: 'Mouse', price: 800, stock: 2 },
  ];

  toggleProducts() {
    this.showProducts = !this.showProducts;
  }

  deleteProduct(id: number) {
    this.products = this.products.filter((product) => product.id !== id);
  }

  clearAllProducts() {
    this.products = [];
  }
}