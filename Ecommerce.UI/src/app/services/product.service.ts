
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiListResponse } from '../models/api-list-response';
import { CreateProductRequest, Product } from '../models/product';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = 'http://localhost:5035/api/Product';

  getAll(): Observable<Product[] | ApiListResponse<Product>> {
    return this.http.get<Product[] | ApiListResponse<Product>>(this.endpoint);
  }

  create(product: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(this.endpoint, product);
  }
}
