
import { Component, inject } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { TokenService } from '../services/token.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  private readonly formBuilder = inject(NonNullableFormBuilder);
  private readonly authService = inject(AuthService);
  private readonly tokenService = inject(TokenService);
  private readonly router = inject(Router);

  readonly loginForm = this.formBuilder.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  statusMessage = '';

  submitLogin(): void {
    this.statusMessage = '';

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const formValue = this.loginForm.getRawValue();

    this.authService.login({
      Email: formValue.email,
      Password: formValue.password,
    }).subscribe({
      next: (response) => {
        this.tokenService.saveToken(response.token);
        this.statusMessage = 'Login successful!';
        this.router.navigate(['/products']);
      },
      error: (error) => {
        this.statusMessage =
          error.error?.message ||
          'Login failed. Please check your credentials.';
      },
    });
  }
}
