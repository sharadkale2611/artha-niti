
import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  TenantCardComponent,
  TenantCardData
} from '../../../../shared/components/tenant-card/tenant-card';

@Component({
  selector: 'app-tenant-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TenantCardComponent
  ],
  templateUrl: './tenant-list.html',
  styleUrl: './tenant-list.css'
})
export class TenantListComponent {

  // Output Events
  @Output() tenantView = new EventEmitter<TenantCardData>();
  @Output() tenantEdit = new EventEmitter<TenantCardData>();
  @Output() addTenant = new EventEmitter<void>();

  // Search and Filter
  searchText = '';
  statusFilter = '';
  subscriptionFilter = '';
  sortBy = 'nameAsc';

  // Sample Tenant Data
  tenants: TenantCardData[] = [
    {
      tenantId: 1,
      code: 'ORG001',
      name: 'Acme Technologies',
      city: 'Pune',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Active',
      subscriptionPlan: 'Enterprise',
      renewalDate: '2026-12-15',
      userCount: 120,
      branchCount: 8
    },
    {
      tenantId: 2,
      code: 'ORG002',
      name: 'Bright Solutions',
      city: 'Mumbai',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Expiring',
      subscriptionPlan: 'Professional',
      renewalDate: '2026-12-05',
      userCount: 85,
      branchCount: 5
    },
    {
      tenantId: 3,
      code: 'ORG003',
      name: 'Nova Enterprises',
      city: 'Kolhapur',
      logo: '',
      tenantStatus: 'Inactive',
      subscriptionStatus: 'Expired',
      subscriptionPlan: 'Basic',
      renewalDate: '2026-10-10',
      userCount: 25,
      branchCount: 2
    },
    {
      tenantId: 4,
      code: 'ORG004',
      name: 'Global Systems',
      city: 'Nashik',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Active',
      subscriptionPlan: 'Enterprise',
      renewalDate: '2027-02-20',
      userCount: 200,
      branchCount: 12
    },
    {
      tenantId: 5,
      code: 'ORG005',
      name: 'Vertex Infotech',
      city: 'Bangalore',
      logo: '',
      tenantStatus: 'Suspended',
      subscriptionStatus: 'Cancelled',
      subscriptionPlan: 'Professional',
      renewalDate: '2026-11-15',
      userCount: 45,
      branchCount: 3
    },
    {
      tenantId: 6,
      code: 'ORG006',
      name: 'Apex Industries',
      city: 'Hyderabad',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Trial',
      subscriptionPlan: 'Basic',
      renewalDate: '2026-12-20',
      userCount: 35,
      branchCount: 2
    },
    {
      tenantId: 7,
      code: 'ORG007',
      name: 'Pioneer Digital',
      city: 'Delhi',
      logo: '',
      tenantStatus: 'Inactive',
      subscriptionStatus: 'Expired',
      subscriptionPlan: 'Professional',
      renewalDate: '2026-09-30',
      userCount: 60,
      branchCount: 4
    },
    {
      tenantId: 8,
      code: 'ORG008',
      name: 'Skyline Business Group',
      city: 'Chennai',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Active',
      subscriptionPlan: 'Enterprise',
      renewalDate: '2027-03-15',
      userCount: 150,
      branchCount: 10
    },
    {
      tenantId: 9,
      code: 'ORG009',
      name: 'Elite Consultancy',
      city: 'Ahmedabad',
      logo: '',
      tenantStatus: 'Suspended',
      subscriptionStatus: 'Cancelled',
      subscriptionPlan: 'Basic',
      renewalDate: '2026-11-01',
      userCount: 18,
      branchCount: 1
    },
    {
      tenantId: 10,
      code: 'ORG010',
      name: 'Smartwave Technologies',
      city: 'Nagpur',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Expiring',
      subscriptionPlan: 'Professional',
      renewalDate: '2026-12-03',
      userCount: 95,
      branchCount: 6
    },
    {
      tenantId: 11,
      code: 'ORG011',
      name: 'Prime Solutions',
      city: 'Satara',
      logo: '',
      tenantStatus: 'Active',
      subscriptionStatus: 'Trial',
      subscriptionPlan: 'Basic',
      renewalDate: '2026-12-25',
      userCount: 30,
      branchCount: 2
    },
    {
      tenantId: 12,
      code: 'ORG012',
      name: 'Future Tech Systems',
      city: 'Solapur',
      logo: '',
      tenantStatus: 'Inactive',
      subscriptionStatus: 'Expired',
      subscriptionPlan: 'Professional',
      renewalDate: '2026-08-15',
      userCount: 55,
      branchCount: 3
    }
  ];

  // Search + Filters + Sorting
  get filteredTenants(): TenantCardData[] {

    const search = this.searchText.trim().toLowerCase();

    let result = this.tenants.filter(tenant => {

      const matchesSearch =
        !search ||
        Object.values(tenant).some(value =>
          String(value ?? '').toLowerCase().includes(search)
        );

      const matchesStatus =
        !this.statusFilter ||
        tenant.tenantStatus === this.statusFilter;

      const matchesSubscription =
        !this.subscriptionFilter ||
        tenant.subscriptionStatus === this.subscriptionFilter;

      return (
        matchesSearch &&
        matchesStatus &&
        matchesSubscription
      );
    });

    result = [...result].sort((a, b) => {

      switch (this.sortBy) {

        case 'nameAsc':
          return a.name.localeCompare(b.name);

        case 'nameDesc':
          return b.name.localeCompare(a.name);

        case 'newest':
          return b.tenantId - a.tenantId;

        case 'oldest':
          return a.tenantId - b.tenantId;

        case 'usersHigh':
          return b.userCount - a.userCount;

        case 'usersLow':
          return a.userCount - b.userCount;

        default:
          return 0;
      }
    });

    return result;
  }

  // Reset All Filters
  clearFilters(): void {
    this.searchText = '';
    this.statusFilter = '';
    this.subscriptionFilter = '';
    this.sortBy = 'nameAsc';
  }

  // Create Tenant
  openCreateDialog(): void {
    this.addTenant.emit();
  }

  // View Tenant
  viewTenant(tenant: TenantCardData): void {
    this.tenantView.emit(tenant);
  }

  // Edit Tenant
  editTenant(tenant: TenantCardData): void {
    this.tenantEdit.emit(tenant);
  }
}
