
import { Routes } from '@angular/router';

import { UserListComponent } from './pages/user-roles-list/user-roles-list';

export const USER_ROLES_ROUTES: Routes = [

  {
    path: '',
    component: UserListComponent,
    title: 'Users & Roles'
  }

];
