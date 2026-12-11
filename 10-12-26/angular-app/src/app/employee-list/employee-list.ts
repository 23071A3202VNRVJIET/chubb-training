import { Component } from '@angular/core';

@Component({
  selector: 'app-employee-list',
  imports: [],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {

  showEmployees = true;

  employees = [ // VSCODE -- VS 2026 API -- MS SQL Database
    { id: 101, name: 'Rahul', department: 'IT', salary: 85000 },
    { id: 102, name: 'Priya', department: 'HR', salary: 45000 },
    { id: 103, name: 'David', department: 'Finance', salary: 65000 },
    { id: 104, name: 'Sneha', department: 'IT', salary: 75000 },
    { id: 105, name: 'Arjun', department: 'Sales', salary: 50000 }
  ];

  selectedDepartment = 'IT';

  toggleEmployees() {
    this.showEmployees = !this.showEmployees;
  }

  changeDepartment(department: string) {
    this.selectedDepartment = department;
  }

  deleteEmployee(id: number) { // call delete api -- database -- delete employee by id
    this.employees = this.employees.filter(e => e.id !== id);
  }

  clearEmployees() {
    this.employees = [];
  }

}