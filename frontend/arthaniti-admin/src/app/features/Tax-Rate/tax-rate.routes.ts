import { Routes } from '@angular/router';

import { TaxRateListComponent } from './pages/tax-rate-list/tax-rate-list';
import { TaxRateDetailsComponent } from './pages/tax-rate-details/tax-rate-details';

export const TAX_RATE_ROUTES: Routes = [
  {
    path: '',
    component: TaxRateListComponent
  },
  {
    path: ':id',
    component: TaxRateDetailsComponent
  }
];