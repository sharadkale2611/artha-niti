
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserDialogComponent } from '../user-roles-dialog/user-roles-dialog';

export type UserRole =
  | 'Tenant Admin'
  | 'Manager'
  | 'Read-only User'
  | 'Partner'
  | 'Accountant'
  | 'Staff';

export type UserStatus = 'active' | 'inactive';

export interface TenantMembership {
  tenant: string;
  role: UserRole;
}

export interface TenantUser {
  id: number;
  fullName: string;
  email: string;
  role: UserRole;
  status: UserStatus;
  memberships: TenantMembership[];
}

export type DialogMode = 'create' | 'edit' | 'assign';

export interface UserDialogData {
  fullName: string;
  email: string;
  role: UserRole;
  status: UserStatus;
  tenant: string;
  membershipRole: UserRole;
}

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
export class UserListComponent {

  Math = Math;

  roles: UserRole[] = [
    'Tenant Admin',
    'Manager',
    'Read-only User',
    'Partner',
    'Accountant',
    'Staff'
  ];

  tenants: string[] = [
    'Mehta',
    'Sharma',
    'Pinnacle',
    'Crestline',
    'ClearPath',
    'Aarav',
    'Kapoor',
    'Veda',
    'Sahyadri',
    'Banyan',
    'Blue',
    'Nair',
    'Summit',
    'Ledgerwise',
    'Kaveri',
    'Triveni'
  ];

  users: TenantUser[] = [
    {
      id: 1,
      fullName: 'Aditi Shah',
      email: 'aditi.shah@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Mehta', role: 'Tenant Admin' },
        { tenant: 'Sharma', role: 'Manager' },
        { tenant: 'Pinnacle', role: 'Read-only User' }
      ]
    },
    {
      id: 2,
      fullName: 'Rohan Mehta',
      email: 'rohan.mehta@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Sharma', role: 'Read-only User' },
        { tenant: 'ClearPath', role: 'Read-only User' }
      ]
    },
    {
      id: 3,
      fullName: 'Neha Iyer',
      email: 'neha.iyer@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Pinnacle', role: 'Read-only User' },
        { tenant: 'Crestline', role: 'Read-only User' }
      ]
    },
    {
      id: 4,
      fullName: 'Vikram Rao',
      email: 'vikram.rao@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Aarav', role: 'Read-only User' },
        { tenant: 'Kapoor', role: 'Manager' }
      ]
    },
    {
      id: 5,
      fullName: 'Ishita Kapoor',
      email: 'ishita.kapoor@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Kapoor', role: 'Manager' },
        { tenant: 'Veda', role: 'Read-only User' }
      ]
    },
    {
      id: 6,
      fullName: 'Karan Patel',
      email: 'karan.patel@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Sahyadri', role: 'Tenant Admin' },
        { tenant: 'Banyan', role: 'Read-only User' }
      ]
    },
    {
      id: 7,
      fullName: 'Priya Nair',
      email: 'priya.nair@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Blue', role: 'Read-only User' },
        { tenant: 'Sahyadri', role: 'Read-only User' }
      ]
    },
    {
      id: 8,
      fullName: 'Arjun Joshi',
      email: 'arjun.joshi@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Nair', role: 'Read-only User' },
        { tenant: 'Summit', role: 'Manager' }
      ]
    },
    {
      id: 9,
      fullName: 'Mira Desai',
      email: 'mira.desai@mail.in',
      role: 'Staff',
      status: 'active',
      memberships: [
        { tenant: 'Ledgerwise', role: 'Manager' },
        { tenant: 'Kaveri', role: 'Read-only User' }
      ]
    },
    {
      id: 10,
      fullName: 'Dev Kulkarni',
      email: 'dev.kulkarni@mail.in',
      role: 'Staff',
      status: 'inactive',
      memberships: [
        { tenant: 'Triveni', role: 'Read-only User' },
        { tenant: 'Blue', role: 'Read-only User' }
      ]
    }
  ];

  searchTerm = '';

  currentPage = 1;
  pageSize = 10;

  isDialogOpen = false;

  dialogMode: DialogMode = 'create';

  selectedUser: TenantUser | null = null;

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

      const memberships = user.memberships.some(item =>
        item.tenant.toLowerCase().includes(search) ||
        item.role.toLowerCase().includes(search)
      );

      return details || memberships;
    });
  }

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

  openCreateDialog(): void {

    this.dialogMode = 'create';
    this.selectedUser = null;
    this.isDialogOpen = true;
  }

  openEditDialog(user: TenantUser): void {

    this.dialogMode = 'edit';
    this.selectedUser = { ...user };
    this.isDialogOpen = true;
  }

  openAssignDialog(user: TenantUser): void {

    this.dialogMode = 'assign';
    this.selectedUser = user;
    this.isDialogOpen = true;
  }

  closeDialog(): void {

    this.isDialogOpen = false;
    this.selectedUser = null;
  }

  handleDialogSave(data: UserDialogData): void {

    if (this.dialogMode === 'create') {

      const newUser: TenantUser = {
        id: Math.max(0, ...this.users.map(u => u.id)) + 1,
        fullName: data.fullName.trim(),
        email: data.email.trim(),
        role: data.role,
        status: data.status,
        memberships: []
      };

      this.users = [...this.users, newUser];
    }

    else if (
      this.dialogMode === 'edit' &&
      this.selectedUser
    ) {

      this.users = this.users.map(user =>
        user.id === this.selectedUser!.id
          ? {
              ...user,
              fullName: data.fullName.trim(),
              email: data.email.trim(),
              role: data.role,
              status: data.status
            }
          : user
      );
    }

    else if (
      this.dialogMode === 'assign' &&
      this.selectedUser
    ) {

      const user = this.users.find(
        item => item.id === this.selectedUser!.id
      );

      if (!user || !data.tenant) {
        return;
      }

      const exists = user.memberships.some(
        item => item.tenant === data.tenant
      );

      if (exists) {
        alert('This tenant is already assigned.');
        return;
      }

      user.memberships = [
        ...user.memberships,
        {
          tenant: data.tenant,
          role: data.membershipRole
        }
      ];

      this.users = [...this.users];
    }

    this.closeDialog();
  }

  removeMembership(userId: number, index: number): void {

    const user = this.users.find(item => item.id === userId);

    if (!user) return;

    user.memberships = user.memberships.filter(
      (_, i) => i !== index
    );

    this.users = [...this.users];
  }

  toggleStatus(user: TenantUser): void {

    user.status =
      user.status === 'active' ? 'inactive' : 'active';

    this.users = [...this.users];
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

  changePageSize(): void {
    this.currentPage = 1;
  }

  trackById(index: number, user: TenantUser): number {
    return user.id;
  }
}
