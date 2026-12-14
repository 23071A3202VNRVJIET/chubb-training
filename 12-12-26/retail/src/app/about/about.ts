import { Component } from '@angular/core';

@Component({
  selector: 'app-about',
  imports: [],
  templateUrl: './about.html',
  styleUrl: './about.css',
})
export class About {
  students = [
    { name: 'Rahul', marks: 85 },
    { name: 'Priya', marks: 72 },
    { name: 'David', marks: 45 },
    { name: 'Sneha', marks: 30 },
    { name: 'Arjun', marks: 95 },
  ];
}