import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'discount'
})
export class DiscountPipe implements PipeTransform {

  transform(price: number, discountPercent: number = 10): number {

    if (price === null || price === undefined || isNaN(price) || price < 0) {
      return 0;
    }

    const discountAmount = (price * discountPercent) / 100;

    return price - discountAmount;

  }

}