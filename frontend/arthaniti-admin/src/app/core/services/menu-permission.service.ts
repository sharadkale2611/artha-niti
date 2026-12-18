import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  MenuPermissionCreateDto,
  MenuPermissionUpdateDto,
  MenuPermissionResponseDto,
} from '../models/menu-permission.model';
import { ApiResponse } from '../models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class MenuPermissionService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    environment.apiUrl.replace(/\/+$/, '');

  private readonly menuPermissionUrl =
    `${this.apiUrl}/MenuPermissions`;

  // GET ALL
  getAll(): Observable<MenuPermissionResponseDto[]> {
    return this.http
      .get<ApiResponse<MenuPermissionResponseDto[]>>(
        this.menuPermissionUrl
      )
      .pipe(
        map(response => this.unwrapResponse(response))
      );
  }

  // GET BY ID
  getById(id: number): Observable<MenuPermissionResponseDto> {
    return this.http
      .get<ApiResponse<MenuPermissionResponseDto>>(
        `${this.menuPermissionUrl}/${id}`
      )
      .pipe(
        map(response => this.unwrapResponse(response))
      );
  }

  // CREATE
  create(
    dto: MenuPermissionCreateDto
  ): Observable<MenuPermissionResponseDto> {

    return this.http
      .post<ApiResponse<MenuPermissionResponseDto>>(
        this.menuPermissionUrl,
        dto
      )
      .pipe(
        map(response => this.unwrapResponse(response))
      );
  }

  // UPDATE
  update(
    id: number,
    dto: MenuPermissionUpdateDto
  ): Observable<MenuPermissionResponseDto> {

    return this.http
      .put<ApiResponse<MenuPermissionResponseDto>>(
        `${this.menuPermissionUrl}/${id}`,
        dto
      )
      .pipe(
        map(response => this.unwrapResponse(response))
      );
  }

  // DELETE
  delete(id: number): Observable<boolean> {

    return this.http
      .delete<ApiResponse<boolean>>(
        `${this.menuPermissionUrl}/${id}`
      )
      .pipe(
        map(response => this.unwrapResponse(response))
      );
  }

  // GET PERMISSIONS BY MENU ID
  getByMenuId(
    menuId: number
  ): Observable<MenuPermissionResponseDto[]> {

    return this.getAll().pipe(
      map(permissions =>
        permissions.filter(
          permission =>
            permission.menuId === menuId &&
            !permission.isDeleted
        )
      )
    );
  }

  // UPDATE ACTIVE STATUS
  updateStatus(
    assignment: MenuPermissionResponseDto,
    isActive: boolean
  ): Observable<MenuPermissionResponseDto> {

    const dto: MenuPermissionUpdateDto = {
      menuId: assignment.menuId,
      permissionId: assignment.permissionId,
      isActive
    };

    return this.update(
      assignment.menuPermissionId,
      dto
    );
  }

  // API RESPONSE HANDLER
  private unwrapResponse<T>(
    response: ApiResponse<T>
  ): T {

    if (!response.success || response.data == null) {
      throw new Error(
        response.message || 'Request failed.'
      );
    }

    return response.data;
  }
}