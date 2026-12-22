
import { Routes } from '@angular/router';

export const TAX_GROUP_ROUTES: Routes = [

  // TAX GROUP LIST
  {
    path: '',
    loadComponent: () =>
      import('./pages/tax-group-list/tax-group-list')
        .then(m => m.TaxGroupList),
  },

];
