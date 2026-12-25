export interface GSTAttachmentCreateDto {
  clientId: number;
  referenceType: string;
  referenceId: number;
  documentType: string;
  attachment: File;
  isActive: boolean;
}

export interface GSTAttachmentUpdateDto {
  clientId: number;
  referenceType: string;
  referenceId: number;
  documentType: string;
  attachment: File | null;
  isActive: boolean;
}

export interface GSTAttachmentResponseDto {
  gstAttachmentId: number;
  tenantId: number;
  clientId: number;
  referenceType: string;
  referenceId: number;
  documentType: string | null;
  fileName: string;
  filePath: string;
  fileSize: number | null;
  contentType: string | null;
  uploadedBy: string | null;
  uploadedAt: string;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}