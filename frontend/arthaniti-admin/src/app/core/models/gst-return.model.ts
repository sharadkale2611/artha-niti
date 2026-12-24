
export interface GSTReturn {
  gstReturnId: number;
  tenantId: number;
  clientId: number;
  gstRegistrationId: number;
  financialYearId: number | null;
  returnType: string;
  returnPeriod: string;
  dueDate: string | null;
  totalInvoices: number;
  taxableValue: number;
  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;
  netTaxLiability: number;
  returnStatus: string;
  versionNumber: number;
  preparedBy: string | null;
  preparedAt: string | null;
  submittedForReviewAt: string | null;
  approvedBy: string | null;
  approvedAt: string | null;
  isActive: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}

export interface GSTReturnCreate {
  clientId: number;
  gstRegistrationId: number;
  financialYearId: number | null;
  returnType: string;
  returnPeriod: string;
  dueDate: string | null;
  totalInvoices: number;
  taxableValue: number;
  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;
  netTaxLiability: number;
  returnStatus: string;
}

export interface GSTReturnUpdate extends GSTReturnCreate {}

