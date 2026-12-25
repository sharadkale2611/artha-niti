import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

export interface FinancialYearOption {
  financialYearId: number;
  yearName: string;
  startDate: string;
  endDate: string;
  isActive: boolean;
  isDeleted: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class FinancialYearService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/$/, '')}/FinancialYears`;

  getAll(): Observable<ApiResponse<FinancialYearOption[]>> {
    return this.http.get<ApiResponse<FinancialYearOption[]>>(this.apiUrl);
  }
}
