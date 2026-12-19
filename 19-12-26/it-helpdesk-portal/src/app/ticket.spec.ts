import { TestBed } from '@angular/core/testing';
import { TicketService } from './ticket';

describe('TicketService', () => {
  let service: TicketService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TicketService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should start with the six reference tickets', () => {
    expect(service.tickets()).toHaveLength(6);
    expect(service.tickets().filter((ticket) => ticket.status === 'Open')).toHaveLength(4);
    expect(service.tickets().filter((ticket) => ticket.status === 'Resolved')).toHaveLength(2);
  });

  it('should update ticket status when resolving a ticket', () => {
    service.resolveTicket(101);

    expect(service.getTicketById(101)?.status).toBe('Resolved');
    expect(service.tickets().filter((ticket) => ticket.status === 'Open')).toHaveLength(3);
    expect(service.tickets().filter((ticket) => ticket.status === 'Resolved')).toHaveLength(3);
  });
});
