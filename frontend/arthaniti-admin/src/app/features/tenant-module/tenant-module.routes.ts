import { Routes } from '@angular/router';

export const TENANTMODULE_LISTCOMPONENET_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/tenant-module-list/tenant-module-list')
        .then(m => m.TenantModuleListComponent)
  }
];