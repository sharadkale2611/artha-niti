
import { Routes } from '@angular/router';
// import { TenantUserListComponent } from './tenant-user-list/tenant-user-list';
import { TenantUserListComponent } from './pages/tenant-user-list/tenant-user-list';

export const TENANT_USERS_ROUTES: Routes = [
  {
    path: '',
    component: TenantUserListComponent
  }
];
