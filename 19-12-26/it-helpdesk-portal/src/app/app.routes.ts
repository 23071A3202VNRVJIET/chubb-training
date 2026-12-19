import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Login } from './login/login';
import { authGuard } from './auth-guard';
import { adminGuard } from './admin-guard';
import { ticketResolver } from './ticket-resolver';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard').then((m) => m.Dashboard),
    children: [
      { path: '', redirectTo: 'tickets', pathMatch: 'full' },
      {
        path: 'tickets',
        loadComponent: () => import('./tickets/tickets').then((m) => m.Tickets),
      },
      {
        path: 'tickets/:id',
        loadComponent: () =>
          import('./ticket-details/ticket-details').then((m) => m.TicketDetails),
        resolve: { ticket: ticketResolver },
      },
      {
        path: 'summary',
        loadComponent: () => import('./summary/summary').then((m) => m.Summary),
      },
    ],
  },
  {
    path: 'admin',
    canActivate: [authGuard, adminGuard],
    loadComponent: () => import('./admin/admin').then((m) => m.Admin),
  },
  { path: '**', redirectTo: '' },
];