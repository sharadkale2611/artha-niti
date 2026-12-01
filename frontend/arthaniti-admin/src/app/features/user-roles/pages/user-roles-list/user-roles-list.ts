
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { UserDialogComponent } from '../user-roles-dialog/user-roles-dialog';

import { UserService } from '../../../../core/services/user-role.service';

import {
  TenantUser,
  UserRole,
  UserStatus,
  DialogMode,
  UserDialogData,
  TenantOption,
  UserCreate,
  UserUpdate,
  TenantAssignmentCreate
} from '../../../../core/models/user-role.model';

import { Observable } from 'rxjs';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    UserDialogComponent
  ],
  templateUrl: './user-roles-list.html',
  styleUrls: ['./user-roles-list.css']
})
export class UserListComponent implements OnInit {

  private readonly userService = inject(UserService);

  Math = Math;

  users: TenantUser[] = [];

  roles: UserRole[] = [
    'Tenant Admin',
    'Manager',
    'Read-only User',
    'Partner',
    'Accountant',
    'Staff'
  ];

  tenants: TenantOption[] = [];

  searchTerm = '';

  currentPage = 1;
  pageSize = 10;

  isDialogOpen = false;
  isLoading = false;
  isSaving = false;

  errorMessage = '';

  dialogMode: DialogMode = 'create';

  selectedUser: TenantUser | null = null;

  ngOnInit(): void {
    this.loadUsers();
  }

  // FETCH USERS

  loadUsers(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.userService.getUsers().subscribe({
      next: (response: TenantUser[]) => {
        this.users = response ?? [];
        this.currentPage = 1;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading users:', error);
        this.errorMessage = 'Unable to load users. Please try again.';
        this.isLoading = false;
      }
    });
  }

  // FILTER USERS

  get filteredUsers(): TenantUser[] {
    const search = this.searchTerm.trim().toLowerCase();

    if (!search) {
      return this.users;
    }

    return this.users.filter(user => {
      const details =
        user.fullName.toLowerCase().includes(search) ||
        user.email.toLowerCase().includes(search) ||
        user.role.toLowerCase().includes(search) ||
        user.status.toLowerCase().includes(search);

      const memberships = (user.memberships ?? []).some(item =>
        item.tenantName.toLowerCase().includes(search) ||
        item.role.toLowerCase().includes(search)
      );

      return details || memberships;
    });
  }

  // PAGINATION

  get totalPages(): number {
    return Math.max(
      1,
      Math.ceil(this.filteredUsers.length / this.pageSize)
    );
  }

  get paginatedUsers(): TenantUser[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredUsers.slice(
      start,
      start + this.pageSize
    );
  }

  getInitials(name: string): string {
    return name
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map(part => part.charAt(0).toUpperCase())
      .join('');
  }

  // CREATE DIALOG

  openCreateDialog(): void {
    this.dialogMode = 'create';
    this.selectedUser = null;
    this.isDialogOpen = true;
  }

  // EDIT DIALOG

  openEditDialog(user: TenantUser): void {
    this.dialogMode = 'edit';
    this.selectedUser = user;
    this.isDialogOpen = true;
  }

  // ASSIGN TENANT DIALOG

  openAssignDialog(user: TenantUser): void {
    this.dialogMode = 'assign';
    this.selectedUser = user;
    this.isDialogOpen = true;
  }

  // CLOSE DIALOG

  closeDialog(): void {
    this.isDialogOpen = false;
    this.selectedUser = null;
  }

  // SAVE / UPDATE / ASSIGN

  handleDialogSave(data: UserDialogData): void {
    this.isSaving = true;

    let request$: Observable<unknown>;

    if (this.dialogMode === 'create') {

      const payload: UserCreate = {
        fullName: data.fullName,
        email: data.email,
        role: data.role
      };

      request$ = this.userService.createUser(payload);

    } else if (
      this.dialogMode === 'edit' &&
      this.selectedUser
    ) {

      const payload: UserUpdate = {
        fullName: data.fullName,
        email: data.email,
        role: data.role,
        isActive: data.status === 'active'
      };

      request$ = this.userService.updateUser(
        this.selectedUser.userId,
        payload
      );

    } else if (
      this.dialogMode === 'assign' &&
      this.selectedUser &&
      data.tenantId !== null
    ) {

      const payload: TenantAssignmentCreate = {
        tenantId: data.tenantId,
        role: data.membershipRole
      };

      request$ = this.userService.assignTenant(
        this.selectedUser.userId,
        payload
      );

    } else {
      this.isSaving = false;
      return;
    }

    request$.subscribe({
      next: () => {
        this.isSaving = false;
        this.closeDialog();
        this.loadUsers();
      },
      error: (error) => {
        console.error('Error saving user:', error);
        this.isSaving = false;
        this.errorMessage = 'Unable to save user. Please try again.';
      }
    });
  }

  // REMOVE MEMBERSHIP

  removeMembership(
    userId: number,
    membershipId: number
  ): void {
    if (!confirm('Are you sure you want to remove this membership?')) {
      return;
    }

    this.userService.removeMembership(
      userId,
      membershipId
    ).subscribe({
      next: () => this.loadUsers(),
      error: (error) => {
        console.error('Error removing membership:', error);
        this.errorMessage = 'Unable to remove membership.';
      }
    });
  }

  // CHANGE ACCOUNT STATUS

  toggleStatus(user: TenantUser): void {
    const newStatus: UserStatus =
      user.status === 'active' ? 'inactive' : 'active';

    this.userService.updateStatus(
      user.userId,
      newStatus
    ).subscribe({
      next: () => this.loadUsers(),
      error: (error) => {
        console.error('Error updating status:', error);
        this.errorMessage = 'Unable to update account status.';
      }
    });
  }

  // PAGINATION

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

  changePageSize(): void {
    this.currentPage = 1;
  }

  trackById(index: number, user: TenantUser): number {
    return user.userId;
  }
}
