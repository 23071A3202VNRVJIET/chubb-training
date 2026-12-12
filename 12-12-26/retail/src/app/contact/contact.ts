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

  onSubmit(form: NgForm) {
    if (form.valid) {
      this.submitted = true;
    }
  }
}