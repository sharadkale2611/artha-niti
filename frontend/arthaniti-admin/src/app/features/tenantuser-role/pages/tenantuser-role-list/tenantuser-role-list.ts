
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

import {
  of,
  catchError,
  finalize,
  timeout,
  take,
  defaultIfEmpty
} from 'rxjs';

import { environment } from '../../../../../environments/environment';

import { TenantUserRoleService } from '../../../../core/services/tenantuser-role.service';

import {
  TenantUserRole,
  TenantUserRoleCreateDto
} from '../../../../core/models/tenantuser-role.model';

interface TenantUser {
  tenantUserId: number;
  tenantId: number;
  userId: string;
  tenantName: string;
  isActive: boolean;
}

interface TenantRole {
  tenantRoleId: number;
  tenantId: number;
  name: string;
  code: string;
  description?: string;
  isActive: boolean;
  isDeleted?: boolean;
}

interface TenantOption {
  tenantId: number;
  name: string;
}

@Component({
  selector: 'app-tenantuser-role-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tenantuser-role-list.html',
  styleUrls: ['./tenantuser-role-list.css']
})
export class TenantUserRolesComponent implements OnInit {

  private readonly http = inject(HttpClient);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly roleService = inject(TenantUserRoleService);

  private readonly apiUrl = environment.apiUrl.replace(/\/$/, '');
  private readonly apiTimeout = 8000;

  // DATA
  tenantUsers: TenantUser[] = [];
  tenantRoles: TenantRole[] = [];
  userRoleRecords: TenantUserRole[] = [];
  tenants: TenantOption[] = [];

  // SEARCH
  searchText = '';

  // LOADING
  isLoading = false;
  isSaving = false;

  // MESSAGES
  errorMessage = '';
  successMessage = '';

  // ADD ROLE MODAL
  showRoleModal = false;

  newRole = {
    name: '',
    code: '',
    description: ''
  };

  // PAGINATION
  currentPage = 1;
  pageSize = 10;

  // INITIALIZE
  ngOnInit(): void {
      console.log('Component Initialized');

    this.loadInitialData();
  }

  // ==========================================
  // EXTRACT API RESPONSE
  // ==========================================

  extractData(response: any): any[] {

    let data =
      response?.data ??
      response?.Data ??
      response?.result ??
      response?.Result ??
      response?.items ??
      response?.Items ??
      response;

    if (Array.isArray(data)) {
      return data;
    }

    if (Array.isArray(data?.$values)) {
      return data.$values;
    }

    if (Array.isArray(data?.items)) {
      return data.items;
    }

    if (Array.isArray(data?.Items)) {
      return data.Items;
    }

    if (Array.isArray(data?.records)) {
      return data.records;
    }

    if (Array.isArray(data?.Records)) {
      return data.Records;
    }

    if (Array.isArray(data?.tenantUsers)) {
      return data.tenantUsers;
    }

    if (Array.isArray(data?.TenantUsers)) {
      return data.TenantUsers;
    }

    if (Array.isArray(data?.tenantRoles)) {
      return data.tenantRoles;
    }

    if (Array.isArray(data?.TenantRoles)) {
      return data.TenantRoles;
    }

    if (Array.isArray(data?.tenants)) {
      return data.tenants;
    }

    if (Array.isArray(data?.Tenants)) {
      return data.Tenants;
    }

    return [];
  }

  // ==========================================
  // LOAD ALL DATA
  // ==========================================

  loadInitialData(): void {

    if (this.isLoading) return;
      console.log('API DATA FETCH STARTED');

    this.isLoading = true;
    this.errorMessage = '';
    const loadErrors: string[] = [];
    let coreRequestsPending = 3;

    const finishCoreRequest = (): void => {
      coreRequestsPending--;

      if (coreRequestsPending <= 0) {
        this.isLoading = false;
      }

      if (loadErrors.length > 0) {
        this.errorMessage = loadErrors.join(' ');
      }

      this.changeDetector.markForCheck();
    };

    // TENANT USERS: update as soon as this response arrives
    this.http.get<any>(`${this.apiUrl}/TenantUsers`).pipe(
      timeout(this.apiTimeout),
      take(1),
      defaultIfEmpty(null),
      catchError(error => {
        console.error('TenantUsers API Error:', error);
        loadErrors.push('Unable to load Tenant Users.');
        return of(null);
      }),
      finalize(finishCoreRequest)
    ).subscribe(response => {
      const users = this.extractData(response);

      this.tenantUsers = users.map((item: any) => {
        const tenantId = Number(
          item.tenantId ?? item.TenantId ?? 0
        );

        return {
          tenantUserId: Number(
            item.tenantUserId ?? item.TenantUserId ?? 0
          ),
          tenantId,
          userId: String(
            item.userId ?? item.UserId ?? ''
          ),
          tenantName:
            item.tenantName ??
            item.TenantName ??
            this.getTenantNameFromList(tenantId),
          isActive:
            item.isActive ??
            item.IsActive ??
            true
        };
      }).filter((user: TenantUser) =>
        user.tenantUserId > 0 && user.isActive
      );

      this.currentPage = 1;
      this.changeDetector.markForCheck();
    });

    // TENANT ROLES
    this.http.get<any>(`${this.apiUrl}/TenantRole`).pipe(
      timeout(this.apiTimeout),
      take(1),
      defaultIfEmpty(null),
      catchError(error => {
        console.error('TenantRole API Error:', error);
        loadErrors.push('Unable to load Tenant Roles.');
        return of(null);
      }),
      finalize(finishCoreRequest)
    ).subscribe(response => {
      this.tenantRoles = this.mapRoles(response);
      this.changeDetector.markForCheck();
    });

    // USER ROLE ASSIGNMENTS
    this.roleService.getAll().pipe(
      timeout(this.apiTimeout),
      take(1),
      defaultIfEmpty([]),
      catchError(error => {
        console.error('TenantUser_Roles API Error:', error);
        loadErrors.push('Unable to load Role Assignments.');
        return of([]);
      }),
      finalize(finishCoreRequest)
    ).subscribe(response => {
      this.userRoleRecords = this.mapAssignments(response);
      this.changeDetector.markForCheck();
    });

    // TENANTS
    this.http.get<any>(`${this.apiUrl}/Tenant`).pipe(
      timeout(this.apiTimeout),
      take(1),
      defaultIfEmpty(null),
      catchError(error => {
        console.error('Tenant API Error:', error);
        if (!loadErrors.includes('Unable to load Tenant Names.')) {
          loadErrors.push('Unable to load Tenant Names.');
        }
        return of(null);
      })
    ).subscribe(response => {
      const tenantList = this.extractData(response);

      this.tenants = tenantList.map((item: any) => ({
        tenantId: Number(
          item.tenantId ?? item.TenantId ?? 0
        ),
        name:
          item.tenantName ??
          item.TenantName ??
          item.name ??
          item.Name ??
          'Unknown Tenant'
      }));

      this.tenantUsers = this.tenantUsers.map(user => ({
        ...user,
        tenantName: this.getTenantNameFromList(user.tenantId)
      }));

      if (loadErrors.length > 0) {
        this.errorMessage = loadErrors.join(' ');
      }

      this.changeDetector.markForCheck();
    });
  }

  // ==========================================
  // MAP ROLES
  // ==========================================

  private mapRoles(response: any): TenantRole[] {

    return this.extractData(response)

      .filter((role: any) =>
        (role.isActive ?? role.IsActive ?? true) &&
        !(role.isDeleted ?? role.IsDeleted ?? false)
      )

      .map((role: any) => ({

        tenantRoleId: Number(
          role.tenantRoleId ??
          role.TenantRoleId ??
          role.id ??
          role.Id ??
          0
        ),

        tenantId: Number(
          role.tenantId ??
          role.TenantId ??
          0
        ),

        name:
          role.name ??
          role.Name ??
          '',

        code:
          role.code ??
          role.Code ??
          '',

        description:
          role.description ??
          role.Description ??
          '',

        isActive:
          role.isActive ??
          role.IsActive ??
          true,

        isDeleted:
          role.isDeleted ??
          role.IsDeleted ??
          false

      }))

      .filter((role: TenantRole) =>
        role.tenantRoleId > 0
      );
  }

  // ==========================================
  // MAP ASSIGNMENTS
  // ==========================================

  private mapAssignments(response: any): TenantUserRole[] {

    return this.extractData(response).map((record: any) => ({

      tenantUserRoleId: Number(
        record.tenantUserRoleId ??
        record.TenantUserRoleId ??
        0
      ),

      tenantId: Number(
        record.tenantId ??
        record.TenantId ??
        0
      ),

      tenantUserId: Number(
        record.tenantUserId ??
        record.TenantUserId ??
        0
      ),

      tenantRoleId: Number(
        record.tenantRoleId ??
        record.TenantRoleId ??
        0
      ),

      isActive:
        record.isActive ??
        record.IsActive ??
        false,

      isDeleted:
        record.isDeleted ??
        record.IsDeleted ??
        false,

      createdAt:
        record.createdAt ??
        record.CreatedAt ??
        '',

      createdBy:
        record.createdBy ??
        record.CreatedBy ??
        null,

      updatedAt:
        record.updatedAt ??
        record.UpdatedAt ??
        null,

      updatedBy:
        record.updatedBy ??
        record.UpdatedBy ??
        null

    }));
  }

  // ==========================================
  // TENANT NAME
  // ==========================================

  getTenantNameFromList(tenantId: number): string {

    return this.tenants.find(
      tenant => tenant.tenantId === tenantId
    )?.name ?? `Tenant ${tenantId}`;
  }

  getTenantName(tenantId: number): string {

    return this.getTenantNameFromList(tenantId);
  }

  // ==========================================
  // LOAD ROLES ONLY
  // ==========================================

  loadRoles(): void {

    this.http.get<any>(
      `${this.apiUrl}/TenantRole`
    ).pipe(
      timeout(this.apiTimeout),
      take(1)
    ).subscribe({

      next: response => {

        this.tenantRoles = this.mapRoles(response);

        console.log('Updated Tenant Roles:', this.tenantRoles);

      },

      error: error => {

        console.error('Tenant Role API Error:', error);

        this.errorMessage =
          'Unable to load Tenant Roles.';

      }

    });
  }

  // ==========================================
  // LOAD ASSIGNMENTS ONLY
  // ==========================================

  loadAssignedRoles(): void {

    this.roleService.getAll().pipe(
      timeout(this.apiTimeout),
      take(1)
    ).subscribe({

      next: response => {

        this.userRoleRecords = this.mapAssignments(response);

        console.log(
          'Updated Assignments:',
          this.userRoleRecords
        );

      },

      error: error => {

        console.error(
          'Tenant User Roles API Error:',
          error
        );

        this.errorMessage =
          'Unable to load assigned roles.';

      }

    });
  }

  // ==========================================
  // CHECK ROLE ASSIGNED
  // ==========================================

  isRoleAssigned(
    userId: number,
    roleId: number
  ): boolean {

    return this.userRoleRecords.some(record =>

      Number(record.tenantUserId) === Number(userId) &&
      Number(record.tenantRoleId) === Number(roleId) &&
      record.isActive === true &&
      record.isDeleted !== true

    );
  }

  // ==========================================
  // ACTIVE ASSIGNMENT COUNT
  // ==========================================

  get activeAssignmentCount(): number {

    return this.userRoleRecords.filter(record =>
      record.isActive === true &&
      record.isDeleted !== true
    ).length;
  }

  // ==========================================
  // ASSIGN / REMOVE ROLE
  // ==========================================

  toggleRole(
    user: TenantUser,
    role: TenantRole,
    event: Event
  ): void {

    const checkbox = event.target as HTMLInputElement;

    if (!checkbox) return;

    const isChecked = checkbox.checked;

    this.errorMessage = '';
    this.successMessage = '';

    if (!user.tenantUserId || !role.tenantRoleId) {

      checkbox.checked = !isChecked;

      this.errorMessage =
        'Invalid User ID or Role ID.';

      return;
    }

    const existingRecord = this.userRoleRecords.find(record =>

      Number(record.tenantUserId) === Number(user.tenantUserId) &&
      Number(record.tenantRoleId) === Number(role.tenantRoleId) &&
      record.isDeleted !== true

    );

    // ASSIGN ROLE
    if (isChecked) {

      if (existingRecord) {

        if (existingRecord.isActive) return;

        this.roleService.updateStatus(
          existingRecord.tenantUserRoleId,
          true
        ).subscribe({

          next: () => {

            existingRecord.isActive = true;

            this.successMessage =
              'Role assigned successfully.';

          },

          error: error => {

            console.error('Role activation error:', error);

            checkbox.checked = false;

            this.errorMessage =
              'Unable to assign role.';

          }

        });

        return;
      }

      const payload: TenantUserRoleCreateDto = {

        tenantUserId: user.tenantUserId,
        tenantRoleId: role.tenantRoleId,
        isActive: true

      };

      this.roleService.create(payload).subscribe({

        next: response => {

          console.log(
            'Create Assignment Response:',
            response
          );

          this.successMessage =
            'Role assigned successfully.';

          this.loadAssignedRoles();

        },

        error: error => {

          console.error('Role assignment error:', error);

          checkbox.checked = false;

          this.errorMessage =
            error?.error?.message ??
            error?.error?.Message ??
            'Unable to assign role.';

        }

      });

      return;
    }

    // REMOVE ROLE
    if (!existingRecord) return;

    this.roleService.updateStatus(
      existingRecord.tenantUserRoleId,
      false
    ).subscribe({

      next: () => {

        existingRecord.isActive = false;

        this.successMessage =
          'Role removed successfully.';

      },

      error: error => {

        console.error('Role removal error:', error);

        checkbox.checked = true;

        this.errorMessage =
          'Unable to remove role.';

      }

    });
  }

  // ==========================================
  // OPEN ADD ROLE MODAL
  // ==========================================

  openRoleModal(): void {

    this.newRole = {
      name: '',
      code: '',
      description: ''
    };

    this.errorMessage = '';
    this.successMessage = '';

    // Only open modal
    // No API reload
    this.showRoleModal = true;
  }

  // ==========================================
  // CLOSE MODAL
  // ==========================================

  closeRoleModal(): void {

    if (this.isSaving) return;

    this.showRoleModal = false;
    this.errorMessage = '';
  }

  // ==========================================
  // CREATE NEW ROLE
  // ==========================================

  addRole(): void {

    if (this.isSaving) return;

    const roleName = this.newRole.name.trim();
    const roleCode = this.newRole.code.trim();

    if (!roleName || !roleCode) {

      this.errorMessage =
        'Role Name and Role Code are required.';

      return;
    }

    // DUPLICATE CHECK
    const duplicateRole = this.tenantRoles.some(role =>

      role.name.toLowerCase() === roleName.toLowerCase() ||
      role.code.toLowerCase() === roleCode.toLowerCase()

    );

    if (duplicateRole) {

      this.errorMessage =
        'Role Name or Role Code already exists.';

      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    const payload = {

      code: roleCode,
      name: roleName,
      description: this.newRole.description.trim() || null,
      isSystemRole: false,
      isActive: true

    };

    console.log('Tenant Role Payload:', payload);

    this.http.post<any>(
      `${this.apiUrl}/TenantRole`,
      payload
    ).pipe(

      timeout(this.apiTimeout),

      take(1),

      finalize(() => {
        this.isSaving = false;
      })

    ).subscribe({

      next: response => {

        console.log('Create Role Response:', response);

        if (
          response?.success === false ||
          response?.Success === false
        ) {

          this.errorMessage =
            response?.message ??
            response?.Message ??
            'Unable to create role.';

          return;
        }

        const roleData =
          response?.data ??
          response?.Data ??
          response?.result ??
          response?.Result ??
          response;

        const createdRoleId = Number(
          roleData?.tenantRoleId ??
          roleData?.TenantRoleId ??
          roleData?.id ??
          roleData?.Id ??
          0
        );

        // ADD NEW ROLE TO TABLE
        if (createdRoleId > 0) {

          const newRole: TenantRole = {

            tenantRoleId: createdRoleId,

            tenantId: Number(
              roleData?.tenantId ??
              roleData?.TenantId ??
              0
            ),

            name:
              roleData?.name ??
              roleData?.Name ??
              roleName,

            code:
              roleData?.code ??
              roleData?.Code ??
              roleCode,

            description:
              roleData?.description ??
              roleData?.Description ??
              payload.description ??
              '',

            isActive: true,
            isDeleted: false

          };

          const alreadyExists = this.tenantRoles.some(
            role => role.tenantRoleId === createdRoleId
          );

          if (!alreadyExists) {

            this.tenantRoles = [
              ...this.tenantRoles,
              newRole
            ];

          }

        } else {

          // ONLY RELOAD ROLES
          this.loadRoles();

        }

        // CLOSE MODAL
        this.showRoleModal = false;

        this.newRole = {
          name: '',
          code: '',
          description: ''
        };

        this.successMessage =
          'Role created successfully.';

        // Do not call loadInitialData() here.

      },

      error: error => {

        console.error('Create Tenant Role Error:', error);

        this.errorMessage =
          error?.error?.message ??
          error?.error?.Message ??
          'Unable to create role. Please check TenantRole API and DTO.';

      }

    });
  }

  // ==========================================
  // SEARCH USERS
  // ==========================================

  get filteredUsers(): TenantUser[] {

    const search = this.searchText.toLowerCase().trim();

    if (!search) {
      return this.tenantUsers;
    }

    return this.tenantUsers.filter(user =>

      (user.userId ?? '').toLowerCase().includes(search) ||
      String(user.tenantUserId).includes(search) ||
      String(user.tenantId).includes(search) ||
      (user.tenantName ?? '').toLowerCase().includes(search)

    );
  }

  // ==========================================
  // TOTAL PAGES
  // ==========================================

  get totalPages(): number {

    return Math.ceil(
      this.filteredUsers.length / this.pageSize
    ) || 1;
  }

  // ==========================================
  // PAGINATED USERS
  // ==========================================

  get paginatedUsers(): TenantUser[] {

    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredUsers.slice(
      start,
      start + this.pageSize
    );
  }

  // ==========================================
  // SEARCH CHANGE
  // ==========================================

  onSearch(): void {
    this.currentPage = 1;
  }

  // ==========================================
  // PREVIOUS PAGE
  // ==========================================

  previousPage(): void {

    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  // ==========================================
  // NEXT PAGE
  // ==========================================

  nextPage(): void {

    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  // ==========================================
  // REFRESH
  // ==========================================

  refresh(): void {

    if (this.isLoading) return;

    this.currentPage = 1;
    this.loadInitialData();
  }

}
