
export interface ClientGSTLocation {
  gstLocationId: number;
  tenantId: number;
  clientId: number;
  gstRegistrationId: number | null;

  locationName: string;
  locationCode?: string | null;

  addressLine1: string;
  addressLine2?: string | null;

  cityId: number;
  cityName?: string;

  stateId: number;
  stateName?: string;

  pincode: string;

  isPrimary: boolean;
  isActive: boolean;
  isDeleted?: boolean;

  createdAt?: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface ClientGSTLocationCreate {
  clientId: number;
  gstRegistrationId: number | null;

  locationName: string;
  locationCode?: string | null;

  addressLine1: string;
  addressLine2?: string | null;

  cityId: number;
  stateId: number;
  pincode: string;

  isPrimary: boolean;
  isActive: boolean;
}

export interface ClientGSTLocationUpdate {
  clientId: number;
  gstRegistrationId: number | null;

  locationName: string;
  locationCode?: string | null;

  addressLine1: string;
  addressLine2?: string | null;

  cityId: number;
  stateId: number;
  pincode: string;

  isPrimary: boolean;
  isActive: boolean;
}
