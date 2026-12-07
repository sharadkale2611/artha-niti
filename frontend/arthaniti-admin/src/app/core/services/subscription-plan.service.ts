import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import {
  SubscriptionPlan,
  SubscriptionPlanCreate,
  SubscriptionPlanUpdate
} from '../models/subscription-plan.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SubscriptionPlanService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/+$/, '')}/SubscriptionPlans`;

  getAll(): Observable<SubscriptionPlan[]> {
    return this.http.get<SubscriptionPlan[]>(this.apiUrl);
  }

  getById(subscriptionPlanId: number): Observable<SubscriptionPlan> {
    return this.http.get<SubscriptionPlan>(
      `${this.apiUrl}/${subscriptionPlanId}`
    );
  }

  create(request: SubscriptionPlanCreate): Observable<SubscriptionPlan> {
    return this.http.post<SubscriptionPlan>(this.apiUrl, request);
  }

  update(
    subscriptionPlanId: number,
    request: SubscriptionPlanUpdate
  ): Observable<SubscriptionPlan> {
    return this.http.put<SubscriptionPlan>(
      `${this.apiUrl}/${subscriptionPlanId}`,
      request
    );
  }

  delete(subscriptionPlanId: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.apiUrl}/${subscriptionPlanId}`
    );
  }

  toggleActive(item: SubscriptionPlan): Observable<SubscriptionPlan> {
    return this.update(
      item.subscriptionPlanId,
      this.toUpdate(item, { isActive: !item.isActive })
    );
  }

  duplicate(item: SubscriptionPlan): Observable<SubscriptionPlan> {
    const suffix = `-COPY-${Date.now()}`;
    const code = `${item.code.slice(0, 50 - suffix.length)}${suffix}`;

    return this.create({
      code,
      name: `${item.name.slice(0, 145)} Copy`,
      description: item.description,
      trialDays: item.trialDays,
      gracePeriodDays: item.gracePeriodDays,
      displayOrder: item.displayOrder,
      monthlyPrice: item.monthlyPrice,
      annualPrice: item.annualPrice,
      currencyCode: item.currencyCode,
      maxUsers: item.maxUsers,
      isUsersUnlimited: item.isUsersUnlimited,
      maxBranches: item.maxBranches,
      isBranchesUnlimited: item.isBranchesUnlimited,
      storageGb: item.storageGb,
      isStorageUnlimited: item.isStorageUnlimited,
      modulesIncluded: item.modulesIncluded,
      isFree: item.isFree,
      isPopular: item.isPopular,
      isPublic: item.isPublic,
      isDefault: false,
      isSystemPlan: false
    });
  }

  toUpdate(
    item: SubscriptionPlan,
    overrides: Partial<SubscriptionPlanUpdate> = {}
  ): SubscriptionPlanUpdate {
    return {
      code: item.code,
      name: item.name,
      description: item.description,
      trialDays: item.trialDays,
      gracePeriodDays: item.gracePeriodDays,
      displayOrder: item.displayOrder,
      monthlyPrice: item.monthlyPrice,
      annualPrice: item.annualPrice,
      currencyCode: item.currencyCode,
      maxUsers: item.maxUsers,
      isUsersUnlimited: item.isUsersUnlimited,
      maxBranches: item.maxBranches,
      isBranchesUnlimited: item.isBranchesUnlimited,
      storageGb: item.storageGb,
      isStorageUnlimited: item.isStorageUnlimited,
      modulesIncluded: item.modulesIncluded,
      isFree: item.isFree,
      isPopular: item.isPopular,
      isPublic: item.isPublic,
      isDefault: item.isDefault,
      isSystemPlan: item.isSystemPlan,
      isActive: item.isActive,
      ...overrides
    };
  }
}
