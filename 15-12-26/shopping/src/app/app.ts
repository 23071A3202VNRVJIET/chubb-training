import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ShoppingCart } from './shopping-cart/shopping-cart';

@Component({
  imports: [RouterOutlet, ShoppingCart],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('shopping');
}
