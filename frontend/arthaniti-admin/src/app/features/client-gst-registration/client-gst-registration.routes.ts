
import { Routes } from '@angular/router';

import { ClientGSTRegistration } from '../../core/models/client-gst-registration.model';
import { GstRegistrationListComponent } from './pages/client-gst-registration-list/client-gst-registration-list';

export const CLIENT_GST_REGISTRATION_ROUTES: Routes = [
  {
    path: '',
    component: GstRegistrationListComponent,
  },
];
