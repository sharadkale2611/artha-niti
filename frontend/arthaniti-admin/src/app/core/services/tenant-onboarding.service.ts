import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/tenant-management.model';
import type { SubscriptionPlanOption, TenantOnboardingRequest, TenantOnboardingResponse, TenantOnboardingDetails, TenantOnboardingUpdateRequest } from '../models/tenant-onboarding';

@Injectable({ providedIn: 'root' })
export class TenantOnboardingService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl.replace(/\/$/, '');
  private readonly onboardingUrl = `${this.apiUrl}/TenantOnboarding`;

  getSubscriptionPlans(): Observable<SubscriptionPlanOption[]> {
    return this.http.get<SubscriptionPlanOption[]>(`${this.apiUrl}/SubscriptionPlans/onboarding`);
  }
  getModuleOptions(): Observable<string[]> {
    return this.http.get<{ data: { moduleName: string; isActive: boolean; isDeleted: boolean }[] }>(`${this.apiUrl}/TenantModule`).pipe(
      map(response => response.data.filter(module => module.isActive && !module.isDeleted).map(module => module.moduleName)),
      map(names => [...new Set(names)])
    );
  }
  getAll(): Observable<ApiResponse<TenantOnboardingDetails[]>> {
    return this.http.get<ApiResponse<TenantOnboardingDetails[]>>(this.onboardingUrl);
  }
  getById(tenantId: number): Observable<ApiResponse<TenantOnboardingDetails>> {
    return this.http.get<ApiResponse<TenantOnboardingDetails>>(`${this.onboardingUrl}/${tenantId}`);
  }
  create(request: TenantOnboardingRequest): Observable<TenantOnboardingResponse> {
    return this.http.post<TenantOnboardingResponse>(this.onboardingUrl, request);
  }
  update(tenantId: number, request: TenantOnboardingUpdateRequest): Observable<TenantOnboardingResponse> {
    return this.http.put<TenantOnboardingResponse>(`${this.onboardingUrl}/${tenantId}`, request);
  }
}
