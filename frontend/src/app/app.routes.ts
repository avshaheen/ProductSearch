import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'search' },
  {
    path: 'search',
    title: 'Search · Product Search',
    loadComponent: () => import('./features/search/search-page').then((m) => m.SearchPage),
  },
  {
    path: 'products',
    title: 'Products · Product Search',
    loadComponent: () => import('./features/products/products-page').then((m) => m.ProductsPage),
  },
  { path: '**', redirectTo: 'search' },
];
