import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TicketService } from '../ticket';

@Component({
  selector: 'app-tickets',
  imports: [RouterLink],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css',
})
export class Tickets {
  private ticketService = inject(TicketService);

  selectedPriority = signal<string>('All');

  filteredTickets = computed(() => {
    const priority = this.selectedPriority();
    const all = this.ticketService.tickets();
    if (priority === 'All') {
      return all;
    }
    return all.filter((t) => t.priority === priority);
  });

  onPriorityChange(event: Event) {
    const value = (event.target as HTMLSelectElement).value;
    this.selectedPriority.set(value);
  }
}