
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  forkJoin,
  finalize,
  timeout,
  TimeoutError
} from 'rxjs';

import {
  TenantModule,
  TenantRole,
  ModulePermissionMatrix,
  ModulePermissionUpdate,
  ModulePermissionBulkUpdate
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
  styleUrls: ['./module-permission-matrix-list.css']
})
export class ModulePermissionMatrixComponent implements OnInit {

  private readonly permissionService = inject(ModulePermissionService);
  private readonly cdr = inject(ChangeDetectorRef);

  // =====================================
  // DATA
  // =====================================

  roles: TenantRole[] = [];
  tenantModules: TenantModule[] = [];
  permissionRecords: ModulePermissionMatrix[] = [];

  selectedRoleId: number | null = null;

  modules: Array<TenantModule & {
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canApprove: boolean;
  }> = [];

  // =====================================
  // LOADING AND MESSAGES
  // =====================================

  isLoading = false;
  isSaving = false;

  errorMessage = '';
  actionError = '';
  successMessage = '';

  // =====================================
  // SEARCH AND PAGINATION
  // =====================================

  searchText = '';

  currentPage = 1;
  readonly pageSize = 10;

  readonly permissionKeys = [
    'canView',
    'canCreate',
    'canEdit',
    'canDelete',
    'canApprove'
  ] as const;

  // =====================================
  // INITIALIZATION
  // =====================================

  ngOnInit(): void {
    this.loadInitialData();
  }

  // =====================================
  // LOAD ROLES AND MODULES
  // =====================================

  loadInitialData(): void {

    this.isLoading = true;
    this.errorMessage = '';
    this.actionError = '';
    this.successMessage = '';

    forkJoin({
      roles: this.permissionService.getRoles(),
      modules: this.permissionService.getModules()
    })
      .pipe(
        timeout(15000)
      )
      .subscribe({

        next: ({ roles, modules }) => {

          // Only active and non-deleted records
          this.roles = (roles ?? []).filter(
            role => role.isActive && !role.isDeleted
          );

          this.tenantModules = (modules ?? []).filter(
            module => module.isActive && !module.isDeleted
          );

          if (this.roles.length === 0) {
            this.isLoading = false;
            this.errorMessage = 'No active roles found.';
            this.cdr.detectChanges();
            return;
          }

          if (this.tenantModules.length === 0) {
            this.isLoading = false;
            this.errorMessage = 'No active modules found.';
            this.cdr.detectChanges();
            return;
          }

          // Select first role by default
          this.selectedRoleId = this.roles[0].tenantRoleId;

          // Load permissions for selected role
          // loadPermissions() manages its own loading state
          this.loadPermissions();
        },

        error: (error: unknown) => {

          console.error('Initial data loading error:', error);

          this.isLoading = false;

          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to load roles and modules.'
          );

          this.cdr.detectChanges();
        }
      });
  }

  // =====================================
  // LOAD PERMISSIONS BY ROLE
  // =====================================

  loadPermissions(): void {

    if (this.selectedRoleId === null) {
      this.errorMessage = 'Please select a role.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.actionError = '';

    const roleId = this.selectedRoleId;

    this.permissionService
      .getByRole(roleId)
      .pipe(
        timeout(15000),
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({

        next: (response) => {

          console.log('Permission Matrix Response:', response);

          this.permissionRecords = response ?? [];

          // Merge modules with saved permissions
          this.modules = this.tenantModules.map(module => {

            const permission = this.permissionRecords.find(
              p => Number(p.moduleId) === Number(module.moduleId)
            );

            return {
              ...module,

              canView: permission?.canView ?? false,
              canCreate: permission?.canCreate ?? false,
              canEdit: permission?.canEdit ?? false,
              canDelete: permission?.canDelete ?? false,
              canApprove: permission?.canApprove ?? false
            };
          });

          this.currentPage = 1;

          this.cdr.detectChanges();
        },

        // error: (error: unknown) => {

        //   console.error('Permission loading error:', error);

        //   this.modules = [];
        //   this.permissionRecords = [];

        //   this.errorMessage = this.getErrorMessage(
        //     error,
        //     'Unable to load module permissions.'
        //   );

        //   this.cdr.detectChanges();
        // }
        error: (error: unknown) => {
  console.error('Permission loading error:', error);

  this.permissionRecords = [];

  // Keep modules visible with unchecked permissions
  this.modules = this.tenantModules.map(module => ({
    ...module,
    canView: false,
    canCreate: false,
    canEdit: false,
    canDelete: false,
    canApprove: false
  }));

  this.errorMessage = this.getErrorMessage(
    error,
    'Unable to load permissions.'
  );

  this.cdr.detectChanges();
}
      });
  }

  // =====================================
  // ROLE CHANGE
  // =====================================

  onRoleChange(): void {

    if (this.selectedRoleId === null) {
      return;
    }

    this.currentPage = 1;
    this.actionError = '';
    this.successMessage = '';
    this.errorMessage = '';

    this.loadPermissions();
  }

  // =====================================
  // SEARCH FILTER
  // =====================================

  get filteredModules() {

    const search = this.searchText.trim().toLowerCase();

    return this.modules.filter(module =>
      !search ||
      (module.moduleName ?? '').toLowerCase().includes(search)
    );
  }

  onFiltersChanged(): void {
    this.currentPage = 1;
  }

  // =====================================
  // PAGINATION
  // =====================================

  get pagedModules() {

    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredModules.slice(
      start,
      start + this.pageSize
    );
  }

  get pageCount(): number {

    return Math.max(
      1,
      Math.ceil(this.filteredModules.length / this.pageSize)
    );
  }

  previousPage(): void {

    this.currentPage = Math.max(
      1,
      this.currentPage - 1
    );
  }

  nextPage(): void {

    this.currentPage = Math.min(
      this.pageCount,
      this.currentPage + 1
    );
  }

  // =====================================
  // TOGGLE PERMISSION
  // =====================================

  togglePermission(
    module: typeof this.modules[number],
    key: typeof this.permissionKeys[number],
    event: Event
  ): void {

    const checked = (event.target as HTMLInputElement).checked;

    module[key] = checked;
  }

  // =====================================
  // SAVE PERMISSIONS
  // =====================================

  savePermissions(): void {

    if (this.isSaving || this.selectedRoleId === null) {
      return;
    }

    if (this.modules.length === 0) {
      this.actionError = 'No module permissions available to save.';
      return;
    }

    this.isSaving = true;
    this.actionError = '';
    this.successMessage = '';

    const permissions: ModulePermissionUpdate[] =
      this.modules.map(module => ({
        moduleId: module.moduleId,
        canView: module.canView,
        canCreate: module.canCreate,
        canEdit: module.canEdit,
        canDelete: module.canDelete,
        canApprove: module.canApprove
      }));

    const payload: ModulePermissionBulkUpdate = {
      roleId: this.selectedRoleId,
      permissions
    };

    this.permissionService
      .saveBulk(payload)
      .pipe(
        timeout(15000),
        finalize(() => {
          this.isSaving = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({

        next: (response) => {

          if (response && response.success === false) {

            this.actionError =
              response.message || 'Failed to save permissions.';

            return;
          }

          this.successMessage =
            response?.message || 'Permissions saved successfully.';

          // Reload saved permissions without clearing success message
          this.loadPermissions();
        },

        error: (error: unknown) => {

          console.error('Permission save error:', error);

          this.actionError = this.getErrorMessage(
            error,
            'Failed to save permissions.'
          );
        }
      });
  }

  // =====================================
  // TRACK BY MODULE ID
  // =====================================

  trackByModuleId(
    _index: number,
    module: TenantModule
  ): number {

    return module.moduleId;
  }

  // =====================================
  // ERROR MESSAGE
  // =====================================

  private getErrorMessage(
    error: unknown,
    fallback: string
  ): string {

    if (error instanceof TimeoutError) {
      return 'Request timed out. Please check whether the backend API is running.';
    }

    const httpError =
      error instanceof HttpErrorResponse ? error : null;

    const body: unknown = httpError?.error;

    if (typeof body === 'object' && body !== null) {

      const obj = body as Record<string, unknown>;

      const message =
        typeof obj['message'] === 'string'
          ? obj['message']
          : '';

      const errors = Array.isArray(obj['errors'])
        ? obj['errors'].filter(
            (item): item is string => typeof item === 'string'
          )
        : [];

      if (errors.length || message) {
        return errors.join(' ') || message;
      }
    }

    switch (httpError?.status) {

      case 0:
        return 'Unable to connect to backend API. Check API URL, server and CORS settings.';

      case 400:
        return 'Invalid request. Please check the submitted data.';

      case 401:
        return 'Your session has expired. Please sign in again.';

      case 403:
        return 'You do not have permission to manage module permissions.';

      case 404:
        return 'Requested API endpoint was not found.';

      case 500:
        return 'Internal server error. Please try again later.';

      default:
        return httpError?.message ||
          (error instanceof Error ? error.message : fallback);
    }
  }
}
