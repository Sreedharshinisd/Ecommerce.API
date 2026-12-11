
import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  private readonly formBuilder = inject(NonNullableFormBuilder);
  private readonly authService = inject(AuthService);

  readonly registerForm = this.formBuilder.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  statusMessage = '';

  submitRegistration(): void {
    this.statusMessage = '';

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const formValue = this.registerForm.getRawValue();

    this.authService.register({
      FullName: formValue.fullName,
      Email: formValue.email,
      Password: formValue.password,
    }).subscribe({
      next: (response) => {
        this.statusMessage = response.message;
        this.registerForm.reset();
      },
      error: (error) => {
        this.statusMessage =
          error.error?.message || 'Registration failed. Please try again.';
      },
    });
  }
}
