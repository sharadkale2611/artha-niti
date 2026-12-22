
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

type ValidationStatus = 'Passed' | 'Warning' | 'Failed';

interface ValidationResult {
  category: string;
  title: string;
  message: string;
  status: ValidationStatus;
}

@Component({
  selector: 'app-gst-transaction-validation',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './gst-transaction-validation.html',
  styleUrl: './gst-transaction-validation.css'
})
export class GSTTransactionValidation implements OnInit {

  private readonly service = inject(GSTTransactionService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  readonly transactionId = signal<number | null>(null);

  readonly transaction =
    signal<GSTTransactionResponseDto | null>(null);

  readonly loading = signal(false);
  readonly validating = signal(false);
  readonly validationCompleted = signal(false);

  readonly errorMessage = signal('');

  readonly results = signal<ValidationResult[]>([]);

  readonly selectedFilter =
    signal<'All' | ValidationStatus>('All');

  // ==========================================
  // VALIDATION SUMMARY
  // ==========================================

  readonly totalChecks = computed(() =>
    this.results().length
  );

  readonly passedCount = computed(() =>
    this.results().filter(
      item => item.status === 'Passed'
    ).length
  );

  readonly warningCount = computed(() =>
    this.results().filter(
      item => item.status === 'Warning'
    ).length
  );

  readonly failedCount = computed(() =>
    this.results().filter(
      item => item.status === 'Failed'
    ).length
  );

  readonly validationScore = computed(() => {

    const total = this.totalChecks();

    return total > 0
      ? Math.round(this.passedCount() / total * 100)
      : 0;
  });

  readonly filteredResults = computed(() => {

    const filter = this.selectedFilter();

    return filter === 'All'
      ? this.results()
      : this.results().filter(
          item => item.status === filter
        );
  });

  readonly overallStatus = computed(() => {

    if (!this.validationCompleted()) {
      return 'Not Validated';
    }

    if (this.failedCount() > 0) {
      return 'Validation Failed';
    }

    if (this.warningCount() > 0) {
      return 'Passed with Warnings';
    }

    return 'Local Checks Passed';
  });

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
  // LOAD TRANSACTION
  // ==========================================

  loadTransaction(): void {

    const id = this.transactionId();

    if (!id || this.loading()) {
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');
    this.validationCompleted.set(false);
    this.results.set([]);

    this.service.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: response => {

          if (!response.success || !response.data) {

            this.transaction.set(null);

            this.errorMessage.set(
              response.message ||
              'Transaction not found.'
            );

            return;
          }

          this.transaction.set(response.data);

          this.runValidation();
        },

        error: error => {

          this.transaction.set(null);

          this.errorMessage.set(
            error?.error?.message ||
            'Unable to load GST transaction.'
          );
        }
      });
  }

  // ==========================================
  // RUN VALIDATION
  // ==========================================

  runValidation(): void {

    const data = this.transaction();

    if (!data || this.validating()) {
      return;
    }

    this.validating.set(true);
    this.validationCompleted.set(false);
    this.selectedFilter.set('All');

    const checks: ValidationResult[] = [];

    try {

      this.validateTransactionInformation(data, checks);

      this.validateClientInformation(data, checks);

      this.validatePartyInformation(data, checks);

      this.validateInvoiceItems(data, checks);

      this.validateTaxCalculation(data, checks);

      this.validateCompliance(data, checks);

      this.validateMasterIntegration(checks);

      this.results.set(checks);

      this.validationCompleted.set(true);

    } catch {

      this.errorMessage.set(
        'Unable to complete transaction validation.'
      );

    } finally {

      this.validating.set(false);
    }
  }

  // ==========================================
  // TRANSACTION INFORMATION
  // ==========================================

  private validateTransactionInformation(
    data: GSTTransactionResponseDto,
    checks: ValidationResult[]
  ): void {

    const category = 'Transaction Information';

    this.addCheck(
      checks,
      category,
      'Transaction Number',
      !!data.transactionNumber?.trim(),
      'Transaction number is available.',
      'Transaction number is required.'
    );

    this.addCheck(
      checks,
      category,
      'Transaction Type',
      [
        'Sales',
        'Purchase',
        'CreditNote',
        'DebitNote'
      ].includes(data.transactionType),
      'Transaction type is valid.',
      'Invalid transaction type.'
    );

    const transactionDate =
      Date.parse(data.transactionDate);

    this.addCheck(
      checks,
      category,
      'Transaction Date',
      Number.isFinite(transactionDate),
      'Transaction date is valid.',
      'Invalid transaction date.'
    );

    this.addCheck(
      checks,
      category,
      'Due Date',
      !data.dueDate ||
      (
        Number.isFinite(Date.parse(data.dueDate)) &&
        Date.parse(data.dueDate) >= transactionDate
      ),
      'Due date is valid or not required.',
      'Due date cannot be before transaction date.'
    );

    this.addCheck(
      checks,
      category,
      'Transaction Status',
      [
        'Draft',
        'Pending',
        'Completed',
        'Filed',
        'Cancelled'
      ].includes(data.transactionStatus),
      'Transaction status is valid.',
      'Invalid transaction status.'
    );

    this.addCheck(
      checks,
      category,
      'Record Status',
      data.isActive && !data.isDeleted,
      'Transaction record is active.',
      'Transaction record is inactive or deleted.',
      'Warning'
    );

    if (
      data.transactionType === 'CreditNote' ||
      data.transactionType === 'DebitNote'
    ) {

      this.addCheck(
        checks,
        category,
        'Original Transaction',
        Number(data.originalTransactionId) > 0 &&
        data.originalTransactionId !== data.gstTransactionId,
        'Original transaction reference is available.',
        'A valid original transaction reference is required.'
      );

      this.addCheck(
        checks,
        category,
        'Adjustment Reason',
        !!data.reason?.trim(),
        'Adjustment reason is available.',
        'Credit or debit note reason is required.'
      );
    }
  }

  // ==========================================
  // CLIENT AND GST INFORMATION
  // ==========================================

  private validateClientInformation(
    data: GSTTransactionResponseDto,
    checks: ValidationResult[]
  ): void {

    const category = 'Client & GST Information';

    this.addCheck(
      checks,
      category,
      'Client Reference',
      Number.isInteger(data.clientId) &&
      data.clientId > 0,
      'Client ID is available.',
      'A valid client ID is required.'
    );

    this.addCheck(
      checks,
      category,
      'GST Registration Reference',
      Number.isInteger(data.gstRegistrationId) &&
      data.gstRegistrationId > 0,
      'GST registration ID is available.',
      'GST registration is required.'
    );

    this.addCheck(
      checks,
      category,
      'GST Location Reference',
      data.gstLocationId == null ||
      (
        Number.isInteger(data.gstLocationId) &&
        data.gstLocationId > 0
      ),
      'Location reference format is valid.',
      'Invalid GST location reference.'
    );

    this.addCheck(
      checks,
      category,
      'Place of Supply',
      Number(data.placeOfSupplyStateId) > 0,
      'Place of supply reference is available.',
      'Place of supply is missing.'
    );

    this.addCheck(
      checks,
      category,
      'Supply Type',
      [
        'B2B',
        'B2C',
        'Export',
        'SEZ'
      ].includes(data.supplyType ?? ''),
      'Supply type is valid.',
      'Supply type is missing or invalid.'
    );
  }

  // ==========================================
  // PARTY INFORMATION
  // ==========================================

  private validatePartyInformation(
    data: GSTTransactionResponseDto,
    checks: ValidationResult[]
  ): void {

    const category = 'Party Information';

    this.addCheck(
      checks,
      category,
      'Party Name',
      !!data.partyName?.trim(),
      'Party name is available.',
      'Party name is required.'
    );

    const gstin = data.partyGSTIN?.trim() ?? '';

    const gstinPattern =
      /^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/;

    if (gstin) {

      this.addCheck(
        checks,
        category,
        'Party GSTIN Format',
        gstinPattern.test(gstin),
        'GSTIN format is valid.',
        'Invalid GSTIN format.'
      );

    } else if (data.supplyType === 'B2B') {

      this.addCheck(
        checks,
        category,
        'Party GSTIN',
        false,
        '',
        'Party GSTIN is required for this B2B check.'
      );

    } else {

      this.addCheck(
        checks,
        category,
        'Party GSTIN',
        true,
        'GSTIN is not provided for this supply type.',
        ''
      );
    }

    this.addCheck(
      checks,
      category,
      'Party Email',
      !data.partyEmail ||
      /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(data.partyEmail),
      'Email format is valid or not provided.',
      'Party email format is invalid.',
      'Warning'
    );

    this.addCheck(
      checks,
      category,
      'Billing Address',
      !!data.billingAddress?.trim(),
      'Billing address is available.',
      'Billing address is missing.',
      'Warning'
    );
  }

  // ==========================================
  // INVOICE ITEM VALIDATION
  // ==========================================

  private validateInvoiceItems(
    data: GSTTransactionResponseDto,
    checks: ValidationResult[]
  ): void {

    const category = 'Invoice Items';

    const items = data.items ?? [];

    this.addCheck(
      checks,
      category,
      'Invoice Items',
      items.length > 0,
      `${items.length} invoice item(s) available.`,
      'No invoice items are available.',
      data.transactionStatus === 'Draft'
        ? 'Warning'
        : 'Failed'
    );

    items.forEach((item, index) => {

      const prefix = `Item ${index + 1}`;

      this.addCheck(
        checks,
        category,
        `${prefix}: Description`,
        !!item.itemDescription?.trim(),
        'Item description is available.',
        'Item description is required.'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: HSN/SAC`,
        /^\d{4,8}$/.test(item.hsN_SAC ?? ''),
        'HSN/SAC has a valid basic format.',
        'HSN/SAC is missing or requires verification.',
        'Warning'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: Quantity`,
        Number.isFinite(item.quantity) &&
        item.quantity > 0,
        'Item quantity is valid.',
        'Quantity must be greater than zero.'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: Rate`,
        Number.isFinite(item.rate) &&
        item.rate >= 0,
        'Item rate is valid.',
        'Item rate cannot be negative or invalid.'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: Discount`,
        Number.isFinite(item.discountAmount) &&
        item.discountAmount >= 0 &&
        item.discountAmount <=
          item.quantity * item.rate + 0.000001,
        'Item discount is valid.',
        'Discount exceeds the item amount or is invalid.'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: GST Rate`,
        Number.isFinite(item.gstRate) &&
        item.gstRate >= 0 &&
        item.gstRate <= 100,
        'GST rate is within the supported numeric range.',
        'GST rate must be between 0 and 100.'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: CESS Rate`,
        Number.isFinite(item.cessRate) &&
        item.cessRate >= 0 &&
        item.cessRate <= 999999.99,
        'CESS rate is within the supported numeric range.',
        'Invalid CESS rate.'
      );

      const expectedTaxable = this.round(
        item.quantity * item.rate -
        item.discountAmount
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: Taxable Value`,
        this.amountMatches(
          item.taxableValue,
          expectedTaxable
        ),
        'Taxable value matches quantity, rate and discount.',
        'Taxable value calculation mismatch.'
      );

      const expectedTotal = this.round(
        item.taxableValue +
        item.igstAmount +
        item.cgstAmount +
        item.sgstAmount +
        item.cessAmount
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: Total Amount`,
        this.amountMatches(
          item.totalAmount,
          expectedTotal
        ),
        'Item total amount matches.',
        'Item total amount calculation mismatch.'
      );
    });
  }

  // ==========================================
  // TAX CALCULATION VALIDATION
  // ==========================================

  private validateTaxCalculation(
    data: GSTTransactionResponseDto,
    checks: ValidationResult[]
  ): void {

    const category = 'Tax Calculation';

    const items = data.items ?? [];

    const specialTreatment =
      data.reverseCharge ||
      data.supplyType === 'Export' ||
      data.supplyType === 'SEZ';

    if (specialTreatment) {

      this.addCheck(
        checks,
        category,
        'Special GST Treatment',
        false,
        '',
        'Reverse charge, Export or SEZ requires specialist validation.',
        'Warning'
      );
    }

    items.forEach((item, index) => {

      const prefix = `Item ${index + 1}`;

      const rates = [
        item.igstRate,
        item.cgstRate,
        item.sgstRate,
        item.cessRate
      ];

      const amounts = [
        item.igstAmount,
        item.cgstAmount,
        item.sgstAmount,
        item.cessAmount
      ];

      this.addCheck(
        checks,
        category,
        `${prefix}: Tax Values`,
        [...rates, ...amounts].every(
          value => Number.isFinite(value) && value >= 0
        ),
        'Tax rates and amounts are non-negative.',
        'Invalid or negative tax values.'
      );

      if (specialTreatment) {
        return;
      }

      const hasIGST =
        item.igstRate > 0 || item.igstAmount > 0;

      const hasCGSTSGST =
        item.cgstRate > 0 ||
        item.sgstRate > 0 ||
        item.cgstAmount > 0 ||
        item.sgstAmount > 0;

      this.addCheck(
        checks,
        category,
        `${prefix}: GST Tax Structure`,
        !(hasIGST && hasCGSTSGST),
        'IGST and CGST/SGST are not mixed.',
        'IGST and CGST/SGST cannot both apply to this ordinary item.'
      );

      this.addCheck(
        checks,
        category,
        `${prefix}: GST Rate Distribution`,
        this.amountMatches(
          item.igstRate +
          item.cgstRate +
          item.sgstRate,
          item.gstRate
        ),
        'Applied GST rates match the total GST rate.',
        'GST rate distribution mismatch.'
      );

      if (hasCGSTSGST) {

        this.addCheck(
          checks,
          category,
          `${prefix}: CGST/SGST Split`,
          this.amountMatches(
            item.cgstRate,
            item.sgstRate
          ) &&
          this.amountMatches(
            item.cgstAmount,
            item.sgstAmount
          ),
          'CGST and SGST are equally distributed.',
          'CGST and SGST distribution mismatch.'
        );
      }

      const taxComponents = [

        {
          name: 'IGST',
          rate: item.igstRate,
          amount: item.igstAmount
        },

        {
          name: 'CGST',
          rate: item.cgstRate,
          amount: item.cgstAmount
        },

        {
          name: 'SGST',
          rate: item.sgstRate,
          amount: item.sgstAmount
        },

        {
          name: 'CESS',
          rate: item.cessRate,
          amount: item.cessAmount
        }
      ];

      taxComponents.forEach(tax => {

        const expected = this.round(
          item.taxableValue * tax.rate / 100
        );

        this.addCheck(
          checks,
          category,
          `${prefix}: ${tax.name} Calculation`,
          this.amountMatches(tax.amount, expected),
          `${tax.name} amount matches the saved rate.`,
          `${tax.name} amount calculation mismatch.`
        );
      });
    });

    // HEADER TOTALS

    const headerChecks = [

      {
        title: 'Taxable Amount',
        actual: data.taxableAmount,
        expected: items.reduce(
          (sum, item) => sum + item.taxableValue, 0
        )
      },

      {
        title: 'IGST Total',
        actual: data.igstAmount,
        expected: items.reduce(
          (sum, item) => sum + item.igstAmount, 0
        )
      },

      {
        title: 'CGST Total',
        actual: data.cgstAmount,
        expected: items.reduce(
          (sum, item) => sum + item.cgstAmount, 0
        )
      },

      {
        title: 'SGST Total',
        actual: data.sgstAmount,
        expected: items.reduce(
          (sum, item) => sum + item.sgstAmount, 0
        )
      },

      {
        title: 'CESS Total',
        actual: data.cessAmount,
        expected: items.reduce(
          (sum, item) => sum + item.cessAmount, 0
        )
      },

      {
        title: 'Discount Total',
        actual: data.discountAmount,
        expected: items.reduce(
          (sum, item) => sum + item.discountAmount, 0
        )
      }
    ];

    headerChecks.forEach(check => {

      this.addCheck(
        checks,
        category,
        check.title,
        this.amountMatches(
          check.actual,
          this.round(check.expected)
        ),
        `${check.title} matches invoice items.`,
        `${check.title} does not match invoice items.`
      );
    });

    const expectedGrandTotal = this.round(
      data.taxableAmount +
      data.igstAmount +
      data.cgstAmount +
      data.sgstAmount +
      data.cessAmount +
      data.roundOffAmount
    );

    this.addCheck(
      checks,
      category,
      'Grand Total',
      this.amountMatches(
        data.totalAmount,
        expectedGrandTotal
      ) &&
      data.totalAmount >= 0,
      'Grand total calculation is correct.',
      'Grand total calculation mismatch.'
    );

    const expectedItemsTotal = this.round(
      items.reduce(
        (sum, item) => sum + item.totalAmount, 0
      ) + data.roundOffAmount
    );

    this.addCheck(
      checks,
      category,
      'Invoice Items Reconciliation',
      this.amountMatches(
        data.totalAmount,
        expectedItemsTotal
      ),
      'Transaction total matches all invoice items.',
      'Transaction total does not match invoice items.'
    );
  }

  // ==========================================
  // COMPLIANCE INFORMATION
  // ==========================================

  private validateCompliance(
    data: GSTTransactionResponseDto,
    checks: ValidationResult[]
  ): void {

    const category = 'Compliance Information';

    if (data.eWayBillNumber) {

      this.addCheck(
        checks,
        category,
        'E-Way Bill Format',
        /^\d{12}$/.test(data.eWayBillNumber),
        'E-Way Bill number has a valid format.',
        'E-Way Bill number must contain 12 digits.'
      );
    }

    if (data.eInvoiceIRN) {

      this.addCheck(
        checks,
        category,
        'E-Invoice IRN Format',
        /^[a-fA-F0-9]{64}$/.test(data.eInvoiceIRN),
        'IRN has a valid hexadecimal format.',
        'IRN must contain 64 hexadecimal characters.'
      );
    }

    this.addCheck(
      checks,
      category,
      'Payment Status',
      [
        'Unpaid',
        'PartiallyPaid',
        'Paid'
      ].includes(data.paymentStatus ?? ''),
      'Payment status is valid.',
      'Payment status is missing or invalid.',
      'Warning'
    );

    this.addCheck(
      checks,
      category,
      'ITC Eligibility',
      [
        'Eligible',
        'Ineligible',
        'Partial',
        'NotApplicable'
      ].includes(data.itcEligibility ?? ''),
      'ITC eligibility value is valid.',
      'ITC eligibility requires verification.',
      'Warning'
    );

    this.addCheck(
      checks,
      category,
      'Statutory Compliance',
      false,
      '',
      'E-Invoice, E-Way Bill applicability and actual ITC eligibility require separate verification.',
      'Warning'
    );
  }

  // ==========================================
  // MASTER DATA INTEGRATION
  // ==========================================

  private validateMasterIntegration(
    checks: ValidationResult[]
  ): void {

    const category = 'Master Data Verification';

    const pendingChecks = [

      {
        title: 'Client & Tenant Verification',
        message: 'Client ownership and tenant access must be verified by the backend.'
      },

      {
        title: 'GST Registration Verification',
        message: 'GST registration status and client mapping require master API integration.'
      },

      {
        title: 'GST Location Verification',
        message: 'GST location and registration mapping require backend verification.'
      },

      {
        title: 'Tax Group & Rate Verification',
        message: 'Applicable GST rates and effective dates require tax master integration.'
      },

      {
        title: 'Place of Supply Verification',
        message: 'Supplier location and place of supply must determine the applicable GST tax type.'
      },

      {
        title: 'Duplicate Invoice Verification',
        message: 'Duplicate invoice and original transaction references require backend validation.'
      }
    ];

    pendingChecks.forEach(check => {

      checks.push({

        category,

        title: check.title,

        message: check.message,

        status: 'Warning'
      });
    });
  }

  // ==========================================
  // VALIDATION HELPERS
  // ==========================================

  private addCheck(
    checks: ValidationResult[],
    category: string,
    title: string,
    passed: boolean,
    successMessage: string,
    failureMessage: string,
    failureStatus: 'Failed' | 'Warning' = 'Failed'
  ): void {

    checks.push({

      category,

      title,

      message: passed
        ? successMessage
        : failureMessage,

      status: passed
        ? 'Passed'
        : failureStatus
    });
  }

  private amountMatches(
    actual: number,
    expected: number
  ): boolean {

    return Number.isFinite(actual) &&
      Number.isFinite(expected) &&
      Math.abs(actual - expected) < 0.005;
  }

  private round(value: number): number {

    return Math.sign(value) *
      Math.round(
        (Math.abs(value) + Number.EPSILON) * 100
      ) / 100;
  }

  setFilter(
    filter: 'All' | ValidationStatus
  ): void {

    this.selectedFilter.set(filter);
  }

  getStatusIcon(status: ValidationStatus): string {

    switch (status) {

      case 'Passed':
        return 'bi-check-circle-fill';

      case 'Warning':
        return 'bi-exclamation-triangle-fill';

      case 'Failed':
        return 'bi-x-circle-fill';
    }
  }

  getStatusClass(status: ValidationStatus): string {

    return `validation-${status.toLowerCase()}`;
  }

  // ==========================================
  // NAVIGATION
  // ==========================================

  goBack(): void {

    this.router.navigate([
      '/gst-transactions'
    ]);
  }

  viewTransaction(): void {

    const id = this.transactionId();

    if (!id) {
      return;
    }

    this.router.navigate([
      '/gst-transactions/details',
      id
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
}
