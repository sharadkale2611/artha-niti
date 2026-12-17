export interface DocumentChecklistItemCreateDto {
  checklistId: number;
  title: string;
  isReceived: boolean;
  documentId: number | null;
  receivedOn: string | null;
  isActive: boolean;
}

export interface DocumentChecklistItemUpdateDto {
  checklistId: number;
  title: string;
  isReceived: boolean;
  documentId: number | null;
  receivedOn: string | null;
  isActive: boolean;
}

export interface DocumentChecklistItemResponseDto {
  documentChecklistItemId: number;
  tenantId: number;
  checklistId: number;
  title: string;
  isReceived: boolean;
  documentId: number | null;
  receivedOn: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}