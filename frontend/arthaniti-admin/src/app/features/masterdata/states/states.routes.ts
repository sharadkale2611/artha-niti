import { Routes } from '@angular/router';

export const STATES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/state-list/state-list')
        .then(m => m.StateList)
  }
];