
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import {
  Client,
  ClientWorkflow,
  CreateClient,
  UpdateClient
} from '../models/client.model';

@Injectable({
  providedIn: 'root'
})
export class ClientService {

  private readonly apiUrl = `${environment.apiUrl.replace(/\/$/, '')}/Client`;

  constructor(private http: HttpClient) {}

  getAll(filters?: {
    search?: string;
    stageId?: number;
    assignedTo?: number;
    month?: number;
    year?: number;
    fromDate?: string;
    toDate?: string;
  }): Observable<ApiResponse<Client[]>> {

    let params = new HttpParams();

    if (filters?.search) {
      params = params.set('search', filters.search);
    }

    if (filters?.stageId) {
      params = params.set('stageId', filters.stageId);
    }

    if (filters?.assignedTo) {
      params = params.set('assignedTo', filters.assignedTo);
    }

    if (filters?.month) {
      params = params.set('month', filters.month);
    }

    if (filters?.year) {
      params = params.set('year', filters.year);
    }

    if (filters?.fromDate) {
      params = params.set('fromDate', filters.fromDate);
    }

    if (filters?.toDate) {
      params = params.set('toDate', filters.toDate);
    }

    return this.http.get<ApiResponse<Client[]>>(
      this.apiUrl,
      { params }
    );
  }

  getById(id: number): Observable<ApiResponse<Client>> {
    return this.http.get<ApiResponse<Client>>(`${this.apiUrl}/${id}`);
  }

  create(data: CreateClient): Observable<ApiResponse<Client>> {
    return this.http.post<ApiResponse<Client>>(this.apiUrl, data);
  }

  update(id: number, data: UpdateClient): Observable<ApiResponse<Client>> {
    return this.http.put<ApiResponse<Client>>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/${id}`);
  }

  getMyClients(): Observable<ApiResponse<Client[]>> {
    return this.http.get<ApiResponse<Client[]>>(
      `${this.apiUrl}/my-clients`
    );
  }

  getAwaitingSignOff(): Observable<ApiResponse<Client[]>> {
    return this.http.get<ApiResponse<Client[]>>(
      `${this.apiUrl}/awaiting-sign-off`
    );
  }

  getWorkflow(id: number): Observable<ApiResponse<ClientWorkflow>> {
    return this.http.get<ApiResponse<ClientWorkflow>>(
      `${this.apiUrl}/${id}/workflow`
    );
  }

  verify(id: number, note?: string): Observable<ApiResponse<ClientWorkflow>> {
    return this.http.put<ApiResponse<ClientWorkflow>>(
      `${this.apiUrl}/${id}/workflow/verify`,
      { note }
    );
  }

  approve(id: number, note?: string): Observable<ApiResponse<ClientWorkflow>> {
    return this.http.put<ApiResponse<ClientWorkflow>>(
      `${this.apiUrl}/${id}/workflow/approve`,
      { note }
    );
  }

  reject(
    id: number,
    stepCode: string,
    note: string
  ): Observable<ApiResponse<ClientWorkflow>> {
    return this.http.put<ApiResponse<ClientWorkflow>>(
      `${this.apiUrl}/${id}/workflow/reject`,
      { stepCode, note }
    );
  }

  reopen(
    id: number,
    stepCode: string
  ): Observable<ApiResponse<ClientWorkflow>> {
    return this.http.put<ApiResponse<ClientWorkflow>>(
      `${this.apiUrl}/${id}/workflow/reopen`,
      { stepCode }
    );
  }

  signOff(id: number): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}/sign-off`,
      {}
    );
  }

  getStages(): Observable<ApiResponse<Array<{
    id: number;
    name: string;
    code: string;
    sortOrder: number;
    progressPercent: number;
    isActive: boolean;
  }>>> {
    return this.http.get<ApiResponse<Array<{
      id: number;
      name: string;
      code: string;
      sortOrder: number;
      progressPercent: number;
      isActive: boolean;
    }>>>(`${this.apiUrl}/stages`);
  }

  getGroups(): Observable<ApiResponse<Array<{
    id: number;
    name: string;
    description?: string;
  }>>> {
    return this.http.get<ApiResponse<Array<{
      id: number;
      name: string;
      description?: string;
    }>>>(`${this.apiUrl}/groups`);
  }

  getAssignedUsers(): Observable<ApiResponse<Array<{
    tenantUserId: number;
    userId: string;
    fullName: string;
    email: string;
    isActive: boolean;
  }>>> {
    return this.http.get<ApiResponse<Array<{
      tenantUserId: number;
      userId: string;
      fullName: string;
      email: string;
      isActive: boolean;
    }>>>(`${this.apiUrl}/assigned-users`);
  }
}
