import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  DocumentMovementCreateDto,
  DocumentMovementResponseDto,
  DocumentMovementUpdateDto
} from '../models/document-movement.model';

@Injectable({ providedIn: 'root' })
export class DocumentMovementService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/DocumentMovements`;

  getAll(): Observable<DocumentMovementResponseDto[]> {
    return this.http.get<ApiResponse<DocumentMovementResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<DocumentMovementResponseDto> {
    return this.http.get<ApiResponse<DocumentMovementResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByDocument(documentId: number): Observable<DocumentMovementResponseDto[]> {
    return this.http.get<ApiResponse<DocumentMovementResponseDto[]>>(
      `${this.apiUrl}/document/${documentId}`
    ).pipe(map(response => this.unwrap(response)));
  }

  create(dto: DocumentMovementCreateDto): Observable<DocumentMovementResponseDto> {
    return this.http.post<ApiResponse<DocumentMovementResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: DocumentMovementUpdateDto): Observable<DocumentMovementResponseDto> {
    return this.http.put<ApiResponse<DocumentMovementResponseDto>>(`${this.apiUrl}/${id}`, dto)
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