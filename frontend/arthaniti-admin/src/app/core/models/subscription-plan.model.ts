export interface SubscriptionPlanCreate {
  code: string;
  name: string;
  description: string | null;
  trialDays: number;
  gracePeriodDays: number;
  displayOrder: number;
  monthlyPrice: number;
  annualPrice: number;
  currencyCode: string;
  maxUsers: number | null;
  isUsersUnlimited: boolean;
  maxBranches: number | null;
  isBranchesUnlimited: boolean;
  storageGb: number | null;
  isStorageUnlimited: boolean;
  modulesIncluded: number;
  isFree: boolean;
  isPopular: boolean;
  isPublic: boolean;
  isDefault: boolean;
  isSystemPlan: boolean;
}

export interface SubscriptionPlanUpdate extends SubscriptionPlanCreate {
  isActive: boolean;
}

export interface SubscriptionPlan extends SubscriptionPlanUpdate {
  subscriptionPlanId: number;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}

export type SubscriptionPlanForm = SubscriptionPlanUpdate;
