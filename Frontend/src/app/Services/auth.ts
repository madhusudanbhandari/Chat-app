import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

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
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private apiUrl = 'https://localhost:7250/api/User';

  constructor(private http: HttpClient) {}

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
    );
  }
}