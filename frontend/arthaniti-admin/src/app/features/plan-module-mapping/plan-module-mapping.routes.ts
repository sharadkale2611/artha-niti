import { Routes } from '@angular/router';

export const PLAN_MODULE_MAPPINGCOMPONENT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/plan-module-mapping-list/plan-module-mapping-list')
        .then(m => m.PlanModuleMappingComponent)
  }
];