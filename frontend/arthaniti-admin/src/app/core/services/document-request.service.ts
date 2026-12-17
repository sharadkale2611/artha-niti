import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  DocumentRequestCreateDto,
  DocumentRequestResponseDto,
  DocumentRequestUpdateDto
} from '../models/document-request.model';

@Injectable({ providedIn: 'root' })
export class DocumentRequestService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/DocumentRequests`;

  getAll(): Observable<DocumentRequestResponseDto[]> {
    return this.http.get<ApiResponse<DocumentRequestResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<DocumentRequestResponseDto> {
    return this.http.get<ApiResponse<DocumentRequestResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByClient(clientId: number): Observable<DocumentRequestResponseDto[]> {
    return this.http.get<ApiResponse<DocumentRequestResponseDto[]>>(`${this.apiUrl}/client/${clientId}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByChecklist(checklistId: number): Observable<DocumentRequestResponseDto[]> {
    return this.http.get<ApiResponse<DocumentRequestResponseDto[]>>(`${this.apiUrl}/checklist/${checklistId}`)
      .pipe(map(response => this.unwrap(response)));
  }

  create(dto: DocumentRequestCreateDto): Observable<DocumentRequestResponseDto> {
    return this.http.post<ApiResponse<DocumentRequestResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: DocumentRequestUpdateDto): Observable<DocumentRequestResponseDto> {
    return this.http.put<ApiResponse<DocumentRequestResponseDto>>(`${this.apiUrl}/${id}`, dto)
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