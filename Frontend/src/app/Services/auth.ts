
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

export interface AddUserDto {
  name: string;
  email: string;
  password: string;
}

export interface LoginUserDto {
  email: string;
  password: string;
}

export interface UserResponse {
  id: number;
  name: string;
  email: string;
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private apiUrl = 'https://localhost:7250/api/User';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  register(dto: AddUserDto): Observable<UserResponse> {
    return this.http.post<UserResponse>(
      `${this.apiUrl}/add-user`,
      dto
    );
  }

  login(dto: LoginUserDto): Observable<UserResponse> {
    return this.http.post<UserResponse>(
      `${this.apiUrl}/login-user`,
      dto
    ).pipe(
      tap(response => {
        this.saveSession(response.token, response.id);
        sessionStorage.setItem('userName', response.name);
        sessionStorage.setItem('userEmail', response.email);
      })
    );
  }

  saveSession(token: string, userId: number): void {
    // Remove any previous localStorage session
    localStorage.removeItem('token');

    sessionStorage.setItem('token', token);
    sessionStorage.setItem('userId', userId.toString());
  }

  getToken(): string | null {
    return sessionStorage.getItem('token');
  }

  getUserId(): number | null {
    const id = sessionStorage.getItem('userId');
    return id ? Number(id) : null;
  }

  getUserName(): string | null {
    return sessionStorage.getItem('userName');
  }

  getUserEmail(): string | null {
    return sessionStorage.getItem('userEmail');
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  logout(): void {

    sessionStorage.removeItem('token');
    sessionStorage.removeItem('userId');

    localStorage.removeItem('token');

    this.router.navigate(['/login']);
  }
}
