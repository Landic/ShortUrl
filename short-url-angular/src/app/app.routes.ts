import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/urls',
    pathMatch: 'full'
  },
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/components/auth.routes').then(m => m.AUTH_ROUTES)
  },
  {
    path: 'urls',
    loadChildren: () => import('./features/short-urls/short-urls.routes').then(m => m.SHORT_URLS_ROUTES)
  },
  {
    path: '**',
    redirectTo: '/urls'
  }
];