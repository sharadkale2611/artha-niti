
export interface GSTRegistrationCreateDto {
  clientId: number;
  gstin: string;
  legalName: string;
  tradeName?: string;
  registrationType: string;
  registrationDate?: string | null;
  stateId: number;
  isComposition: boolean;
  isReverseChargeApplicable: boolean;
  filingFrequency?: string;
  isPrimary: boolean;
  isActive: boolean;
  status: string;
}

export interface GSTRegistrationUpdateDto
  extends GSTRegistrationCreateDto {}

export interface GSTRegistrationResponseDto {
  gstRegistrationId: number;
  tenantId: number;
  clientId: number;
  clientName?: string;
  gstin: string;
  legalName: string;
  tradeName?: string | null;
  registrationType: string;
  registrationDate?: string | null;
  stateId: number;
  stateName?: string;
  isComposition: boolean;
  isReverseChargeApplicable: boolean;
  filingFrequency?: string | null;
  isPrimary: boolean;
  status: string;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface GSTRegistrationSummary {
  totalRegistrations: number;
  primaryRegistrations: number;
  regularRegistrations: number;
  compositionRegistrations: number;
}
