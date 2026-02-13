import { Injectable } from '@angular/core';
import { map } from 'rxjs';


@Injectable({ providedIn: 'root' })
export class AuthService {
  private key = 'token';

  get token(): string | null {
    return localStorage.getItem(this.key);
  }
  

  logout(): void {
    localStorage.removeItem(this.key);
  }

  isAuthenticated(): boolean {
    const token = this.token;
    if (!token) return false;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const exp = payload['exp'];
      if (!exp) return true;

      const nowSeconds = Math.floor(Date.now() / 1000);
      return exp > nowSeconds;
    } catch {
      return false;
    }
  }

  getUsername(): string | null {
    const token = this.token;
    if (!token) return null;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return (
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
        payload['unique_name'] ??
        payload['sub'] ??
        null
      );
    } catch {
      return null;
    }
  }
}
