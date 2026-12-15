//version-17

import { Component } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs.html',
  styleUrl: './rxjs.css'
})
export class RxjsDemo {

  startObservable() {

    let subject = new BehaviorSubject<number>(0);

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

    subject.next(10);
    subject.next(20);

    subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });

    subject.next(30);
    subject.next(40);

    subject.complete();

  }

}



// --------------------------------------------------


//verison-16

// import { Component, OnDestroy } from '@angular/core';
// import { Subject, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo implements OnDestroy {

//   notifications = new Subject<string>();

//   user1?: Subscription;
//   user2?: Subscription;

//   subscribeUser1() {

//     this.user1?.unsubscribe();

//     this.user1 = this.notifications.subscribe(message => {
//       console.log('User 1:', message);
//     });

//   }

//   subscribeUser2() {

//     this.user2?.unsubscribe();

//     this.user2 = this.notifications.subscribe(message => {
//       console.log('User 2:', message);
//     });

//   }

//   sendNotification() {

//     this.notifications.next('New order received');

//   }

//   unsubscribeUser1() {

//     this.user1?.unsubscribe();

//   }

//   unsubscribeUser2() {

//     this.user2?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.user1?.unsubscribe();
//     this.user2?.unsubscribe();
//     this.notifications.complete();

//   }

// }


// -----------------------------------------


// version-13--> using interval and take
// import { Component } from '@angular/core';
// import { of, interval, take, filter, map } from 'rxjs';

// @Component ({
// selector: 'app-rxjs-demo',
// imports: [],
// templateUrl: './rxjs.html',
// styleUrl: './rxjs.css'
// })

// export class RxjsDemo {

//   //if api this block will be executed


// startObservable() {

// interval(1000).pipe(

// take(5)

// ).subscribe({

// next: value => console.log(value),

// complete: () => console. log('Completed')

// });
// }
// }

//write the interval in the catch block of api calling logic


// ------------------------------------------------

//version-12-->with filter


// import { Component } from '@angular/core';
// import {map, of,filter } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })

// export class RxjsDemo {

// startObservable() {

// let observable = of(100, 201, 300, 400);
// observable.pipe(

// filter(value => value % 2 === 0)

// ).subscribe(value => {

// console.log(value);

// });

// }
//}

// -----------------------------------------------

//version-11-->dynamic time changes

// import { Component } from '@angular/core';
// import {map, of } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })

// export class RxjsDemo {

// startObservable() {

// let observable = of(100, 200, 300, 400);
// observable.pipe(

// // attach operators to the ob

// map(price => price + price * 0.18)

// ).subscribe(value => {

// console.log(value);

// });

// }
// }
//VERSION-10---COMBINATION OF TIMER AND INTERVAL

// import { Component, OnDestroy } from '@angular/core';
// import { timer, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo implements OnDestroy {

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     console.log('Started');

//     this.subscription = timer(3000, 1000).subscribe({

//       next: value => console.log('Timer fired:', value), // incremented by 1 every second after the initial delay of 3 seconds

//       error: err => console.log('Error:', err),

//       complete: () => console.log('Completed')

//     });

//   }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.stopObservable();

//   }

// }

// ----------------------------------------------


//VERSION-9

// import { Component } from '@angular/core';
// import { timer, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo {

//   subscription?: Subscription;

//   startObservable() {

//   console.log('Started');

//   timer(5000).subscribe({

//     next: value => console.log('Timer fired:', value),

//     complete: () => console.log('Completed')

//   });

// }

//   stopObservable() {
//     this.subscription?.unsubscribe();
//   }

// }

// --------------------------------------------------
//verSION-8

// import { Component, signal, OnDestroy } from '@angular/core';
// import { of, from, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo implements OnDestroy {

//   counter = signal(0);

//   subscription?: Subscription;

//   startObservable() {

//   let employees = ['Rahul', 'Priya', 'David', 'Sneha'];

//   let observable = from(employees);

//   observable.subscribe({

//     next: value => console.log(value),

//     complete: () => console.log('Completed')

//   });

// }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.stopObservable();

//   }

// }
// -----------------------------------------

//version-7

// import { Component, signal, OnDestroy } from '@angular/core';
// import { of, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo implements OnDestroy {

//   counter = signal(0);

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     let observable = of(10, 20, 30, 40); // next and complete will be called immediately after subscription

//     this.subscription = observable.subscribe({

//       next: value => {
//         console.log(value);
//         this.counter.set(value);
//       },

//       error: err => {
//         console.log('Error:', err);
//       },

//       complete: () => {
//         console.log('Completed');
//       }

//     });

//   }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.stopObservable();

//   }

// }

// -------------------------------------


//VERSION-6--->ngOne

// import { Component, signal, OnDestroy } from '@angular/core';
// import { interval, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo implements OnDestroy {

//   counter = signal(0);

//   subscription?: Subscription;

//   startCounter() {

//     this.subscription?.unsubscribe();

//     this.subscription = interval(1000).subscribe(value => {

//       this.counter.set(value + 1);

//       console.log('Counter:', this.counter());

//     });

//   }

//   stopCounter() {

//     this.subscription?.unsubscribe();

//     console.log('Subscription stopped');

//   }

//   resetCounter() {

//     this.stopCounter();

//     this.counter.set(0);

//   }

//   // Home (100 images)      Todays Deals   About Us   Contact Us

//   ngOnDestroy() { // Lifecycle hook called when the component is destroyed

//     // unload all the 100 images and free up memory
//     console.log('Component is being destroyed');

//     this.stopCounter();

//   }

// }



// ---------------------------------------------

//VERSION-5-- LIVE TEMPERATURE MONITORING

// import { Component } from '@angular/core';
// import { Observable, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo {

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     let observable = new Observable<number>(subscriber => {

//       let timer = setInterval(() => {

//         let temperature = Math.floor(Math.random() * 15) + 20;

//         subscriber.next(temperature);

//       }, 1000);

//       return () => {
//         clearInterval(timer); // SetInterval, ClearInterval, SetTimeout, ClearTimeout, SetImmediate, ClearImmediate, RequestAnimationFrame, CancelAnimationFrame
//         console.log('Sensor stopped');
//       };

//     });

//     this.subscription = observable.subscribe({

//       next: temperature => {
//         console.log('Temperature:', temperature);
//       },

//       error: err => {
//         console.log('Error:', err);
//       },

//       complete: () => {
//         console.log('Completed');
//       }

//     });

//   }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

// }

// ------------------------------------------------

//VERSION-4
// import { Component } from '@angular/core';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo {

//   startObservable() {

//   let observable = new Observable<number>(subscriber => {

//     subscriber.next(1500);
//     subscriber.next(1550);
//     subscriber.next(1480);

//     subscriber.error('Connection to server lost');

//   });

//   observable.subscribe({

//     next: price => {
//       console.log('Current stock price:', price);
//     },

//     error: err => {
//       console.log('Connection failed:', err);
//     },

//     complete: () => {
//       console.log('Market closed');
//     }

//   });

// }

// }


// --------------------------------------------------

//VERSION-3
// import { Component } from '@angular/core';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo {

//   startObservable() {

//   let observable = new Observable<number>(subscriber => {

//     subscriber.next(10);
//     subscriber.next(20);

//     // Simulating an error condition
//     // Uncomment the following line to simulate an error
//      subscriber.error('Something went wrong!');
//     subscriber.next(30);

//     subscriber.complete();

//   });

//   observable.subscribe({

//     next: value => {
//       console.log('Received:', value);
//     },

//     error: err => {
//       console.log('Error:', err);
//     },

//     complete: () => {
//       console.log('Execution completed');
//     }

//   });

// }

//   }


// --------------------------------------------
//VERSION-2
// import { Component } from '@angular/core';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   startObservable() {

//   let observable = new Observable<number>(subscriber => {

//     // SetTimeout has TWO parameters, 
//     // first is the callback function and 
//     // second is the time in milliseconds 

//     setTimeout(() => {
//       subscriber.next(10);
//     }, 1000); 
//     setTimeout(() => {
//       subscriber.next(20);
//     }, 2000);

//     setTimeout(() => {
//       subscriber.next(30);
//     }, 3000);

//     setTimeout(() => {
//       subscriber.next(40);
//       subscriber.complete();
//     }, 4000);

//   });


//   observable.subscribe(value => {
//     console.log('Received:', value);
//   });

//   console.log('Subscription started');

// }

//   }

// -----------------------------------------------

//VERSION-1
// import { Component } from '@angular/core';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs.html',
//   styleUrl: './rxjs.css'
// })
// export class RxjsDemo {

//   // startObservable() {

//   //   let observable = new Observable<number>(subscriber => {

//   //     subscriber.next(10);
//   //     subscriber.next(20);
//   //     subscriber.next(30);
//   //     subscriber.next(40);

//   //     subscriber.complete();

//   //   });

//   //   observable.subscribe(value => { // Youtube Subscribe Button
//   //     console.log(value);
//   //   });

//   // }

//   startObservable() {

//   console.log('Step 1: Creating Observable');

//   let observable = new Observable<number>(subscriber => {

//     console.log('Step 3: Observable started');

//     subscriber.next(10);
//     subscriber.next(20);
//     subscriber.next(30);
//     subscriber.next(40);

//     subscriber.complete();

//   });

//   console.log('Step 2: Subscribing');

//   observable.subscribe(value => {
//     console.log('Received:', value);
//   });

//   console.log('Step 4: Finished');

// }

// }