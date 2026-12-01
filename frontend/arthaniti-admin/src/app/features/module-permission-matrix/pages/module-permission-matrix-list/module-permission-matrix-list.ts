import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

import {
  ModulePermission,
  ModulePermissionUpdate
} from '../../../../core/models/module-permission-matrix.model';

import {
  ModulePermissionService
} from '../../../../core/services/module-permission-matrix.service';

@Component({
  selector: 'app-module-permission-matrix',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './module-permission-matrix-list.html',
  // styleUrls: [
  //   './module-permission-matrix-list.css',
  //   '../../../shared/shared-ui.css'
  // ]
  styleUrls: [
  './module-permission-matrix-list.css'
]
})
export class ModulePermissionMatrixComponent implements OnInit {

  private readonly permissionService = inject(ModulePermissionService);
  private readonly cdr = inject(ChangeDetectorRef);

  modules: ModulePermission[] = [];

  isLoading = false;
  isSaving = false;

  errorMessage = '';
  actionError = '';
  successMessage = '';

  searchText = '';
  selectedRole = 'platform-super-admin';

  currentPage = 1;
  readonly pageSize = 10;

  readonly roles = [
    { value: 'platform-super-admin', label: 'Platform Super Admin' },
    { value: 'tenant-admin', label: 'Tenant Admin' },
    { value: 'partner', label: 'Partner' },
    { value: 'accountant', label: 'Accountant' },
    { value: 'staff', label: 'Staff' }
  ];

  readonly permissionKeys = ['view', 'create', 'edit', 'delete', 'approve'] as const;

  ngOnInit(): void {
    this.loadPermissions();
  }

  private extractArray<T>(response: unknown): T[] {
    if (Array.isArray(response)) {
      return response as T[];
    }

    if (typeof response !== 'object' || response === null) {
      return [];
    }

    const obj = response as Record<string, unknown>;

    for (const key of ['data', 'items', 'results', '$values']) {
      const value = obj[key];

      if (Array.isArray(value)) {
        return value as T[];
      }

      if (typeof value === 'object' && value !== null) {
        const nested = this.extractArray<T>(value);
        if (nested.length > 0) {
          return nested;
        }
      }
    }

    return [];
  }

  loadPermissions(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.permissionService
      .getByRole(this.selectedRole)
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          this.modules = this.extractArray<ModulePermission>(response)
            .map(m => ({
              ...m,
              moduleId: Number(m.moduleId)
            }));

          this.currentPage = Math.min(this.currentPage, this.pageCount);
          this.cdr.detectChanges();
        },
        error: (error: unknown) => {
          console.error('Failed to load module permissions:', error);
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to load module permissions.'
          );
          this.cdr.detectChanges();
        }
      });
  }

  get filteredModules(): ModulePermission[] {
    const search = this.searchText.trim().toLowerCase();

    return this.modules.filter(m =>
      !search ||
      (m.moduleName ?? '').toLowerCase().includes(search)
    );
  }

  get pagedModules(): ModulePermission[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.filteredModules.slice(start, start + this.pageSize);
  }

  get pageCount(): number {
    return Math.max(1, Math.ceil(this.filteredModules.length / this.pageSize));
  }

  onRoleChange(): void {
    this.currentPage = 1;
    this.loadPermissions();
  }

  onFiltersChanged(): void {
    this.currentPage = 1;
  }

  previousPage(): void {
    this.currentPage = Math.max(1, this.currentPage - 1);
  }

  nextPage(): void {
    this.currentPage = Math.min(this.pageCount, this.currentPage + 1);
  }

  togglePermission(module: ModulePermission, key: string, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    (module as any)[key] = checked;
  }

  savePermissions(): void {
    if (this.isSaving) {
      return;
    }

    this.isSaving = true;
    this.actionError = '';
    this.successMessage = '';

    const payload: ModulePermissionUpdate[] = this.modules.map(m => ({
      moduleId: m.moduleId,
      role: this.selectedRole,
      view: m.view,
      create: m.create,
      edit: m.edit,
      delete: m.delete,
      approve: m.approve
    }));

    this.permissionService
      .updateBulk(payload)
      .pipe(
        finalize(() => {
          this.isSaving = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          if (response && response.success === false) {
            this.actionError = response.message || 'Failed to save permissions.';
            return;
          }

          this.successMessage = response?.message || 'Permissions saved successfully.';
          this.loadPermissions();
        },
        error: (error: unknown) => {
          console.error('Failed to save permissions:', error);
          this.actionError = this.getErrorMessage(
            error,
            'Failed to save permissions.'
          );
        }
      });
  }

  trackByModuleId(_index: number, module: ModulePermission): number {
    return module.moduleId;
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    const httpError = error instanceof HttpErrorResponse ? error : null;
    const body: unknown = httpError?.error;

    if (typeof body === 'object' && body !== null) {
      const obj = body as Record<string, unknown>;

      const message = typeof obj['message'] === 'string' ? obj['message'] : '';
      const errors = Array.isArray(obj['errors'])
        ? obj['errors'].filter((item): item is string => typeof item === 'string')
        : [];

      if (errors.length || message) {
        return errors.join(' ') || message;
      }
    }

    switch (httpError?.status) {
      case 400:
        return 'The request is invalid. Check the submitted details.';
      case 401:
        return 'Your session has expired. Please sign in again.';
      case 403:
        return 'You do not have permission to manage module permissions.';
      case 404:
        return 'The requested API endpoint or record was not found.';
      case 500:
        return 'The server encountered an error. Please try again later.';
      default:
        return httpError?.message ||
          (error instanceof Error ? error.message : fallback);
    }
  }
}