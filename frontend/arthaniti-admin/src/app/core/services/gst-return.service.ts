
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response.model';
import {
  GSTReturn,
  GSTReturnCreate,
  GSTReturnUpdate,
} from '../models/gst-return.model';

@Injectable({
  providedIn: 'root'
})
export class GSTReturnService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'https://localhost:7051/api/GSTReturn';

  // GET: api/GSTReturn
  getAll(): Observable<ApiResponse<GSTReturn[]>> {
    return this.http.get<ApiResponse<GSTReturn[]>>(
      this.apiUrl
    );
  }

  // GET: api/GSTReturn/{id}
  getById(id: number): Observable<ApiResponse<GSTReturn>> {
    return this.http.get<ApiResponse<GSTReturn>>(
      `${this.apiUrl}/${id}`
    );
  }

  // POST: api/GSTReturn
  create(
    data: GSTReturnCreate
  ): Observable<ApiResponse<GSTReturn>> {
    return this.http.post<ApiResponse<GSTReturn>>(
      this.apiUrl,
      data
    );
  }

  // PUT: api/GSTReturn/{id}
  update(
    id: number,
    data: GSTReturnUpdate
  ): Observable<ApiResponse<GSTReturn>> {
    return this.http.put<ApiResponse<GSTReturn>>(
      `${this.apiUrl}/${id}`,
      data
    );
  }

  // DELETE: api/GSTReturn/{id}
  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${this.apiUrl}/${id}`
    );
  }
}
