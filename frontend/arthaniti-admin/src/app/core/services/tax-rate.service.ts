
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';

import {
  TaxRateCreateDto,
  TaxRateResponseDto,
  TaxRateUpdateDto
} from '../models/tax-rate.model';

@Injectable({
  providedIn: 'root'
})
export class TaxRateService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/TaxRates`;

  getAll(): Observable<TaxRateResponseDto[]> {
    return this.http.get<TaxRateResponseDto[]>(this.apiUrl);
  }

  getById(id: number): Observable<TaxRateResponseDto> {
    return this.http.get<TaxRateResponseDto>(`${this.apiUrl}/${id}`);
  }

  create(data: TaxRateCreateDto): Observable<TaxRateResponseDto> {
    return this.http.post<TaxRateResponseDto>(this.apiUrl, data);
  }

  update(
    id: number,
    data: TaxRateUpdateDto
  ): Observable<TaxRateResponseDto> {
    return this.http.put<TaxRateResponseDto>(
      `${this.apiUrl}/${id}`,
      data
    );
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
