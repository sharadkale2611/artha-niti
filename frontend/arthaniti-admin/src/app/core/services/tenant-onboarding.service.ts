import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { TenantOnboardingRequest } from '../models/tenant-onboarding';

@Injectable({ providedIn: 'root' })
export class TenantOnboardingService {
  private readonly http = inject(HttpClient);

  create(request: TenantOnboardingRequest) {
    return this.http.post<{ success: boolean; message?: string; data: number | { tenantId: number } }>(
      environment.apiUrl.replace(/\/$/, '') + '/TenantOnboarding', request
    );
  }
}
