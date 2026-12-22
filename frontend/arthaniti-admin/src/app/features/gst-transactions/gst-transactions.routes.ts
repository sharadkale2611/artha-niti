
import { Routes } from '@angular/router';

export const GST_TRANSACTIONS_ROUTES: Routes = [

  // GST Transactions List
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-transactions-list/gst-transactions-list')
        .then(m => m.GSTTransactionsList),
    pathMatch: 'full'
  },

  // Create GST Transaction
  {
    path: 'create',
    loadComponent: () =>
      import('./pages/gst-transaction-dialog/gst-transaction-dialog')
        .then(m => m.GSTTransactionDialog)
  },

  // Edit GST Transaction
  {
    path: 'edit/:id',
    loadComponent: () =>
      import('./pages/gst-transaction-dialog/gst-transaction-dialog')
        .then(m => m.GSTTransactionDialog)
  },

  // GST Transaction Details
  {
    path: 'details/:id',
    loadComponent: () =>
      import('./pages/gst-transaction-details/gst-transaction-details')
        .then(m => m.GSTTransactionDetails)
  },

  // GST Transaction Validation
  {
    path: 'validation/:id',
    loadComponent: () =>
      import('./pages/gst-transaction-validation/gst-transaction-validation')
        .then(m => m.GSTTransactionValidation)
  },

  // Invalid Route
  {
    path: '**',
    redirectTo: ''
  }

];
