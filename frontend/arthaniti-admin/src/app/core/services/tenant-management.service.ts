
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  ApiResponse,
  TenantManagement
} from '../models/tenant-management.model';

//import { environment } from '../../../environments/environment';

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
}
