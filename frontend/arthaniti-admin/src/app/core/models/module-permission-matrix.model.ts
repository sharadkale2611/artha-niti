
/* =====================================
   1. TENANT MODULE MODEL
===================================== */

export interface TenantModule {
  moduleId: number;
  tenantId: number;
  moduleName: string;

  isActive: boolean;
  isDeleted: boolean;

  createdAt?: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}


/* =====================================
   2. TENANT ROLE MODEL
===================================== */

export interface TenantRole {
  tenantRoleId: number;
  tenantId: number;

  code: string;
  name: string;
  description?: string | null;

  isSystemRole: boolean;
  isActive: boolean;
  isDeleted: boolean;
}


/* =====================================
   3. MODULE PERMISSION MATRIX MODEL
===================================== */

export interface ModulePermissionMatrix {
  matrixId: number;
  tenantId: number;
  roleId: number;
  moduleId: number;

  canView: boolean;
  canCreate: boolean;
  canEdit: boolean;
  canDelete: boolean;
  canApprove: boolean;

  isActive: boolean;
  isDeleted: boolean;

  createdAt?: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}


/* =====================================
   4. ROLE DROPDOWN MODEL
===================================== */

export interface ModulePermissionRole {
  roleId: number;
  roleName: string;
  code?: string;
}


/* =====================================
   5. MATRIX DISPLAY MODEL
   TenantModule + ModulePermissionMatrix
===================================== */

export interface ModulePermission {
  moduleId: number;
  moduleName: string;

  canView: boolean;
  canCreate: boolean;
  canEdit: boolean;
  canDelete: boolean;
  canApprove: boolean;
}


/* =====================================
   6. SINGLE PERMISSION UPDATE MODEL
===================================== */

// export interface ModulePermissionUpdate {
//   moduleId: number;

//   canView: boolean;
//   canCreate: boolean;
//   canEdit: boolean;
//   canDelete: boolean;
//   canApprove: boolean;
// }
export interface ModulePermissionUpdate {
  roleId: number;
  moduleId: number;

  canView: boolean;
  canCreate: boolean;
  canEdit: boolean;
  canDelete: boolean;
  canApprove: boolean;

  isActive: boolean;
}


/* =====================================
   7. BULK PERMISSION UPDATE MODEL
===================================== */

// export interface ModulePermissionBulkUpdate {
//   roleId: number;
//   permissions: ModulePermissionUpdate[];
// }
