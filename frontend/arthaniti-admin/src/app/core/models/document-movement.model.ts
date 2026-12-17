export interface DocumentMovementCreateDto {
  documentId: number;
  direction: number;
  partyName: string;
  movementDate: string;
  mode: string;
  remarks: string | null;
  isActive: boolean;
}

export interface DocumentMovementUpdateDto {
  documentId: number;
  direction: number;
  partyName: string;
  movementDate: string;
  mode: string;
  remarks: string | null;
  isActive: boolean;
}

export interface DocumentMovementResponseDto {
  documentMovementId: number;
  tenantId: number;
  documentId: number | null;
  direction: number;
  partyName: string;
  movementDate: string;
  mode: string;
  remarks: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}