import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

export interface Course {
  id: number;
  name: string;
  category: string;
  duration: string;
  fee: string;
}

@Component({
  selector: 'app-courses',
  imports: [RouterLink],
  templateUrl: './courses.html',
  styleUrl: './courses.css',
})
export class Courses implements OnInit {
  private route = inject(ActivatedRoute);

  allCourses: Course[] = [
    { id: 101, name: 'Angular Fundamentals', category: 'Development', duration: '40 hours', fee: '₹5,000' },
    { id: 102, name: 'Azure Fundamentals', category: 'Cloud', duration: '24 hours', fee: '₹4,000' },
    { id: 103, name: 'Python Programming', category: 'Development', duration: '30 hours', fee: '₹3,500' },
    { id: 104, name: 'AWS Fundamentals', category: 'Cloud', duration: '25 hours', fee: '₹4,500' },
    { id: 105, name: 'SQL Fundamentals', category: 'Database', duration: '20 hours', fee: '₹3,000' },
    { id: 106, name: 'MongoDB', category: 'Database', duration: '15 hours', fee: '₹2,500' },
  ];

  selectedCategory = signal<string>('All');

  filteredCourses = computed(() => {
    const cat = this.selectedCategory();
    if (cat === 'All') {
      return this.allCourses;
    }
    return this.allCourses.filter((c) => c.category === cat);
  });

  ngOnInit() {
    this.route.queryParamMap.subscribe((params) => {
      this.selectedCategory.set(params.get('category') ?? 'All');
    });
  }
}