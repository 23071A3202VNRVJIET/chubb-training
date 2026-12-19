import { Injectable, signal } from '@angular/core';

export interface Ticket {
  id: number;
  issue: string;
  department: string;
  priority: 'High' | 'Medium' | 'Low';
  status: 'Open' | 'Resolved';
}

@Injectable({
  providedIn: 'root',
})
export class TicketService {
  tickets = signal<Ticket[]>([
    { id: 101, issue: 'Laptop not working', department: 'IT', priority: 'High', status: 'Open' },
    { id: 102, issue: 'VPN connection failed', department: 'Finance', priority: 'High', status: 'Open' },
    { id: 103, issue: 'Password reset', department: 'HR', priority: 'Low', status: 'Resolved' },
    { id: 104, issue: 'Printer not responding', department: 'HR', priority: 'Medium', status: 'Open' },
    { id: 105, issue: 'Software installation', department: 'IT', priority: 'Low', status: 'Resolved' },
    { id: 106, issue: 'Email access issue', department: 'Sales', priority: 'Medium', status: 'Open' },
  ]);

  getTicketById(id: number): Ticket | undefined {
    return this.tickets().find((t) => t.id === id);
  }

  resolveTicket(id: number) {
    this.tickets.update((list) =>
      list.map((t) => (t.id === id ? { ...t, status: 'Resolved' } : t))
    );
  }
}