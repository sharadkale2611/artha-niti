
import { Routes } from '@angular/router';
import { TenantListComponent } from './pages/tenant-list/tenant-list';

export const TENANTS_ROUTES: Routes = [
  {
    path: '',
    component: TenantListComponent
  }
];
