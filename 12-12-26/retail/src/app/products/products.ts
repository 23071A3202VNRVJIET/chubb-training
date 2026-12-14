import { Component } from '@angular/core';

@Component({
  selector: 'app-products',
  imports: [],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products {
  products = [
    { id: 101, name: 'Laptop', price: 55000, rating: '4.5 ★', stock: 10 },
    { id: 102, name: 'Mouse', price: 800, rating: '4.2 ★', stock: 0 },
    { id: 103, name: 'Keyboard', price: 1500, rating: '4.1 ★', stock: 3 },
    { id: 104, name: 'Monitor', price: 12000, rating: '4.4 ★', stock: 15 },
  ];

  purchaseProduct(name: string) {
    alert(`${name} added to cart!`);
  }
}