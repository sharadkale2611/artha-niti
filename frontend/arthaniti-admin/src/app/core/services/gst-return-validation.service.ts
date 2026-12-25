
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiResponse } from '../models/api-response.model';

import {
  GSTReturnValidationCreateDto,
  GSTReturnValidationUpdateDto,
  GSTReturnValidationResponseDto
} from '../models/gst-return-validation.model';

@Injectable({
  providedIn: 'root'
})
export class GSTReturnValidationService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'https://localhost:7051/api/GSTReturnValidation';

  // GET: api/GSTReturnValidation
  getAll(): Observable<ApiResponse<GSTReturnValidationResponseDto[]>> {
    return this.http.get<ApiResponse<GSTReturnValidationResponseDto[]>>(
      this.apiUrl
    );
  }

  // GET: api/GSTReturnValidation/{id}
  getById(id: number): Observable<ApiResponse<GSTReturnValidationResponseDto>> {
    return this.http.get<ApiResponse<GSTReturnValidationResponseDto>>(
      `${this.apiUrl}/${id}`
    );
  }

  // POST: api/GSTReturnValidation
  create(
    data: GSTReturnValidationCreateDto
  ): Observable<ApiResponse<GSTReturnValidationResponseDto>> {
    return this.http.post<ApiResponse<GSTReturnValidationResponseDto>>(
      this.apiUrl,
      data
    );
  }

  // PUT: api/GSTReturnValidation/{id}
  update(
    id: number,
    data: GSTReturnValidationUpdateDto
  ): Observable<ApiResponse<GSTReturnValidationResponseDto>> {
    return this.http.put<ApiResponse<GSTReturnValidationResponseDto>>(
      `${this.apiUrl}/${id}`,
      data
    );
  }

  // DELETE: api/GSTReturnValidation/{id}
  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}`
    );
  }
}
