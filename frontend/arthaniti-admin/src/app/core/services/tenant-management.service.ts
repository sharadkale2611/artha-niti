
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs';
import {
  TenantManagement
} from '../models/tenant-management.model';
import { ApiResponse } from '../models/api-response.model';

//import { environment } from '../../../environments/environment';
import { TenantModule } from '../models/tenant-module.model';
//import env from '../../../environments/environment.prod';
import { environment } from '../../../../environments/environment';
@Injectable({
  providedIn: 'root'
})
export class TenantManagementService {

  private http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/TenantManagement`;

  getAll(): Observable<ApiResponse<TenantManagement[]>> {
    return this.http.get<ApiResponse<TenantManagement[]>>(
      this.apiUrl
    );
  }

  getById(tenantId: number): Observable<ApiResponse<TenantManagement>> {
    return this.http.get<ApiResponse<TenantManagement>>(
      `${this.apiUrl}/${tenantId}`
    );
  }
  // GET MODULES BY TENANT ID
  getByTenantId(tenantId: number): Observable<TenantModule[]> {
    return this.http
      .get<ApiResponse<TenantModule[]>>(
        `${this.apiUrl}/tenant/${tenantId}`
      )
      .pipe(map(response => response.data ?? []));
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
      .pipe(map(response => response.success && response.data === true));
  }
}
