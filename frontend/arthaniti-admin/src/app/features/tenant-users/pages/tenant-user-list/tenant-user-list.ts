
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import {
  TenantUser,
  TenantOption,
  TenantUserDialogComponent
} from '../tenant-user-dialog/tenant-user-dialog';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-tenant-user-list',
  standalone: true,
  imports: [CommonModule, TenantUserDialogComponent,FormsModule],
  templateUrl: './tenant-user-list.html',
  styleUrl: './tenant-user-list.css'
})
export class TenantUserListComponent {

  searchText = '';
  selectedTenantId = 0;
  showDialog = false;
  editMode = false;
  selectedUser: TenantUser | null = null;

  // Temporary UI data. Replace with Tenants API response.
  tenants: TenantOption[] = [
    { tenantId: 1, name: 'Development CA Firm' },
    { tenantId: 2, name: 'ABC CA Firm' },
    { tenantId: 3, name: 'XYZ CA Firm' }
  ];

  tenantUsers: TenantUser[] = [
    {
      tenantUserId: 1,
      tenantId: 1,
      userId: 'user-001',
      isPrimary: true,
      status: 1,
      joinedAt: '2026-01-10',
      isActive: true
    },
    {
      tenantUserId: 2,
      tenantId: 1,
      userId: 'user-002',
      isPrimary: false,
      status: 1,
      joinedAt: '2026-02-15',
      isActive: true
    },
    {
      tenantUserId: 3,
      tenantId: 2,
      userId: 'user-003',
      isPrimary: true,
      status: 0,
      joinedAt: '2026-03-20',
      isActive: false
    }
  ];

  get filteredUsers(): TenantUser[] {
    return this.tenantUsers.filter(user => {

      const tenantMatch =
        !this.selectedTenantId ||
        user.tenantId === this.selectedTenantId;

      const search = this.searchText.toLowerCase();

      const searchMatch =
        !search ||
        user.userId.toLowerCase().includes(search) ||
        this.getTenantName(user.tenantId).toLowerCase().includes(search);

      return tenantMatch && searchMatch;
    });
  }

  getTenantName(tenantId: number): string {
    return this.tenants.find(t => t.tenantId === tenantId)?.name ?? 'Unknown';
  }

  openCreateDialog(): void {
    this.editMode = false;
    this.selectedUser = null;
    this.showDialog = true;
  }

  openEditDialog(user: TenantUser): void {
    this.editMode = true;
    this.selectedUser = { ...user };
    this.showDialog = true;
  }

  saveUser(user: TenantUser): void {

    if (this.editMode) {
      this.tenantUsers = this.tenantUsers.map(item =>
        item.tenantUserId === user.tenantUserId
          ? user
          : item
      );
    } else {
      const newUser: TenantUser = {
        ...user,
        tenantUserId: Math.max(
          0,
          ...this.tenantUsers.map(x => x.tenantUserId)
        ) + 1
      };

      this.tenantUsers = [newUser, ...this.tenantUsers];
    }

    this.closeDialog();
  }

  deleteUser(user: TenantUser): void {
    const confirmed = confirm(
      'Are you sure you want to remove this tenant user?'
    );

    if (confirmed) {
      this.tenantUsers = this.tenantUsers.filter(
        x => x.tenantUserId !== user.tenantUserId
      );
    }
  }

  closeDialog(): void {
    this.showDialog = false;
    this.selectedUser = null;
  }
}
