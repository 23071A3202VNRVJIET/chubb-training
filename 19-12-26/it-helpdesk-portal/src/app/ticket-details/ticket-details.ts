import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Ticket, TicketService } from '../ticket';

@Component({
  selector: 'app-ticket-details',
  imports: [RouterLink],
  templateUrl: './ticket-details.html',
  styleUrl: './ticket-details.css',
})
export class TicketDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private ticketService = inject(TicketService);

  ticket = signal<Ticket | undefined>(undefined);

  ngOnInit() {
    const resolvedTicket = this.route.snapshot.data['ticket'] as Ticket | undefined;
    this.ticket.set(resolvedTicket);
  }

  resolveTicket() {
    const current = this.ticket();
    if (!current) return;

    this.ticketService.resolveTicket(current.id);
    this.ticket.set(this.ticketService.getTicketById(current.id));
  }
}