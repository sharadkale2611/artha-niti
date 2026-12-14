import {
  HttpErrorResponse,
  type HttpInterceptorFn,
  type HttpRequest,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import {
  catchError,
  finalize,
  type Observable,
  shareReplay,
  switchMap,
  throwError,
} from 'rxjs';

import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';

const apiBase = environment.apiUrl.replace(/\/+$/, '');
const apiOrigin = new URL(apiBase).origin;
const apiPath = new URL(apiBase).pathname.replace(/\/+$/, '');

const authEndpoints = new Set([
  '/auth/login',
  '/auth/register',
  '/auth/refresh-token',
  '/auth/logout',
]);

let refreshInFlight: Observable<string> | null = null;

function toApiUrl(url: string): string {
  if (
    !url.startsWith('/') ||
    url.startsWith('//') ||
    url.startsWith('/assets/')
  ) {
    return url;
  }

  if (apiPath && (url === apiPath || url.startsWith(`${apiPath}/`))) {
    return `${apiOrigin}${url}`;
  }

  return `${apiBase}${url}`;
}

function withBearer(
  request: HttpRequest<unknown>,
  token: string
): HttpRequest<unknown> {
  return request.clone({
    setHeaders: { Authorization: `Bearer ${token}` },
  });
}

export const apiInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const url = toApiUrl(request.url);
  const apiRequest = url === request.url ? request : request.clone({ url });
  const isApiRequest = url === apiBase || url.startsWith(`${apiBase}/`);

  if (!isApiRequest) {
    return next(apiRequest);
  }

  const endpoint = url
    .slice(apiBase.length)
    .split(/[?#]/)[0]
    .replace(/\/+$/, '')
    .toLowerCase();

  if (authEndpoints.has(endpoint) || apiRequest.headers.has('Authorization')) {
    return next(apiRequest);
  }

  const token = auth.getAccessToken();
  if (!token) return next(apiRequest);

  const originalUser = auth.getStoredUser();

  function retryWithToken(newToken: string) {
    const currentUser = auth.getStoredUser();

    if (
      !originalUser ||
      !currentUser ||
      currentUser.userId !== originalUser.userId ||
      currentUser.tenantId !== originalUser.tenantId ||
      auth.getAccessToken() !== newToken
    ) {
      return throwError(() => new Error('The signed-in session changed.'));
    }

    return next(withBearer(apiRequest, newToken));
  }

  return next(withBearer(apiRequest, token)).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401) {
        return throwError(() => error);
      }

      const currentToken = auth.getAccessToken();

      if (currentToken && currentToken !== token) {
        return retryWithToken(currentToken);
      }

      if (!refreshInFlight) {
        refreshInFlight = auth.refreshSession(token).pipe(
          finalize(() => {
            refreshInFlight = null;
          }),
          shareReplay({ bufferSize: 1, refCount: false })
        );
      }

      return refreshInFlight.pipe(
        catchError((refreshError: unknown) => {
          if (auth.getAccessToken() === token) {
            auth.logout();
            void router.navigate(['/auth/login']);
          }

          return throwError(() => refreshError);
        }),
        switchMap(newToken => retryWithToken(newToken))
      );
    })
  );
};