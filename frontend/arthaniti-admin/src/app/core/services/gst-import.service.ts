
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  GSTImportCreateDto,
  GSTImportResponseDto,
  GSTImportUpdateDto
} from '../models/gst-import.model';

@Injectable({ providedIn: 'root' })
export class GSTImportService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/GSTImport`;

  getAll(): Observable<GSTImportResponseDto[]> {
    return this.http.get<ApiResponse<GSTImportResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<GSTImportResponseDto> {
    return this.http.get<ApiResponse<GSTImportResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByClient(clientId: number): Observable<GSTImportResponseDto[]> {
    return this.http.get<ApiResponse<GSTImportResponseDto[]>>(
      `${this.apiUrl}/client/${clientId}`
    ).pipe(map(response => this.unwrap(response)));
  }

  create(dto: GSTImportCreateDto): Observable<GSTImportResponseDto> {
    return this.http.post<ApiResponse<GSTImportResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: GSTImportUpdateDto): Observable<GSTImportResponseDto> {
    return this.http.put<ApiResponse<GSTImportResponseDto>>(`${this.apiUrl}/${id}`, dto)
      .pipe(map(response => this.unwrap(response)));
  }

 

  delete(id: number): Observable<boolean> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  private unwrap<T>(response: ApiResponse<T>): T {
    if (!response.success || response.data == null) {
      throw new Error(response.message || 'Invalid API response.');
    }
    return response.data;
  }
}
