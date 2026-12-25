import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

import type {
  GSTAttachmentCreateDto,
  GSTAttachmentResponseDto,
  GSTAttachmentUpdateDto
} from '../models/gst-attachment.model';

@Injectable({ providedIn: 'root' })
export class GSTAttachmentService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
  `${environment.apiUrl.replace(/\/+$/, '')}/GSTAttachments`;

  // GET: All GST Attachments
  getAll(): Observable<GSTAttachmentResponseDto[]> {
    return this.http
      .get<ApiResponse<GSTAttachmentResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  // GET: GST Attachment By ID
  getById(id: number): Observable<GSTAttachmentResponseDto> {
    return this.http
      .get<ApiResponse<GSTAttachmentResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  // GET: GST Attachments By Client
  getByClient(clientId: number): Observable<GSTAttachmentResponseDto[]> {
    return this.http
      .get<ApiResponse<GSTAttachmentResponseDto[]>>(
        `${this.apiUrl}/client/${clientId}`
      )
      .pipe(map(response => this.unwrap(response)));
  }

  // POST: Create GST Attachment
  create(dto: GSTAttachmentCreateDto): Observable<GSTAttachmentResponseDto> {
    return this.http
      .post<ApiResponse<GSTAttachmentResponseDto>>(
        this.apiUrl,
        this.toFormData(dto)
      )
      .pipe(map(response => this.unwrap(response)));
  }

  // PUT: Update GST Attachment
  update(
    id: number,
    dto: GSTAttachmentUpdateDto
  ): Observable<GSTAttachmentResponseDto> {
    return this.http
      .put<ApiResponse<GSTAttachmentResponseDto>>(
        `${this.apiUrl}/${id}`,
        this.toFormData(dto)
      )
      .pipe(map(response => this.unwrap(response)));
  }

  // PATCH: Update Status
  updateStatus(id: number, isActive: boolean): Observable<boolean> {
    return this.http
      .patch<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}/status?isActive=${isActive}`,
        {}
      )
      .pipe(map(response => this.unwrap(response)));
  }

  // DELETE: Soft Delete
  delete(id: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  // GET: Download Attachment
  download(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}/download`, {
      responseType: 'blob'
    });
  }

  // Convert DTO to FormData
  private toFormData(
    dto: GSTAttachmentCreateDto | GSTAttachmentUpdateDto
  ): FormData {
    const formData = new FormData();

    formData.append('ClientId', String(dto.clientId));
    formData.append('ReferenceType', dto.referenceType);
    formData.append('ReferenceId', String(dto.referenceId));

    formData.append('DocumentType', dto.documentType);

    if (dto.attachment) {
      formData.append('Attachment', dto.attachment);
    }

    formData.append('IsActive', String(dto.isActive));

    return formData;
  }

  // Unwrap API Response
  private unwrap<T>(response: ApiResponse<T>): T {
    if (!response.success || response.data == null) {
      throw new Error(response.message || 'Invalid API response.');
    }

    return response.data;
  }
}