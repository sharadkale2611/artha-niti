
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import type {
  TaxGroupCreateDto,
  TaxGroupResponseDto,
  TaxGroupUpdateDto
} from '../models/tax-group.model';

@Injectable({ providedIn: 'root' })
export class TaxGroupService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl.replace(/\/+$/, '')}/TaxGroups`;

  // GET ALL TAX GROUPS
  getAll(): Observable<TaxGroupResponseDto[]> {
    return this.http.get<ApiResponse<TaxGroupResponseDto[]>>(this.apiUrl)
      .pipe(map(response => this.unwrap(response)));
  }

  // GET TAX GROUP BY ID
  getById(id: number): Observable<TaxGroupResponseDto> {
    return this.http.get<ApiResponse<TaxGroupResponseDto>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  // CREATE TAX GROUP
  create(dto: TaxGroupCreateDto): Observable<TaxGroupResponseDto> {
    return this.http.post<ApiResponse<TaxGroupResponseDto>>(this.apiUrl, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  // UPDATE TAX GROUP
  update(id: number, dto: TaxGroupUpdateDto): Observable<TaxGroupResponseDto> {
    return this.http.put<ApiResponse<TaxGroupResponseDto>>(`${this.apiUrl}/${id}`, dto)
      .pipe(map(response => this.unwrap(response)));
  }

  // SOFT DELETE TAX GROUP
  delete(id: number): Observable<boolean> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => this.unwrap(response)));
  }

  // HANDLE API RESPONSE
  private unwrap<T>(response: ApiResponse<T>): T {
    if (!response.success || response.data == null) {
      throw new Error(response.message || 'Invalid API response.');
    }
    return response.data;
  }
}
