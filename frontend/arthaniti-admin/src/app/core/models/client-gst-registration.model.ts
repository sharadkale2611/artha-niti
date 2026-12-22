
export interface ClientGSTRegistration {
  gstRegistrationId: number;
  tenantId?: number;

  clientId: number;
  gstin: string;
  legalName: string;
  tradeName?: string;

  registrationType: string;
  registrationDate?: string;

  stateId: number;

  isComposition: boolean;
  isReverseChargeApplicable: boolean;

  filingFrequency?: string;
  isPrimary: boolean;

  status: string;
  isActive: boolean;
  isDeleted: boolean;

  createdAt?: string;
  createdBy?: string;
  updatedAt?: string;
  updatedBy?: string;

  clientName?: string;
  stateName?: string;
}

export interface CreateClientGSTRegistration {
  clientId: number;
  gstin: string;
  legalName: string;
  tradeName?: string;

  registrationType: string;
  registrationDate?: string;

  stateId: number;

  isComposition: boolean;
  isReverseChargeApplicable: boolean;

  filingFrequency?: string;
  isPrimary: boolean;

  status: string;
}

export interface UpdateClientGSTRegistration
  extends CreateClientGSTRegistration {}
