export interface DocumentCreateDto {
  documentFolderId: number;
  clientId: number;
  documentTypeId: number;
  fileName: string;
  filePath: File;
  mimeType: string;
  sizeKb: number;
  financialYearId: number;
  status: number;
  isActive: boolean;
}

export interface DocumentUpdateDto {
  documentFolderId: number;
  clientId: number;
  documentTypeId: number;
  fileName: string;
  filePath: File | null;
  mimeType: string;
  sizeKb: number;
  financialYearId: number;
  status: number;
  isActive: boolean;
}

export interface DocumentResponseDto {
  documentId: number;
  tenantId: number;
  documentFolderId: number;
  clientId: number;
  documentTypeId: number;
  fileName: string;
  filePath: string;
  mimeType: string;
  sizeKb: number;
  financialYearId: number;
  status: number;
  uploadedBy: string;
  deletedAt: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}