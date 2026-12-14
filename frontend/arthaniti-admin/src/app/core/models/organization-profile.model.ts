// organization-profile.model.ts

export interface OrganizationProfile {
  tenantId: number;
  tenantCode: string;
  tenantName: string;
  displayName: string | null;
  businessType: string | null;
  slug: string;
  email: string | null;
  phoneNumber: string | null;
  logo: string | null;

  // Contact
  contactPersonName: string | null;
  contactEmail: string | null;
  contactPhoneNumber: string | null;
  address: string | null;
  city: string | null;
  state: string | null;
  pinCode: string | null;
  gstin: string | null;
  pan: string | null;

  // Domain
  domainName: string | null;
  domainType: string | null;
  isDomainVerified: boolean;
  isPrimaryDomain: boolean;

  // Subscription
  subscriptionPlanName: string | null;
  billingCycle: string | null;
  subscriptionAmount: number | null;
  currencyCode: string | null;
  subscriptionStartDate: string | null;
  subscriptionEndDate: string | null;
  nextBillingDate: string | null;
  subscriptionStatus: string | null;

  isActive: boolean;
  createdAt: string | null;
}

// PUT request DTO
export interface OrganizationProfileUpdate {
  tenantName: string;
  displayName: string | null;
  businessType: string | null;
  email: string | null;
  phoneNumber: string | null;

  contactPersonName: string;
  contactEmail: string;
  contactPhoneNumber: string;
  address: string | null;
  city: string;
  state: string | null;
  pinCode: string | null;
  gstin: string | null;
  pan: string | null;
}

// Common API response
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}

// Logo API response (TenantResponseDto)
export interface TenantLogoResponse {
  tenantId: number;
  tenantCode: string;
  tenantName: string;
  logo: string | null;
}