import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}



// import { Component } from '@angular/core';
// import { Card } from "./card/card";

// @Component({
//   selector: 'app-root',
//   imports: [Card],
//   templateUrl: './app.html',
// })
// export class App {}


// import { Component } from '@angular/core';
// import { CurrencyPipe } from '@angular/common';
// import { DiscountPipe } from './discount-pipe';

// @Component({
//   selector: 'app-root',
//   imports: [DiscountPipe, CurrencyPipe],
//   templateUrl: './app.html',
// })
// export class App {}



// import { Component } from '@angular/core';
// import { MaskPipe } from './mask-pipe';

// @Component ({
// selector: 'app-root',
// imports: [MaskPipe],
// templateUrl: './app.html',
// styleUrl: './app.css'
// })

// export class App {

// policyNumber = '123456789012';

// accountNumber = '987654321098';

// mobileNumber = '9876543210';

// }


// import { Component } from '@angular/core';

// import {
//   UpperCasePipe,
//   LowerCasePipe,
//   TitleCasePipe,
//   CurrencyPipe,
//   DatePipe,
//   DecimalPipe,
//   PercentPipe,
//   JsonPipe,
//   SlicePipe
// } from '@angular/common';

// @Component({
//   selector: 'app-root',
//   imports: [
//     UpperCasePipe,
//     LowerCasePipe,
//     TitleCasePipe,
//     CurrencyPipe,
//     DatePipe,
//     DecimalPipe,
//     PercentPipe,
//     JsonPipe,
//     SlicePipe
//   ],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   name = 'rahul sharma';

//   salary = 50000;

//   joiningDate = new Date(2026, 11, 17);

//   performance = 0.85;

//   rating = 4.56789;

//   employee = {
//     id: 101,
//     name: 'Rahul Sharma',
//     department: 'IT'
//   };

// }


// import { Component } from '@angular/core';
// //import { Highlight } from './highlight';
// import { Font } from "./font";

// @Component({
//   selector: 'app-root',
//   imports: [Font],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

// }


// import { Component, signal } from '@angular/core';
// import { Employee } from './employee/employee';

// @Component({
//   selector: 'app-root',
//   imports: [Employee],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   showEmployee = signal(false);

//   salary = signal(50000);

//   showComponent() {
//     this.showEmployee.set(true);
//   }

//   hideComponent() {
//     this.showEmployee.set(false);
//   }

//   increaseSalary() {
//     this.salary.update(value => value + 5000);
//   }

// }