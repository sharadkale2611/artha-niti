
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

import {
  ClientGSTRegistration,
  CreateClientGSTRegistration,
  UpdateClientGSTRegistration
} from '../models/client-gst-registration.model';

@Injectable({
  providedIn: 'root'
})
export class ClientGSTRegistrationService {

  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/$/, '')}/ClientGSTRegistrations`;

  constructor(private http: HttpClient) {}

  // Get all GST registrations
  getAll(filters?: {
    search?: string;
    clientId?: number;
    stateId?: number;
    registrationType?: string;
    status?: string;
  }): Observable<ApiResponse<ClientGSTRegistration[]>> {

    let params = new HttpParams();

    if (filters?.search) {
      params = params.set('search', filters.search);
    }

    if (filters?.clientId) {
      params = params.set('clientId', filters.clientId);
    }

    if (filters?.stateId) {
      params = params.set('stateId', filters.stateId);
    }

    if (filters?.registrationType) {
      params = params.set(
        'registrationType',
        filters.registrationType
      );
    }

    if (filters?.status) {
      params = params.set('status', filters.status);
    }

    return this.http.get<ApiResponse<ClientGSTRegistration[]>>(
      this.apiUrl,
      { params }
    );
  }

  // Get GST registration by ID
  getById(
    id: number
  ): Observable<ApiResponse<ClientGSTRegistration>> {

    return this.http.get<ApiResponse<ClientGSTRegistration>>(
      `${this.apiUrl}/${id}`
    );
  }

  // Create GST registration
  create(
    data: CreateClientGSTRegistration
  ): Observable<ApiResponse<ClientGSTRegistration>> {

    return this.http.post<ApiResponse<ClientGSTRegistration>>(
      this.apiUrl,
      data
    );
  }

  // Update GST registration
  update(
    id: number,
    data: UpdateClientGSTRegistration
  ): Observable<ApiResponse<ClientGSTRegistration>> {

    return this.http.put<ApiResponse<ClientGSTRegistration>>(
      `${this.apiUrl}/${id}`,
      data
    );
  }

  // Delete GST registration
  delete(
    id: number
  ): Observable<ApiResponse<boolean>> {

    return this.http.delete<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}`
    );
  }

  // Get registrations for a particular client
  getByClientId(
    clientId: number
  ): Observable<ApiResponse<ClientGSTRegistration[]>> {

    return this.http.get<ApiResponse<ClientGSTRegistration[]>>(
      `${this.apiUrl}/client/${clientId}`
    );
  }

  // Get primary GST registration for a client
  getPrimary(
    clientId: number
  ): Observable<ApiResponse<ClientGSTRegistration>> {

    return this.http.get<ApiResponse<ClientGSTRegistration>>(
      `${this.apiUrl}/client/${clientId}/primary`
    );
  }
}
