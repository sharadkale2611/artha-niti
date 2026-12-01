import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { ApiResponse } from '../models/api-response.model';
import { environment } from '../../../environments/environment';

import {
  ModulePermission,
  ModulePermissionUpdate,
  ModulePermissionBulkUpdate
} from '../models/module-permission-matrix.model';

@Injectable({
  providedIn: 'root'
})
export class ModulePermissionService {
  private readonly apiUrl =
    `${environment.apiUrl}/ModulePermission`;

  constructor(private http: HttpClient) {}

  /**
   * Get all module permissions for a specific role
   */
  getByRole(role: string): Observable<ModulePermission[]> {
    return this.http
      .get<ApiResponse<ModulePermission[]>>(
        `${this.apiUrl}/role/${role}`
      )
      .pipe(
        map(response => {
          if (!response.success || response.data === null) {
            throw new Error(
              response.message ||
              'Failed to load module permissions.'
            );
          }

          return response.data;
        })
      );
  }

  /**
   * Get all modules with permissions (optional – if backend supports)
   */
  getAll(): Observable<ModulePermission[]> {
    return this.http
      .get<ApiResponse<ModulePermission[]>>(this.apiUrl)
      .pipe(
        map(response => {
          if (!response.success || response.data === null) {
            throw new Error(
              response.message ||
              'Failed to load module permissions.'
            );
          }

          return response.data;
        })
      );
  }

  /**
   * Update permissions for a single module
   */
  update(
    moduleId: number,
    data: ModulePermissionUpdate
  ): Observable<ApiResponse<unknown>> {
    return this.http.put<ApiResponse<unknown>>(
      `${this.apiUrl}/${moduleId}`,
      data
    );
  }

  /**
   * Bulk update permissions for a role
   */
  updateBulk(
    data: ModulePermissionUpdate[]
  ): Observable<ApiResponse<unknown>> {
    return this.http.put<ApiResponse<unknown>>(
      `${this.apiUrl}/bulk`,
      data
    );
  }

  /**
   * Alternative bulk update with role wrapper
   */
  updateBulkByRole(
    payload: ModulePermissionBulkUpdate
  ): Observable<ApiResponse<unknown>> {
    return this.http.put<ApiResponse<unknown>>(
      `${this.apiUrl}/bulk-by-role`,
      payload
    );
  }
}