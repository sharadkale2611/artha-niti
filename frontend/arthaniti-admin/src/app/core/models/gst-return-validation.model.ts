
export interface GSTReturnValidationCreateDto {
  gstReturnId: number;
  errorCode: string | null;
  errorMessage: string;
  severity: string;
  sourceReference: string | null;
  isResolved: boolean;
  resolvedBy: string | null;
  resolvedAt: string | null;
  isActive: boolean;
}

export interface GSTReturnValidationUpdateDto {
  gstReturnId: number;
  errorCode: string | null;
  errorMessage: string;
  severity: string;
  sourceReference: string | null;
  isResolved: boolean;
  resolvedBy: string | null;
  resolvedAt: string | null;
  isActive: boolean;
}

export interface GSTReturnValidationResponseDto {
  gstReturnValidationId: number;
  tenantId: number;
  gstReturnId: number;

  errorCode: string | null;
  errorMessage: string;
  severity: string;
  sourceReference: string | null;

  isResolved: boolean;
  resolvedBy: string | null;
  resolvedAt: string | null;

  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}
