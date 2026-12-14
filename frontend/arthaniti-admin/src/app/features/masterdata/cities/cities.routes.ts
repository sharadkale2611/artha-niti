import { Routes } from '@angular/router';

export const CITIES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/city-list/city-list')
        .then(m => m.CityList)
  }
];