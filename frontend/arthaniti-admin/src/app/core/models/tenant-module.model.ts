export interface TenantModule {
  moduleId: number;
  tenantId: number;
  moduleName: string;

  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy?: string | null;

  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface TenantModuleCreateDto {
  moduleName: string;
  isActive: boolean;
}

export interface TenantModuleUpdateDto {
  moduleName: string;
  isActive?: boolean | null;
}