import { Routes } from '@angular/router';

export const MODULEPERMISSIONMATRIX_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/module-permission-matrix-list/module-permission-matrix-list')
        .then(m => m.ModulePermissionMatrixComponent)
  }
];