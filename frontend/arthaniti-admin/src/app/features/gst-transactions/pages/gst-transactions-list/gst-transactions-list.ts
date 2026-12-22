
import { CommonModule } from '@angular/common';
import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';

import {
  GSTTransactionResponseDto,
  GSTTransactionType,
  GSTTransactionStatus
} from '../../../../core/models/gst-transaction.model';

import {
  GSTTransactionService
} from '../../../../core/services/gst-transaction.service';

@Component({
  selector: 'app-gst-transactions-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './gst-transactions-list.html',
  styleUrl: './gst-transactions-list.css'
})
export class GSTTransactionsList implements OnInit {

  private readonly service = inject(GSTTransactionService);
  private readonly router = inject(Router);

  // ==========================================
  // STATE
  // ==========================================

  readonly transactions =
    signal<GSTTransactionResponseDto[]>([]);

  readonly loading = signal(false);
  readonly deletingId = signal<number | null>(null);

  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  // ==========================================
  // FILTERS
  // ==========================================

  readonly searchText = signal('');

  readonly selectedType =
    signal<GSTTransactionType | 'All'>('All');

  readonly selectedStatus =
    signal<GSTTransactionStatus | 'All'>('All');

  readonly fromDate = signal('');
  readonly toDate = signal('');

  readonly currentPage = signal(1);
  readonly pageSize = signal(10);

  readonly tabs: {
    label: string;
    value: GSTTransactionType | 'All';
  }[] = [
    { label: 'All Transactions', value: 'All' },
    { label: 'Sales', value: 'Sales' },
    { label: 'Purchases', value: 'Purchase' },
    { label: 'Credit Notes', value: 'CreditNote' },
    { label: 'Debit Notes', value: 'DebitNote' }
  ];

  readonly statuses: GSTTransactionStatus[] = [
    'Draft',
    'Pending',
    'Completed',
    'Filed',
    'Cancelled'
  ];

  // ==========================================
  // INITIALIZATION
  // ==========================================

  ngOnInit(): void {
    this.loadTransactions();
  }

  // ==========================================
  // LOAD TRANSACTIONS
  // ==========================================

  loadTransactions(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.service.getAll()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: (response) => {

          if (response.success) {
            this.transactions.set(response.data ?? []);
            this.currentPage.set(1);
          } else {
            this.errorMessage.set(
              response.message || 'Unable to load transactions.'
            );
          }
        },
        error: (error) => {
          this.errorMessage.set(
            error?.error?.message ||
            'Failed to load GST transactions.'
          );
        }
      });
  }

  // ==========================================
  // SUMMARY CARDS
  // ==========================================

  readonly summary = computed(() => {

    const records = this.transactions().filter(x =>
      x.isActive &&
      !x.isDeleted &&
      (
        x.transactionStatus === 'Completed' ||
        x.transactionStatus === 'Filed'
      )
    );

    const sales = records.filter(
      x => x.transactionType === 'Sales'
    );

    const purchases = records.filter(
      x => x.transactionType === 'Purchase'
    );

    const totalSales = sales.reduce(
      (sum, x) => sum + x.totalAmount, 0
    );

    const totalPurchases = purchases.reduce(
      (sum, x) => sum + x.totalAmount, 0
    );

    const outputGST = sales.reduce(
      (sum, x) =>
        sum +
        x.igstAmount +
        x.cgstAmount +
        x.sgstAmount +
        x.cessAmount,
      0
    );

    const inputGST = purchases.reduce(
      (sum, x) =>
        sum +
        x.igstAmount +
        x.cgstAmount +
        x.sgstAmount +
        x.cessAmount,
      0
    );

    return {
      totalSales,
      totalPurchases,
      outputGST,
      inputGST,
      salesCount: sales.length,
      purchaseCount: purchases.length
    };
  });

  // ==========================================
  // FILTERED TRANSACTIONS
  // ==========================================

  readonly filteredTransactions = computed(() => {

    const search = this.searchText()
      .trim()
      .toLowerCase();

    const type = this.selectedType();
    const status = this.selectedStatus();

    const from = this.fromDate();
    const to = this.toDate();

    return this.transactions().filter(transaction => {

      if (transaction.isDeleted) {
        return false;
      }

      const transactionDate =
        this.getCalendarDate(transaction.transactionDate);

      const matchesSearch =
        !search ||
        [
          transaction.transactionNumber,
          transaction.partyName,
          transaction.partyGSTIN,
          transaction.transactionType,
          transaction.clientId
        ].some(value =>
          String(value ?? '')
            .toLowerCase()
            .includes(search)
        );

      const matchesType =
        type === 'All' ||
        transaction.transactionType === type;

      const matchesStatus =
        status === 'All' ||
        transaction.transactionStatus === status;

      const matchesFromDate =
        !from || transactionDate >= from;

      const matchesToDate =
        !to || transactionDate <= to;

      return (
        matchesSearch &&
        matchesType &&
        matchesStatus &&
        matchesFromDate &&
        matchesToDate
      );
    });
  });

  // ==========================================
  // PAGINATION
  // ==========================================

  readonly totalRecords = computed(() =>
    this.filteredTransactions().length
  );

  readonly totalPages = computed(() =>
    Math.max(
      1,
      Math.ceil(this.totalRecords() / this.pageSize())
    )
  );

  readonly paginatedTransactions = computed(() => {

    const page = Math.min(
      this.currentPage(),
      this.totalPages()
    );

    const start = (page - 1) * this.pageSize();

    return this.filteredTransactions().slice(
      start,
      start + this.pageSize()
    );
  });

  readonly showingFrom = computed(() =>
    this.totalRecords() === 0
      ? 0
      : (this.currentPage() - 1) * this.pageSize() + 1
  );

  readonly showingTo = computed(() =>
    Math.min(
      this.currentPage() * this.pageSize(),
      this.totalRecords()
    )
  );

  changePage(page: number): void {

    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
    }
  }

  changePageSize(size: number): void {
    this.pageSize.set(Number(size));
    this.currentPage.set(1);
  }

  // ==========================================
  // FILTER ACTIONS
  // ==========================================

  changeTab(type: GSTTransactionType | 'All'): void {
    this.selectedType.set(type);
    this.currentPage.set(1);
  }

  onFilterChange(): void {
    this.currentPage.set(1);
  }

  resetFilters(): void {
    this.searchText.set('');
    this.selectedType.set('All');
    this.selectedStatus.set('All');
    this.fromDate.set('');
    this.toDate.set('');
    this.currentPage.set(1);
  }

  // ==========================================
  // TAB COUNTS
  // ==========================================

  getTabCount(type: GSTTransactionType | 'All'): number {

    const records = this.transactions()
      .filter(x => !x.isDeleted);

    if (type === 'All') {
      return records.length;
    }

    return records.filter(
      x => x.transactionType === type
    ).length;
  }

  // ==========================================
  // NAVIGATION
  // ==========================================

  addTransaction(): void {
    this.router.navigate([
      '/gst-transactions/create'
    ]);
  }

  viewTransaction(id: number): void {
    this.router.navigate([
      '/gst-transactions/details', id
    ]);
  }

  editTransaction(id: number): void {
    this.router.navigate([
      '/gst-transactions/edit', id
    ]);
  }

  validateTransaction(id: number): void {
    this.router.navigate([
      '/gst-transactions/validation', id
    ]);
  }

  // ==========================================
  // DELETE TRANSACTION
  // ==========================================

  deleteTransaction(
    transaction: GSTTransactionResponseDto
  ): void {

    if (
      transaction.transactionStatus !== 'Draft' ||
      this.deletingId() !== null
    ) {
      return;
    }

    const confirmed = window.confirm(
      `Delete transaction ${transaction.transactionNumber}?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');

    this.deletingId.set(
      transaction.gstTransactionId
    );

    this.service.delete(
      transaction.gstTransactionId
    )
    .pipe(
      finalize(() => this.deletingId.set(null))
    )
    .subscribe({
      next: (response) => {

        if (response.success) {

          this.transactions.update(records =>
            records.filter(x =>
              x.gstTransactionId !==
              transaction.gstTransactionId
            )
          );

          this.currentPage.set(
            Math.min(
              this.currentPage(),
              this.totalPages()
            )
          );

          this.successMessage.set(
            response.message ||
            'Transaction deleted successfully.'
          );

        } else {
          this.errorMessage.set(
            response.message ||
            'Unable to delete transaction.'
          );
        }
      },
      error: (error) => {
        this.errorMessage.set(
          error?.error?.message ||
          'Failed to delete transaction.'
        );
      }
    });
  }

  // ==========================================
  // DISPLAY HELPERS
  // ==========================================

  getTaxAmount(
    transaction: GSTTransactionResponseDto
  ): number {

    return (
      transaction.igstAmount +
      transaction.cgstAmount +
      transaction.sgstAmount +
      transaction.cessAmount
    );
  }

  getTypeLabel(type: string): string {

    switch (type) {
      case 'CreditNote':
        return 'Credit Note';

      case 'DebitNote':
        return 'Debit Note';

      default:
        return type;
    }
  }

  getTypeClass(type: string): string {

    switch (type) {
      case 'Sales':
        return 'type-sales';

      case 'Purchase':
        return 'type-purchase';

      case 'CreditNote':
        return 'type-credit';

      case 'DebitNote':
        return 'type-debit';

      default:
        return 'type-default';
    }
  }

  getStatusClass(status: string): string {
    return `status-${status.toLowerCase()}`;
  }

  getPaymentLabel(status?: string | null): string {

    if (status === 'PartiallyPaid') {
      return 'Partially Paid';
    }

    return status || '—';
  }

  formatDate(value: string | null | undefined): string {
    const date = this.getCalendarDate(value);
    if (!date) return '—';

    const [year, month, day] = date.split('-');
    const months = [
      'Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
      'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'
    ];

    return `${day} ${months[Number(month) - 1]} ${year}`;
  }

  private getCalendarDate(value: string | null | undefined): string {
    const match = /^(\d{4})-(\d{2})-(\d{2})/.exec(value ?? '');
    if (!match) return '';

    const [, year, month, day] = match;
    const date = new Date(0);
    date.setUTCHours(0, 0, 0, 0);
    date.setUTCFullYear(Number(year), Number(month) - 1, Number(day));

    if (
      date.getUTCFullYear() !== Number(year) ||
      date.getUTCMonth() !== Number(month) - 1 ||
      date.getUTCDate() !== Number(day)
    ) {
      return '';
    }

    return `${year}-${month}-${day}`;
  }

  canEdit(transaction: GSTTransactionResponseDto): boolean {

    return (
      transaction.transactionStatus !== 'Filed' &&
      transaction.transactionStatus !== 'Cancelled'
    );
  }

  trackById(
    index: number,
    transaction: GSTTransactionResponseDto
  ): number {
    return transaction.gstTransactionId;
  }
}
