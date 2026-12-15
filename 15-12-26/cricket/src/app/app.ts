import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CricketScore } from './cricket-score/cricket-score';

@Component({
  imports: [RouterOutlet,CricketScore],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('cricket');
}
