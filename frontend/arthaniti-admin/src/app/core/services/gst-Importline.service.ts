
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  GSTImportLine,
  GSTImportLineCreate,
  GSTImportLineUpdate,
  ApiResponse
} from '../models/gst-Importline.model';

@Injectable({
  providedIn: 'root'
})
export class GSTImportLineService {

  private apiUrl = 'https://localhost:7051/api/GSTImportLines';

  constructor(private http: HttpClient) {}

  // GET ALL
  getAll(): Observable<ApiResponse<GSTImportLine[]>> {
    return this.http.get<ApiResponse<GSTImportLine[]>>(
      this.apiUrl
    );
  }

  // GET BY ID
  getById(id: number): Observable<ApiResponse<GSTImportLine>> {
    return this.http.get<ApiResponse<GSTImportLine>>(
      `${this.apiUrl}/${id}`
    );
  }

  // CREATE
  create(
    data: GSTImportLineCreate
  ): Observable<ApiResponse<GSTImportLine>> {
    return this.http.post<ApiResponse<GSTImportLine>>(
      this.apiUrl,
      data
    );
  }

  // UPDATE
  update(
    id: number,
    data: GSTImportLineUpdate
  ): Observable<ApiResponse<GSTImportLine>> {
    return this.http.put<ApiResponse<GSTImportLine>>(
      `${this.apiUrl}/${id}`,
      data
    );
  }

  // SOFT DELETE
  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}`
    );
  }
}
