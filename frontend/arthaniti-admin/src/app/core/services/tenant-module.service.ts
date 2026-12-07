import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';

import { ApiResponse } from '../models/api-response.model';

import {
  TenantModule,
  TenantModuleCreateDto,
  TenantModuleUpdateDto
} from '../models/tenant-module.model';

@Injectable({
  providedIn: 'root'
})
export class TenantModuleService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/$/, '')}/TenantModule`;

  // GET ALL
  getAll(): Observable<TenantModule[]> {
    return this.http
      .get<ApiResponse<TenantModule[]>>(this.apiUrl)
      .pipe(map(response => response.data ?? []));
  }

  // GET BY ID
  getById(id: number): Observable<TenantModule> {
    return this.http
      .get<ApiResponse<TenantModule>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(map(response => response.data!));
  }

  // CREATE
  create(
    dto: TenantModuleCreateDto
  ): Observable<TenantModule> {
    return this.http
      .post<ApiResponse<TenantModule>>(
        this.apiUrl,
        dto
      )
      .pipe(map(response => response.data!));
  }

  // UPDATE
  update(
    id: number,
    dto: TenantModuleUpdateDto
  ): Observable<TenantModule> {
    return this.http
      .put<ApiResponse<TenantModule>>(
        `${this.apiUrl}/${id}`,
        dto
      )
      .pipe(map(response => response.data!));
  }

  // UPDATE STATUS
  updateStatus(
    module: TenantModule,
    isActive: boolean
  ): Observable<TenantModule> {
    return this.update(module.moduleId, {
      moduleName: module.moduleName,
      isActive
    });
  }

  // DELETE
  delete(id: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(map(response => response.data ?? false));
  }
  // GET MODULES BY TENANT ID
getByTenantId(
  tenantId: number
): Observable<TenantModule[]> {

  return this.http
    .get<ApiResponse<TenantModule[]>>(
      `${this.apiUrl}/tenant/${tenantId}`
    )
    .pipe(
      map(response => response.data ?? [])
    );
}

// UPDATE TENANT MODULE STATUS
updateTenantModuleStatus(
  tenantId: number,
  moduleId: number,
  isActive: boolean
): Observable<boolean> {

  return this.http
    .patch<ApiResponse<boolean>>(
      `${this.apiUrl}/tenant/${tenantId}/${moduleId}/status`,
      null,
      {
        params: {
          isActive: String(isActive)
        }
      }
    )
    .pipe(
      map(response =>
        response.success && response.data === true
      )
    );
}
}