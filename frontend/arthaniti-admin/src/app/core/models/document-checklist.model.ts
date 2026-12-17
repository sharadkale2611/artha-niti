export interface DocumentChecklistCreateDto {
  clientId: number | null;
  serviceId: number | null;
  name: string;
  dueDate: string | null;
  isActive: boolean;
}

export interface DocumentChecklistUpdateDto {
  clientId: number | null;
  serviceId: number | null;
  name: string;
  dueDate: string | null;
  isActive: boolean;
}

export interface DocumentChecklistResponseDto {
  documentChecklistId: number;
  tenantId: number;
  clientId: number | null;
  serviceId: number | null;
  name: string;
  dueDate: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}