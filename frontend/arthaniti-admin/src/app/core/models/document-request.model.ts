export interface DocumentRequestCreateDto {
  clientId: number | null;
  checklistId: number;
  requestedOn: string;
  status: number;
  reminderCount: number;
  isActive: boolean;
}

export interface DocumentRequestUpdateDto {
  clientId: number | null;
  checklistId: number;
  requestedOn: string;
  status: number;
  reminderCount: number;
  isActive: boolean;
}

export interface DocumentRequestResponseDto {
  documentRequestId: number;
  tenantId: number;
  clientId: number | null;
  checklistId: number;
  requestedOn: string;
  status: number;
  reminderCount: number;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}