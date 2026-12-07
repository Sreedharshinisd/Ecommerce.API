export interface Category {
  categoryId: number;
  categoryName: string;
  description: string | null;
}

export interface CreateCategoryRequest {
  CategoryName: string;
  Description: string;
}
