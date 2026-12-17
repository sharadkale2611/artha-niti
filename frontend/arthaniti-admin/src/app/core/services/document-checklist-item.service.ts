import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  DocumentChecklistItemCreateDto,
  DocumentChecklistItemResponseDto,
  DocumentChecklistItemUpdateDto
} from '../models/document-checklist-item.model';

@Injectable({ providedIn: 'root' })
export class DocumentChecklistItemService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/DocumentChecklistItems`;

  getAll(): Observable<DocumentChecklistItemResponseDto[]> {
    return this.http.get<ApiResponse<DocumentChecklistItemResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<DocumentChecklistItemResponseDto> {
    return this.http.get<ApiResponse<DocumentChecklistItemResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByChecklist(checklistId: number): Observable<DocumentChecklistItemResponseDto[]> {
    return this.http.get<ApiResponse<DocumentChecklistItemResponseDto[]>>(
      `${this.apiUrl}/checklist/${checklistId}`
    ).pipe(map(response => this.unwrap(response)));
  }

  create(dto: DocumentChecklistItemCreateDto): Observable<DocumentChecklistItemResponseDto> {
    return this.http.post<ApiResponse<DocumentChecklistItemResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: DocumentChecklistItemUpdateDto): Observable<DocumentChecklistItemResponseDto> {
    return this.http.put<ApiResponse<DocumentChecklistItemResponseDto>>(`${this.apiUrl}/${id}`, dto)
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