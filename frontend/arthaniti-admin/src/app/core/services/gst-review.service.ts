import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GSTReviewRequest, GSTReviewResponse } from '../models/gst-review.model';

interface ApiEnvelope<T> {
  success: boolean;
  message: string;
  data: T;
}

@Injectable({ providedIn: 'root' })
export class GSTReviewService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/+$/, '')}/GSTReviews`;

  getAll(): Observable<ApiEnvelope<GSTReviewResponse[]>> {
    return this.http.get<ApiEnvelope<GSTReviewResponse[]>>(this.apiUrl);
  }

  getById(id: number): Observable<ApiEnvelope<GSTReviewResponse>> {
    return this.http.get<ApiEnvelope<GSTReviewResponse>>(`${this.apiUrl}/${id}`);
  }

  create(data: GSTReviewRequest): Observable<ApiEnvelope<GSTReviewResponse>> {
    return this.http.post<ApiEnvelope<GSTReviewResponse>>(this.apiUrl, data);
  }

  update(id: number, data: GSTReviewRequest): Observable<ApiEnvelope<GSTReviewResponse>> {
    return this.http.put<ApiEnvelope<GSTReviewResponse>>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number): Observable<ApiEnvelope<boolean>> {
    return this.http.delete<ApiEnvelope<boolean>>(`${this.apiUrl}/${id}`);
  }
}
