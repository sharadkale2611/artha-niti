import { Routes } from '@angular/router';
import { GSTReviewListComponent } from './pages/gst-review-list/gst-review-list';
import { GSTReviewDetailsComponent } from './pages/gst-review-details/gst-review-details';

export const GST_REVIEW_ROUTES: Routes = [
  { path: '', component: GSTReviewListComponent },
  { path: ':id', component: GSTReviewDetailsComponent }
];
