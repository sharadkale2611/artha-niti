export interface TaxRateResponseDto {
  taxRateId: number;
  tenantId: number;
  taxName: string;
  taxComponent: string;
  taxType: string | null;
  rate: number;
  effectiveFrom: string;
  effectiveTo: string | null;
  description: string | null;
  isSystemDefault: boolean;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}

export interface TaxRateCreateDto {
  taxName: string;
  taxComponent: string;
  taxType: string | null;
  rate: number;
  effectiveFrom: string;
  effectiveTo: string | null;
  description: string | null;
  isSystemDefault: boolean;
}

export interface TaxRateUpdateDto extends TaxRateCreateDto {
  isActive: boolean;
}