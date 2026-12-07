import { Routes } from '@angular/router';
import { CategoryComponent } from './categories/category.component';
import { ProductComponent } from './products/product.component';

export const routes: Routes = [
  { path: '', redirectTo: 'categories', pathMatch: 'full' },
  { path: 'categories', component: CategoryComponent },
  { path: 'products', component: ProductComponent },
  { path: '**', redirectTo: 'categories' },
];
