import { Injectable, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, of, Subscription } from 'rxjs';
import { map, tap, delay, finalize } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';
import { ApplicationUser } from '../models/application-user';
import { CreateUser } from '../models/user.model';

interface LoginResult {
  email: string;
  role: string;
  originalEmail: string;
  accessToken: string;
  refreshToken: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService implements OnDestroy {
  private readonly apiUrl = `${environment.apiUrl}/api/auth`;
  private readonly STORAGE_KEYS = {
    ACCESS_TOKEN: 'access_token',
    REFRESH_TOKEN: 'refresh_token',
    LOGIN_EVENT: 'login-event',
    LOGOUT_EVENT: 'logout-event'
  } as const;

  private timer?: Subscription;
  private _user = new BehaviorSubject<ApplicationUser | null | undefined>(undefined);
  user$ = this._user.asObservable();

  constructor(private router: Router, private http: HttpClient) {
    window.addEventListener('storage', this.storageEventListener.bind(this));
    setTimeout(() => this.initializeAuth(), 0);
  }

  ngOnDestroy(): void {
    window.removeEventListener('storage', this.storageEventListener.bind(this));
    this.stopTokenTimer();
  }

  login(email: string, password: string): Observable<LoginResult> {
    return this.http
      .post<LoginResult>(`${this.apiUrl}/login`, { email, password })
      .pipe(
        map((response) => {
          this.setUser(response);
          this.setLocalStorage(response);
          this.startTokenTimer();
          return response;
        })
      );
  }

  logout(): void {
    this.http
      .post(`${this.apiUrl}/logout`, {})
      .pipe(
        finalize(() => {
          this.clearLocalStorage();
          this._user.next(null);
          this.stopTokenTimer();
          this.router.navigate(['login']);
        })
      )
      .subscribe();
  }

  registerUser(command: CreateUser): Observable<string> {
    return this.http.post<string>(`${environment.apiUrl}/api/auth/register`, command);
  }

  refreshToken(): Observable<LoginResult | null> {
    const refreshToken = localStorage.getItem(this.STORAGE_KEYS.REFRESH_TOKEN);
    
    if (!refreshToken) {
      this.clearLocalStorage();
      return of(null);
    }

    return this.http
      .post<LoginResult>(`${this.apiUrl}/refresh-token`, { refreshToken })
      .pipe(
        map((response) => {
          this.setUser(response);
          this.setLocalStorage(response);
          this.startTokenTimer();
          return response;
        })
      );
  }

  private initializeAuth(): void {
    const accessToken = localStorage.getItem(this.STORAGE_KEYS.ACCESS_TOKEN);
    
    if (!accessToken || !this.isTokenValid()) {
      this._user.next(null);
      return;
    }

    this.loadUserFromApi();
  }

  private loadUserFromApi(): void {
    this.http.get<LoginResult>(`${this.apiUrl}/user`).subscribe({
      next: (response) => {
        this.setUser(response);
        this.startTokenTimer();
      },
      error: () => {
        this.clearLocalStorage();
        this._user.next(null);
      }
    });
  }

  private setUser(loginResult: LoginResult): void {
    this._user.next({
      email: loginResult.email,
      role: loginResult.role,
      originalEmail: loginResult.originalEmail,
    });
  }

  private storageEventListener(event: StorageEvent): void {
    if (event.storageArea !== localStorage) {
      return;
    }

    if (event.key === this.STORAGE_KEYS.LOGOUT_EVENT) {
      this.handleLogoutEvent();
    }

    if (event.key === this.STORAGE_KEYS.LOGIN_EVENT) {
      this.handleLoginEvent();
    }
  }

  private handleLogoutEvent(): void {
    this.stopTokenTimer();
    this._user.next(null);
  }

  private handleLoginEvent(): void {
    this.stopTokenTimer();
    this.loadUserFromApi();
  }

  private setLocalStorage(loginResult: LoginResult): void {
    localStorage.setItem(this.STORAGE_KEYS.ACCESS_TOKEN, loginResult.accessToken);
    localStorage.setItem(this.STORAGE_KEYS.REFRESH_TOKEN, loginResult.refreshToken);
    localStorage.setItem(this.STORAGE_KEYS.LOGIN_EVENT, 'login' + Math.random());
  }

  private clearLocalStorage(): void {
    localStorage.removeItem(this.STORAGE_KEYS.ACCESS_TOKEN);
    localStorage.removeItem(this.STORAGE_KEYS.REFRESH_TOKEN);
    localStorage.setItem(this.STORAGE_KEYS.LOGOUT_EVENT, 'logout' + Math.random());
  }

  private isTokenValid(): boolean {
    return this.getTokenRemainingTime() > 0;
  }

  private getTokenRemainingTime(): number {
    const accessToken = localStorage.getItem(this.STORAGE_KEYS.ACCESS_TOKEN);
    
    if (!accessToken) {
      return 0;
    }

    try {
      const jwtToken = JSON.parse(atob(accessToken.split('.')[1]));
      const expires = new Date(jwtToken.exp * 1000);
      return expires.getTime() - Date.now();
    } catch {
      return 0;
    }
  }

  private startTokenTimer(): void {
    this.stopTokenTimer();
    
    const timeout = this.getTokenRemainingTime();
    this.timer = of(true)
      .pipe(
        delay(timeout),
        tap(() => this.refreshToken().subscribe())
      )
      .subscribe();
  }

  private stopTokenTimer(): void {
    this.timer?.unsubscribe();
  }
}