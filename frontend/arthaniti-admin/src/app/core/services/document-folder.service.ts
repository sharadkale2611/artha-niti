import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  DocumentFolderCreateDto,
  DocumentFolderResponseDto,
  DocumentFolderUpdateDto
} from '../models/document-folder.model';

@Injectable({ providedIn: 'root' })
export class DocumentFolderService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/DocumentFolder`;

  getAll(): Observable<DocumentFolderResponseDto[]> {
    return this.http.get<ApiResponse<DocumentFolderResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<DocumentFolderResponseDto> {
    return this.http.get<ApiResponse<DocumentFolderResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByClient(clientId: number): Observable<DocumentFolderResponseDto[]> {
    return this.http.get<ApiResponse<DocumentFolderResponseDto[]>>(`${this.apiUrl}/client/${clientId}`)
      .pipe(map(response => this.unwrap(response)));
  }

  create(dto: DocumentFolderCreateDto): Observable<DocumentFolderResponseDto> {
    return this.http.post<ApiResponse<DocumentFolderResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: DocumentFolderUpdateDto): Observable<DocumentFolderResponseDto> {
    return this.http.put<ApiResponse<DocumentFolderResponseDto>>(`${this.apiUrl}/${id}`, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  updateStatus(id: number, isActive: boolean): Observable<boolean> {
    return this.http.patch<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}/status?isActive=${isActive}`, {}
    ).pipe(map(response => this.unwrap(response)));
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