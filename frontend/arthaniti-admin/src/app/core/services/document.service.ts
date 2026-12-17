import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  DocumentCreateDto,
  DocumentResponseDto,
  DocumentUpdateDto
} from '../models/document.model';

@Injectable({ providedIn: 'root' })
export class DocumentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/Document`;

  getAll(): Observable<DocumentResponseDto[]> {
    return this.http.get<ApiResponse<DocumentResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  getById(id: number): Observable<DocumentResponseDto> {
    return this.http.get<ApiResponse<DocumentResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getByClient(clientId: number): Observable<DocumentResponseDto[]> {
    return this.http.get<ApiResponse<DocumentResponseDto[]>>(`${this.apiUrl}/client/${clientId}`)
      .pipe(map(response => this.unwrap(response)));
  }

  getTrash(): Observable<DocumentResponseDto[]> {
    return this.http.get<ApiResponse<DocumentResponseDto[]>>(`${this.apiUrl}/trash`)
      .pipe(map(response => this.unwrap(response)));
  }

  restore(id: number): Observable<DocumentResponseDto> {
    return this.http.patch<ApiResponse<DocumentResponseDto>>(
      `${this.apiUrl}/${id}/restore`, {}
    ).pipe(map(response => this.unwrap(response)));
  }

  preview(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}/preview`, {
      responseType: 'blob'
    });
  }

  download(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}/download`, {
      responseType: 'blob'
    });
  }

  create(dto: DocumentCreateDto): Observable<DocumentResponseDto> {
    return this.http.post<ApiResponse<DocumentResponseDto>>(
      this.apiUrl, this.toFormData(dto)
    ).pipe(map(response => this.unwrap(response)));
  }

  update(id: number, dto: DocumentUpdateDto): Observable<DocumentResponseDto> {
    return this.http.put<ApiResponse<DocumentResponseDto>>(
      `${this.apiUrl}/${id}`, this.toFormData(dto)
    ).pipe(map(response => this.unwrap(response)));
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

  private toFormData(dto: DocumentCreateDto | DocumentUpdateDto): FormData {
    const formData = new FormData();
    formData.append('DocumentFolderId', String(dto.documentFolderId));
    formData.append('ClientId', String(dto.clientId));
    formData.append('DocumentTypeId', String(dto.documentTypeId));
    formData.append('FileName', dto.fileName);
    if (dto.filePath) formData.append('FilePath', dto.filePath);
    formData.append('MimeType', dto.mimeType);
    formData.append('SizeKb', String(dto.sizeKb));
    formData.append('FinancialYearId', String(dto.financialYearId));
    formData.append('Status', String(dto.status));
    formData.append('IsActive', String(dto.isActive));
    return formData;
  }

  private unwrap<T>(response: ApiResponse<T>): T {
    if (!response.success || response.data == null) {
      throw new Error(response.message || 'Invalid API response.');
    }
    return response.data;
  }
}