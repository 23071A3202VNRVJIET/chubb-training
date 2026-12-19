import { Component, computed, inject } from '@angular/core';
import { TicketService } from '../ticket';

@Component({
  selector: 'app-summary',
  imports: [],
  templateUrl: './summary.html',
  styleUrl: './summary.css',
})
export class Summary {
  private ticketService = inject(TicketService);

  total = computed(() => this.ticketService.tickets().length);
  open = computed(() => this.ticketService.tickets().filter((t) => t.status === 'Open').length);
  resolved = computed(
    () => this.ticketService.tickets().filter((t) => t.status === 'Resolved').length
  );
}