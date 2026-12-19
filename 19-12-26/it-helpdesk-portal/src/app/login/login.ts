import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private auth = inject(Auth);
  private router = inject(Router);

  username = '';
  password = '';
  errorMessage = signal('');

  login() {
    this.errorMessage.set('');
    this.auth.loginWithApi(this.username, this.password).subscribe({
      next: () => this.router.navigate(['/dashboard/tickets']),
      error: () => this.errorMessage.set('Invalid username or password'),
    });
  }

  loginDemo(role: 'admin' | 'user') {
    this.auth.loginSimulated(role);
    this.router.navigate(['/dashboard/tickets']);
  }
}