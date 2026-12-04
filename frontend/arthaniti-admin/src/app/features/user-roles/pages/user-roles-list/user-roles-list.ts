
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import {
  forkJoin,
  finalize,
  TimeoutError,
  timeout
} from 'rxjs';

import { UserRoleService } from '../../../../core/services/user-role.service';

import {
  TenantUser,
  TenantUserRole,
  TenantRole,
  Tenant,
  UserRoleRow,
  DialogMode,
  UserDialogData,
  DEFAULT_TENANT_ROLES
} from '../../../../core/models/user-role.model';

import { UserDialogComponent } from '../user-roles-dialog/user-roles-dialog';

@Component({
  selector: 'app-user-roles-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    UserDialogComponent
  ],
  templateUrl: './user-roles-list.html',
  styleUrl: './user-roles-list.css'
})
export class UserRolesList implements OnInit {

  private readonly userRoleService = inject(UserRoleService);
  private readonly cdr = inject(ChangeDetectorRef);
  private tenantRequestVersion = 0;

  users: TenantUser[] = [];
  assignments: TenantUserRole[] = [];
  roles: TenantRole[] = [];
  tenants: Tenant[] = [];

  rows: UserRoleRow[] = [];

  searchText = '';
  currentPage = 1;
  pageSize = 10;

  loading = false;
  errorMessage = '';
  warningMessage = '';
  successMessage = '';

  selectedRoleByUser: Record<number, number | null> = {};
  pendingUserActions = new Set<number>();

  // User Dialog
  showUserDialog = false;
  dialogMode: DialogMode = 'create';
  selectedUser: TenantUser | null = null;
  savingUser = false;
  dialogErrorMessage = '';

  ngOnInit(): void {
    this.loadData();
  }

  // Load all data
  loadData(): void {
    this.loading = true;
    this.errorMessage = '';
    this.warningMessage = '';
    this.successMessage = '';

    const tenantRequestVersion = ++this.tenantRequestVersion;
    this.tenants = [];

    this.userRoleService.getTenants()
      .pipe(
        timeout({ first: 15000 }),
        finalize(() => this.cdr.markForCheck())
      )
      .subscribe({
        next: response => {
          if (tenantRequestVersion !== this.tenantRequestVersion) {
            return;
          }

          if (!response.success || !Array.isArray(response.data)) {
            this.warningMessage =
              response.message || 'Tenant names could not be loaded.';
            this.buildRows();
            return;
          }

          this.tenants = response.data;
          this.buildRows();
        },
        error: error => {
          if (tenantRequestVersion !== this.tenantRequestVersion) {
            return;
          }

          this.warningMessage =
            `Tenant names could not be loaded. ${this.describeRequestError(error)}`;
          this.buildRows();
        }
      });

    forkJoin({
      users: this.userRoleService.getUsers(),

      assignments: this.userRoleService.getUserRoles(),

      roles: this.userRoleService.getRoles()
    })
    .pipe(
      timeout({ first: 15000 }),
      finalize(() => this.cdr.markForCheck())
    )
    .subscribe({

      next: response => {
        const invalidResponse = [
          response.users,
          response.assignments,
          response.roles
        ].find(item => !item.success || !Array.isArray(item.data));

        if (invalidResponse) {
          this.loading = false;
          this.errorMessage =
            (!invalidResponse.success && invalidResponse.message) ||
            'The API returned an invalid Users & Roles response.';
          return;
        }

        this.users = response.users.data;

        this.assignments = response.assignments.data;

        this.roles = response.roles.data
          .filter(role => role.isActive);

        this.buildRows();

        this.loading = false;
      },

      error: error => {

        console.error('Users & Roles API error:', error);

        this.loading = false;

        this.errorMessage = this.describeRequestError(error);
      }
    });
  }

  // API error handling
  private describeRequestError(error: unknown): string {

    if (error instanceof TimeoutError) {
      return 'The API did not respond within 15 seconds. Check that the backend is running.';
    }

    if (error instanceof HttpErrorResponse) {

      const endpoint = error.url || 'the API';

      if (error.status === 0) {
        return `Could not connect to ${endpoint}. Check backend, HTTPS certificate and CORS configuration.`;
      }

      if (error.status === 401) {
        return `Authentication failed for ${endpoint}. Please sign in again.`;
      }

      if (error.status === 403) {
        return `Access denied for ${endpoint}. Check your account permissions.`;
      }

      const detail = error.error?.message || error.message;

      return `${endpoint} returned HTTP ${error.status}${detail ? `: ${detail}` : '.'}`;
    }

    return 'Unable to load Users & Roles due to an unexpected error.';
  }

  // Build user rows
  buildRows(): void {

    this.rows = this.users.map(user => {

      const tenant = this.tenants.find(
        x => x.tenantId === user.tenantId
      );

      return {
        ...user,

        tenantName:
          tenant?.name ||
          tenant?.tenantName ||
          `Tenant ${user.tenantId}`,

        roles: this.assignments.filter(
          assignment =>
            assignment.tenantUserId === user.tenantUserId &&
            assignment.isActive
        )
      };
    });
  }

  // Search
  get filteredRows(): UserRoleRow[] {

    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      return this.rows;
    }

    return this.rows.filter(user => {

      const roleNames = user.roles
        .map(role => this.getRoleName(role.tenantRoleId))
        .join(' ');

      return (
        (user.fullName?.toLowerCase().includes(search) ?? false) ||
        (user.email?.toLowerCase().includes(search) ?? false) ||
        (user.tenantName?.toLowerCase().includes(search) ?? false) ||
        roleNames.toLowerCase().includes(search)
      );
    });
  }

  // Pagination
  get paginatedRows(): UserRoleRow[] {

    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredRows.slice(start, start + this.pageSize);
  }

  get totalPages(): number {

    return Math.max(
      1,
      Math.ceil(this.filteredRows.length / this.pageSize)
    );
  }

  onSearchChange(): void {
    this.currentPage = 1;
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
  }

  previousPage(): void {

    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  nextPage(): void {

    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  // Role name
  getRoleName(roleId: number): string {

    return this.roles.find(
      role => role.tenantRoleId === roleId
    )?.name || `Role ${roleId}`;
  }

  // Available role options
  getRoleOptions(user: UserRoleRow): TenantRole[] {

    const assignedIds = user.roles.map(
      role => role.tenantRoleId
    );

    return this.roles.filter(role =>
      role.tenantId === user.tenantId &&
      !assignedIds.includes(role.tenantRoleId)
    );
  }

  // User initials
  getInitials(name: string): string {

    return (name || 'U')
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map(part => part.charAt(0).toUpperCase())
      .join('');
  }

  // Assign role
  assignRole(user: UserRoleRow): void {

    const roleId = this.selectedRoleByUser[user.tenantUserId];

    if (!roleId) {
      return;
    }

    this.userRoleService
      .assignRole(user.tenantUserId, roleId)
      .pipe(finalize(() => this.cdr.markForCheck()))
      .subscribe({

        next: () => {

          this.selectedRoleByUser[user.tenantUserId] = null;

          this.loadData();
        },

        error: error => {

          alert(
            error?.error?.message ||
            'Unable to assign role.'
          );
        }
      });
  }

  // Remove only role assignment
  removeRole(assignment: TenantUserRole): void {

    const confirmed = confirm(
      'Are you sure you want to remove this role assignment?'
    );

    if (!confirmed) {
      return;
    }

    this.userRoleService
      .removeRole(assignment.tenantUserRoleId)
      .pipe(finalize(() => this.cdr.markForCheck()))
      .subscribe({

        next: () => {
          this.loadData();
        },

        error: error => {

          alert(
            error?.error?.message ||
            'Unable to remove role.'
          );
        }
      });
  }

  toggleUserStatus(user: UserRoleRow): void {
    if (this.pendingUserActions.has(user.tenantUserId)) {
      return;
    }

    const isActive = !user.isActive;
    const action = isActive ? 'activate' : 'deactivate';
    this.pendingUserActions.add(user.tenantUserId);
    this.successMessage = '';

    this.userRoleService.updateUser(user.tenantUserId, {
      isPrimary: user.isPrimary,
      status: isActive ? 1 : 0,
      isActive
    }).pipe(finalize(() => {
      this.pendingUserActions.delete(user.tenantUserId);
      this.cdr.markForCheck();
    })).subscribe({
      next: response => {
        if (!response.success || !response.data) {
          alert(response.message || `Unable to ${action} user.`);
          return;
        }

        this.loadData();
        this.successMessage = `User ${isActive ? 'activated' : 'deactivated'} successfully.`;
      },
      error: error => {
        alert(error?.error?.message || `Unable to ${action} user.`);
      }
    });
  }

  deleteUser(user: UserRoleRow): void {
    if (
      this.pendingUserActions.has(user.tenantUserId) ||
      !confirm(`Delete ${user.fullName}? This will remove the user from the list.`)
    ) {
      return;
    }

    this.pendingUserActions.add(user.tenantUserId);
    this.successMessage = '';

    this.userRoleService.deleteUser(user.tenantUserId)
      .pipe(finalize(() => {
        this.pendingUserActions.delete(user.tenantUserId);
        this.cdr.markForCheck();
      }))
      .subscribe({
        next: response => {
          if (!response.success) {
            alert(response.message || 'Unable to delete user.');
            return;
          }

          this.loadData();
          this.successMessage = 'User deleted successfully.';
        },
        error: error => {
          alert(error?.error?.message || 'Unable to delete user.');
        }
      });
  }

  // Open Create User Dialog
  openCreateUserDialog(): void {

    this.dialogMode = 'create';

    this.selectedUser = null;

    this.showUserDialog = true;
  }

  openEditUserDialog(user: UserRoleRow): void {
    this.dialogMode = 'edit';
    this.selectedUser = { ...user };
    this.dialogErrorMessage = '';
    this.showUserDialog = true;
  }

  // Close Dialog
  closeUserDialog(): void {
    if (this.savingUser) {
      return;
    }

    this.showUserDialog = false;

    this.selectedUser = null;
    this.dialogErrorMessage = '';
  }

  // Dialog Save
  handleDialogSave(data: UserDialogData): void {
    if (this.savingUser) {
      return;
    }

    if (this.dialogMode === 'edit') {
      if (!this.selectedUser) {
        this.dialogErrorMessage = 'Select a user before saving changes.';
        return;
      }

      const status = data.status === 'active' ? 1 : 0;
      this.savingUser = true;
      this.dialogErrorMessage = '';

      this.userRoleService.updateUser(this.selectedUser.tenantUserId, {
        isPrimary: data.isPrimary,
        status,
        isActive: status === 1
      }).pipe(finalize(() => this.cdr.markForCheck())).subscribe({
        next: response => {
          this.savingUser = false;

          if (!response.success || !response.data) {
            this.dialogErrorMessage =
              response.message || 'The user could not be updated.';
            return;
          }

          this.closeUserDialog();
          this.loadData();
          this.successMessage = 'User updated successfully.';
        },
        error: error => {
          this.savingUser = false;
          this.dialogErrorMessage = this.describeRequestError(error);
        }
      });
      return;
    }

    const defaultRole = DEFAULT_TENANT_ROLES.find(
      role => role.code === data.role
    );

    if (!defaultRole) {
      this.dialogErrorMessage =
        'Select one of the available default roles.';
      return;
    }

    this.savingUser = true;
    this.dialogErrorMessage = '';

    this.userRoleService.provisionUser({
      fullName: data.fullName,
      email: data.email,
      tenantRoleCode: defaultRole.code,
      status: data.status
    }).pipe(finalize(() => this.cdr.markForCheck())).subscribe({
      next: response => {
        this.savingUser = false;

        if (!response.success || !response.data) {
          this.dialogErrorMessage =
            response.message || 'The user could not be created.';
          return;
        }

        const password = response.data.temporaryPassword;
        this.closeUserDialog();
        this.loadData();
        this.successMessage = password
          ? `User created. Temporary password: ${password}`
          : 'User created, but the temporary password was not returned. Do not retry; reset the password before sharing access.';
      },
      error: error => {
        this.savingUser = false;
        this.dialogErrorMessage = this.describeRequestError(error);
      }
    });
  }

  // Track rows
  trackByUserId(
    index: number,
    user: UserRoleRow
  ): number {

    return user.tenantUserId;
  }

  trackByAssignmentId(
    index: number,
    role: TenantUserRole
  ): number {

    return role.tenantUserRoleId;
  }
}
