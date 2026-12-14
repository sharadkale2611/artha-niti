import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

import type {
  CityCreateDto,
  CityUpdateDto,
  CityResponseDto
} from '../models/city.model';

@Injectable({
  providedIn: 'root'
})
export class CityService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    environment.apiUrl.replace(/\/$/, '');

  private readonly cityUrl =
    `${this.apiUrl}/Cities`;

  // GET ALL CITIES
  getAll(): Observable<CityResponseDto[]> {
    return this.http
      .get<ApiResponse<CityResponseDto[]>>(
        this.cityUrl
      )
      .pipe(
        map(response => response.data ?? [])
      );
  }

  // GET CITY BY ID
  getById(cityId: number): Observable<CityResponseDto> {
    return this.http
      .get<ApiResponse<CityResponseDto>>(
        `${this.cityUrl}/${cityId}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // GET ACTIVE CITIES BY STATE ID
  getByStateId(stateId: number): Observable<CityResponseDto[]> {
    return this.http
      .get<ApiResponse<CityResponseDto[]>>(
        `${this.cityUrl}/state/${stateId}`
      )
      .pipe(
        map(response => response.data ?? [])
      );
  }

  // CREATE CITY
  create(dto: CityCreateDto): Observable<number> {
    return this.http
      .post<ApiResponse<number>>(
        this.cityUrl,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // UPDATE CITY
  update(
    cityId: number,
    dto: CityUpdateDto
  ): Observable<boolean> {
    return this.http
      .put<ApiResponse<boolean>>(
        `${this.cityUrl}/${cityId}`,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // DELETE CITY
  delete(cityId: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.cityUrl}/${cityId}`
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