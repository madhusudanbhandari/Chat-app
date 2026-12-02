
import { Component } from '@angular/core';

import {
  FormBuilder,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

import { RouterLink, Router } from '@angular/router';
import { Auth } from '../../Services/auth';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  loginForm;

  constructor(
    private fb: FormBuilder,
    private authService: Auth,
    private router: Router
  ) {

    this.loginForm = this.fb.nonNullable.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });

  }

  onSubmit(): void {

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const loginData = this.loginForm.getRawValue();

    this.authService.login(loginData).subscribe({

      next: (response) => {

        console.log('Login successful');

        console.log(
          'Session saved:',
          this.authService.isLoggedIn()
        );

        if (this.authService.isLoggedIn()) {
          this.router.navigate(['/posts']);
        } else {
          console.error('JWT session was not saved.');
        }

      },

      error: (error) => {

        console.error('Login failed:', error);

        alert(
          error.error?.message || 'Invalid email or password'
        );

      }

    });

  }

}
