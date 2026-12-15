import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
//import { ReactiveEmployee } from './reactive-employee/reactive-employee';
//import { EmployeeSkills } from './employee-skills/employee-skills';
//import { CustomerAddress } from './customer-address/customer-address';
//import { PurchaseOrder } from './purchase-order/purchase-order';
//import { EmpExperience } from './emp-experience/emp-experience';
//import { AccountRegistration } from './account-reg/account-reg';
import {RxjsDemo} from './rxjs/rxjs';
//import {countdownTimer} from './countdown-timer/countdown-timer';

@Component({
  imports: [RxjsDemo, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
