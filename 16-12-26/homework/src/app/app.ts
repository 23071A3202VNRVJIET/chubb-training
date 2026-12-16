import { Component, signal } from '@angular/core';
import { Users } from './users/users';

@Component({
  imports: [Users],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('http-demo');
}