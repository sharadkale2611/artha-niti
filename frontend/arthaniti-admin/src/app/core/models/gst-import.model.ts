export interface GSTImportCreateDto {
  clientId: number;
  gstRegistrationId: number;
  importType: string;
  returnPeriod: string | null;
  fileName: string;
  filePath: File | null;
  fileHash: string | null;
  importedBy: string | null;
  totalRecords: number;
  successRecords: number;
  failedRecords: number;
  importStatus: string;
  errorMessage: string | null;
  isActive: boolean;
}

export interface GSTImportUpdateDto {
  clientId: number;
  gstRegistrationId: number;
  importType: string;
  returnPeriod: string | null;
  fileName: string;
  filePath?: File | null;
  fileHash: string | null;
  importedBy: string | null;
  totalRecords: number;
  successRecords: number;
  failedRecords: number;
  importStatus: string;
  errorMessage: string | null;
  isActive: boolean;
}

export interface GSTImportResponseDto {
  gstImportId: number;
  tenantId: number;
  clientId: number;
  gstRegistrationId: number;
  importType: string;
  returnPeriod: string | null;

  fileName: string;
  filePath: string | null;
  fileHash: string | null;

  importedAt: string;
  importedBy: string | null;

  totalRecords: number;
  successRecords: number;
  failedRecords: number;

  importStatus: string;
  errorMessage: string | null;
  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}
