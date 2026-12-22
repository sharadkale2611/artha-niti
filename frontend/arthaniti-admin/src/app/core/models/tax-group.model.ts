
export interface TaxGroupCreateDto {
  groupName: string;
  description: string | null;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  isActive: boolean;
}

export interface TaxGroupUpdateDto {
  groupName: string;
  description: string | null;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  isActive: boolean;
}

export interface TaxGroupResponseDto {
  taxGroupId: number;
  tenantId: number;
  groupName: string;
  description: string | null;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}
