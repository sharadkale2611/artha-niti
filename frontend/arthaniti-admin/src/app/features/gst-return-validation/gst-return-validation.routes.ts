
import { Routes } from '@angular/router';

export const GST_RETURN_VALIDATION_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-return-validation-list/gst-return-validation-list')
        .then(m => m.GSTReturnValidationListComponent)
  }
];
