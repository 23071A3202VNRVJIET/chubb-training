import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import {Employee} from './employee/employee';
import { FormsModule } from '@angular/forms';

@Component({
  //2-way data binding we need to import FormsModule in the component 
  imports: [RouterOutlet, Employee, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('angular-app');
}
