
import { CommonModule } from '@angular/common';
import {
  Component,
  OnInit,
  inject,
  signal,
  computed,
  DestroyRef
} from '@angular/core';

import {
  ActivatedRoute,
  Router
} from '@angular/router';

import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  GSTTransactionResponseDto
} from '../../../../core/models/gst-transaction.model';

import {
  GSTTransactionService
} from '../../../../core/services/gst-transaction.service';

@Component({
  selector: 'app-gst-transaction-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './gst-transaction-details.html',
  styleUrl: './gst-transaction-details.css'
})
export class GSTTransactionDetails implements OnInit {

  private readonly service = inject(GSTTransactionService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly transaction =
    signal<GSTTransactionResponseDto | null>(null);

  readonly transactionId = signal<number | null>(null);

  readonly loading = signal(false);
  readonly errorMessage = signal('');

  // ==========================================
  // COMPUTED VALUES
  // ==========================================

  readonly totalTax = computed(() => {

    const data = this.transaction();

    if (!data) {
      return 0;
    }

    return (
      data.igstAmount +
      data.cgstAmount +
      data.sgstAmount +
      data.cessAmount
    );
  });

  readonly grossAmount = computed(() => {

    const data = this.transaction();

    return data
      ? data.taxableAmount + data.discountAmount
      : 0;
  });

  readonly itemCount = computed(() =>
    this.transaction()?.items?.length ?? 0
  );

  readonly canEdit = computed(() => {

    const data = this.transaction();

    return !!data &&
      !data.isDeleted &&
      data.transactionStatus !== 'Filed' &&
      data.transactionStatus !== 'Cancelled';
  });

  // ==========================================
  // INITIALIZATION
  // ==========================================

  ngOnInit(): void {

    const id = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!Number.isInteger(id) || id <= 0) {

      this.errorMessage.set(
        'Invalid transaction ID.'
      );

      return;
    }

    this.transactionId.set(id);

    this.loadTransaction();
  }

  // ==========================================
  // GET TRANSACTION BY ID
  // ==========================================

  loadTransaction(): void {

    const id = this.transactionId();

    if (!id || this.loading()) {
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.service.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: response => {

          if (response.success && response.data) {

            this.transaction.set(response.data);

          } else {

            this.transaction.set(null);

            this.errorMessage.set(
              response.message ||
              'Transaction not found.'
            );
          }
        },

        error: error => {

          this.transaction.set(null);

          this.errorMessage.set(
            error?.error?.message ||
            'Unable to load transaction details.'
          );
        }
      });
  }

  // ==========================================
  // NAVIGATION
  // ==========================================

  goBack(): void {

    this.router.navigate([
      '/gst-transactions'
    ]);
  }

  editTransaction(): void {

    const id = this.transactionId();

    if (!id || !this.canEdit()) {
      return;
    }

    this.router.navigate([
      '/gst-transactions/edit',
      id
    ]);
  }

  validateTransaction(): void {

    const id = this.transactionId();

    if (!id || !this.canEdit()) {
      return;
    }

    this.router.navigate([
      '/gst-transactions/validation',
      id
    ]);
  }

  // ==========================================
  // PRINT TRANSACTION DETAILS
  // ==========================================

  printTransaction(): void {

    if (this.transaction()) {
      window.print();
    }
  }

  // ==========================================
  // DISPLAY HELPERS
  // ==========================================

  getTypeLabel(type: string): string {

    switch (type) {

      case 'Sales':
        return 'Sales Invoice';

      case 'Purchase':
        return 'Purchase Invoice';

      case 'CreditNote':
        return 'Credit Note';

      case 'DebitNote':
        return 'Debit Note';

      default:
        return type;
    }
  }

  getStatusClass(status: string): string {

    return `status-${status.toLowerCase()}`;
  }

  getTypeClass(type: string): string {

    return `type-${type.toLowerCase()}`;
  }

  getPaymentLabel(
    status?: string | null
  ): string {

    return status === 'PartiallyPaid'
      ? 'Partially Paid'
      : status || '—';
  }

  formatDate(value: string | null | undefined): string {
    const match = /^(\d{4})-(\d{2})-(\d{2})/.exec(value ?? '');
    if (!match) return '—';

    const [, year, month, day] = match;
    const date = new Date(0);
    date.setUTCHours(0, 0, 0, 0);
    date.setUTCFullYear(Number(year), Number(month) - 1, Number(day));

    if (
      date.getUTCFullYear() !== Number(year) ||
      date.getUTCMonth() !== Number(month) - 1 ||
      date.getUTCDate() !== Number(day)
    ) {
      return '—';
    }

    const months = [
      'Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
      'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'
    ];

    return `${day} ${months[Number(month) - 1]} ${year}`;
  }

  getITCLabel(
    status?: string | null
  ): string {

    return status === 'NotApplicable'
      ? 'Not Applicable'
      : status || '—';
  }

  getSupplyMode(): string {

    const data = this.transaction();

    if (!data) {
      return '—';
    }

    if (
      data.reverseCharge ||
      data.supplyType === 'Export' ||
      data.supplyType === 'SEZ'
    ) {
      return 'Special GST Treatment';
    }

    if (data.igstAmount > 0) {
      return 'IGST Applied';
    }

    if (
      data.cgstAmount > 0 ||
      data.sgstAmount > 0
    ) {
      return 'CGST / SGST Applied';
    }

    return 'Not Determined';
  }
}
