
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  ApiResponse,
  GSTReturnSectionCreateDto,
  GSTReturnSectionResponseDto,
  GSTReturnSectionUpdateDto
} from '../models/gst-return-section.model';

@Injectable({
  providedIn: 'root'
})
export class GSTReturnSectionService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/+$/, '')}/GSTReturnSections`;

  getAll(): Observable<ApiResponse<GSTReturnSectionResponseDto[]>> {
    return this.http.get<ApiResponse<GSTReturnSectionResponseDto[]>>(
      this.apiUrl
    );
  }

  getById(
    id: number
  ): Observable<ApiResponse<GSTReturnSectionResponseDto>> {
    return this.http.get<ApiResponse<GSTReturnSectionResponseDto>>(
      `${this.apiUrl}/${id}`
    );
  }

  create(
    dto: GSTReturnSectionCreateDto
  ): Observable<ApiResponse<GSTReturnSectionResponseDto>> {
    return this.http.post<ApiResponse<GSTReturnSectionResponseDto>>(
      this.apiUrl,
      dto
    );
  }

  update(
    id: number,
    dto: GSTReturnSectionUpdateDto
  ): Observable<ApiResponse<GSTReturnSectionResponseDto>> {
    return this.http.put<ApiResponse<GSTReturnSectionResponseDto>>(
      `${this.apiUrl}/${id}`,
      dto
    );
  }

  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}`
    );
  }
}
