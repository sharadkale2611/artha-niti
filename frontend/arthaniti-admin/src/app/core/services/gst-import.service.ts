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

@Injectable({
  providedIn: 'root'
})
export class GSTImportService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/+$/, '')}/GSTImport`;

  // =========================
  // GET ALL
  // =========================
  getAll(): Observable<GSTImportResponseDto[]> {
    return this.http
      .get<ApiResponse<GSTImportResponseDto[]>>(this.apiUrl)
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // GET BY ID
  // =========================
  getById(id: number): Observable<GSTImportResponseDto> {
    return this.http
      .get<ApiResponse<GSTImportResponseDto>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  getData(id: number): Observable<string> {
    return this.http
      .get(`${this.apiUrl}/${id}/data`, { responseType: 'text' });
  }

  // =========================
  // GET BY CLIENT
  // =========================
  getByClient(clientId: number): Observable<GSTImportResponseDto[]> {
    return this.http
      .get<ApiResponse<GSTImportResponseDto[]>>(
        `${this.apiUrl}/client/${clientId}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // CREATE GST IMPORT
  // =========================
  create(dto: GSTImportCreateDto): Observable<GSTImportResponseDto> {

    if (!dto.filePath || !(dto.filePath instanceof File)) {
      throw new Error('Please select a GST Import file.');
    }

    const formData = this.toFormData(dto);

    return this.http
      .post<ApiResponse<GSTImportResponseDto>>(
        this.apiUrl,
        formData
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // UPDATE GST IMPORT
  // =========================
  update(
    id: number,
    dto: GSTImportUpdateDto
  ): Observable<GSTImportResponseDto> {

    const formData = this.toFormData(dto);

    return this.http
      .put<ApiResponse<GSTImportResponseDto>>(
        `${this.apiUrl}/${id}`,
        formData
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // DELETE GST IMPORT
  // =========================
  delete(id: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.apiUrl}/${id}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // =========================
  // CONVERT DTO TO FORMDATA
  // =========================
  private toFormData(
    dto: GSTImportCreateDto | GSTImportUpdateDto
  ): FormData {

    const formData = new FormData();

    Object.entries(dto).forEach(([key, value]) => {

      if (value === null || value === undefined) {
        return;
      }

      // FilePath must be sent as IFormFile
      if (key.toLowerCase() === 'filepath') {

        if (value instanceof File) {
          formData.append('FilePath', value, value.name);
        }

        return;
      }

      // Other files/blobs
      if (value instanceof Blob) {
        formData.append(key, value);
        return;
      }

      // Primitive values
      formData.append(key, String(value));
    });

    return formData;
  }

  // =========================
  // API RESPONSE
  // =========================
  private unwrap<T>(response: ApiResponse<T>): T {

    if (!response || !response.success || response.data == null) {
      throw new Error(
        response?.message || 'Invalid API response.'
      );
    }

    return response.data;
  }
}
