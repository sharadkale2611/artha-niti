
export interface PlanModuleMapping {
  planModuleMappingId: number;
  tenantId: number;
  subscriptionPlanId: number;
  moduleId: number;
  isIncluded: boolean;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface PlanModuleMappingCreate {
  subscriptionPlanId: number;
  moduleId: number;
  isIncluded: boolean;
}

export interface PlanModuleMappingUpdate {
  subscriptionPlanId: number;
  moduleId: number;
  isIncluded: boolean;
  isActive: boolean;
}

export interface ModulePlanAccess {
  moduleId: number;
  moduleName: string;
  freeTrial: boolean;
  starter: boolean;
  professional: boolean;
  enterprise: boolean;
}

export interface PlanModuleMappingApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}
