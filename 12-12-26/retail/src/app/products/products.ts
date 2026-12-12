import { Component } from '@angular/core';

@Component({
  selector: 'app-products',
  imports: [],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products {
  products = [
    { id: 101, name: 'Laptop', price: 55000, rating: '4.5 ★' },
    { id: 102, name: 'Smartphone', price: 25000, rating: '4.3 ★' },
    { id: 103, name: 'Monitor', price: 12000, rating: '4.4 ★' },
    { id: 104, name: 'Keyboard', price: 1500, rating: '4.1 ★' },
    { id: 105, name: 'Mouse', price: 800, rating: '4.2 ★' },
  ];
}