import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

export interface AuthUser {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private http = inject(HttpClient);

  isLoggedIn = signal(false);
  currentUser = signal<AuthUser | null>(null);

  login(username: string, password: string) {
    return this.http
      .post<AuthUser>('https://dummyjson.com/auth/login', {
        username,
        password,
      })
      .pipe(
        tap((user) => {
          this.currentUser.set(user);
          this.isLoggedIn.set(true);
        })
      );
  }

  logout() {
    this.currentUser.set(null);
    this.isLoggedIn.set(false);
  }
}