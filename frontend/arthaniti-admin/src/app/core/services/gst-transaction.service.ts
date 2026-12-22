
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  GSTTransactionCreateDto,
  GSTTransactionUpdateDto,
  GSTTransactionResponseDto
} from '../models/gst-transaction.model';

import { ApiResponse } from '../models/api-response.model';

interface DeleteResponse {
  success: boolean;
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class GSTTransactionService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/GSTTransactions`;

  // ==========================================
  // GET ALL TRANSACTIONS
  // ==========================================

  getAll(): Observable<ApiResponse<GSTTransactionResponseDto[]>> {
    return this.http.get<
      ApiResponse<GSTTransactionResponseDto[]>
    >(this.apiUrl);
  }

  // ==========================================
  // GET TRANSACTION BY ID
  // ==========================================

  getById(
    id: number
  ): Observable<ApiResponse<GSTTransactionResponseDto>> {

    return this.http.get<
      ApiResponse<GSTTransactionResponseDto>
    >(`${this.apiUrl}/${id}`);
  }

  // ==========================================
  // CREATE TRANSACTION WITH ITEMS
  // ==========================================

  create(
    dto: GSTTransactionCreateDto
  ): Observable<ApiResponse<GSTTransactionResponseDto>> {

    return this.http.post<
      ApiResponse<GSTTransactionResponseDto>
    >(this.apiUrl, dto);
  }

  // ==========================================
  // UPDATE TRANSACTION WITH ITEMS
  // ==========================================

  update(
    id: number,
    dto: GSTTransactionUpdateDto
  ): Observable<ApiResponse<GSTTransactionResponseDto>> {

    return this.http.put<
      ApiResponse<GSTTransactionResponseDto>
    >(`${this.apiUrl}/${id}`, dto);
  }

  // ==========================================
  // SOFT DELETE TRANSACTION WITH ITEMS
  // ==========================================

  delete(id: number): Observable<DeleteResponse> {

    return this.http.delete<DeleteResponse>(
      `${this.apiUrl}/${id}`
    );
  }
}
