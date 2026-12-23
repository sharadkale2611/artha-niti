
export interface GSTReturnSectionCreateDto {
  gstReturnId: number;
  sectionCode: string;
  sectionName: string | null;
  supplyType: string | null;
  totalRecords: number;
  taxableValue: number;
  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;
  otherDetails: string | null;
  isActive: boolean;
}

export interface GSTReturnSectionUpdateDto
  extends GSTReturnSectionCreateDto {}

export interface GSTReturnSectionResponseDto
  extends GSTReturnSectionCreateDto {
  gstReturnSectionId: number;
  tenantId: number;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: unknown;
}
