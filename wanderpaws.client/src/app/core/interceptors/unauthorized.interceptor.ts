import { Injectable } from '@angular/core';
import {
    HttpRequest,
    HttpHandler,
    HttpEvent,
    HttpInterceptor,
    HttpErrorResponse
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';

@Injectable()
export class UnauthorizedInterceptor implements HttpInterceptor {
    private readonly publicEndpoints = [
        '/api/pets/qr/',
    ];

    private readonly STORAGE_KEYS = {
        ACCESS_TOKEN: 'access_token',
        REFRESH_TOKEN: 'refresh_token',
        LOGOUT_EVENT: 'logout-event'
    } as const;

    private readonly SKIP_INTERCEPTOR_HEADER = 'skip-interceptor';

    constructor(private router: Router) {}

    intercept(
        request: HttpRequest<unknown>,
        next: HttpHandler
    ): Observable<HttpEvent<unknown>> {
        
        if (this.shouldSkipInterceptor(request)) {
            return next.handle(this.removeSkipHeader(request));
        }
        
        if (this.isPublicEndpoint(request.url)) {
            return next.handle(request);
        }
        
        return next.handle(request).pipe(
            catchError((error: HttpErrorResponse) => this.handleError(error))
        );
    }

    private shouldSkipInterceptor(request: HttpRequest<unknown>): boolean {
        return request.headers.has(this.SKIP_INTERCEPTOR_HEADER);
    }

    private removeSkipHeader(request: HttpRequest<unknown>): HttpRequest<unknown> {
        return request.clone({
            headers: request.headers.delete(this.SKIP_INTERCEPTOR_HEADER)
        });
    }

    private isPublicEndpoint(url: string): boolean {
        return this.publicEndpoints.some(endpoint => url.includes(endpoint));
    }

    private handleError(error: HttpErrorResponse): Observable<never> {
        if (error.status === 401) {
            this.handleUnauthorized();
        }

        if (!environment.production) {
            console.error('HTTP Error:', error);
        }

        const errorMessage = error.error?.message || error.statusText || 'Unknown error';
        return throwError(() => new Error(errorMessage));
    }

    private handleUnauthorized(): void {
        this.clearLocalStorage();
        
        const returnUrl = this.router.routerState.snapshot.url;
        this.router.navigate(['auth/login'], {
            queryParams: { returnUrl }
        });
    }

    private clearLocalStorage(): void {
        localStorage.removeItem(this.STORAGE_KEYS.ACCESS_TOKEN);
        localStorage.removeItem(this.STORAGE_KEYS.REFRESH_TOKEN);
        localStorage.setItem(this.STORAGE_KEYS.LOGOUT_EVENT, 'logout' + Math.random());
    }
}