import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private readonly ACCESS_TOKEN_KEY = 'access_token';
  private readonly AUTH_HEADER = 'Authorization';

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    const token = this.getAccessToken();

    if (!token || !this.isApiUrl(request.url)) {
      return next.handle(request);
    }

    const authorizedRequest = this.addAuthorizationHeader(request, token);
    return next.handle(authorizedRequest);
  }

  private getAccessToken(): string | null {
    return localStorage.getItem(this.ACCESS_TOKEN_KEY);
  }

  private isApiUrl(url: string): boolean {
    return url.startsWith(environment.apiUrl);
  }

  private addAuthorizationHeader(request: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
    return request.clone({
      setHeaders: {
        [this.AUTH_HEADER]: `Bearer ${token}`
      }
    });
  }
}