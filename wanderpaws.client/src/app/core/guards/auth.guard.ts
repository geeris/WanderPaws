import { Injectable } from '@angular/core';
import { CanActivate, Router, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';
import { filter, map, take } from 'rxjs/operators';
import { AuthService } from '../../features/auth/services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  canActivate(): Observable<boolean | UrlTree> {
    const returnUrl = this.getCurrentUrl();

    return this.authService.user$.pipe(
      filter(user => user !== undefined), // Skip loading state
      take(1),
      map(user => this.handleAuthCheck(user, returnUrl))
    );
  }

  private getCurrentUrl(): string {
    const navigation = this.router.getCurrentNavigation();
    return navigation?.extractedUrl.toString() || '/';
  }

  private handleAuthCheck(user: any, returnUrl: string): boolean | UrlTree {
    if (user) {
      return true;
    }

    return this.router.createUrlTree(['auth', 'login'], {
      queryParams: { returnUrl }
    });
  }
}