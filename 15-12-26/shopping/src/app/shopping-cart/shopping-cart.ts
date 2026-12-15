import { Component, OnDestroy, signal } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-shopping-cart',
  styleUrl: './shopping-cart.css',
  templateUrl: './shopping-cart.html',
})
export class ShoppingCart implements OnDestroy {
  cartCount$ = new BehaviorSubject<number>(0);

  currentCount = signal(0);
  sub1Value = signal<number | null>(null);
  sub2Value = signal<number | null>(null);
  logs = signal<string[]>([]);

  sub1?: Subscription;
  sub2?: Subscription;

  addProduct() {
    const nextCount = this.cartCount$.value + 1;
    this.cartCount$.next(nextCount);
    this.currentCount.set(nextCount);
  }

  removeProduct() {
    if (this.cartCount$.value > 0) {
      const nextCount = this.cartCount$.value - 1;
      this.cartCount$.next(nextCount);
      this.currentCount.set(nextCount);
    }
  }

  toggleSub1() {
    if (this.sub1 && !this.sub1.closed) {
      this.sub1.unsubscribe();
      this.sub1 = undefined;
      this.sub1Value.set(null);
      this.addLog('Subscriber 1 unsubscribed');
    } else {
      this.sub1 = this.cartCount$.subscribe((value) => {
        this.sub1Value.set(value);
        this.addLog(`Subscriber 1: ${value}`);
      });
    }
  }

  toggleSub2() {
    if (this.sub2 && !this.sub2.closed) {
      this.sub2.unsubscribe();
      this.sub2 = undefined;
      this.sub2Value.set(null);
      this.addLog('Subscriber 2 unsubscribed');
    } else {
      this.sub2 = this.cartCount$.subscribe((value) => {
        this.sub2Value.set(value);
        this.addLog(`Subscriber 2: ${value}`);
      });
    }
  }

  resetDemo() {
    this.sub1?.unsubscribe();
    this.sub2?.unsubscribe();
    this.sub1 = undefined;
    this.sub2 = undefined;

    this.cartCount$ = new BehaviorSubject<number>(0);
    this.currentCount.set(0);
    this.sub1Value.set(null);
    this.sub2Value.set(null);
    this.logs.set([]);
  }

  private addLog(message: string) {
    console.log(message);
    this.logs.update((prev) => [...prev, message]);
  }

  ngOnDestroy() {
    this.sub1?.unsubscribe();
    this.sub2?.unsubscribe();
    this.cartCount$.complete();
  }
}
