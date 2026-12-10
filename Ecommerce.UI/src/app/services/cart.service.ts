import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { TokenService } from '../auth/services/token.service';
import { Cart } from '../models/cart';

@Injectable({
  providedIn: 'root',
})
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly tokenService = inject(TokenService);
  private readonly endpoint = 'http://localhost:5035/api/cart';

  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.endpoint, { headers: this.getHeaders() });
  }

  updateQuantity(cartItemId: number, quantity: number): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.endpoint}/items/${cartItemId}`,
      { quantity },
      { headers: this.getHeaders() }
    );
  }

  removeItem(cartItemId: number): Observable<Cart> {
    return this.http.delete<Cart>(
      `${this.endpoint}/items/${cartItemId}`,
      { headers: this.getHeaders() }
    );
  }

  private getHeaders(): HttpHeaders {
    const token = this.tokenService.getToken();
    return token
      ? new HttpHeaders({ Authorization: `Bearer ${token}` })
      : new HttpHeaders();
  }
}
