
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

import type {
  GSTReturnValidationCreateDto,
  GSTReturnValidationResponseDto,
  GSTReturnValidationUpdateDto
} from '../models/gst-return-validation.model';

@Injectable({
  providedIn: 'root'
})
export class GSTReturnValidationService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/+$/, '')}/GSTReturnValidation`;

  // =========================
  // GET ALL
  // =========================
  getAll(): Observable<GSTReturnValidationResponseDto[]> {
    return this.http
      .get<ApiResponse<GSTReturnValidationResponseDto[]>>(
        this.apiUrl
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // GET BY ID
  // =========================
  getById(id: number): Observable<GSTReturnValidationResponseDto> {
    return this.http
      .get<ApiResponse<GSTReturnValidationResponseDto>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // CREATE GST RETURN VALIDATION
  // =========================
  create(
    dto: GSTReturnValidationCreateDto
  ): Observable<GSTReturnValidationResponseDto> {

    return this.http
      .post<ApiResponse<GSTReturnValidationResponseDto>>(
        this.apiUrl,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // UPDATE GST RETURN VALIDATION
  // =========================
  update(
    id: number,
    dto: GSTReturnValidationUpdateDto
  ): Observable<GSTReturnValidationResponseDto> {

    return this.http
      .put<ApiResponse<GSTReturnValidationResponseDto>>(
        `${this.apiUrl}/${id}`,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // DELETE GST RETURN VALIDATION
  // =========================
  delete(id: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // API RESPONSE
  // =========================
  private unwrap<T>(response: ApiResponse<T>): T {

    if (!response || !response.success || response.data == null) {
      throw new Error(
        response?.message || 'Invalid API response.'
      );
    }

    return response.data;
  }
}
