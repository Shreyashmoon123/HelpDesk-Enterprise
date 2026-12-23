import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, map, of, tap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthResponse, AuthSession, LoginRequest } from '../../shared/models/auth.models';
import { UserRoleResponse } from '../../shared/models/organization.models';

const SESSION_KEY = 'helpdesk_auth_session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiUrl = `${environment.apiUrl}/Auth`;

  private readonly sessionSignal = signal<AuthSession | null>(this.loadSession());

  readonly session = this.sessionSignal.asReadonly();
  readonly isAuthenticated = computed(() => {
    const s = this.sessionSignal();
    return Boolean(s?.accessToken && s?.refreshToken);
  });
  readonly currentUserId = computed(() => this.sessionSignal()?.userId ?? '');
  readonly currentUserName = computed(() => this.sessionSignal()?.fullName ?? '');
  readonly currentUserEmail = computed(() => this.sessionSignal()?.email ?? '');
  readonly currentUserRoles = computed(() => this.sessionSignal()?.roles ?? []);

  readonly userInitials = computed(() => {
    const name = this.currentUserName().trim();
    if (!name) return 'HD';
    const parts = name.split(/\s+/);
    return parts.slice(0, 2).map((p) => p[0]?.toUpperCase() ?? '').join('');
  });

  login(request: LoginRequest): Observable<AuthSession> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, request).pipe(
      map((res) => this.persistSession(res)),
      tap((session) => {
        this.loadCurrentUserRoles(session.userId);
      }),
    );
  }

  refreshToken(): Observable<AuthSession> {
    const current = this.sessionSignal();
    if (!current?.refreshToken) {
      return throwError(() => new Error('No refresh token available.'));
    }

    return this.http
      .post<AuthResponse>(`${this.apiUrl}/refresh`, { refreshToken: current.refreshToken })
      .pipe(
        map((res) => this.persistSession(res, current.roles)),
        catchError((err) => {
          this.clearSession();
          return throwError(() => err);
        }),
      );
  }

  logout(redirectToLogin = true): void {
    const current = this.sessionSignal();
    if (current?.refreshToken) {
      this.http
        .post(`${this.apiUrl}/logout`, { refreshToken: current.refreshToken })
        .pipe(catchError(() => of(null)))
        .subscribe();
    }
    this.clearSession();
    if (redirectToLogin) {
      this.router.navigate(['/login']);
    }
  }

  getAccessToken(): string | null {
    return this.sessionSignal()?.accessToken ?? null;
  }

  hasRole(roleName: string): boolean {
    const roles = this.sessionSignal()?.roles ?? [];
    return roles.some((r) => r.toLowerCase() === roleName.toLowerCase());
  }

  hasAnyRole(roleNames: string[]): boolean {
    const roles = this.sessionSignal()?.roles ?? [];
    if (roles.length === 0) return true;
    return roleNames.some((name) => roles.some((r) => r.toLowerCase() === name.toLowerCase()));
  }

  isAccessTokenExpired(): boolean {
    const s = this.sessionSignal();
    if (!s?.accessTokenExpiresAt) return true;
    return new Date(s.accessTokenExpiresAt).getTime() <= Date.now() + 10_000;
  }

  clearSession(): void {
    localStorage.removeItem(SESSION_KEY);
    this.sessionSignal.set(null);
  }

  private loadCurrentUserRoles(userId: string): void {
    if (!userId) return;
    this.http
      .get<UserRoleResponse[]>(`${environment.apiUrl}/Roles/users/${userId}`)
      .pipe(catchError(() => of([])))
      .subscribe((userRoles) => {
        if (userRoles.length === 0) return;
        const current = this.sessionSignal();
        if (!current || current.userId !== userId) return;
        const updated: AuthSession = {
          ...current,
          roles: userRoles.map((r) => r.roleName),
        };
        localStorage.setItem(SESSION_KEY, JSON.stringify(updated));
        this.sessionSignal.set(updated);
      });
  }

  private persistSession(res: AuthResponse, existingRoles: string[] = []): AuthSession {
    const session: AuthSession = {
      accessToken: res.accessToken,
      refreshToken: res.refreshToken,
      accessTokenExpiresAt: res.accessTokenExpiresAt,
      refreshTokenExpiresAt: res.refreshTokenExpiresAt,
      userId: res.userId,
      email: res.email,
      fullName: res.fullName,
      roles: existingRoles,
    };
    localStorage.setItem(SESSION_KEY, JSON.stringify(session));
    this.sessionSignal.set(session);
    return session;
  }

  private loadSession(): AuthSession | null {
    try {
      const raw = localStorage.getItem(SESSION_KEY);
      if (!raw) return null;
      const parsed = JSON.parse(raw) as AuthSession;
      if (!parsed.accessToken || !parsed.refreshToken) return null;
      if (new Date(parsed.refreshTokenExpiresAt).getTime() <= Date.now()) {
        localStorage.removeItem(SESSION_KEY);
        return null;
      }
      return parsed;
    } catch {
      localStorage.removeItem(SESSION_KEY);
      return null;
    }
  }
}
