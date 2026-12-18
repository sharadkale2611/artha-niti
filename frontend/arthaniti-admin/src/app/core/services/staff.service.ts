import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

import type {
  StaffCreateDto,
  StaffUpdateDto,
  StaffResponseDto
} from '../models/staff.model';

@Injectable({
  providedIn: 'root'
})
export class StaffService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    environment.apiUrl.replace(/\/$/, '');

  private readonly staffUrl =
    `${this.apiUrl}/Staff`;

  // GET ALL STAFF
  getAll(): Observable<StaffResponseDto[]> {
    return this.http
      .get<ApiResponse<StaffResponseDto[]>>(
        this.staffUrl
      )
      .pipe(
        map(response => response.data ?? [])
      );
  }

  // GET STAFF BY ID
  getById(staffId: number): Observable<StaffResponseDto> {
    return this.http
      .get<ApiResponse<StaffResponseDto>>(
        `${this.staffUrl}/${staffId}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // GET LOGGED-IN STAFF PROFILE
  getMyProfile(): Observable<StaffResponseDto> {
    return this.http
      .get<ApiResponse<StaffResponseDto>>(
        `${this.staffUrl}/me`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // CREATE STAFF
  create(dto: StaffCreateDto): Observable<StaffResponseDto> {
    return this.http
      .post<ApiResponse<StaffResponseDto>>(
        this.staffUrl,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // UPDATE STAFF
  update(
    staffId: number,
    dto: StaffUpdateDto
  ): Observable<StaffResponseDto> {
    return this.http
      .put<ApiResponse<StaffResponseDto>>(
        `${this.staffUrl}/${staffId}`,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // DELETE STAFF
  delete(staffId: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.staffUrl}/${staffId}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // HANDLE NULL API RESPONSE
  private unwrap<T>(response: ApiResponse<T>): T {
    if (!response.success || response.data == null) {
      throw new Error(
        response.message || 'Invalid API response.'
      );
    }

    return response.data;
  }
}