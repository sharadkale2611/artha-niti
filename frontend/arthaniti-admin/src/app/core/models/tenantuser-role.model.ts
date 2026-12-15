export interface TenantUserRole {
  tenantUserRoleId: number;
  tenantId: number;
  tenantUserId: number;
  tenantRoleId: number;

  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy?: string | null;

  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface TenantUserRoleCreateDto {
  tenantUserId: number;
  tenantRoleId: number;
  isActive: boolean;
}

export interface TenantUserRoleUpdateDto {
  tenantUserId: number;
  tenantRoleId: number;
  isActive?: boolean | null;
}

export interface TenantUserRoleApiResponse {
  success: boolean;
  message: string;
  data: TenantUserRole | TenantUserRole[] | null;
  errors?: string[] | null;
}