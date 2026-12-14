import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../../environments/environment';

import {
  ApiResponse,
  OrganizationProfile,
  OrganizationProfileUpdate,
  TenantLogoResponse
} from '../models/organization-profile.model';

@Injectable({
  providedIn: 'root'
})
export class OrganizationProfileService {

  private http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/Tenant`;

  // GET: api/Tenant/my-organization
  getMyOrganization(): Observable<ApiResponse<OrganizationProfile>> {

  const url = `${this.apiUrl}/my-organization`;

  console.log('Organization API URL:', url);

  return this.http.get<ApiResponse<OrganizationProfile>>(url).pipe(

    tap({
      next: (response) => {
        console.log('SERVICE RESPONSE:', response);
      },
      error: (error) => {
        console.error('SERVICE ERROR:', error);
      },
      complete: () => {
        console.log('SERVICE REQUEST COMPLETED');
      }
    })

  );
}

  // PUT: api/Tenant/my-organization
  updateMyOrganization(
    data: OrganizationProfileUpdate
  ): Observable<ApiResponse<OrganizationProfile>> {
    return this.http.put<ApiResponse<OrganizationProfile>>(
      `${this.apiUrl}/my-organization`,
      data
    );
  }

  // POST: api/Tenant/{id}/logo
  uploadLogo(
    tenantId: number,
    logo: File
  ): Observable<ApiResponse<TenantLogoResponse>> {

    const formData = new FormData();
    formData.append('logo', logo);

    return this.http.post<ApiResponse<TenantLogoResponse>>(
      `${this.apiUrl}/${tenantId}/logo`,
      formData
    );
  }
}