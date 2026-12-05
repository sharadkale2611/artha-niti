
import { Routes } from '@angular/router';

import { UserRolesList} from './pages/user-roles-list/user-roles-list';

export const USER_ROLES_ROUTES: Routes = [

  {
    path: '',
    component: UserRolesList,
    title: 'Users & Roles'
  }

];
