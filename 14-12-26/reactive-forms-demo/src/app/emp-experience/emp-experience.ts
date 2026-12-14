import { Component } from '@angular/core';
import {
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-emp-experience',
  styleUrl: './emp-experience.css',
  templateUrl: './emp-experience.html',
})
export class EmpExperience {
  experienceForm = new FormGroup({
    employeeName: new FormControl('', Validators.required),
    email: new FormControl('', [Validators.required, Validators.email]),
    experiences: new FormArray([this.createExperience()]),
  });

  get experiences() {
    return this.experienceForm.controls.experiences;
  }

  get totalCompanies() {
    return this.experiences.length;
  }

  get totalExperience() {
    return this.experiences.controls.reduce(
      (total, experience) => total + (experience.controls.years.value ?? 0),
      0,
    );
  }

  createExperience() {
    return new FormGroup({
      companyName: new FormControl('', Validators.required),
      designation: new FormControl('', Validators.required),
      years: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0),
      ]),
      previousSalary: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0),
      ]),
    });
  }

  addExperience() {
    this.experiences.push(this.createExperience());
  }

  removeExperience(index: number) {
    if (index >= 0 && index < this.experiences.length) {
      this.experiences.removeAt(index);
    }
  }

  submitForm() {
    if (this.experienceForm.valid && this.experiences.length > 0) {
      console.log(this.experienceForm.value);
    }
  }
}
