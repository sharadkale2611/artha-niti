
import { Routes } from '@angular/router';

import {SubscriptionPlanListComponent } from './pages/subscription-plan-list/subscription-plan-list';

export const SUBSCRIPTION_PLANS_ROUTES: Routes = [

  {
    path: '',
    component: SubscriptionPlanListComponent,
    title: 'Subscription Plans'
  }

];
