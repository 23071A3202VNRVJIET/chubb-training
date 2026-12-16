import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LoggingInterceptor } from './logging-interceptor';

describe('LoggingInterceptor', () => {
  let component: LoggingInterceptor;
  let fixture: ComponentFixture<LoggingInterceptor>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoggingInterceptor],
    }).compileComponents();

    fixture = TestBed.createComponent(LoggingInterceptor);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
