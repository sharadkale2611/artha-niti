
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { ApiResponse } from '../models/api-response.model';
import { environment } from '../../../environments/environment';

import {
  TenantModule,
  TenantRole,
  ModulePermissionMatrix,
  ModulePermissionRole,
  ModulePermissionUpdate,
} from '../models/module-permission-matrix.model';

@Injectable({
  providedIn: 'root'
})
export class ModulePermissionService {

  private readonly apiUrl =
    `${environment.apiUrl}/ModulePermissionMatrix`;

  private readonly moduleApiUrl =
    `${environment.apiUrl}/TenantModule`;

  private readonly roleApiUrl =
    `${environment.apiUrl}/TenantRole`;

  constructor(private http: HttpClient) {}


  // =====================================
  // 1. GET ALL TENANT MODULES
  // =====================================

  getModules(): Observable<TenantModule[]> {

    return this.http
      .get<ApiResponse<TenantModule[]>>(this.moduleApiUrl)
      .pipe(
        map(response => {

          if (!response.success || !response.data) {
            throw new Error(
              response.message || 'Failed to load modules.'
            );
          }
           return response.data;
          // return response.data.filter(
          //   module => module.isActive && !module.isDeleted
          // );
        })
      );
  }


  // =====================================
  // 2. GET ALL TENANT ROLES
  // =====================================

  getRoles(): Observable<TenantRole[]> {

    return this.http
      .get<ApiResponse<TenantRole[]>>(this.roleApiUrl)
      .pipe(
        map(response => {

          if (!response.success || !response.data) {
            throw new Error(
              response.message || 'Failed to load roles.'
            );
          }

          return response.data.filter(
            role => role.isActive && !role.isDeleted
          );
        })
      );
  }


  // =====================================
  // 3. GET MODULE PERMISSIONS BY ROLE
  // =====================================

  getByRole(roleId: number): Observable<ModulePermissionMatrix[]> {

    return this.http
      .get<ApiResponse<ModulePermissionMatrix[]>>(
        `${this.apiUrl}/role/${roleId}`
      )
      .pipe(
        map(response => {

          if (!response.success || !response.data) {
            throw new Error(
              response.message ||
              'Failed to load module permissions.'
            );
          }

          return response.data;
        })
      );
  }


  // =====================================
  // 4. GET ALL MODULE PERMISSION RECORDS
  // =====================================

  getAll(): Observable<ModulePermissionMatrix[]> {

    return this.http
      .get<ApiResponse<ModulePermissionMatrix[]>>(
        this.apiUrl
      )
      .pipe(
        map(response => {

          if (!response.success || !response.data) {
            throw new Error(
              response.message ||
              'Failed to load permission records.'
            );
          }

          return response.data;
        })
      );
  }


  // =====================================
  // 5. UPDATE SINGLE MODULE PERMISSION
  // =====================================

  // update(
  //   matrixId: number,
  //   data: ModulePermissionUpdate
  // ): Observable<ApiResponse<unknown>> {

  //   return this.http.put<ApiResponse<unknown>>(
  //     `${this.apiUrl}/${matrixId}`,
  //     data
  //   );
  // }


  // =====================================
  // 6. SAVE ALL PERMISSIONS BY ROLE
  // =====================================

  // saveBulk(
  //   payload: ModulePermissionBulkUpdate
  // ): Observable<ApiResponse<unknown>> {

  //   return this.http.put<ApiResponse<unknown>>(
  //     `${this.apiUrl}/bulk`,
  //     payload
  //   );
  // }
  // CREATE SINGLE MODULE PERMISSION
create(
  data: ModulePermissionUpdate
): Observable<ApiResponse<ModulePermissionMatrix>> {
  return this.http.post<ApiResponse<ModulePermissionMatrix>>(
    this.apiUrl,
    data
  );
}

// UPDATE SINGLE MODULE PERMISSION
update(
  matrixId: number,
  data: ModulePermissionUpdate
): Observable<ApiResponse<ModulePermissionMatrix>> {
  return this.http.put<ApiResponse<ModulePermissionMatrix>>(
    `${this.apiUrl}/${matrixId}`,
    data
  );
}

}
