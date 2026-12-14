import { Component } from '@angular/core';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs.html',
  styleUrl: './rxjs.css'
})
export class RxjsDemo {

  // startObservable() {

  //   let observable = new Observable<number>(subscriber => {

  //     subscriber.next(10);
  //     subscriber.next(20);
  //     subscriber.next(30);
  //     subscriber.next(40);

  //     subscriber.complete();

  //   });

  //   observable.subscribe(value => { // Youtube Subscribe Button
  //     console.log(value);
  //   });

  // }

  startObservable() {

  console.log('Step 1: Creating Observable');

  let observable = new Observable<number>(subscriber => {

    console.log('Step 3: Observable started');

    subscriber.next(10);
    subscriber.next(20);
    subscriber.next(30);
    subscriber.next(40);

    subscriber.complete();

  });

  console.log('Step 2: Subscribing');

  observable.subscribe(value => {
    console.log('Received:', value);
  });

  console.log('Step 4: Finished');

}

}