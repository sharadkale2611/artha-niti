
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import {
  ClientGSTLocation,
  ClientGSTLocationCreate,
  ClientGSTLocationUpdate
} from '../models/clientgst-location.model';

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class ClientGSTLocationService {

  private readonly apiUrl =
    `${environment.apiUrl}/ClientGSTLocations`;

  constructor(private http: HttpClient) {}

  // GET: Get all GST locations
  getAll(): Observable<ApiResponse<ClientGSTLocation[]>> {
    return this.http.get<ApiResponse<ClientGSTLocation[]>>(
      this.apiUrl
    );
  }

  // GET: Get GST location by ID
  getById(id: number): Observable<ApiResponse<ClientGSTLocation>> {
    return this.http.get<ApiResponse<ClientGSTLocation>>(
      `${this.apiUrl}/${id}`
    );
  }

  // GET: Get GST locations by registration ID
  getByRegistrationId(
    registrationId: number
  ): Observable<ApiResponse<ClientGSTLocation[]>> {
    return this.http.get<ApiResponse<ClientGSTLocation[]>>(
      `${this.apiUrl}/by-registration/${registrationId}`
    );
  }

  // POST: Create GST location
  create(
    model: ClientGSTLocationCreate
  ): Observable<ApiResponse<ClientGSTLocation>> {
    return this.http.post<ApiResponse<ClientGSTLocation>>(
      this.apiUrl,
      model
    );
  }

  // PUT: Update GST location
  update(
    id: number,
    model: ClientGSTLocationUpdate
  ): Observable<ApiResponse<ClientGSTLocation>> {
    return this.http.put<ApiResponse<ClientGSTLocation>>(
      `${this.apiUrl}/${id}`,
      model
    );
  }

  // DELETE: Delete GST location
  delete(id: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(
      `${this.apiUrl}/${id}`
    );
  }
}
