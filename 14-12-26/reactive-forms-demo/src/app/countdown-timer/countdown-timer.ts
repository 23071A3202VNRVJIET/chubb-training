import { Component, signal, OnDestroy } from '@angular/core';
import { interval, Subscription } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-countdown-timer',
  styleUrl: './countdown-timer.css',
  templateUrl: './countdown-timer.html',
})

export class countdownTimer implements OnDestroy {

  counter = signal(10);
  status = signal('Ready to start');

  subscription?: Subscription;

  startCounter() {
    if (this.counter() === 0) {
      return;
    }

    this.subscription?.unsubscribe();
    this.status.set('Running...');

    this.subscription = interval(1000).subscribe(() => {
      if (this.counter() > 0) {
        this.counter.update(val => val - 1);
        console.log('Counter:', this.counter());
      }

      if (this.counter() === 0) {
        this.stopCounter();
        this.status.set("Time's up!");
      }
    });
  }

  stopCounter() {
    this.subscription?.unsubscribe();
    if (this.counter() > 0) {
      this.status.set('Stopped');
    }
    console.log('Subscription stopped');
  }

resetCounter() {
    this.subscription?.unsubscribe();
    this.counter.set(10);
    this.status.set('Ready to start');
  }

  // Home (100 images)      Todays Deals   About Us   Contact Us

  ngOnDestroy() { // Lifecycle hook called when the component is destroyed

    // unload all the 100 images and free up memory
    console.log('Component is being destroyed');

    this.stopCounter();

  }

}



