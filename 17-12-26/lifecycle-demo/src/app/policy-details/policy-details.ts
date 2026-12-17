import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-policy-details',
  imports: [RouterLink],
  templateUrl: './policy-details.html',
  styleUrl: './policy-details.css',
})
export class PolicyDetails implements OnInit {
  private route = inject(ActivatedRoute);

  policyId = signal<string | null>(null);

  private policies = [
    { id: 101, name: 'Health Shield', type: 'Health', premium: 12000, coverage: '₹5,00,000', description: 'Covers hospitalization, pre/post care, and cashless treatment.' },
    { id: 102, name: 'Life Secure Plus', type: 'Life', premium: 18000, coverage: '₹25,00,000', description: 'Term life coverage protecting your family with flexible payouts.' },
    { id: 103, name: 'Auto Protect', type: 'Vehicle', premium: 7500, coverage: '₹8,00,000', description: 'Comprehensive protection against accidents, theft, and third-party liability.' },
    { id: 104, name: 'Home Guard', type: 'Property', premium: 9500, coverage: '₹15,00,000', description: 'Covers fire, burglary, and natural disaster damage to your home.' },
  ];

  policy = signal<any>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    this.policyId.set(id);

    const found = this.policies.find((p) => p.id === Number(id));
    this.policy.set(found ?? null);
  }
}