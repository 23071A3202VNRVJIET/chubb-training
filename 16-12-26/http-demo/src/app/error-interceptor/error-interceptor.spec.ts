import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ErrorInterceptor } from './error-interceptor';

describe('ErrorInterceptor', () => {
  let component: ErrorInterceptor;
  let fixture: ComponentFixture<ErrorInterceptor>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ErrorInterceptor],
    }).compileComponents();

    fixture = TestBed.createComponent(ErrorInterceptor);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
