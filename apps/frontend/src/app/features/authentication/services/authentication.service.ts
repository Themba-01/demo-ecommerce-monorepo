// apps/frontend/src/app/features/authentication/services/authentication.service.ts
import { inject, Injectable, signal, linkedSignal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import type { LoginRequest } from '~features/authentication/types/login-request.type';
import type { RefreshTokenResponseData } from '~features/authentication/types/refresh-token.response.type';
import type { RegisterRequest } from '~features/authentication/types/register-request.type';
import { LanguageService } from '~core/services/language.service';
import type { User } from '~features/authentication/types/user.type';
import { clearCache } from '~core/interceptors/caching.interceptor';
import { getEndpoints } from '~core/constants/endpoints.constants';
import { Language } from '~core/enums/language.enum';

// Define actual response types
interface ActualLoginResponse {
  flag: boolean;
  message: string; // JWT token
}

interface ActualRegisterResponse {
  flag: boolean;
  message: string; // JWT token
}

interface ActualRefreshTokenResponse {
  flag: boolean;
  message: string; // JWT token
}

export const ACCESS_TOKEN_KEY = 'access-token';
export const REFRESH_TOKEN_KEY = 'refresh-token';

@Injectable({
  providedIn: 'root',
})
export class AuthenticationService {
  private readonly endpoints = getEndpoints();
  private readonly httpClient = inject(HttpClient);
  private readonly languageService = inject(LanguageService);

  private readonly authTokens = signal<{
    accessToken?: string;
    refreshToken?: string;
    userId?: number;
  }>({
    accessToken: undefined,
    refreshToken: undefined,
    userId: undefined,
  });

  readonly authState = linkedSignal({
    source: this.authTokens,
    computation: (tokens) => ({
      isLoggedIn: !!tokens.accessToken,
      hasRefreshToken: !!tokens.refreshToken,
      accessToken: tokens.accessToken,
      refreshToken: tokens.refreshToken,
      userId: tokens.userId,
    }),
  });

  /**
   * Decodes JWT token to extract userId from 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier' claim.
   * @param token The JWT access token.
   * @returns The user ID or undefined if not found.
   */
  private decodeJwt(token: string | null | undefined): number | undefined {
    if (!token) return undefined;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const userId = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];
      return userId ? parseInt(userId, 10) : undefined;
    } catch (e) {
      console.error('Failed to decode JWT:', e);
      return undefined;
    }
  }

  /**
   * Initializes authState from localStorage on app startup.
   */
  initAuthState() {
    const accessToken = localStorage.getItem(ACCESS_TOKEN_KEY);
    const refreshToken = localStorage.getItem(REFRESH_TOKEN_KEY);
    this.authTokens.set({
      accessToken: accessToken ?? undefined,
      refreshToken: refreshToken ?? undefined,
      userId: this.decodeJwt(accessToken),
    });
  }

  register(registerRequest: RegisterRequest): Observable<{ accessToken: string; user: User }> {
    const payload = {
      email: registerRequest.email.toLowerCase(),
      password: registerRequest.password,
      name: registerRequest.name,
      telephoneNumber: registerRequest.telephoneNumber,
      address: registerRequest.address,
      role: registerRequest.role,
      ...(registerRequest.id !== undefined && { id: registerRequest.id }),
    };
    return this.httpClient
      .post<ActualRegisterResponse>(
        this.endpoints.auth.v1.authentication,
        payload,
        {
          headers: {
            'Accept-Language': this.languageService.convertLocaleToAcceptLanguage(),
            'Api-Gateway': 'ecommerce-client',
          },
        }
      )
      .pipe(
        map((response: ActualRegisterResponse) => {
          console.log('Register response:', response);
          if (!response.flag) {
            throw new Error('Registration failed');
          }
          const user: User = {
            email: registerRequest.email,
            name: registerRequest.name,
            language: this.languageService.getCurrentLanguage(),
            caughtPokemonIds: [],
          };
          this.saveTokens({ accessToken: response.message });
          return { accessToken: response.message, user };
        }),
        catchError((error: HttpErrorResponse) => {
          console.error('Register error:', error);
          return throwError(() => error);
        })
      );
  }

  logIn(loginRequest: LoginRequest): Observable<User> {
    return this.httpClient
      .post<ActualLoginResponse>(
        this.endpoints.auth.v1.login,
        {
          email: loginRequest.email.toLowerCase(),
          password: loginRequest.password,
        },
        {
          headers: {
            'Accept-Language': this.languageService.convertLocaleToAcceptLanguage(),
            'Api-Gateway': 'ecommerce-client',
          },
        }
      )
      .pipe(
        map((response: ActualLoginResponse) => {
          console.log('Login response:', response);
          if (!response.flag) {
            throw new Error('Login failed');
          }
          const user: User = {
            email: loginRequest.email,
            language: this.languageService.getCurrentLanguage(),
            caughtPokemonIds: [],
          };
          this.saveTokens({ accessToken: response.message });
          return user;
        }),
        catchError((error: HttpErrorResponse) => {
          console.error('Login error:', error);
          return throwError(() => error);
        })
      );
  }

  refreshToken(): Observable<RefreshTokenResponseData> {
    console.warn('Refresh token not supported by backend');
    return throwError(() => new Error('Refresh token endpoint not implemented'));
  }

  logOut() {
    console.log('Logging out, clearing tokens');
    clearCache();
    this.removeTokens();
  }

  private saveTokens(data: { accessToken: string; refreshToken?: string }) {
    console.log('Saving tokens:', data);
    localStorage.setItem(ACCESS_TOKEN_KEY, data.accessToken);
    if (data.refreshToken) {
      localStorage.setItem(REFRESH_TOKEN_KEY, data.refreshToken);
    }
    this.authTokens.set({
      accessToken: data.accessToken,
      refreshToken: data.refreshToken,
      userId: this.decodeJwt(data.accessToken),
    });
    console.log('Token saved, localStorage:', localStorage.getItem(ACCESS_TOKEN_KEY));
  }

  private removeTokens() {
    console.log('Removing tokens');
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    this.authTokens.set({
      accessToken: undefined,
      refreshToken: undefined,
      userId: undefined,
    });
  }
}