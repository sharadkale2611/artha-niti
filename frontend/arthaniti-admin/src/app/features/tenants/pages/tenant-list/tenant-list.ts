
import { Component, EventEmitter, OnInit, Output, inject ,ChangeDetectorRef} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { Router } from '@angular/router';
import {
  TenantCardComponent,
  TenantCardData
} from '../../../../shared/components/tenant-card/tenant-card';

import { TenantManagementService } from '../../../../core/services/tenant-management.service';

import {
  TenantManagement
} from '../../../../core/models/tenant-management.model';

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
export class TenantListComponent implements OnInit {

  private tenantService = inject(TenantManagementService);
  private cdr = inject(ChangeDetectorRef);
  private readonly router = inject(Router);

  // Output Events
  @Output() tenantView = new EventEmitter<TenantCardData>();
  @Output() tenantEdit = new EventEmitter<TenantCardData>();
  @Output() addTenant = new EventEmitter<void>();

  // Search and Filter
  searchText = '';
  statusFilter = '';
  subscriptionFilter = '';
  sortBy = 'nameAsc';

  // API Data
  tenants: TenantCardData[] = [];

  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadTenants();
  }

  // Load Tenant Management API
 loadTenants(): void {
  this.isLoading = true;
  this.errorMessage = '';

  this.tenantService.getAll()
    .pipe(
     finalize(() => {
  this.isLoading = false;
  this.cdr.detectChanges();

  console.log('LOADING COMPLETED:', this.isLoading);
  console.log('TENANTS:', this.tenants.length);
})
    )
    .subscribe({
      next: (response) => {
        console.log('TENANT API RESPONSE:', response);

        if (response.success && Array.isArray(response.data)) {
          this.tenants = response.data.map(
            tenant => this.mapTenantData(tenant)
          );

          console.log('MAPPED TENANTS:', this.tenants);
        } else {
          this.tenants = [];
          this.errorMessage =
            response.message || 'Unable to load tenants.';
        }
      },
      error: (error) => {
        console.error('Tenant Management API Error:', error);

        this.tenants = [];
        this.errorMessage =
          error.error?.message ||
          'Failed to load tenant records.';
      }
    });
}

  // Convert API Model to Existing Tenant Card Model
  private mapTenantData(tenant: TenantManagement): TenantCardData {

    return {

      tenantId: tenant.tenantId,

      code: tenant.tenantCode,

      name: tenant.tenantName,
      

      // City is not currently returned by TenantManagement API.
      city: '',
      
      // Organization logo comes from Tenants.Logo.
     logo: tenant.logo
  ? `${environment.apiUrl.replace(/\/api\/?$/, '')}${tenant.logo}`
  : '',

      tenantStatus: tenant.isActive
        ? 'Active'
        : 'Inactive',

      subscriptionStatus:
        tenant.subscription?.statusName || 'No Subscription',

      subscriptionPlan:
        tenant.subscription?.planName || 'No Plan',

      renewalDate:
        tenant.subscription?.nextBillingDate || '',

      userCount:
        tenant.usage?.totalUsers ?? 0,

      branchCount:
        tenant.usage?.totalBranches ?? 0

    };
  }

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

  // Refresh API
  refreshTenants(): void {
    this.loadTenants();
  }

  // Create Tenant
  openCreateDialog(): void {
    void this.router.navigate(['/tenants/new']);
  }

  // View Tenant
  viewTenant(tenant: TenantCardData): void {
    this.tenantView.emit(tenant);
  }

  // Edit Tenant
  editTenant(tenant: TenantCardData): void {

  console.log('Selected Tenant:', tenant);
  console.log('Tenant ID:', tenant.tenantId);

  void this.router.navigate([
    '/tenants',
    tenant.tenantId,
    'edit'
  ]);

  }
}
