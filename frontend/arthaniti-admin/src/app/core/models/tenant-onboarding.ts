export interface SubscriptionPlanOption {
  subscriptionPlanId: number;
  subscriptionPlanPriceId: number;

  code: string;
  name: string;
  description: string | null;

  monthlyPrice: number;
  currencyCode: string;

  maxUsers: number | null;
  maxBranches: number | null;
  storageGb: number | null;

  isUsersUnlimited: boolean;
  isBranchesUnlimited: boolean;
  isStorageUnlimited: boolean;

  trialDays: number;
  isActive: boolean;
}

export interface TenantOnboardingRequest {
  organization: {
    tenantName: string;
    displayName: string;
    businessType: string;
    tenantCode: string;
    subdomain: string;
  };

  contact: {
    contactPersonName: string;
    email: string;
    phoneNumber: string;
    gstin: string;
    pan: string;
    city: string;
    state: string;
    pinCode: string;
    address: string;
  };

  administrator: {
    fullName: string;
    email: string;
    roleCode: string;
  };

  planId: number;
  moduleNames: string[];
}

export interface TenantOnboardingResponse {
  success: boolean;
  message?: string;
  data: number | { tenantId: number } | null;
}

export function newApplication(): TenantOnboardingRequest {
  return {
    organization: {
      tenantName: '',
      displayName: '',
      businessType: 'CA Firm',
      tenantCode: '',
      subdomain: '',
    },
    contact: {
      contactPersonName: '',
      email: '',
      phoneNumber: '',
      gstin: '',
      pan: '',
      city: '',
      state: '',
      pinCode: '',
      address: '',
    },
    administrator: {
      fullName: '',
      email: '',
      roleCode: 'TenantAdmin',
    },
    planId: 0,
    moduleNames: [],
  };
}

export interface TenantOnboardingDetails {
  tenantId: number;

  organization: {
    tenantName: string;
    displayName: string | null;
    businessType: string | null;
    tenantCode: string;
    subdomain: string;
  };

  tenantContactId: number | null;

  contact: {
    contactPersonName: string;
    email: string;
    phoneNumber: string;
    gstin: string | null;
    pan: string | null;
    city: string;
    state: string | null;
    pinCode: string | null;
    address: string | null;
  } | null;

  administrator: {
    fullName: string;
    email: string;
    roleCode: string;
  } | null;

  planId: number | null;
  subscriptionPlanPriceId: number | null;
  tenantSubscriptionId: number | null;

  moduleNames: string[];
  isActive: boolean;
}

export interface TenantOnboardingUpdateRequest {
  organization: TenantOnboardingRequest['organization'];

  tenantContactId: number;

  contact: TenantOnboardingRequest['contact'];

  moduleNames: string[];
}
