
import { CommonModule } from '@angular/common';
import {
  Component,
  OnInit,
  inject,
  signal,
  DestroyRef
} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import {
  ActivatedRoute,
  Router
} from '@angular/router';

import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  GSTTransactionCreateDto,
  GSTTransactionItemCreateDto,
  GSTTransactionResponseDto,
  GSTTransactionItemCalculation,
  GSTTransactionTotals,
  GSTTransactionType
} from '../../../../core/models/gst-transaction.model';

import {
  GSTTransactionService
} from '../../../../core/services/gst-transaction.service';

@Component({
  selector: 'app-gst-transaction-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './gst-transaction-dialog.html',
  styleUrl: './gst-transaction-dialog.css'
})
export class GSTTransactionDialog implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly service = inject(GSTTransactionService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  readonly loading = signal(false);
  readonly saving = signal(false);

  readonly errorMessage = signal('');

  readonly isEditMode = signal(false);
  readonly transactionId = signal<number | null>(null);

  readonly supplyMode =
    signal<'IntraState' | 'InterState' | null>(null);

  readonly calculatedItems =
    signal<GSTTransactionItemCalculation[]>([]);

  readonly totals = signal<GSTTransactionTotals>({
    taxableAmount: 0,
    igstAmount: 0,
    cgstAmount: 0,
    sgstAmount: 0,
    cessAmount: 0,
    discountAmount: 0,
    roundOffAmount: 0,
    totalAmount: 0
  });

  readonly transactionTypes = [
    { value: 'Sales', label: 'Sales Invoice' },
    { value: 'Purchase', label: 'Purchase Invoice' },
    { value: 'CreditNote', label: 'Credit Note' },
    { value: 'DebitNote', label: 'Debit Note' }
  ];

  readonly gstRates = [
    0, 0.25, 1, 1.5, 3, 5, 12, 18, 28, 40
  ];

  readonly units = [
    'NOS',
    'PCS',
    'KGS',
    'GMS',
    'LTR',
    'MTR',
    'BOX',
    'SET',
    'OTH'
  ];

  // ==========================================
  // MAIN TRANSACTION FORM
  // ==========================================

  readonly form = this.fb.group({

    clientId: [
      null as number | null,
      [Validators.required, Validators.min(1)]
    ],

    gstRegistrationId: [
      null as number | null,
      [Validators.required, Validators.min(1)]
    ],

    gstLocationId: [
      null as number | null,
      Validators.min(1)
    ],

    transactionNumber: [
      '',
      [
        Validators.required,
        Validators.maxLength(100)
      ]
    ],

    transactionType: [
      'Sales' as GSTTransactionType,
      Validators.required
    ],

    transactionDate: [
      this.getToday(),
      Validators.required
    ],

    dueDate: [''],

    partyName: [
      '',
      [
        Validators.required,
        Validators.maxLength(200)
      ]
    ],

    partyGSTIN: [
      '',
      Validators.pattern(
        /^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/
      )
    ],

    partyEmail: [
      '',
      [
        Validators.email,
        Validators.maxLength(150)
      ]
    ],

    partyMobile: [
      '',
      Validators.maxLength(20)
    ],

    billingAddress: [
      '',
      Validators.maxLength(500)
    ],

    shippingAddress: [
      '',
      Validators.maxLength(500)
    ],

    placeOfSupplyStateId: [
      null as number | null,
      [Validators.required, Validators.min(1)]
    ],

    supplyType: ['B2B'],

    reverseCharge: [false],

    originalTransactionId: [
      null as number | null,
      Validators.min(1)
    ],

    reason: [
      '',
      Validators.maxLength(500)
    ],

    eWayBillNumber: [
      '',
      Validators.pattern(/^[0-9]{12}$/)
    ],

    eInvoiceIRN: [
      '',
      Validators.maxLength(64)
    ],

    roundOffAmount: [0],

    itcEligibility: ['NotApplicable'],

    paymentStatus: ['Unpaid'],

    notes: [
      '',
      Validators.maxLength(1000)
    ],

    isActive: [true],
    items: this.fb.array<
    ReturnType<GSTTransactionDialog['createItemForm']>
    >([])
  });

  // ==========================================
  // FORM ARRAY
  // ==========================================

  get items() {
    return this.form.controls.items;
  }

  get isCreditOrDebitNote(): boolean {

    const type =
      this.form.controls.transactionType.value;

    return (
      type === 'CreditNote' ||
      type === 'DebitNote'
    );
  }

  // ==========================================
  // INITIALIZATION
  // ==========================================

  ngOnInit(): void {

    const id = this.route.snapshot.paramMap.get('id');

    this.form.valueChanges
      .pipe(
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.calculateTotals();
      });

    if (id !== null) {

      const transactionId = Number(id);

      if (
        !Number.isInteger(transactionId) ||
        transactionId <= 0
      ) {
        this.errorMessage.set(
          'Invalid transaction ID.'
        );
        return;
      }

      this.isEditMode.set(true);
      this.transactionId.set(transactionId);

      this.loadTransaction(transactionId);

    } else {

      this.addItem();
    }
  }

  // ==========================================
  // CREATE ITEM FORM
  // ==========================================
    private createItemForm(
    item?: GSTTransactionItemCreateDto
    ) {

    return this.fb.group({

      taxGroupId: [
        item?.taxGroupId ?? null,
        Validators.min(1)
      ],

      itemDescription: [
        item?.itemDescription ?? '',
        [
          Validators.required,
          Validators.maxLength(250)
        ]
      ],

      hsN_SAC: [
        item?.hsN_SAC ?? '',
        Validators.maxLength(20)
      ],

      quantity: [
        item?.quantity ?? 1,
        [
          Validators.required,
          Validators.min(0.001)
        ]
      ],

      unit: [
        item?.unit ?? 'NOS'
      ],

      rate: [
        item?.rate ?? 0,
        [
          Validators.required,
          Validators.min(0)
        ]
      ],

      discountAmount: [
        item?.discountAmount ?? 0,
        [
          Validators.required,
          Validators.min(0)
        ]
      ],

      gstRate: [
        item?.gstRate ?? 18,
        [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]
      ],

      cessRate: [
        item?.cessRate ?? 0,
        [
          Validators.required,
          Validators.min(0),
          Validators.max(999999.99)
        ]
      ]
    });
  }

  // ==========================================
  // ADD / REMOVE ITEMS
  // ==========================================

  addItem(): void {

    this.items.push(
      this.createItemForm()
    );

    this.calculateTotals();
  }

  removeItem(index: number): void {

    if (this.saving()) {
      return;
    }

    this.items.removeAt(index);

    this.calculateTotals();
  }

  // ==========================================
  // EDIT TRANSACTION
  // ==========================================

  loadTransaction(id: number): void {

    this.loading.set(true);
    this.errorMessage.set('');

    this.service.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: response => {

          if (!response.success || !response.data) {

            this.errorMessage.set(
              response.message ||
              'Transaction not found.'
            );

            return;
          }

          this.bindTransaction(response.data);
        },

        error: error => {

          this.errorMessage.set(
            error?.error?.message ||
            'Unable to load transaction.'
          );
        }
      });
  }

  private bindTransaction(
    transaction: GSTTransactionResponseDto
  ): void {

    if (
      transaction.transactionStatus === 'Filed' ||
      transaction.transactionStatus === 'Cancelled'
    ) {

      this.errorMessage.set(
        'This transaction cannot be edited.'
      );

      this.form.disable({
        emitEvent: false
      });

      return;
    }

    this.form.patchValue({

      ...transaction,

      transactionDate:
        transaction.transactionDate?.slice(0, 10),

      dueDate:
        transaction.dueDate?.slice(0, 10) ?? ''

    }, {
      emitEvent: false
    });

    this.items.clear({
      emitEvent: false
    });

    for (const item of transaction.items ?? []) {

      this.items.push(
        this.createItemForm(item),
        { emitEvent: false }
      );
    }

    if (transaction.igstAmount > 0) {

      this.supplyMode.set('InterState');

    } else if (
      transaction.cgstAmount > 0 ||
      transaction.sgstAmount > 0
    ) {

      this.supplyMode.set('IntraState');
    }

    this.calculateTotals();
  }

  // ==========================================
  // SUPPLY MODE - PREVIEW ONLY
  // ==========================================

  changeSupplyMode(value: string): void {

    this.supplyMode.set(
      value === 'IntraState' ||
      value === 'InterState'
        ? value
        : null
    );

    this.calculateTotals();
  }

  // ==========================================
  // GST CALCULATION PREVIEW
  // ==========================================

  calculateTotals(): void {

    const mode = this.supplyMode();

    const calculated =
      this.items.getRawValue().map(item => {

        const quantity =
          this.toNumber(item.quantity);

        const rate =
          this.toNumber(item.rate);

        const discount =
          this.toNumber(item.discountAmount);

        const gstRate =
          this.toNumber(item.gstRate);

        const cessRate =
          this.toNumber(item.cessRate);

        const taxableValue = this.round(
          Math.max(
            0,
            quantity * rate - discount
          )
        );

        const igstRate =
          mode === 'InterState'
            ? gstRate
            : 0;

        const cgstRate =
          mode === 'IntraState'
            ? gstRate / 2
            : 0;

        const sgstRate =
          mode === 'IntraState'
            ? gstRate / 2
            : 0;

        const igstAmount = this.round(
          taxableValue * igstRate / 100
        );

        const cgstAmount = this.round(
          taxableValue * cgstRate / 100
        );

        const sgstAmount = this.round(
          taxableValue * sgstRate / 100
        );

        const cessAmount = this.round(
          taxableValue * cessRate / 100
        );

        const totalAmount = this.round(
          taxableValue +
          igstAmount +
          cgstAmount +
          sgstAmount +
          cessAmount
        );

        return {

          ...item,

          quantity,
          rate,

          discountAmount: discount,

          gstRate,
          cessRate,

          taxableValue,

          igstRate,
          cgstRate,
          sgstRate,

          igstAmount,
          cgstAmount,
          sgstAmount,
          cessAmount,

          totalAmount

        } as GSTTransactionItemCalculation;
      });

    this.calculatedItems.set(calculated);

    const roundOffAmount = this.round(
      this.toNumber(
        this.form.controls.roundOffAmount.value
      )
    );

    this.totals.set({

      taxableAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.taxableValue, 0
        )
      ),

      igstAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.igstAmount, 0
        )
      ),

      cgstAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.cgstAmount, 0
        )
      ),

      sgstAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.sgstAmount, 0
        )
      ),

      cessAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.cessAmount, 0
        )
      ),

      discountAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.discountAmount, 0
        )
      ),

      roundOffAmount,

      totalAmount: this.round(
        calculated.reduce(
          (sum, item) =>
            sum + item.totalAmount, 0
        ) + roundOffAmount
      )
    });
  }

  // ==========================================
  // COPY BILLING ADDRESS
  // ==========================================

  copyBillingAddress(): void {

    this.form.controls.shippingAddress.setValue(
      this.form.controls.billingAddress.value
    );
  }

  // ==========================================
  // VALIDATION
  // ==========================================

  private validateForm(
    status: 'Draft' | 'Completed'
  ): boolean {

    this.errorMessage.set('');

    if (this.form.disabled) {
      return false;
    }

    this.form.markAllAsTouched();

    if (this.form.invalid) {

      this.errorMessage.set(
        'Please complete all required fields correctly.'
      );

      return false;
    }

    const value = this.form.getRawValue();

    if (
      value.dueDate &&
      value.transactionDate &&
      value.dueDate < value.transactionDate
    ) {

      this.errorMessage.set(
        'Due date cannot be before transaction date.'
      );

      return false;
    }

    if (
      status === 'Completed' &&
      this.items.length === 0
    ) {

      this.errorMessage.set(
        'At least one transaction item is required.'
      );

      return false;
    }

    if (this.isCreditOrDebitNote) {

      if (
        !value.originalTransactionId ||
        !value.reason?.trim()
      ) {

        this.errorMessage.set(
          'Original transaction and reason are required.'
        );

        return false;
      }
    }

    for (const item of this.items.getRawValue()) {

      if (!item.itemDescription?.trim()) {

        this.errorMessage.set(
          'Item description is required.'
        );

        return false;
      }

      if (
        this.toNumber(item.discountAmount) >
        this.toNumber(item.quantity) *
        this.toNumber(item.rate)
      ) {

        this.errorMessage.set(
          'Discount cannot exceed item amount.'
        );

        return false;
      }

      if (
        !this.hasPrecision(item.quantity, 3) ||
        !this.hasPrecision(item.rate, 2) ||
        !this.hasPrecision(item.discountAmount, 2) ||
        !this.hasPrecision(item.gstRate, 2) ||
        !this.hasPrecision(item.cessRate, 2)
      ) {

        this.errorMessage.set(
          'Invalid decimal precision in invoice items.'
        );

        return false;
      }
    }

    if (
      status === 'Completed' &&
      !this.supplyMode()
    ) {

      this.errorMessage.set(
        'Select a supply mode for the GST preview.'
      );

      return false;
    }

    if (this.totals().totalAmount < 0) {

      this.errorMessage.set(
        'Total amount cannot be negative.'
      );

      return false;
    }

    return true;
  }

  // ==========================================
  // PREPARE API PAYLOAD
  // ==========================================

  private buildPayload(
    status: 'Draft' | 'Completed'
  ): GSTTransactionCreateDto {

    const value = this.form.getRawValue();

    return {

      clientId: Number(value.clientId),

      gstRegistrationId:
        Number(value.gstRegistrationId),

      gstLocationId:
        value.gstLocationId || null,

      transactionNumber:
        value.transactionNumber?.trim() ?? '',

      transactionType:
        value.transactionType ?? 'Sales',

      transactionDate:
        value.transactionDate ?? '',

      dueDate:
        value.dueDate || null,

      partyName:
        value.partyName?.trim() ?? '',

      partyGSTIN:
        this.optionalText(
          value.partyGSTIN?.toUpperCase()
        ),

      partyEmail:
        this.optionalText(value.partyEmail),

      partyMobile:
        this.optionalText(value.partyMobile),

      billingAddress:
        this.optionalText(value.billingAddress),

      shippingAddress:
        this.optionalText(value.shippingAddress),

      placeOfSupplyStateId:
        value.placeOfSupplyStateId || null,

      supplyType:
        value.supplyType as
          GSTTransactionCreateDto['supplyType'],

      reverseCharge:
        value.reverseCharge ?? false,

      originalTransactionId:
        this.isCreditOrDebitNote
          ? value.originalTransactionId
          : null,

      reason:
        this.isCreditOrDebitNote
          ? this.optionalText(value.reason)
          : null,

      eWayBillNumber:
        this.optionalText(value.eWayBillNumber),

      eInvoiceIRN:
        this.optionalText(value.eInvoiceIRN),

      roundOffAmount:
        this.round(
          this.toNumber(value.roundOffAmount)
        ),

      itcEligibility:
        value.itcEligibility as
          GSTTransactionCreateDto['itcEligibility'],

      paymentStatus:
        value.paymentStatus as
          GSTTransactionCreateDto['paymentStatus'],

      transactionStatus: status,

      notes:
        this.optionalText(value.notes),

      isActive:
        value.isActive ?? true,

      items: this.items.getRawValue().map(item => ({

        taxGroupId:
          item.taxGroupId || null,

        itemDescription:
          item.itemDescription?.trim() ?? '',

        hsN_SAC:
          this.optionalText(item.hsN_SAC),

        quantity:
          this.toNumber(item.quantity),

        unit:
          this.optionalText(item.unit),

        rate:
          this.toNumber(item.rate),

        discountAmount:
          this.toNumber(item.discountAmount),

        gstRate:
          this.toNumber(item.gstRate),

        cessRate:
          this.toNumber(item.cessRate)

      }))
    };
  }

  // ==========================================
  // SAVE DRAFT / SAVE TRANSACTION
  // ==========================================

  save(
    status: 'Draft' | 'Completed'
  ): void {

    if (
      this.saving() ||
      this.loading()
    ) {
      return;
    }

    if (!this.validateForm(status)) {
      return;
    }

    const id = this.transactionId();

    if (this.isEditMode() && !id) {

      this.errorMessage.set(
        'Invalid transaction ID.'
      );

      return;
    }

    const payload = this.buildPayload(status);

    this.saving.set(true);

    const request$ = this.isEditMode() && id

      ? this.service.update(id, payload)

      : this.service.create(payload);

    request$
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: response => {

          if (response.success) {

            this.router.navigate([
              '/gst-transactions'
            ]);

          } else {

            this.errorMessage.set(
              response.message ||
              'Unable to save transaction.'
            );
          }
        },

        error: error => {

          if (error.status === 501) {

            this.errorMessage.set(
              'GST master data integration is pending.'
            );

            return;
          }

          this.errorMessage.set(
            error?.error?.message ||
            error?.error?.title ||
            'Failed to save GST transaction.'
          );
        }
      });
  }

  // ==========================================
  // CANCEL
  // ==========================================

  cancel(): void {

    if (this.saving()) {
      return;
    }

    if (
      this.form.dirty &&
      !window.confirm('Discard unsaved changes?')
    ) {
      return;
    }

    this.router.navigate([
      '/gst-transactions'
    ]);
  }

  // ==========================================
  // HELPERS
  // ==========================================

  isInvalid(field: string): boolean {

    const control = this.form.get(field);

    return !!(
      control &&
      control.invalid &&
      control.touched
    );
  }

  private optionalText(
    value?: string | null
  ): string | null {

    return value?.trim() || null;
  }

  private toNumber(value: unknown): number {

    const number = Number(value ?? 0);

    return Number.isFinite(number)
      ? number
      : 0;
  }

  private hasPrecision(
    value: unknown,
    decimals: number
  ): boolean {

    const number = this.toNumber(value);
    const factor = Math.pow(10, decimals);

    return Math.abs(
      number * factor -
      Math.round(number * factor)
    ) < 0.000001;
  }

  private round(value: number): number {

    return Math.sign(value) *
      Math.round(
        (Math.abs(value) + Number.EPSILON) * 100
      ) / 100;
  }

  private getToday(): string {

    const date = new Date();

    const year = date.getFullYear();

    const month = String(
      date.getMonth() + 1
    ).padStart(2, '0');

    const day = String(
      date.getDate()
    ).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }
}
