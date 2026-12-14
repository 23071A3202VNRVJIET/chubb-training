import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  day = 1;
  daysList = [1, 2, 3, 4, 5, 6, 7];

  setDay(selectedDay: number) {
    this.day = selectedDay;
  }
}