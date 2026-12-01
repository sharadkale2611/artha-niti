
export type UserRole =
  | 'Tenant Admin'
  | 'Manager'
  | 'Read-only User'
  | 'Partner'
  | 'Accountant'
  | 'Staff';

export type UserStatus = 'active' | 'inactive';

export interface TenantMembership {
  membershipId: number;
  tenantId: number;
  tenantName: string;
  role: UserRole;
}

export interface TenantUser {
  userId: number;
  fullName: string;
  email: string;
  role: UserRole;
  status: UserStatus;
  memberships: TenantMembership[];
  createdAt?: string;
  updatedAt?: string | null;
}

export interface UserCreate {
  fullName: string;
  email: string;
  role: UserRole;
}

export interface UserUpdate extends UserCreate {
  isActive: boolean;
}

export interface TenantAssignmentCreate {
  tenantId: number;
  role: UserRole;
}

export type DialogMode = 'create' | 'edit' | 'assign';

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
