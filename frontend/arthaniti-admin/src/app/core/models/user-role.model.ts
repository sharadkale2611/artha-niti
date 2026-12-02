
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[] | null;
}

export interface TenantUser {
  tenantUserId: number;
  tenantId: number;
  userId: string;
  fullName: string;
  email: string;
  isPrimary: boolean;
  status: number;
  joinedAt: string;
  isActive: boolean;
}

export interface TenantUserRole {
  tenantUserRoleId: number;
  tenantId: number;
  tenantUserId: number;
  tenantRoleId: number;
  isActive: boolean;
  createdAt: string;
}

export interface TenantRole {
  tenantRoleId: number;
  tenantId: number;
  name: string;
  code: string;
  description?: string;
  isActive: boolean;
}

export interface Tenant {
  tenantId: number;
  name?: string;
  tenantName?: string;
}

export interface UserRoleRow extends TenantUser {
  tenantName: string;
  roles: TenantUserRole[];
}

export type UserStatus = 'active' | 'inactive';

export type DialogMode = 'create' | 'edit' | 'assign';

export type UserRole = string;

export interface TenantOption {
  tenantId: number;
  tenantName: string;
}

export interface UserDialogData {
  fullName: string;
  email: string;
  role: UserRole;
  status: UserStatus;
  tenantId: number | null;
  membershipRole: UserRole;
}

