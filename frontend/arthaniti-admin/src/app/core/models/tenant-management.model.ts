
export interface TenantManagement {
  tenantId: number;
  tenantCode: string;
  tenantName: string;
  logo: string | null;
  slug: string;
  email: string | null;
  phoneNumber: string | null;
  tenantStatus: number;
  isActive: boolean;
  createdAt: string;

  subscription: TenantSubscriptionInfo | null;
  usage: TenantUsage;
  planFeatures: TenantPlanFeature[];
}

export interface TenantSubscriptionInfo {
  tenantSubscriptionId: number;
  subscriptionNumber: string;
  subscriptionPlanId: number;
  planName: string;
  planCode: string;
  status: number;
  statusName: string;
  billingCycleName: string;
  subscriptionAmount: number;
  originalPrice: number;
  sellingPrice: number;
  setupFee: number;
  taxPercentage: number;
  currencyCode: string;
  startDate: string | null;
  endDate: string | null;
  trialEndDate: string | null;
  nextBillingDate: string | null;
  gracePeriodEndDate: string | null;
  autoRenew: boolean;
  isCurrent: boolean;
  isFree: boolean;
  trialDays: number;
  gracePeriodDays: number;
}

export interface TenantUsage {
  totalBranches: number;
  activeBranches: number;
  totalUsers: number;
  activeUsers: number;
}

export interface TenantPlanFeature {
  code: string;
  name: string;
  moduleCode: string;
  featureType: number;
  isEnabled: boolean;
  isUnlimited: boolean;
  limitValue: number | null;
  featureValue: string | null;
  unit: string | null;
  resetPeriod: number;
  resetPeriodName: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[] | null;
}
