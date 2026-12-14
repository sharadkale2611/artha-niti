import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  SubscriptionFeature,
  SubscriptionFeatureCreateDto,
  SubscriptionFeatureUpdateDto
} from '../models/subscription-feature.model';

@Injectable({
  providedIn: 'root'
})
export class SubscriptionFeatureService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/$/, '')}/SubscriptionFeatures`;

  // GET ALL
  getAll(): Observable<SubscriptionFeature[]> {
    return this.http.get<SubscriptionFeature[]>(
      this.apiUrl
    );
  }

  // GET BY ID
  getById(id: number): Observable<SubscriptionFeature> {
    return this.http.get<SubscriptionFeature>(
      `${this.apiUrl}/${id}`
    );
  }

  // CREATE
  create(
    dto: SubscriptionFeatureCreateDto
  ): Observable<SubscriptionFeature> {
    return this.http.post<SubscriptionFeature>(
      this.apiUrl,
      dto
    );
  }

  // UPDATE
  update(
    id: number,
    dto: SubscriptionFeatureUpdateDto
  ): Observable<SubscriptionFeature> {
    return this.http.put<SubscriptionFeature>(
      `${this.apiUrl}/${id}`,
      dto
    );
  }

  // UPDATE STATUS
  updateStatus(
    feature: SubscriptionFeature,
    isActive: boolean
  ): Observable<SubscriptionFeature> {

    const dto: SubscriptionFeatureUpdateDto = {
      code: feature.code,
      name: feature.name,
      description: feature.description,

      moduleCode: feature.moduleCode,
      pluginCode: feature.pluginCode,

      featureType: feature.featureType,

      unit: feature.unit,
      defaultValue: feature.defaultValue,

      displayOrder: feature.displayOrder,

      isVisible: feature.isVisible,
      isActive
    };

    return this.update(
      feature.subscriptionFeatureId,
      dto
    );
  }

  // DELETE
  delete(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.apiUrl}/${id}`
    );
  }
}