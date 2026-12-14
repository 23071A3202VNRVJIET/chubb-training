import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CustomerAddress } from './customer-address';

describe('CustomerAddress', () => {
  let component: CustomerAddress;
  let fixture: ComponentFixture<CustomerAddress>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerAddress],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerAddress);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('limits the address list to five entries', () => {
    while (component.addresses.length < component.maxAddresses) {
      component.addAddress();
    }

    component.addAddress();

    expect(component.addresses.length).toBe(5);
  });

  it('clears all addresses', () => {
    component.addAddress();

    component.clearAllAddresses();

    expect(component.addresses.length).toBe(0);
  });

  it('requires a valid ten-digit mobile number', () => {
    const mobile = component.addressForm.controls.mobile;

    mobile.setValue('9876543210');
    expect(mobile.valid).toBe(true);

    mobile.setValue('12345');
    expect(mobile.valid).toBe(false);
  });
});
