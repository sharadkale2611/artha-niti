import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

import type {
  StateCreateDto,
  StateUpdateDto,
  StateResponseDto
} from '../models/state.model';

@Injectable({
  providedIn: 'root'
})
export class StateService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    environment.apiUrl.replace(/\/$/, '');

  private readonly stateUrl =
    `${this.apiUrl}/States`;

  // GET ALL STATES
  getAll(): Observable<StateResponseDto[]> {
    return this.http
      .get<ApiResponse<StateResponseDto[]>>(
        this.stateUrl
      )
      .pipe(
        map(response => response.data ?? [])
      );
  }

  // GET STATE BY ID
  getById(stateId: number): Observable<StateResponseDto> {
    return this.http
      .get<ApiResponse<StateResponseDto>>(
        `${this.stateUrl}/${stateId}`
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // GET ACTIVE STATES
  getActive(): Observable<StateResponseDto[]> {
    return this.http
      .get<ApiResponse<StateResponseDto[]>>(
        `${this.stateUrl}/active`
      )
      .pipe(
        map(response => response.data ?? [])
      );
  }

  // CREATE STATE
  create(dto: StateCreateDto): Observable<number> {
    return this.http
      .post<ApiResponse<number>>(
        this.stateUrl,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // UPDATE STATE
  update(
    stateId: number,
    dto: StateUpdateDto
  ): Observable<boolean> {
    return this.http
      .put<ApiResponse<boolean>>(
        `${this.stateUrl}/${stateId}`,
        dto
      )
      .pipe(
        map(response => this.unwrap(response))
      );
  }

  // DELETE STATE
  delete(stateId: number): Observable<boolean> {
    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.stateUrl}/${stateId}`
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