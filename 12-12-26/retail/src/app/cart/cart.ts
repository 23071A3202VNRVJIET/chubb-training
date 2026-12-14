import { Component } from '@angular/core';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class Cart {
  orderPlaced = false;

  placeOrder() {
    this.orderPlaced = true;
  }
}