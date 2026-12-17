export interface DocumentFolderCreateDto {
  clientId: number;
  parentId: number | null;
  name: string;
  isSystem: boolean;
  isActive: boolean;
}

export interface DocumentFolderUpdateDto {
  clientId: number;
  parentId: number | null;
  name: string;
  isSystem: boolean;
  isActive: boolean;
}

export interface DocumentFolderResponseDto {
  documentFolderId: number;
  tenantId: number;
  clientId: number;
  parentId: number | null;
  name: string;
  isSystem: boolean;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}