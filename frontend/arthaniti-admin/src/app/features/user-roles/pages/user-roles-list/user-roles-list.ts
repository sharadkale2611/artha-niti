
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { forkJoin, of, TimeoutError, timeout } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { UserRoleService } from '../../../../core/services/user-role.service';

import {
  TenantUser,
  TenantUserRole,
  TenantRole,
  Tenant,
  UserRoleRow
} from '../../../../core/models/user-role.model';

@Component({
  selector: 'app-user-roles-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-roles-list.html',
  styleUrl: './user-roles-list.css'
})
export class UserRolesList implements OnInit {
  private readonly userRoleService = inject(UserRoleService);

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

  selectedRoleByUser: Record<number, number | null> = {};

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.errorMessage = '';
    this.warningMessage = '';

    forkJoin({
      users: this.userRoleService.getUsers(),
      assignments: this.userRoleService.getUserRoles(),
      roles: this.userRoleService.getRoles(),
      tenants: this.userRoleService.getTenants().pipe(
        catchError(error => {
          this.warningMessage = `Tenant names could not be loaded. ${this.describeRequestError(error)}`;
          return of({ success: false, data: [], message: '', errors: null });
        })
      )
    }).pipe(timeout({ first: 15000 })).subscribe({
      next: (response) => {
        this.users = response.users.data ?? [];
        this.assignments = response.assignments.data ?? [];
        this.roles = (response.roles.data ?? []).filter(x => x.isActive);
        this.tenants = response.tenants.data ?? [];

        this.buildRows();
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage = this.describeRequestError(error);
      }
    });
  }

  private describeRequestError(error: unknown): string {
    if (error instanceof TimeoutError) {
      return 'The API did not respond within 15 seconds. Check that the backend is running and responding.';
    }

    if (error instanceof HttpErrorResponse) {
      const endpoint = error.url || 'the API';

      if (error.status === 0) {
        return `Could not connect to ${endpoint}. Check the backend, HTTPS certificate, and CORS configuration.`;
      }

      if (error.status === 401) {
        return `Authentication failed for ${endpoint} (HTTP 401). Sign in again with a valid account.`;
      }

      if (error.status === 403) {
        return `Access was denied for ${endpoint} (HTTP 403). Check that your account has the required role.`;
      }

      const detail = error.error?.message || error.message;
      return `${endpoint} returned HTTP ${error.status}${detail ? `: ${detail}` : '.'}`;
    }

    return 'Unable to load Users & Roles due to an unexpected error.';
  }

  buildRows(): void {
    this.rows = this.users.map(user => {
      const tenant = this.tenants.find(
        x => x.tenantId === user.tenantId
      );

      return {
        ...user,
        tenantName: tenant?.name || tenant?.tenantName || `Tenant ${user.tenantId}`,
        roles: this.assignments.filter(
          assignment =>
            assignment.tenantUserId === user.tenantUserId &&
            assignment.isActive
        )
      };
    });
  }

  get filteredRows(): UserRoleRow[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      return this.rows;
    }

    return this.rows.filter(user => {
      const roleNames = user.roles
        .map(x => this.getRoleName(x.tenantRoleId))
        .join(' ');

      return (
        (user.fullName?.toLowerCase().includes(search) ?? false) ||
        (user.email?.toLowerCase().includes(search) ?? false) ||
        (user.tenantName?.toLowerCase().includes(search) ?? false) ||
        roleNames.toLowerCase().includes(search)
      );
    });
  }

  get paginatedRows(): UserRoleRow[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredRows.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.filteredRows.length / this.pageSize));
  }

  getRoleName(roleId: number): string {
    return this.roles.find(x => x.tenantRoleId === roleId)?.name
      || `Role ${roleId}`;
  }

  getRoleOptions(user: UserRoleRow): TenantRole[] {
    const assignedIds = user.roles.map(x => x.tenantRoleId);

    return this.roles.filter(role =>
      role.tenantId === user.tenantId &&
      !assignedIds.includes(role.tenantRoleId)
    );
  }

  getInitials(name: string): string {
    return (name || 'U')
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map(part => part.charAt(0).toUpperCase())
      .join('');
  }

  onSearchChange(): void {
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

  assignRole(user: UserRoleRow): void {
    const roleId = this.selectedRoleByUser[user.tenantUserId];

    if (!roleId) {
      return;
    }

    this.userRoleService
      .assignRole(user.tenantUserId, roleId)
      .subscribe({
        next: () => {
          this.selectedRoleByUser[user.tenantUserId] = null;
          this.loadData();
        },
        error: error => {
          alert(error?.error?.message || 'Unable to assign role.');
        }
      });
  }

  removeRole(assignment: TenantUserRole): void {
    const confirmed = confirm(
      'Are you sure you want to remove this role assignment?'
    );

    if (!confirmed) {
      return;
    }

    this.userRoleService
      .removeRole(assignment.tenantUserRoleId)
      .subscribe({
        next: () => this.loadData(),
        error: error => {
          alert(error?.error?.message || 'Unable to remove role.');
        }
      });
  }

  trackByUserId(index: number, user: UserRoleRow): number {
    return user.tenantUserId;
  }

  trackByAssignmentId(index: number, role: TenantUserRole): number {
    return role.tenantUserRoleId;
  }
}
