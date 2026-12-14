import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EmpExperience } from './emp-experience';

describe('EmpExperience', () => {
  let component: EmpExperience;
  let fixture: ComponentFixture<EmpExperience>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmpExperience],
    }).compileComponents();

    fixture = TestBed.createComponent(EmpExperience);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('adds and removes experience entries and updates the company total', () => {
    component.addExperience();
    expect(component.totalCompanies).toBe(2);

    component.removeExperience(0);
    expect(component.totalCompanies).toBe(1);
  });

  it('calculates total years of experience', () => {
    component.experiences.at(0).controls.years.setValue(3);
    component.addExperience();
    component.experiences.at(1).controls.years.setValue(4);

    expect(component.totalExperience).toBe(7);
  });
});
