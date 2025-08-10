import type {
  HttpErrorResponse,
  HttpEvent,
  HttpHandlerFn,
  HttpRequest,
} from '@angular/common/http';
import type { Observable } from 'rxjs';
import { BehaviorSubject, throwError } from 'rxjs';
import { catchError, filter, switchMap, take } from 'rxjs/operators';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import {
  ACCESS_TOKEN_KEY,
  AuthenticationService,
} from '~features/authentication/services/authentication.service';
import { AppError } from '~core/enums/app-error.enum';
import { AUTH_URLS } from '~core/constants/urls.constants';
import { LOCAL_STORAGE } from '~core/providers/local-storage';
import { translations } from '../../../locale/translations';
import { AlertStore } from '~core/services/ui/alert.store';

const isRefreshing = new BehaviorSubject<boolean>(false);

export function authenticationInterceptor(
  request: HttpRequest<unknown>,
  next: HttpHandlerFn,
): Observable<HttpEvent<unknown>> {
  const authenticationService = inject(AuthenticationService);
  const alertStore = inject(AlertStore);
  const storageService = inject(LOCAL_STORAGE);
  const router = inject(Router);

  const clonedRequest = attachAccessToken(request, storageService);
  return handleRequest({
    request: clonedRequest,
    next,
    authenticationService,
    alertStore,
    storageService,
    router,
  });
}

function attachAccessToken(
  request: HttpRequest<unknown>,
  storageService: Storage | null,
): HttpRequest<unknown> {
  const accessToken = storageService?.getItem(ACCESS_TOKEN_KEY);
  console.log('Attaching token for', request.url, ':', accessToken ? 'Present' : 'Missing'); // Debug log
  if (accessToken && !isPublicEndpoint(request.url)) {
    return request.clone({
      setHeaders: {
        Authorization: `Bearer ${accessToken}`,
        'Api-Gateway': 'ecommerce-client',
      },
    });
  }
  return request.clone({
    setHeaders: {
      'Api-Gateway': 'ecommerce-client',
    },
  });
}

function isPublicEndpoint(url: string): boolean {
  return url.includes('/api/products'); // Allow anonymous access to products
}

function handleRequest(parameters: {
  request: HttpRequest<unknown>;
  next: HttpHandlerFn;
  authenticationService: AuthenticationService;
  alertStore: AlertStore;
  storageService: Storage | null;
  router: Router;
}): Observable<HttpEvent<unknown>> {
  console.log('Handling request:', parameters.request.url); // Debug log
  return parameters.next(parameters.request).pipe(
    catchError((errorResponse: HttpErrorResponse) => {
      console.log('Interceptor caught error:', {
        url: errorResponse.url,
        status: errorResponse.status,
        error: errorResponse.error,
        message: errorResponse.message,
        headers: parameters.request.headers.keys().reduce((acc: Record<string, string>, key) => {
          acc[key] = parameters.request.headers.get(key) || '';
          return acc;
        }, {}),
      }); // Debug log
      return handleErrors({
        errorResponse,
        ...parameters,
      });
    }),
  );
}

function handleErrors(parameters: {
  request: HttpRequest<unknown>;
  next: HttpHandlerFn;
  authenticationService: AuthenticationService;
  alertStore: AlertStore;
  storageService: Storage | null;
  router: Router;
  errorResponse: HttpErrorResponse;
}): Observable<HttpEvent<unknown>> {
  if (isAccessTokenError(parameters.errorResponse) && !isPublicEndpoint(parameters.request.url)) {
    console.log('Detected access token error, logging out for', parameters.request.url); // Debug log
    parameters.authenticationService.logOut();
    parameters.alertStore.createErrorAlert(translations.sessionExpired);
    void parameters.router.navigate([AUTH_URLS.logIn]);
    return throwError(() => new Error('Session expired. Please log in again.'));
  }

  console.log('Non-token error or public endpoint, passing through:', parameters.errorResponse); // Debug log
  return throwError(() => parameters.errorResponse);
}

function isAccessTokenError(errorResponse: HttpErrorResponse): boolean {
  const internalCode = errorResponse.error?.internalCode;
  console.log('Checking access token error, status:', errorResponse.status, 'internalCode:', internalCode); // Debug log
  return (
    errorResponse.status === 401 &&
    (!internalCode || // Handle missing internalCode
      [AppError.ACCESS_TOKEN_NOT_FOUND, AppError.ACCESS_TOKEN_EXPIRED].includes(internalCode))
  );
}

// Kept for future backend support
function isRefreshTokenError(errorResponse: HttpErrorResponse): boolean {
  const internalCode = errorResponse.error?.internalCode;
  console.log('Checking refresh token error, status:', errorResponse.status, 'internalCode:', internalCode); // Debug log
  return (
    errorResponse.status === 401 &&
    internalCode &&
    [AppError.REFRESH_TOKEN_NOT_FOUND, AppError.REFRESH_TOKEN_EXPIRED].includes(internalCode)
  );
}

function tryRefreshToken(parameters: {
  request: HttpRequest<unknown>;
  next: HttpHandlerFn;
  authenticationService: AuthenticationService;
  alertStore: AlertStore;
  storageService: Storage | null;
  router: Router;
}): Observable<HttpEvent<unknown>> {
  if (!isRefreshing.getValue()) {
    return handleTokenRefresh(parameters);
  }

  return waitForTokenRefresh(parameters);
}

function handleTokenRefresh(parameters: {
  request: HttpRequest<unknown>;
  next: HttpHandlerFn;
  authenticationService: AuthenticationService;
  alertStore: AlertStore;
  storageService: Storage | null;
  router: Router;
}): Observable<HttpEvent<unknown>> {
  isRefreshing.next(true);

  return parameters.authenticationService.refreshToken().pipe(
    switchMap(() => {
      console.log('Token refreshed, retrying request'); // Debug log
      isRefreshing.next(false);
      return retryRequestWithRefreshedToken(parameters);
    }),
    catchError((error: HttpErrorResponse) => {
      console.error('Refresh token failed:', error); // Debug log
      isRefreshing.next(false);
      handleRefreshError(parameters);
      return throwError(() => error);
    }),
  );
}

function waitForTokenRefresh(parameters: {
  request: HttpRequest<unknown>;
  next: HttpHandlerFn;
  storageService: Storage | null;
}): Observable<HttpEvent<unknown>> {
  return isRefreshing.pipe(
    filter((refreshing) => !refreshing),
    take(1),
    switchMap(() => {
      console.log('Token refresh complete, retrying queued request'); // Debug log
      return retryRequestWithRefreshedToken(parameters);
    }),
  );
}

function retryRequestWithRefreshedToken(parameters: {
  request: HttpRequest<unknown>;
  next: HttpHandlerFn;
  storageService: Storage | null;
}): Observable<HttpEvent<unknown>> {
  const refreshedToken = parameters.storageService?.getItem(ACCESS_TOKEN_KEY);
  const clonedRequest = refreshedToken
    ? parameters.request.clone({
        setHeaders: {
          Authorization: `Bearer ${refreshedToken}`,
          'Api-Gateway': 'ecommerce-client',
        },
      })
    : parameters.request;
  return parameters.next(clonedRequest);
}

function handleRefreshError(parameters: {
  authenticationService: AuthenticationService;
  alertStore: AlertStore;
  router: Router;
}): void {
  console.log('Handling refresh error, logging out'); // Debug log
  parameters.authenticationService.logOut();
  parameters.alertStore.createErrorAlert(translations.sessionExpired);
  void parameters.router.navigate([AUTH_URLS.logIn]);
}