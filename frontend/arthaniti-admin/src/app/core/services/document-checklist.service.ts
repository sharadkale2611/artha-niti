import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  DocumentChecklistCreateDto,
  DocumentChecklistResponseDto,
  DocumentChecklistUpdateDto
} from '../models/document-checklist.model';

@Injectable({ providedIn: 'root' })
export class DocumentChecklistService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/DocumentChecklists`;

  getAll(): Observable<DocumentChecklistResponseDto[]> {
    return this.http.get<ApiResponse<DocumentChecklistResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<DocumentChecklistResponseDto> {
    return this.http.get<ApiResponse<DocumentChecklistResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByClient(clientId: number): Observable<DocumentChecklistResponseDto[]> {
    return this.http.get<ApiResponse<DocumentChecklistResponseDto[]>>(`${this.apiUrl}/client/${clientId}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByService(serviceId: number): Observable<DocumentChecklistResponseDto[]> {
    return this.http.get<ApiResponse<DocumentChecklistResponseDto[]>>(`${this.apiUrl}/service/${serviceId}`)
      .pipe(map(response => this.unwrap(response)));
  }

  create(dto: DocumentChecklistCreateDto): Observable<DocumentChecklistResponseDto> {
    return this.http.post<ApiResponse<DocumentChecklistResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: DocumentChecklistUpdateDto): Observable<DocumentChecklistResponseDto> {
    return this.http.put<ApiResponse<DocumentChecklistResponseDto>>(`${this.apiUrl}/${id}`, dto)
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