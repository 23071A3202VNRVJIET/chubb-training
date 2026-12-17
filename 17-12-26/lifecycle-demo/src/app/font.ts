import { Directive, signal, input } from '@angular/core';

@Directive({
  selector: '[appFont]',
  host: {
    '(mouseenter)': 'isHovered.set(true)',
    '(mouseleave)': 'isHovered.set(false)',
    '[style.fontSize]': 'isHovered() ? appFont() : null'
  }
})
export class Font {

  appFont = input('20px');

  isHovered = signal(false);

}