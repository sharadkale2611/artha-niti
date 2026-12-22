
// ==========================================
// GST TRANSACTION TYPES
// ==========================================

export type GSTTransactionType =
  | 'Sales'
  | 'Purchase'
  | 'CreditNote'
  | 'DebitNote';

export type GSTTransactionStatus =
  | 'Draft'
  | 'Pending'
  | 'Completed'
  | 'Filed'
  | 'Cancelled';

export type GSTSupplyType =
  | 'B2B'
  | 'B2C'
  | 'Export'
  | 'SEZ';

export type GSTPaymentStatus =
  | 'Unpaid'
  | 'PartiallyPaid'
  | 'Paid';

export type GSTITCEligibility =
  | 'Eligible'
  | 'Ineligible'
  | 'Partial'
  | 'NotApplicable';


// ==========================================
// 1. GST TRANSACTION ITEM CREATE DTO
// ==========================================

export interface GSTTransactionItemCreateDto {
  taxGroupId?: number | null;

  itemDescription: string;
  hsN_SAC?: string | null;

  quantity: number;
  unit?: string | null;

  rate: number;
  discountAmount: number;

  gstRate: number;
  cessRate: number;
}


// ==========================================
// 2. GST TRANSACTION CREATE DTO
// ==========================================

export interface GSTTransactionCreateDto {
  clientId: number;
  gstRegistrationId: number;
  gstLocationId?: number | null;

  transactionNumber: string;
  transactionType: GSTTransactionType;

  transactionDate: string;
  dueDate?: string | null;

  partyName: string;
  partyGSTIN?: string | null;
  partyEmail?: string | null;
  partyMobile?: string | null;

  billingAddress?: string | null;
  shippingAddress?: string | null;

  placeOfSupplyStateId?: number | null;
  supplyType?: GSTSupplyType | null;

  reverseCharge: boolean;

  originalTransactionId?: number | null;
  reason?: string | null;

  eWayBillNumber?: string | null;
  eInvoiceIRN?: string | null;

  roundOffAmount: number;

  itcEligibility?: GSTITCEligibility | null;
  paymentStatus?: GSTPaymentStatus | null;

  transactionStatus: GSTTransactionStatus;

  notes?: string | null;

  isActive: boolean;

  items: GSTTransactionItemCreateDto[];
}


// ==========================================
// 3. GST TRANSACTION UPDATE DTO
// ==========================================

export interface GSTTransactionUpdateDto
  extends GSTTransactionCreateDto {
}


// ==========================================
// 4. GST TRANSACTION ITEM RESPONSE DTO
// ==========================================

export interface GSTTransactionItemResponseDto
  extends GSTTransactionItemCreateDto {

  gstTransactionItemId: number;

  tenantId: number;
  gstTransactionId: number;

  taxableValue: number;

  igstRate: number;
  cgstRate: number;
  sgstRate: number;

  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;

  totalAmount: number;

  isActive: boolean;
  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;

  updatedAt: string | null;
  updatedBy: string | null;
}


// ==========================================
// 5. GST TRANSACTION RESPONSE DTO
// ==========================================

export interface GSTTransactionResponseDto
  extends GSTTransactionCreateDto {

  gstTransactionId: number;
  tenantId: number;

  taxableAmount: number;

  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;

  discountAmount: number;
  totalAmount: number;

  isDeleted: boolean;

  createdAt: string;
  createdBy: string | null;

  updatedAt: string | null;
  updatedBy: string | null;

  items: GSTTransactionItemResponseDto[];
}


// ==========================================
// FRONTEND ITEM CALCULATION MODEL
// ==========================================

export interface GSTTransactionItemCalculation
  extends GSTTransactionItemCreateDto {

  taxableValue: number;

  igstRate: number;
  cgstRate: number;
  sgstRate: number;

  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;

  totalAmount: number;
}


// ==========================================
// FRONTEND TRANSACTION TOTALS MODEL
// ==========================================

export interface GSTTransactionTotals {
  taxableAmount: number;

  igstAmount: number;
  cgstAmount: number;
  sgstAmount: number;
  cessAmount: number;

  discountAmount: number;
  roundOffAmount: number;

  totalAmount: number;
}


// ==========================================
// TRANSACTION LIST FILTER
// ==========================================

export interface GSTTransactionFilter {
  search?: string;

  clientId?: number | null;
  gstRegistrationId?: number | null;

  transactionType?: GSTTransactionType | 'All';

  transactionStatus?: GSTTransactionStatus | 'All';

  paymentStatus?: GSTPaymentStatus | 'All';

  fromDate?: string | null;
  toDate?: string | null;
}
