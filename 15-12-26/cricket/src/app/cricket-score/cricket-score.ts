import { Component, OnDestroy, signal } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  selector: 'app-cricket-score',
  imports: [],
  templateUrl: './cricket-score.html',
  styleUrl: './cricket-score.css',
})
export class CricketScore implements OnDestroy {
  score$ = new BehaviorSubject<number>(0);

  totalRuns = signal(0);
  sub1Score = signal<number | null>(null);
  sub2Score = signal<number | null>(null);

  sub1?: Subscription;
  sub2?: Subscription;

  addRuns(runs: number) {
    const updatedScore = this.score$.value + runs;
    this.score$.next(updatedScore);
    this.totalRuns.set(updatedScore);
  }

  resetScore() {
    this.score$.next(0);
    this.totalRuns.set(0);
  }

  toggleSub1() {
    if (this.sub1 && !this.sub1.closed) {
      this.sub1.unsubscribe();
      this.sub1 = undefined;
      this.sub1Score.set(null);
    } else {
      this.sub1 = this.score$.subscribe((score) => {
        this.sub1Score.set(score);
      });
    }
  }

  toggleSub2() {
    if (this.sub2 && !this.sub2.closed) {
      this.sub2.unsubscribe();
      this.sub2 = undefined;
      this.sub2Score.set(null);
    } else {
      this.sub2 = this.score$.subscribe((score) => {
        this.sub2Score.set(score);
      });
    }
  }

  ngOnDestroy() {
    this.sub1?.unsubscribe();
    this.sub2?.unsubscribe();
    this.score$.complete();
  }
}