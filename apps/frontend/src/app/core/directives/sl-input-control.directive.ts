// File: C:\Users\USER\demo-ecommerce-monorepo\apps\frontend\src\app\core\directives\sl-input-control.directive.ts
import { Directive, ElementRef, HostListener, forwardRef, inject } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Directive({
  selector: 'sl-input[formControlName],sl-input[formControl],sl-input[ngModel]',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => SlInputControlDirective),
      multi: true,
    },
  ],
})
export class SlInputControlDirective implements ControlValueAccessor {
  private readonly el = inject(ElementRef);
  private onChange: (value: string) => void = () => {};
  private onTouched: () => void = () => {};

  @HostListener('sl-input', ['$event'])
  onInput(event: CustomEvent) {
    const value = this.el.nativeElement.value;
    this.onChange(value);
  }

  @HostListener('sl-blur')
  onBlur() {
    this.onTouched();
  }

  writeValue(value: string): void {
    this.el.nativeElement.value = value || '';
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.el.nativeElement.disabled = isDisabled;
  }
}