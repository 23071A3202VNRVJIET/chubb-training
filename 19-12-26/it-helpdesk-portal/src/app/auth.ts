import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

export interface SessionUser {
  username: string;
  role: 'admin' | 'user';
  simulated: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private http = inject(HttpClient);

  isLoggedIn = signal(false);
  currentUser = signal<SessionUser | null>(null);

  loginWithApi(username: string, password: string) {
    return this.http
      .post<{ username: string }>('https://dummyjson.com/auth/login', {
        username,
        password,
      })
      .pipe(
        tap((res) => {
          this.currentUser.set({
            username: res.username,
            role: res.username === 'emilys' ? 'admin' : 'user',
            simulated: false,
          });
          this.isLoggedIn.set(true);
        })
      );
  }

  loginSimulated(role: 'admin' | 'user') {
    this.currentUser.set({
      username: role === 'admin' ? 'demo-admin' : 'demo-user',
      role,
      simulated: true,
    });
    this.isLoggedIn.set(true);
  }

  logout() {
    this.currentUser.set(null);
    this.isLoggedIn.set(false);
  }
}