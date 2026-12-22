import { Routes } from '@angular/router';

export const CLIENTGST_LOCATIONLIST_COMPONENT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/clientgst-location-list/clientgst-location-list')
        .then(m => m.ClientGSTLocationListComponent)
  }
];