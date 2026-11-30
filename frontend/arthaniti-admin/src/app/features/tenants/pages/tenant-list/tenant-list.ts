
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Tenant, TenantDialogComponent } from '../tenant-dialog/tenant-dialog';

@Component({
  selector: 'app-tenant-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TenantDialogComponent],
  templateUrl: './tenant-list.html',
  styleUrl: './tenant-list.css'
})
export class TenantListComponent {

  searchText = '';
  statusFilter = 'all';
  activeFilter = 'all';

  isDialogOpen = false;
  selectedTenant: Tenant | null = null;

  tenants: Tenant[] = [
    {
      tenantId: 1,
      code: 'TEN001',
      name: 'Acme Technologies',
      slug: 'acme-technologies',
      email: 'admin@acme.com',
      phoneNumber: '+91 9876543210',
      logo: '',
      status: 1,
      isActive: true,
      isDeleted: false,
      createdAt: new Date('2026-01-10')
    },
    {
      tenantId: 2,
      code: 'TEN002',
      name: 'Bright Solutions',
      slug: 'bright-solutions',
      email: 'info@bright.com',
      phoneNumber: '+91 9876543211',
      logo: '',
      status: 1,
      isActive: true,
      isDeleted: false,
      createdAt: new Date('2026-02-15')
    },
    {
      tenantId: 3,
      code: 'TEN003',
      name: 'Nova Enterprises',
      slug: 'nova-enterprises',
      email: 'contact@nova.com',
      phoneNumber: '+91 9876543212',
      logo: '',
      status: 2,
      isActive: false,
      isDeleted: false,
      createdAt: new Date('2026-03-05')
    },
    {
      tenantId: 4,
      code: 'TEN004',
      name: 'Global Systems',
      slug: 'global-systems',
      email: 'hello@global.com',
      phoneNumber: '+91 9876543213',
      logo: '',
      status: 3,
      isActive: true,
      isDeleted: false,
      createdAt: new Date('2026-03-20')
    }
  ];

  get filteredTenants(): Tenant[] {
    return this.tenants.filter(tenant => {
      if (tenant.isDeleted) return false;

      const search = this.searchText.toLowerCase().trim();

      const matchesSearch =
        !search ||
        tenant.name.toLowerCase().includes(search) ||
        tenant.code.toLowerCase().includes(search) ||
        tenant.slug.toLowerCase().includes(search) ||
        tenant.email.toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'all' ||
        tenant.status.toString() === this.statusFilter;

      const matchesActive =
        this.activeFilter === 'all' ||
        tenant.isActive.toString() === this.activeFilter;

      return matchesSearch && matchesStatus && matchesActive;
    });
  }

  get totalTenants(): number {
    return this.tenants.filter(t => !t.isDeleted).length;
  }

  get activeTenants(): number {
    return this.tenants.filter(t => !t.isDeleted && t.isActive).length;
  }

  get inactiveTenants(): number {
    return this.tenants.filter(t => !t.isDeleted && !t.isActive).length;
  }

  get suspendedTenants(): number {
    return this.tenants.filter(t => !t.isDeleted && t.status === 3).length;
  }

  openCreateDialog(): void {
    this.selectedTenant = null;
    this.isDialogOpen = true;
  }

  openEditDialog(tenant: Tenant): void {
    this.selectedTenant = { ...tenant };
    this.isDialogOpen = true;
  }

  closeDialog(): void {
    this.isDialogOpen = false;
    this.selectedTenant = null;
  }

  saveTenant(tenant: Tenant): void {
    if (tenant.tenantId === 0) {
      const duplicateCode = this.tenants.some(
        t => !t.isDeleted && t.code.toLowerCase() === tenant.code.toLowerCase()
      );

      const duplicateSlug = this.tenants.some(
        t => !t.isDeleted && t.slug.toLowerCase() === tenant.slug.toLowerCase()
      );

      if (duplicateCode || duplicateSlug) {
        alert(duplicateCode ? 'Tenant code already exists!' : 'Tenant slug already exists!');
        return;
      }

      tenant.tenantId = Math.max(0, ...this.tenants.map(t => t.tenantId)) + 1;
      tenant.createdAt = new Date();
      this.tenants.unshift(tenant);
    } else {
      const index = this.tenants.findIndex(t => t.tenantId === tenant.tenantId);

      if (index !== -1) {
        const duplicateCode = this.tenants.some(
          t => t.tenantId !== tenant.tenantId &&
                !t.isDeleted &&
                t.code.toLowerCase() === tenant.code.toLowerCase()
        );

        const duplicateSlug = this.tenants.some(
          t => t.tenantId !== tenant.tenantId &&
                !t.isDeleted &&
                t.slug.toLowerCase() === tenant.slug.toLowerCase()
        );

        if (duplicateCode || duplicateSlug) {
          alert(duplicateCode ? 'Tenant code already exists!' : 'Tenant slug already exists!');
          return;
        }

        this.tenants[index] = { ...tenant };
      }
    }

    this.closeDialog();
  }

  toggleActive(tenant: Tenant): void {
    tenant.isActive = !tenant.isActive;
  }

  changeStatus(tenant: Tenant, status: number): void {
    tenant.status = status;
  }

  deleteTenant(tenant: Tenant): void {
    const confirmDelete = confirm(
      `Are you sure you want to delete ${tenant.name}?`
    );

    if (confirmDelete) {
      tenant.isDeleted = true;
    }
  }

  getStatusLabel(status: number): string {
    switch (status) {
      case 1: return 'Active';
      case 2: return 'Inactive';
      case 3: return 'Suspended';
      default: return 'Unknown';
    }
  }

  getStatusClass(status: number): string {
    switch (status) {
      case 1: return 'status-active';
      case 2: return 'status-inactive';
      case 3: return 'status-suspended';
      default: return '';
    }
  }
}
