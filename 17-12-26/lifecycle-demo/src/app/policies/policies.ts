import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

export interface Policy {
  id: number;
  name: string;
  type: string;
  premium: number;
  coverage: string;
}

@Component({
  selector: 'app-policies',
  imports: [RouterLink],
  templateUrl: './policies.html',
  styleUrl: './policies.css',
})
export class Policies {
  policies: Policy[] = [
    { id: 101, name: 'Health Shield', type: 'Health', premium: 12000, coverage: '₹5,00,000' },
    { id: 102, name: 'Life Secure Plus', type: 'Life', premium: 18000, coverage: '₹25,00,000' },
    { id: 103, name: 'Auto Protect', type: 'Vehicle', premium: 7500, coverage: '₹8,00,000' },
    { id: 104, name: 'Home Guard', type: 'Property', premium: 9500, coverage: '₹15,00,000' },
  ];
}