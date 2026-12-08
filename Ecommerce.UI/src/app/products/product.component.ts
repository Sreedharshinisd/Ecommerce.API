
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

  categories: Category[] = [];
  products: Product[] = [];

  loadingProducts = true;
  loadingCategories = true;
  saving = false;

  errorMessage = '';
  categoryErrorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

loadProducts(): void {
  this.loadingProducts = true;
  this.errorMessage = '';

  this.productService.getAll().subscribe({
    next: (response) => {
      this.products = Array.isArray(response)
        ? response
        : response.value ?? [];

      this.loadingProducts = false;
      this.cdr.markForCheck();
    },
    error: (error: unknown) => {
      this.errorMessage = this.getErrorMessage(error);
      this.loadingProducts = false;
      this.cdr.markForCheck();
    },
  });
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
        this.products = [...this.products, product];

        this.productForm.reset({
          ProductName: '',
          Description: '',
          Price: 0,
          Stock: 0,
          CategoryId: 0,
        });

        this.successMessage = 'Product created successfully.';
        this.saving = false;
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
