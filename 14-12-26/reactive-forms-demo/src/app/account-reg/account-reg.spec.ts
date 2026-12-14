// import { ComponentFixture, TestBed } from '@angular/core/testing';
// import { AccountRegistration } from './account-reg';

// describe('AccountRegistration', () => {
//   let component: AccountRegistration;
//   let fixture: ComponentFixture<AccountRegistration>;

//   beforeEach(async () => {
//     await TestBed.configureTestingModule({
//       imports: [AccountRegistration],
//     }).compileComponents();

//     fixture = TestBed.createComponent(AccountRegistration);
//     component = fixture.componentInstance;
//     await fixture.whenStable();
//   });

//   it('should create', () => {
//     expect(component).toBeTruthy();
//   });

//   it('rejects usernames containing whitespace', () => {
//     const username = component.registrationForm.controls.username;
//     username.setValue('rahul sharma');

//     expect(username.hasError('spacesNotAllowed')).toBe(true);
//     expect(component.registrationForm.invalid).toBe(true);
//   });

//   it('accepts only a ten-digit phone number', () => {
//     const phoneNumber = component.registrationForm.controls.phoneNumber;

//     phoneNumber.setValue('123456789');
//     expect(phoneNumber.invalid).toBe(true);

//     phoneNumber.setValue('1234567890');
//     expect(phoneNumber.valid).toBe(true);

//     phoneNumber.setValue('12345abc90');
//     expect(phoneNumber.invalid).toBe(true);
//   });

//   it('requires matching passwords before registration is valid', () => {
//     component.registrationForm.controls.username.setValue('rahulsharma');
//     component.registrationForm.controls.phoneNumber.setValue('1234567890');
//     component.registrationForm.controls.password.setValue('Angular123');
//     component.registrationForm.controls.confirmPassword.setValue('Angular456');

//     expect(component.registrationForm.hasError('passwordMismatch')).toBe(true);

//     component.registrationForm.controls.confirmPassword.setValue('Angular123');

//     expect(component.registrationForm.valid).toBe(true);
//   });
// });
