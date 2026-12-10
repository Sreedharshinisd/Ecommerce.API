import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { Cart, CartItem } from '../models/cart';
import { CartService } from '../services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.css',
})
export class CartComponent implements OnInit {
  private readonly cartService = inject(CartService);
  private readonly cdr = inject(ChangeDetectorRef);

  cart: Cart | null = null;
  loading = true;
  mutatingCartItemId: number | null = null;
  errorMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.loading = true;
    this.errorMessage = '';

    this.cartService
      .getCart()
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (cart) => {
          this.cart = cart;
          this.cdr.markForCheck();
        },
        error: (error: unknown) => {
          this.errorMessage = this.getErrorMessage(error);
          this.cdr.markForCheck();
        },
      });
  }

  increaseQuantity(item: CartItem): void {
    this.updateQuantity(item, item.quantity + 1);
  }

  decreaseQuantity(item: CartItem): void {
    if (item.quantity === 1) {
      this.removeItem(item);
      return;
    }

    this.updateQuantity(item, item.quantity - 1);
  }

  updateQuantity(item: CartItem, quantity: number): void {
    this.mutatingCartItemId = item.cartItemId;
    this.errorMessage = '';

    this.cartService
      .updateQuantity(item.cartItemId, quantity)
      .pipe(
        finalize(() => {
          this.mutatingCartItemId = null;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (cart) => {
          this.cart = cart;
          this.cdr.markForCheck();
        },
        error: (error: unknown) => {
          this.errorMessage = this.getErrorMessage(error);
          this.cdr.markForCheck();
        },
      });
  }

  removeItem(item: CartItem): void {
    this.mutatingCartItemId = item.cartItemId;
    this.errorMessage = '';

    this.cartService
      .removeItem(item.cartItemId)
      .pipe(
        finalize(() => {
          this.mutatingCartItemId = null;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (cart) => {
          this.cart = cart;
          this.cdr.markForCheck();
        },
        error: (error: unknown) => {
          this.errorMessage = this.getErrorMessage(error);
          this.cdr.markForCheck();
        },
      });
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const backendMessage =
        error.error && typeof error.error === 'object' && 'message' in error.error
          ? error.error.message
          : null;

      return typeof backendMessage === 'string'
        ? backendMessage
        : error.status === 401
          ? 'Please log in to view your cart.'
          : error.message;
    }

    return 'An unexpected error occurred.';
  }
}
