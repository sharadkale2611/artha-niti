
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';

import { ApiResponse } from '../models/api-response.model';

import {
  TenantUserRole,
  TenantUserRoleCreateDto,
  TenantUserRoleUpdateDto
} from '../models/tenantuser-role.model';

@Injectable({
  providedIn: 'root'
})
export class TenantUserRoleService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/$/, '')}/TenantUser_Roles`;

  // GET ALL
  getAll(): Observable<TenantUserRole[]> {
    return this.http
      .get<ApiResponse<TenantUserRole[]>>(this.apiUrl)
      .pipe(map(response => response.data ?? []));
  }

  // GET BY ID
  getById(id: number): Observable<TenantUserRole> {
    return this.http
      .get<ApiResponse<TenantUserRole>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(map(response => response.data!));
  }

  // CREATE / ASSIGN ROLE
  create(
    dto: TenantUserRoleCreateDto
  ): Observable<TenantUserRole> {
    return this.http
      .post<ApiResponse<TenantUserRole>>(
        this.apiUrl,
        dto
      )
      .pipe(map(response => response.data!));
  }

  // UPDATE
  update(
    id: number,
    dto: TenantUserRoleUpdateDto
  ): Observable<boolean> {
    return this.http
      .put<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}`,
        dto
      )
      .pipe(map(response => response.success && response.data === true));
  }

  // UPDATE STATUS / ASSIGN OR REMOVE ROLE
  updateStatus(
    id: number,
    isActive: boolean
  ): Observable<boolean> {
    return this.http
      .patch<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}/status`,
        null,
        {
          params: {
            isActive: String(isActive)
          }
        }
      )
      .pipe(
        map(response => response.success && response.data === true)
      );
  }

  // DELETE
  delete(id: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(
        map(response => response.success && response.data === true)
      );
  }

  // GET ROLES BY TENANT ID
  getByTenantId(
    tenantId: number
  ): Observable<TenantUserRole[]> {
    return this.http
      .get<ApiResponse<TenantUserRole[]>>(
        `${this.apiUrl}/tenant/${tenantId}`
      )
      .pipe(
        map(response => response.data ?? [])
      );
  }
}
