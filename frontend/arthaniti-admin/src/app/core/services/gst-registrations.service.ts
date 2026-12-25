
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import {
  GSTRegistrationCreateDto,
  GSTRegistrationUpdateDto,
  GSTRegistrationResponseDto,
  GSTRegistrationSummary
} from '../models/gst-registration.model';

@Injectable({
  providedIn: 'root'
})
export class GSTRegistrationService {

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/$/, '')}/ClientGSTRegistrations`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<GSTRegistrationResponseDto[]>> {
    return this.http.get<ApiResponse<GSTRegistrationResponseDto[]>>(
      this.apiUrl
    );
  }

  getById(
    id: number
  ): Observable<ApiResponse<GSTRegistrationResponseDto>> {
    return this.http.get<ApiResponse<GSTRegistrationResponseDto>>(
      `${this.apiUrl}/${id}`
    );
  }

  getByClientId(
    clientId: number
  ): Observable<ApiResponse<GSTRegistrationResponseDto[]>> {
    return this.http.get<ApiResponse<GSTRegistrationResponseDto[]>>(
      `${this.apiUrl}/client/${clientId}`
    );
  }

  getSummary(
    clientId?: number
  ): Observable<ApiResponse<GSTRegistrationSummary>> {

    let params = new HttpParams();

    if (clientId !== undefined && clientId !== null) {
      params = params.set('clientId', clientId);
    }

    return this.http.get<ApiResponse<GSTRegistrationSummary>>(
      `${this.apiUrl}/summary`,
      { params }
    );
  }

  create(
    data: GSTRegistrationCreateDto
  ): Observable<ApiResponse<GSTRegistrationResponseDto>> {
    return this.http.post<ApiResponse<GSTRegistrationResponseDto>>(
      this.apiUrl,
      data
    );
  }

  update(
    id: number,
    data: GSTRegistrationUpdateDto
  ): Observable<ApiResponse<GSTRegistrationResponseDto>> {
    return this.http.put<ApiResponse<GSTRegistrationResponseDto>>(
      `${this.apiUrl}/${id}`,
      data
    );
  }

  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}`
    );
  }
}
