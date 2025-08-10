// File: C:\Users\USER\demo-ecommerce-monorepo\apps\frontend\src\app\features\authentication\pages\register\register.component.ts
import type { OnInit } from '@angular/core';
import {
  ChangeDetectionStrategy,
  Component,
  CUSTOM_ELEMENTS_SCHEMA,
  DestroyRef,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, type FormControl, type FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { NgOptimizedImage } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, EMPTY, merge } from 'rxjs';
import { AUTH_URLS, ROOT_URLS } from '~core/constants/urls.constants';
import { emailValidator } from '~core/validators/email.validator';
import { passwordValidator } from '~core/validators/password.validator';
import { SlInputControlDirective } from '~core/directives/sl-input-control.directive';
import { AppSlCheckboxControlDirective } from '~core/directives/sl-checkbox-control.directive';
import { AppSlSelectControlDirective } from '~core/directives/sl-select-control.directive';
import { SlInputIconFocusDirective } from '~core/directives/sl-input-icon-focus.directive';
import { LowercaseDirective } from '~core/directives/lowercase.directive';
import { TrimDirective } from '~core/directives/trim.directive';
import { AlertStore } from '~core/services/ui/alert.store';
import { AuthenticationService } from '../../services/authentication.service';
import { translations } from '../../../../../locale/translations';

import '@shoelace-style/shoelace/dist/components/button/button.js';
import '@shoelace-style/shoelace/dist/components/input/input.js';
import '@shoelace-style/shoelace/dist/components/icon/icon.js';
import '@shoelace-style/shoelace/dist/components/checkbox/checkbox.js';
import '@shoelace-style/shoelace/dist/components/select/select.js';
import '@shoelace-style/shoelace/dist/components/option/option.js';

// Define form types
type RegisterFormGroup = FormGroup<{
  name: FormControl<string | null>;
  email: FormControl<string | null>;
  password: FormControl<string | null>;
  confirmPassword: FormControl<string | null>;
  telephoneNumber: FormControl<string | null>;
  address: FormControl<string | null>;
  role: FormControl<string | null>;
  terms: FormControl<boolean | null>;
}>;

type RegisterFormValue = {
  name: string | null;
  email: string | null;
  password: string | null;
  confirmPassword: string | null;
  telephoneNumber: string | null;
  address: string | null;
  role: string | null;
  terms: boolean | null;
};

type RegisterFormState = {
  isLoading: boolean;
  isSubmitted: boolean;
  isRegistrationCompleted: boolean;
  passwordsMatch: boolean;
};

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterModule,
    ReactiveFormsModule,
    NgOptimizedImage,
    SlInputControlDirective,
    AppSlCheckboxControlDirective,
    AppSlSelectControlDirective,
    SlInputIconFocusDirective,
    LowercaseDirective,
    TrimDirective,
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class RegisterComponent implements OnInit {
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthenticationService);
  private readonly alertStore = inject(AlertStore);
  private readonly destroyRef = inject(DestroyRef);

  readonly translations = translations;
  readonly authUrls = AUTH_URLS;
  readonly registerForm = this.createRegisterForm();
  readonly formControls = {
    name: this.registerForm.controls.name,
    email: this.registerForm.controls.email,
    password: this.registerForm.controls.password,
    confirmPassword: this.registerForm.controls.confirmPassword,
    telephoneNumber: this.registerForm.controls.telephoneNumber,
    address: this.registerForm.controls.address,
    role: this.registerForm.controls.role,
    terms: this.registerForm.controls.terms,
  };
  readonly formState = signal<RegisterFormState>({
    isLoading: false,
    isSubmitted: false,
    isRegistrationCompleted: false,
    passwordsMatch: false,
  });

  ngOnInit() {
    merge(this.formControls.password.valueChanges, this.formControls.confirmPassword.valueChanges)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.checkPasswords();
      });
  }

  sendForm(): void {
    this.updateFormState({ isSubmitted: true });
  
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
  
    const formValue = this.registerForm.getRawValue();
    if (!formValue.name || !formValue.email || !formValue.password || !formValue.telephoneNumber || !formValue.address || !formValue.role || formValue.terms !== true) {
      this.handleRegistrationError();
      return;
    }
  
    this.updateFormState({ isLoading: true });
  
    this.authService
      .register({
        name: formValue.name,
        email: formValue.email,
        password: formValue.password,
        telephoneNumber: formValue.telephoneNumber,
        address: formValue.address,
        role: formValue.role,
      })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(() => {
          this.handleRegistrationError();
          return EMPTY;
        }),
      )
      .subscribe(() => {
        this.handleRegistrationSuccess();
      });
  }
  private createRegisterForm(): RegisterFormGroup {
    return this.formBuilder.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.minLength(4), emailValidator()]],
      password: ['', [Validators.required, passwordValidator()]],
      confirmPassword: ['', [Validators.required, passwordValidator()]],
      telephoneNumber: ['', [Validators.required, Validators.minLength(10)]],
      address: ['', [Validators.required, Validators.minLength(5)]],
      role: ['', [Validators.required]],
      terms: [false, [Validators.requiredTrue]],
    });
  }

  private checkPasswords(): void {
    const password = this.formControls.password.value;
    const confirmPassword = this.formControls.confirmPassword.value;
    const passwordsMatch = password === confirmPassword && password !== null && confirmPassword !== null;
    this.updateFormState({ passwordsMatch });
    if (passwordsMatch) {
      this.formControls.confirmPassword.setErrors(null);
    } else {
      this.formControls.confirmPassword.setErrors({ notEqual: true });
    }
  }

  private handleRegistrationSuccess() {
    this.updateFormState({ isRegistrationCompleted: true });
    void this.router.navigate([ROOT_URLS.myPokedex]);
  }

  private handleRegistrationError(): void {
    this.alertStore.createErrorAlert(translations.genericErrorAlert);
    this.updateFormState({ isLoading: false });
  }

  private updateFormState(updates: Partial<RegisterFormState>): void {
    this.formState.update((state) => ({ ...state, ...updates }));
  }
}