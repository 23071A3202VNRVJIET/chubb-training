import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  selector: 'app-contact',
  imports: [FormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.css',
})
export class Contact {
  submitted = false;
  formData = { name: '', email: '', message: '' };

  // Exercise 5: City Management
  cities = ['Hyderabad', 'Mumbai', 'Delhi', 'Pune', 'Chennai'];
  showCities = true;

  onSubmit(form: NgForm) {
    if (form.valid) {
      this.submitted = true;
    }
  }

  toggleCities() {
    this.showCities = !this.showCities;
  }

  deleteCity(index: number) {
    this.cities.splice(index, 1);
  }

  clearAllCities() {
    this.cities = [];
  }
}