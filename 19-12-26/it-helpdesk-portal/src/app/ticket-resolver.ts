import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { Ticket, TicketService } from './ticket';

export const ticketResolver: ResolveFn<Ticket | undefined> = (route) => {
  const ticketService = inject(TicketService);
  const id = Number(route.paramMap.get('id'));
  return ticketService.getTicketById(id);
};