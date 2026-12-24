
export interface GSTImportLine {
  gstImportLineId: number;
  tenantId: number;
  gstImportId: number;

  supplierGSTIN?: string | null;
  supplierName?: string | null;
  documentNumber?: string | null;
  documentDate?: string | null;
  documentType?: string | null;

  taxableValue: number;
  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;
  totalAmount: number;

  rawData?: string | null;
  validationStatus?: string | null;
  errorMessage?: string | null;
  fileName?: string | null;
  isActive: boolean;
  isDeleted: boolean;

  createdAt?: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface GSTImportLineCreate {
  gstImportId: number;
  supplierGSTIN?: string | null;
  supplierName?: string | null;
  documentNumber?: string | null;
  documentDate?: string | null;
  documentType?: string | null;

  taxableValue: number;
  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;
  totalAmount: number;

  rawData?: string | null;
  validationStatus?: string | null;
  errorMessage?: string | null;

  isActive: boolean;
}

export interface GSTImportLineUpdate extends GSTImportLineCreate {}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}
