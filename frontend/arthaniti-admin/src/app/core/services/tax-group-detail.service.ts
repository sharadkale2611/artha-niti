import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  TaxGroupDetailCreateDto,
  TaxGroupDetailResponseDto,
  TaxGroupDetailUpdateDto
} from '../models/tax-group-detail.model';

@Injectable({ providedIn: 'root' })
export class TaxGroupDetailService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl =
    `${environment.apiUrl.replace(/\/+$/, '')}/TaxGroupDetails`;

  getAll(taxGroupId: number): Observable<TaxGroupDetailResponseDto[]> {
    return this.http.get<TaxGroupDetailResponseDto[]>(this.apiUrl, {
      params: { taxGroupId }
    });
  }

  create(
    dto: TaxGroupDetailCreateDto
  ): Observable<TaxGroupDetailResponseDto> {
    return this.http.post<TaxGroupDetailResponseDto>(this.apiUrl, dto);
  }

  update(
    id: number,
    dto: TaxGroupDetailUpdateDto
  ): Observable<TaxGroupDetailResponseDto> {
    return this.http.put<TaxGroupDetailResponseDto>(
      `${this.apiUrl}/${id}`,
      dto
    );
  }

  delete(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/${id}`);
  }
}
