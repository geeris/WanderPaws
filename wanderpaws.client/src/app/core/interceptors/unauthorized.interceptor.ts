// interceptors/unauthorized.interceptor.ts
import { Injectable } from '@angular/core';
import {
    HttpRequest,
    HttpHandler,
    HttpEvent,
    HttpInterceptor,
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService } from '../../features/auth/services/auth.service';
import { environment } from '../../../environments/environment';
import { Router } from '@angular/router';

@Injectable()
export class UnauthorizedInterceptor implements HttpInterceptor {
    // List of public endpoints
    private publicEndpoints = [
        '/api/pets/qr/',
        //'/api/auth/login',
        //'/api/auth/register'
    ];

    constructor(private authService: AuthService, private router: Router) {}

    intercept(
        request: HttpRequest<unknown>,
        next: HttpHandler
    ): Observable<HttpEvent<unknown>> {
        
        // Check skip-interceptor header
        if (request.headers.has('skip-interceptor')) {
            console.log('Interceptor is skipped - header');
            const clonedRequest = request.clone({
                headers: request.headers.delete('skip-interceptor')
            });
            return next.handle(clonedRequest);
        }
        
        // ← Check if URL is in public endpoints list ✅
        const isPublicEndpoint = this.publicEndpoints.some(endpoint => 
            request.url.includes(endpoint)
        );

        console.log(isPublicEndpoint)
        
        if (isPublicEndpoint) {
            console.log('Interceptor is skipped - public endpoint:', request.url);
            return next.handle(request);
        }
        
        console.log('Interceptor is active for:', request.url);
        
        return next.handle(request).pipe(
            catchError((err) => {
                if (err.status === 401) {
                    this.authService.clearLocalStorage();
                    console.log('Storage is cleaned - redirecting to login');
                    this.router.navigate(['auth/login'], {
                        queryParams: { returnUrl: this.router.routerState.snapshot.url },
                    });
                }

                if (!environment.production) {
                    console.error(err);
                }
                
                const error = (err && err.error && err.error.message) || err.statusText;
                throw Error(error);
            })
        );
    }
}