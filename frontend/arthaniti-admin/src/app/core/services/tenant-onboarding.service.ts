import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';

import type {
  SubscriptionPlanOption,
  TenantOnboardingRequest,
  TenantOnboardingResponse,
} from '../models/tenant-onboarding';

@Injectable({ providedIn: 'root' })
export class TenantOnboardingService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    environment.apiUrl.replace(/\/$/, '');

  // GET SUBSCRIPTION PLANS
  getSubscriptionPlans(): Observable<SubscriptionPlanOption[]> {
    return this.http.get<SubscriptionPlanOption[]>(
      `${this.apiUrl}/SubscriptionPlans/onboarding`
    );
  }

  // GET MODULE OPTIONS
  getModuleOptions(): Observable<string[]> {
    return this.http.get<{
      data: {
        moduleName: string;
        isActive: boolean;
        isDeleted: boolean;
      }[];
    }>(`${this.apiUrl}/TenantModule`).pipe(
      map(response => response.data
        .filter(module =>
          module.isActive && !module.isDeleted
        )
        .map(module => module.moduleName)
      ),
      map(names => [...new Set(names)])
    );
  }

  // CREATE TENANT
  create(
    request: TenantOnboardingRequest
  ): Observable<TenantOnboardingResponse> {

    return this.http.post<TenantOnboardingResponse>(
      `${this.apiUrl}/TenantOnboarding`,
      request
    );
  }
}