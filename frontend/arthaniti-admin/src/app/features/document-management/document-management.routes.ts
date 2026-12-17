import { Routes } from '@angular/router';

export const DOCUMENT_MANAGEMENT_ROUTES: Routes = [

  // DOCUMENTS
  {
    path: 'documents',
    loadComponent: () =>
      import('./documents/pages/documents-list/documents-list')
        .then(m => m.DocumentsList),
  },

  {
    path: 'recent-documents',
    loadComponent: () =>
      import('./recent-documents/pages/recent-documents-list/recent-documents-list')
        .then(m => m.RecentDocumentsList),
  },

  {
    path: 'trash',
    loadComponent: () =>
      import('./trash/pages/trash-list/trash-list')
        .then(m => m.TrashList),
  },

  // DOCUMENT FOLDERS
  {
    path: 'document-folders',
    loadComponent: () =>
      import('./document-folders/pages/document-folders-list/document-folders-list')
        .then(m => m.DocumentFoldersList),
  },

  // DOCUMENT CHECKLISTS
  {
    path: 'document-checklists',
    loadComponent: () =>
      import('./document-checklists/pages/document-checklists-list/document-checklists-list')
        .then(m => m.DocumentChecklistsList),
  },

  // CHECKLIST ITEMS - CHECKLIST WISE
  {
    path: 'document-checklist-items/:checklistId',
    loadComponent: () =>
      import('./document-checklist-items/pages/document-checklist-items-list/document-checklist-items-list')
        .then(m => m.DocumentChecklistItemsList),
  },

  // CHECKLIST ITEMS - ALL ITEMS
  {
    path: 'document-checklist-items',
    loadComponent: () =>
      import('./document-checklist-items/pages/document-checklist-items-list/document-checklist-items-list')
        .then(m => m.DocumentChecklistItemsList),
  },

  // DOCUMENT REQUESTS
  {
    path: 'document-requests',
    loadComponent: () =>
      import('./document-requests/pages/document-requests-list/document-requests-list')
        .then(m => m.DocumentRequestsList),
  },

  // INWARD / OUTWARD REGISTER
  {
    path: 'document-movements',
    loadComponent: () =>
      import('./document-movements/pages/document-movements-list/document-movements-list')
        .then(m => m.DocumentMovementsList),
  },

  // DEFAULT ROUTE
  {
    path: '',
    redirectTo: 'documents',
    pathMatch: 'full',
  },

];