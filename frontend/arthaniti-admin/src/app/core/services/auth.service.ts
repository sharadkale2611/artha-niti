import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, firstValueFrom, from } from 'rxjs';

import { environment } from '../../../environments/environment';
import type {
  AuthApiResponse,
  AuthResponse,
  LoginRequest,
  StoredUser,
} from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/Auth`;
  private readonly lockName = 'arthaniti-admin-auth-session';

  login(request: LoginRequest): Observable<AuthResponse> {
    return from(
      this.withSessionLock(async () => {
        const response = await firstValueFrom(
          this.http.post<AuthApiResponse>(`${this.apiUrl}/login`, request)
        );

        return this.storeSession(response);
      })
    );
  }

  getAccessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

  getStoredUser(): StoredUser | null {
    const raw = localStorage.getItem('user');
    if (!raw) return null;

    try {
      return JSON.parse(raw) as StoredUser;
    } catch {
      return null;
    }
  }

  isAuthenticated(): boolean {
    return !!this.getAccessToken();
  }

  // hasAdminRole(): boolean {
  //   return this.getStoredUser()?.roles?.includes('SuperAdmin') ?? false;
  // }
  hasSuperAdminRole(): boolean {
    const roles = this.getStoredUser()?.roles ?? [];

    return roles.includes('SuperAdmin');
  }

  hasAdminRole(): boolean {
    const roles = this.getStoredUser()?.roles ?? [];

    return roles.includes('Admin') &&
          !roles.includes('SuperAdmin');
  }

  hasStaffRole(): boolean {
    const roles = this.getStoredUser()?.roles ?? [];

    return roles.includes('STAFF');
  }

  refreshSession(failedAccessToken: string): Observable<string> {
    return from(
      this.withSessionLock(async () => {
        const currentToken = this.getAccessToken();
        const refreshToken = localStorage.getItem('refreshToken');

        if (!currentToken || !refreshToken) {
          throw new Error('Please sign in again.');
        }

        // Another request may have refreshed the session while this one waited.
        if (currentToken !== failedAccessToken) {
          return currentToken;
        }

        const response = await firstValueFrom(
          this.http.post<AuthApiResponse>(
            `${this.apiUrl}/refresh-token`,
            { refreshToken }
          )
        );

        if (
          this.getAccessToken() !== currentToken ||
          localStorage.getItem('refreshToken') !== refreshToken
        ) {
          throw new Error('The session changed during refresh.');
        }

        return this.storeSession(response).token;
      })
    );
  }

  signOut(): Observable<void> {
    return from(
      this.withSessionLock(async () => {
        const refreshToken = localStorage.getItem('refreshToken');

        try {
          if (refreshToken) {
            await firstValueFrom(
              this.http.post(`${this.apiUrl}/logout`, { refreshToken })
            );
          }
        } finally {
          if (localStorage.getItem('refreshToken') === refreshToken) {
            this.logout();
          }
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
  }

  private storeSession(response: AuthApiResponse): AuthResponse {
    const session = response?.data;

    if (!response?.success || !session?.token || !session.refreshToken) {
      throw new Error(
        response?.message || 'The API returned an incomplete session.'
      );
    }

    const { token, refreshToken, ...user } = session;

    localStorage.setItem('accessToken', token);
    localStorage.setItem('refreshToken', refreshToken);
    localStorage.setItem('user', JSON.stringify(user));

    return session;
  }

  private withSessionLock<T>(action: () => Promise<T>): Promise<T> {
    if (navigator.locks) {
      return navigator.locks.request(this.lockName, action);
    }

    return action();
  }
}