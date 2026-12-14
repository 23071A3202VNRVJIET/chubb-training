import { JsonPipe } from '@angular/common';
import { Component } from '@angular/core';
import {
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';

@Component({
  imports: [ReactiveFormsModule, JsonPipe],
  selector: 'app-customer-address',
  styleUrl: './customer-address.css',
  templateUrl: './customer-address.html',
})
export class CustomerAddress {
  readonly maxAddresses = 5;

  addressForm = new FormGroup({
    name: new FormControl('', Validators.required),
    mobile: new FormControl('', [
      Validators.required,
      Validators.pattern(/^\d{10}$/),
    ]),
    address: new FormArray([
      new FormControl('', Validators.required),
    ]),
  });

  get addresses() {
    return this.addressForm.controls.address;
  }

  addAddress() {
    if (this.addresses.length < this.maxAddresses) {
      this.addresses.push(new FormControl('', Validators.required));
    }
  }

  removeAddress(index: number) {
    if (index >= 0 && index < this.addresses.length) {
      this.addresses.removeAt(index);
    }
  }

  clearAllAddresses() {
    this.addresses.clear();
  }

  submitForm() {
    if (this.addressForm.valid) {
      console.log(this.addressForm.value);
    }
  }
}