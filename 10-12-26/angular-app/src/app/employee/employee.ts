import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  // imports: [],
  // for two-way data binding we need to import FormsModule in the component
  imports:[FormsModule],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})

//1-way data binding uses--interpolation
//2-way data binding uses --ngmodel
export class Employee {

employeeId = 101;
employeeName = 'Rahul Sharma';
designation = 'Software Architect';
experience = 18;
salary = 85000;
department = 'IT';
}

// export class Employee {
//   isDisabled = true;;
//   website = 'https://angular.dev';
// }


// export class Employee {
// salary = 85000;

// increaseSalary() {
// this.salary = this.salary + 5000;

// }

// decreaseSalary() {
// this.salary = this.salary - 5000;
// }

// resetSalary() {
// this.salary = 85000;

// }
// }

// updateEmployeeDetails(){
//   console.log('Employee details updated successfully');
// }