import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
// export class Employee {
// employeeId = 101;
// employeeName = 'Rahul Sharma';
// designation = 'Software Architect';
// experience = 18;
// salary = 85000;
// department = 'IT';
// }

export class Employee {
  isDisabled = true;;
  website = 'https://angular.dev';
}