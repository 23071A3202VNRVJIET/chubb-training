import { Component, inject, signal } from '@angular/core';
import { UserService, User } from '../user-service/user-service';

@Component({
  selector: 'app-users',
  imports: [],
  templateUrl: './users.html',
  styleUrl: './users.css'
})
export class Users {

  userService = inject(UserService);

  users = signal<User[]>([]);

  message = signal('');

  loadUsers() {
    this.userService.getUsers().subscribe({
      next: data => {
        this.users.set(data);
        this.message.set('Users loaded');
      },
      error: err => {
        console.log(err);
        this.message.set('Unable to load users');
      }
    });
  }

  getUser(id: number) {
    this.userService.getUserById(id).subscribe({
      next: data => {
        this.message.set('User found: ' + data.name);
      },
      error: err => {
        console.log(err);
        this.message.set('User could not be retrieved');
      }
    });
  }

  addUser() {
    let newUser = {
      name: 'Rahul Sharma',
      email: 'rahul@example.com',
      phone: '9876543210',
      website: 'example.com'
    };

    this.userService.addUser(newUser).subscribe({
      next: data => {
        this.users.update(oldUsers => [
          ...oldUsers.filter(u => u.id !== data.id),
          data
        ]);
        this.message.set('User created successfully');
      },
      error: err => console.log(err)
    });
  }

}