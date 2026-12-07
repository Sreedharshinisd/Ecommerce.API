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
