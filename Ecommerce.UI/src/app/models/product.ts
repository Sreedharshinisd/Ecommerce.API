export interface Product {
  productId: number;
  productName: string;
  description: string;
  price: number;
  stock: number;
  categoryId: number;
}

export interface CreateProductRequest {
  ProductName: string;
  Description: string;
  Price: number;
  Stock: number;
  CategoryId: number;
}

export interface ProductSearchQuery {
  keyword?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: 'name' | 'price';
  sortOrder?: 'asc' | 'desc';
  pageNumber: number;
  pageSize: number;
}

export interface ProductSearchResponse {
  items: Product[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
