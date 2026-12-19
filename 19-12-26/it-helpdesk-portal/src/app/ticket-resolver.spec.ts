import { TestBed } from '@angular/core/testing';
import { ResolveFn } from '@angular/router';
import { Ticket } from './ticket';
import { ticketResolver } from './ticket-resolver';

describe('ticketResolver', () => {
  const executeResolver: ResolveFn<Ticket | undefined> = (...resolverParameters) =>
    TestBed.runInInjectionContext(() => ticketResolver(...resolverParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({});
  });

  it('should be created', () => {
    expect(executeResolver).toBeTruthy();
  });
});
