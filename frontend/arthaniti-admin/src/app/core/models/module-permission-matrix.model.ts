export interface ModulePermission {
  moduleId: number;
  moduleName: string;
  role: string;
  view: boolean;
  create: boolean;
  edit: boolean;
  delete: boolean;
  approve: boolean;
  isActive?: boolean;
  isDeleted?: boolean;
  createdAt?: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface ModulePermissionUpdate {
  moduleId: number;
  role: string;
  view: boolean;
  create: boolean;
  edit: boolean;
  delete: boolean;
  approve: boolean;
}

export interface ModulePermissionBulkUpdate {
  role: string;
  permissions: ModulePermissionUpdate[];
}