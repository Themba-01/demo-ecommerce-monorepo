import type { FormControl, FormGroup } from '@angular/forms';
import type { WritableSignal } from '@angular/core';

export type RegisterFormGroup = FormGroup<{
  name: FormControl<string>;
  email: FormControl<string>;
  password: FormControl<string>;
  confirmPassword: FormControl<string>;
  telephoneNumber: FormControl<string>;
  address: FormControl<string>;
  role: FormControl<string>;
  terms: FormControl<boolean>;
}>;

export type RegisterFormValue = {
  name: string;
  email: string;
  password: string;
  confirmPassword: string;
  telephoneNumber: string;
  address: string;
  role: string;
  terms: boolean;
};

export type RegisterFormState = {
  isLoading: boolean;
  isSubmitted: boolean;
  isRegistrationCompleted: boolean;
  passwordsMatch: boolean;
};