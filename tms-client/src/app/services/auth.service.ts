import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment';

export interface TmsUser {
  displayName: string;
  role: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private readonly baseAuthUrl = `${environment.apiUrl}/auth`;

  // Reactive state signal to track the authenticated profile securely
  currentUser = signal<TmsUser | null>(null);

  // Check structural role capabilities reactively
  hasRole(role: string): boolean {
    const user = this.currentUser();
    return user?.role === role || user?.role === 'Admin';
  }

  async login(credentials: LoginRequest): Promise<void> {
    // 1. Submit credentials — the .NET server responds with a secure Set-Cookie header
    await firstValueFrom(
      this.http.post<void>(`${this.baseAuthUrl}/login`, credentials)
    );

    // 2. Query user profile — browser automatically shares the newly saved cookie back
    const user = await firstValueFrom(
      this.http.get<TmsUser>(`${this.baseAuthUrl}/me`)
    );

    this.currentUser.set(user);
  }
}
