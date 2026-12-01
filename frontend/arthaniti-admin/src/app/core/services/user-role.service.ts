import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  TenantUser,
  UserCreate,
  UserUpdate,
  TenantAssignmentCreate,
  TenantMembership,
  UserStatus
} from '../../core/models/user-role.model';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/TenantUserRoles`;

  // GET ALL USERS
  getUsers(): Observable<TenantUser[]> {
    return this.http.get<TenantUser[]>(this.apiUrl);
  }

  // CREATE USER
  createUser(data: UserCreate): Observable<TenantUser> {
    return this.http.post<TenantUser>(this.apiUrl, data);
  }

  // UPDATE USER
  updateUser(
    userId: number,
    data: UserUpdate
  ): Observable<TenantUser> {
    return this.http.put<TenantUser>(
      `${this.apiUrl}/${userId}`,
      data
    );
  }

  // ASSIGN TENANT
  assignTenant(
    userId: number,
    data: TenantAssignmentCreate
  ): Observable<TenantMembership> {
    return this.http.post<TenantMembership>(
      `${this.apiUrl}/${userId}/memberships`,
      data
    );
  }

  // REMOVE TENANT MEMBERSHIP
  removeMembership(
    userId: number,
    membershipId: number
  ): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${userId}/memberships/${membershipId}`
    );
  }

  // UPDATE ACCOUNT STATUS
  updateStatus(
    userId: number,
    status: UserStatus
  ): Observable<TenantUser> {
    return this.http.patch<TenantUser>(
      `${this.apiUrl}/${userId}/status`,
      { status }
    );
  }
}