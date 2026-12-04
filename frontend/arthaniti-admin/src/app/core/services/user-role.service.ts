
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';

import {
  ApiResponse,
  TenantUser,
  TenantUserRole,
  TenantRole,
  Tenant,
  TenantUserProvisionRequest,
  TenantUserProvisionResponse
} from '../models/user-role.model';

@Injectable({
  providedIn: 'root'
})
export class UserRoleService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl;

  // Tenant Users
  getUsers(): Observable<ApiResponse<TenantUser[]>> {
    return this.http.get<ApiResponse<TenantUser[]>>(
      `${this.baseUrl}/TenantUsers`
    );
  }

  provisionUser(
    request: TenantUserProvisionRequest
  ): Observable<ApiResponse<TenantUserProvisionResponse>> {
    return this.http.post<ApiResponse<TenantUserProvisionResponse>>(
      `${this.baseUrl}/TenantUsers/provision`,
      request
    );
  }

  updateUser(
    tenantUserId: number,
    request: { isPrimary: boolean; status: number; isActive: boolean }
  ): Observable<ApiResponse<TenantUser>> {
    return this.http.put<ApiResponse<TenantUser>>(
      `${this.baseUrl}/TenantUsers/${tenantUserId}`,
      request
    );
  }

  deleteUser(tenantUserId: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(
      `${this.baseUrl}/TenantUsers/${tenantUserId}`
    );
  }

  // User Role Assignments
  getUserRoles(): Observable<ApiResponse<TenantUserRole[]>> {
    return this.http.get<ApiResponse<TenantUserRole[]>>(
      `${this.baseUrl}/TenantUserRoles`
    );
  }

  // Tenant Roles
  getRoles(): Observable<ApiResponse<TenantRole[]>> {
    return this.http.get<ApiResponse<TenantRole[]>>(
      `${this.baseUrl}/TenantRole`
    );
  }

  // Tenants
  getTenants(): Observable<ApiResponse<Tenant[]>> {
    return this.http.get<ApiResponse<Tenant[]>>(
      `${this.baseUrl}/Tenant`
    );
  }

  // Assign Role
  assignRole(
    tenantUserId: number,
    tenantRoleId: number
  ): Observable<ApiResponse<TenantUserRole>> {
    return this.http.post<ApiResponse<TenantUserRole>>(
      `${this.baseUrl}/TenantUserRoles`,
      {
        tenantUserId,
        tenantRoleId
      }
    );
  }

  // Remove only Role Assignment
  removeRole(
    tenantUserRoleId: number
  ): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${this.baseUrl}/TenantUserRoles/${tenantUserRoleId}`
    );
  }
}
export class UserRoleServices {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl;

  constructor() {
    console.log('API BASE URL:', this.baseUrl);
  }
}