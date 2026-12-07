
import {
  Component,
  OnInit,
  ChangeDetectionStrategy,
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { BillingService } from '../../../../core/services/billing.service';

import {
  BillingInvoice,
  BillingPayment,
  InvoiceStatus,
  PaymentStatus
} from '../../../../core/models/billing.models';
@Component({
  selector: 'app-billing-payments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './billing-payments.html',
  styleUrl: './billing-payments.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BillingPaymentsComponent implements OnInit {
  activeTab: 'invoices' | 'payments' = 'invoices';

  searchText = '';

  invoiceStatus = 'All';
  paymentStatus = 'All';

  pageSize = 10;
  currentPage = 1;

  invoices: BillingInvoice[] = [];
  payments: BillingPayment[] = [];

  summary = {
    invoiceVolume: 0,
    paidInvoices: 0,
    outstandingAmount: 0,
    failedPayments: 0,
  };

  constructor(private readonly billingService: BillingService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.invoices = this.billingService.getInvoices();
    this.payments = this.billingService.getPayments();
    this.summary = this.billingService.getSummary();
  }

  setTab(tab: 'invoices' | 'payments'): void {
    this.activeTab = tab;
    this.currentPage = 1;
    this.searchText = '';
    this.invoiceStatus = 'All';
    this.paymentStatus = 'All';
  }

  get filteredInvoices(): BillingInvoice[] {
    const search = this.searchText.trim().toLowerCase();

    return this.invoices.filter((invoice) => {
      const matchesSearch =
        invoice.invoiceNumber.toLowerCase().includes(search) ||
        invoice.tenantName.toLowerCase().includes(search);

      const matchesStatus =
        this.invoiceStatus === 'All' ||
        invoice.status === this.invoiceStatus;

      return matchesSearch && matchesStatus;
    });
  }

  get filteredPayments(): BillingPayment[] {
    const search = this.searchText.trim().toLowerCase();

    return this.payments.filter((payment) => {
      const matchesSearch =
        payment.paymentReference.toLowerCase().includes(search) ||
        payment.invoiceNumber.toLowerCase().includes(search) ||
        payment.tenantName.toLowerCase().includes(search) ||
        payment.transactionId.toLowerCase().includes(search);

      const matchesStatus =
        this.paymentStatus === 'All' ||
        payment.status === this.paymentStatus;

      return matchesSearch && matchesStatus;
    });
  }

  get totalRecords(): number {
    return this.activeTab === 'invoices'
      ? this.filteredInvoices.length
      : this.filteredPayments.length;
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalRecords / this.pageSize));
  }

  get startRecord(): number {
    return this.totalRecords === 0
      ? 0
      : (this.currentPage - 1) * this.pageSize + 1;
  }

  get endRecord(): number {
    return Math.min(this.currentPage * this.pageSize, this.totalRecords);
  }

  get paginatedInvoices(): BillingInvoice[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredInvoices.slice(start, start + this.pageSize);
  }

  get paginatedPayments(): BillingPayment[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredPayments.slice(start, start + this.pageSize);
  }

  onSearch(): void {
    this.currentPage = 1;
  }

  onStatusChange(): void {
    this.currentPage = 1;
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  getInvoiceStatusClass(status: InvoiceStatus): string {
    switch (status) {
      case 'Paid':
        return 'status-paid';

      case 'Pending':
        return 'status-pending';

      case 'Failed':
        return 'status-failed';

      case 'Overdue':
        return 'status-overdue';

      default:
        return '';
    }
  }

  getPaymentStatusClass(status: PaymentStatus): string {
    switch (status) {
      case 'Success':
        return 'status-paid';

      case 'Pending':
        return 'status-pending';

      case 'Failed':
        return 'status-failed';

      case 'Refunded':
        return 'status-refunded';

      default:
        return '';
    }
  }

  printInvoice(invoice: BillingInvoice): void {
    const content = `
      <html>
        <head>
          <title>${invoice.invoiceNumber}</title>
          <style>
            body {
              font-family: Arial, sans-serif;
              padding: 40px;
              color: #263238;
            }
            h1 {
              color: #1e40af;
            }
            table {
              width: 100%;
              border-collapse: collapse;
              margin-top: 30px;
            }
            td, th {
              border: 1px solid #ddd;
              padding: 12px;
              text-align: left;
            }
            .total {
              font-weight: bold;
              font-size: 18px;
            }
          </style>
        </head>
        <body>
          <h1>ArthaNiti Platform</h1>
          <h2>Invoice</h2>

          <p><strong>Invoice:</strong> ${invoice.invoiceNumber}</p>
          <p><strong>Tenant:</strong> ${invoice.tenantName}</p>
          <p><strong>Period:</strong> ${invoice.billingPeriod}</p>
          <p><strong>Invoice Date:</strong> ${invoice.invoiceDate}</p>
          <p><strong>Due Date:</strong> ${invoice.dueDate}</p>

          <table>
            <tr>
              <th>Description</th>
              <th>Amount</th>
            </tr>
            <tr>
              <td>Subscription Charges</td>
              <td>₹${invoice.subTotal.toLocaleString('en-IN')}</td>
            </tr>
            <tr>
              <td>GST</td>
              <td>₹${invoice.taxAmount.toLocaleString('en-IN')}</td>
            </tr>
            <tr class="total">
              <td>Total Amount</td>
              <td>₹${invoice.totalAmount.toLocaleString('en-IN')}</td>
            </tr>
          </table>

          <p><strong>Status:</strong> ${invoice.status}</p>
        </body>
      </html>
    `;

    const printWindow = window.open('', '_blank');

    if (!printWindow) {
      alert('Please allow popups to print the invoice.');
      return;
    }

    printWindow.document.write(content);
    printWindow.document.close();

    printWindow.onload = () => {
      printWindow.print();
    };
  }

  trackInvoice(
    index: number,
    invoice: BillingInvoice,
  ): number {
    return invoice.invoiceId;
  }

  trackPayment(
    index: number,
    payment: BillingPayment,
  ): number {
    return payment.paymentId;
  }
}
