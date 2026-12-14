
export type InvoiceStatus = 'Paid' | 'Pending' | 'Failed' | 'Overdue';

export type PaymentStatus =
  | 'Success'
  | 'Pending'
  | 'Failed'
  | 'Refunded';

export interface BillingInvoice {
  invoiceId: number;
  invoiceNumber: string;
  tenantId: number;
  tenantName: string;
  subscriptionId: number;
  billingPeriod: string;
  invoiceDate: string;
  dueDate: string;
  subTotal: number;
  taxAmount: number;
  totalAmount: number;
  paidAmount: number;
  balanceAmount: number;
  status: InvoiceStatus;
}

export interface BillingPayment {
  paymentId: number;
  tenantId: number;
  tenantName: string;
  invoiceId: number;
  invoiceNumber: string;
  paymentReference: string;
  paymentMethod: string;
  gatewayName: string;
  amount: number;
  paymentDate: string;
  status: PaymentStatus;
  transactionId: string;
}

export interface BillingSummary {
  invoiceVolume: number;
  paidInvoices: number;
  outstandingAmount: number;
  failedPayments: number;
}
