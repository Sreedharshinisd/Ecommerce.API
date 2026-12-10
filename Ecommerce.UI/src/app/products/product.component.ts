
import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Category } from '../models/category';
import { CreateProductRequest, Product } from '../models/product';
import { CategoryService } from '../services/category.service';
import { ProductService } from '../services/product.service';

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './product.component.html',
  styleUrl: './product.component.css',
})
export class ProductComponent implements OnInit {
  private readonly formBuilder = inject(NonNullableFormBuilder);
  private readonly categoryService = inject(CategoryService);
  private readonly productService = inject(ProductService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly productForm = this.formBuilder.group({
    ProductName: ['', Validators.required],
    Description: [''],
    Price: [0, [Validators.required, Validators.min(0)]],
    Stock: [0, [Validators.required, Validators.min(0)]],
    CategoryId: [0, Validators.min(1)],
  });

  readonly searchForm = this.formBuilder.group({
    keyword: [''],
    categoryId: [0],
    minPrice: [null as number | null],
    maxPrice: [null as number | null],
    sortBy: ['name' as 'name' | 'price'],
    sortOrder: ['asc' as 'asc' | 'desc'],
  });

  categories: Category[] = [];
  products: Product[] = [];

  loadingProducts = true;
  loadingCategories = true;
  saving = false;

  totalCount = 0;
  pageNumber = 1;
  pageSize = 10;
  totalPages = 0;

  errorMessage = '';
  searchErrorMessage = '';
  categoryErrorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadProducts(1);
    this.loadCategories();
  }

  loadProducts(pageNumber = this.pageNumber): void {
    const filters = this.searchForm.getRawValue();

    if (
      filters.minPrice !== null &&
      filters.maxPrice !== null &&
      filters.minPrice > filters.maxPrice
    ) {
      this.searchErrorMessage = 'Minimum price cannot be greater than maximum price.';
      return;
    }

    this.loadingProducts = true;
    this.searchErrorMessage = '';

    this.productService.search({
      keyword: filters.keyword,
      categoryId: filters.categoryId > 0 ? filters.categoryId : undefined,
      minPrice: filters.minPrice ?? undefined,
      maxPrice: filters.maxPrice ?? undefined,
      sortBy: filters.sortBy,
      sortOrder: filters.sortOrder,
      pageNumber,
      pageSize: this.pageSize,
    }).subscribe({
      next: (response) => {
        this.products = response.items;
        this.totalCount = response.totalCount;
        this.pageNumber = response.pageNumber;
        this.pageSize = response.pageSize;
        this.totalPages = response.totalPages;
        this.loadingProducts = false;
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        this.searchErrorMessage = this.getErrorMessage(error);
        this.loadingProducts = false;
        this.cdr.markForCheck();
      },
    });
  }

  applyFilters(): void {
    this.loadProducts(1);
  }

  clearFilters(): void {
    this.searchForm.reset({
      keyword: '',
      categoryId: 0,
      minPrice: null,
      maxPrice: null,
      sortBy: 'name',
      sortOrder: 'asc',
    });
    this.loadProducts(1);
  }

  goToPage(pageNumber: number): void {
    if (pageNumber < 1 || pageNumber > this.totalPages) {
      return;
    }
    this.loadProducts(pageNumber);
  }
  
 loadCategories(): void {
    this.loadingCategories = true;
    this.categoryErrorMessage = '';

    this.categoryService.getAll().subscribe({
      next: (response) => {
        this.categories = response;
        this.loadingCategories = false;
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        this.categoryErrorMessage = this.getErrorMessage(error);
        this.loadingCategories = false;
        this.cdr.markForCheck();
      },
    });
  }

  createProduct(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const formValue = this.productForm.getRawValue();

    const request: CreateProductRequest = {
      ...formValue,
      Description: formValue.Description.trim(),
    };

    this.saving = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.productService.create(request).subscribe({
      next: (product) => {
        this.productForm.reset({
          ProductName: '',
          Description: '',
          Price: 0,
          Stock: 0,
          CategoryId: 0,
        });

        this.successMessage = 'Product created successfully.';
        this.saving = false;
        this.loadProducts(this.pageNumber);
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        this.errorMessage = this.getErrorMessage(error);
        this.saving = false;
        this.cdr.markForCheck();
      },
    });
  }

  getCategoryName(categoryId: number): string {
    return this.categories.find(
      (category) => category.categoryId === categoryId
    )?.categoryName ?? 'Unknown';
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const backendMessage =
        error.error && typeof error.error === 'object' && 'message' in error.error
          ? error.error.message
          : null;

      return typeof backendMessage === 'string'
        ? backendMessage
        : error.message;
    }

    return 'An unexpected error occurred.';
  }
}
