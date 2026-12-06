import { Routes } from '@angular/router';

export const MODULES_FEATURES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('../modules-features/pages/modules-features')
        .then(m => m.ModulesFeatures),
  },
];