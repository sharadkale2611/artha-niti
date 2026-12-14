
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, forkJoin } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  PlanModuleMapping,
  PlanModuleMappingCreate,
  PlanModuleMappingUpdate,
  PlanModuleMappingApiResponse
} from '../models/plan-module-mapping.model';

@Injectable({
  providedIn: 'root'
})
export class PlanModuleMappingService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/PlanModuleMapping`;

  // GET ALL MAPPINGS
  getAll(): Observable<PlanModuleMappingApiResponse<PlanModuleMapping[]>> {
    return this.http.get<
      PlanModuleMappingApiResponse<PlanModuleMapping[]>
    >(this.apiUrl);
  }

  // GET MAPPING BY ID
  getById(
    id: number
  ): Observable<PlanModuleMappingApiResponse<PlanModuleMapping>> {
    return this.http.get<
      PlanModuleMappingApiResponse<PlanModuleMapping>
    >(`${this.apiUrl}/${id}`);
  }

  // GET MAPPINGS BY SUBSCRIPTION PLAN
  getByPlan(
    subscriptionPlanId: number
  ): Observable<PlanModuleMappingApiResponse<PlanModuleMapping[]>> {
    return this.http.get<
      PlanModuleMappingApiResponse<PlanModuleMapping[]>
    >(`${this.apiUrl}/plan/${subscriptionPlanId}`);
  }

  // CREATE MAPPING
  create(
    dto: PlanModuleMappingCreate
  ): Observable<PlanModuleMappingApiResponse<PlanModuleMapping>> {
    return this.http.post<
      PlanModuleMappingApiResponse<PlanModuleMapping>
    >(this.apiUrl, dto);
  }

  // UPDATE MAPPING
  update(
    id: number,
    dto: PlanModuleMappingUpdate
  ): Observable<PlanModuleMappingApiResponse<PlanModuleMapping>> {
    return this.http.put<
      PlanModuleMappingApiResponse<PlanModuleMapping>
    >(`${this.apiUrl}/${id}`, dto);
  }

  // UPDATE STATUS
  updateStatus(
    id: number,
    isActive: boolean
  ): Observable<PlanModuleMappingApiResponse<boolean>> {
    return this.http.patch<
      PlanModuleMappingApiResponse<boolean>
    >(`${this.apiUrl}/${id}/status?isActive=${isActive}`, {});
  }

  // DELETE MAPPING
  delete(
    id: number
  ): Observable<PlanModuleMappingApiResponse<boolean>> {
    return this.http.delete<
      PlanModuleMappingApiResponse<boolean>
    >(`${this.apiUrl}/${id}`);
  }

  // SAVE MODULE ACCESS FOR ALL PLANS
  saveModulePlanAccess(
    moduleId: number,
    access: {
      subscriptionPlanId: number;
      isIncluded: boolean;
    }[],
    existingMappings: PlanModuleMapping[]
  ): Observable<PlanModuleMappingApiResponse<PlanModuleMapping>[]> {

    const requests = access.map(item => {

      const existing = existingMappings.find(
        x =>
          x.moduleId === moduleId &&
          x.subscriptionPlanId === item.subscriptionPlanId
      );

      if (existing) {
        const dto: PlanModuleMappingUpdate = {
          subscriptionPlanId: item.subscriptionPlanId,
          moduleId: moduleId,
          isIncluded: item.isIncluded,
          isActive: true
        };

        return this.update(existing.planModuleMappingId, dto);
      }

      const dto: PlanModuleMappingCreate = {
        subscriptionPlanId: item.subscriptionPlanId,
        moduleId: moduleId,
        isIncluded: item.isIncluded
      };

      return this.create(dto);
    });

    return requests.length
      ? forkJoin(requests)
      : forkJoin([]);
  }
}
