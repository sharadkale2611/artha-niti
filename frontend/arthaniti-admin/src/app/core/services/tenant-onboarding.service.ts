import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import type {
  SubscriptionPlanOption,
  TenantOnboardingRequest,
  TenantOnboardingResponse,
} from '../models/tenant-onboarding';

@Injectable({ providedIn: 'root' })
export class TenantOnboardingService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl.replace(/\/$/, '');

  getSubscriptionPlans(): Observable<SubscriptionPlanOption[]> {
    return this.http.get<SubscriptionPlanOption[]>(
      `${this.apiUrl}/SubscriptionPlans`
    );
  }

  create(
    request: TenantOnboardingRequest
  ): Observable<TenantOnboardingResponse> {
    return this.http.post<TenantOnboardingResponse>(
      `${this.apiUrl}/TenantOnboarding`,
      request
    );
  }
}