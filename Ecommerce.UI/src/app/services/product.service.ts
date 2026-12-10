
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiListResponse } from '../models/api-list-response';
import {
  CreateProductRequest,
  Product,
  ProductSearchQuery,
  ProductSearchResponse,
} from '../models/product';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = 'http://localhost:5035/api/Product';

  getAll(): Observable<Product[] | ApiListResponse<Product>> {
    return this.http.get<Product[] | ApiListResponse<Product>>(this.endpoint);
  }

  search(query: ProductSearchQuery): Observable<ProductSearchResponse> {
    let params = new HttpParams()
      .set('pageNumber', query.pageNumber)
      .set('pageSize', query.pageSize);

    if (query.keyword?.trim()) {
      params = params.set('keyword', query.keyword.trim());
    }
    if (query.categoryId !== undefined) {
      params = params.set('categoryId', query.categoryId);
    }
    if (query.minPrice !== undefined) {
      params = params.set('minPrice', query.minPrice);
    }
    if (query.maxPrice !== undefined) {
      params = params.set('maxPrice', query.maxPrice);
    }
    if (query.sortBy) {
      params = params.set('sortBy', query.sortBy);
    }
    if (query.sortOrder) {
      params = params.set('sortOrder', query.sortOrder);
    }

    return this.http.get<ProductSearchResponse>(`${this.endpoint}/search`, { params });
  }

  create(product: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(this.endpoint, product);
  }
}
