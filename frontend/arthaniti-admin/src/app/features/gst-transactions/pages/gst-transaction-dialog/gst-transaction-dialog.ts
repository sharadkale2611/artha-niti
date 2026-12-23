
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

import { finalize, forkJoin, map, of, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  GSTTransactionCreateDto,
  GSTTransactionItemCreateDto,
  GSTTransactionResponseDto,
  GSTTransactionItemCalculation,
  GSTTransactionTotals,
  GSTTransactionType
} from '../../../../core/models/gst-transaction.model';
import { GSTTransactionService } from "../../../../core/services/gst-transaction.service";

import { ClientService } from '../../../../core/services/client.service';
import { ClientGSTRegistrationService } from '../../../../core/services/client-gst-registration.service';
import { ClientGSTLocationService } from '../../../../core/services/clientgst-location.service';
import { StateService } from '../../../../core/services/state.service';
import { TaxGroupService } from '../../../../core/services/tax-group.service';
import { TaxGroupDetailService } from '../../../../core/services/tax-group-detail.service';
import { TaxRateService } from '../../../../core/services/tax-rate.service';
import { Client } from '../../../../core/models/client.model';
import { ClientGSTRegistration } from '../../../../core/models/client-gst-registration.model';
import { ClientGSTLocation } from '../../../../core/models/clientgst-location.model';
import { StateResponseDto } from '../../../../core/models/state.model';
import { TaxGroupResponseDto } from '../../../../core/models/tax-group.model';
import { TaxGroupDetailResponseDto } from '../../../../core/models/tax-group-detail.model';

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

  private readonly clientService = inject(ClientService);
  private readonly registrationService = inject(ClientGSTRegistrationService);
  private readonly locationService = inject(ClientGSTLocationService);
  private readonly stateService = inject(StateService);
  private readonly taxGroupService = inject(TaxGroupService);
  private readonly taxGroupDetailService = inject(TaxGroupDetailService);
  private readonly taxRateService = inject(TaxRateService);

  readonly clients = signal<Client[]>([]);
  readonly transactions = signal<GSTTransactionResponseDto[]>([]);
  readonly registrations = signal<ClientGSTRegistration[]>([]);
  readonly locations = signal<ClientGSTLocation[]>([]);
  readonly states = signal<StateResponseDto[]>([]);
  readonly taxGroups = signal<TaxGroupResponseDto[]>([]);
  readonly filteredRegistrations = signal<ClientGSTRegistration[]>([]);
  readonly filteredLocations = signal<ClientGSTLocation[]>([]);
  readonly availableTaxGroups = signal<TaxGroupResponseDto[]>([]);
  readonly mastersLoading = signal(false);
  readonly mastersReady = signal(false);
  readonly masterError = signal('');
  private groupDetails = new Map<number, TaxGroupDetailResponseDto[]>();
  private rates = new Map<number, { rate: number; taxComponent: string; effectiveFrom: string; effectiveTo: string | null; isActive: boolean; isDeleted: boolean }>();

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

  get eligibleOriginalTransactions(): GSTTransactionResponseDto[] {
    const requiredType = this.form.controls.transactionType.value === 'CreditNote'
      ? 'Sales'
      : this.form.controls.transactionType.value === 'DebitNote'
        ? 'Purchase'
        : null;

    if (!requiredType) return [];

    return this.transactions().filter(transaction =>
      transaction.transactionType === requiredType &&
      (transaction.transactionStatus === 'Completed' || transaction.transactionStatus === 'Filed') &&
      transaction.isActive &&
      !transaction.isDeleted &&
      transaction.gstTransactionId !== this.transactionId()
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
        this.refreshMasterSelection();
        this.calculateTotals();
      });

    this.loadMasters();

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

  private loadMasters(): void {
    this.mastersLoading.set(true);
    this.mastersReady.set(false);
    this.masterError.set('');
    forkJoin({
      clients: this.clientService.getAll(),
      transactions: this.service.getAll(),
      registrations: this.registrationService.getAll(),
      locations: this.locationService.getAll(),
      states: this.stateService.getActive(),
      groups: this.taxGroupService.getAll(),
      rates: this.taxRateService.getAll()
    }).pipe(
      switchMap(result => {
        if (!result.clients.success || !result.transactions.success || !result.registrations.success || !result.locations.success) {
          throw new Error('Unable to load GST master records.');
        }
        const groups = result.groups.filter(g => g.isActive && !g.isDeleted);
        const requests = groups.map(g => this.taxGroupDetailService.getAll(g.taxGroupId).pipe(
          map(details => ({ id: g.taxGroupId, details }))
        ));
        return (requests.length ? forkJoin(requests) : of([])).pipe(
          map(details => ({ result, groups, details }))
        );
      }),
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.mastersLoading.set(false))
    ).subscribe({
      next: ({ result, groups, details }) => {
        this.clients.set(result.clients.data ?? []);
        this.transactions.set(result.transactions.data ?? []);
        this.registrations.set((result.registrations.data ?? []).filter(r => r.isActive && !r.isDeleted && r.status === 'Active'));
        this.locations.set((result.locations.data ?? []).filter(l => l.isActive && !l.isDeleted));
        this.states.set(result.states);
        this.taxGroups.set(groups);
        this.groupDetails = new Map(details.map(d => [d.id, d.details] as const));
        this.rates = new Map(result.rates.map(r => [r.taxRateId, r] as const));
        this.mastersReady.set(true);
        this.refreshMasterSelection();
        this.calculateTotals();
      },
      error: error => {
        this.masterError.set(error?.error?.message || error?.message || 'Unable to load GST master data.');
        this.errorMessage.set(this.masterError());
      }
    });
  }

  private effective(from: string | null, to: string | null, date: string): boolean {
    return !!date && (!from || from.slice(0, 10) <= date) && (!to || to.slice(0, 10) >= date);
  }

  private refreshMasterSelection(): void {
    if (!this.mastersReady() || this.form.disabled) return;
    const c = this.form.controls;
    const registrations = this.registrations().filter(r => r.clientId === c.clientId.value);
    this.filteredRegistrations.set(registrations);
    const registration = registrations.find(r => r.gstRegistrationId === c.gstRegistrationId.value);
    const locations = this.locations().filter(l => l.clientId === c.clientId.value && l.gstRegistrationId === registration?.gstRegistrationId);
    this.filteredLocations.set(locations);
    const date = c.transactionDate.value ?? '';
    this.availableTaxGroups.set(this.taxGroups().filter(g => this.effective(g.effectiveFrom, g.effectiveTo, date)));
    if (this.isCreditOrDebitNote) {
      const original = this.getSelectedOriginalTransaction();
      const originalRegistration = original
        ? this.registrations().find(r => r.gstRegistrationId === original.gstRegistrationId)
        : undefined;
      const supplierState = original?.transactionType === 'Purchase'
        ? this.stateFromGstin(original.partyGSTIN)
        : originalRegistration?.stateId;
      const originalPlace = c.placeOfSupplyStateId.value;
      const originalTaxMode = original
        ? original.igstAmount > 0
          ? 'InterState'
          : original.cgstAmount > 0 || original.sgstAmount > 0
            ? 'IntraState'
            : null
        : null;

      this.supplyMode.set(originalTaxMode ?? (originalPlace && supplierState
        ? supplierState === originalPlace ? 'IntraState' : 'InterState'
        : null));
      return;
    }

    const place = c.placeOfSupplyStateId.value;
    let supplierState: number | undefined;
    if (c.transactionType.value === 'Sales') {
      supplierState = registration?.stateId;
    } else if (c.transactionType.value === 'Purchase') {
      const gstin = c.partyGSTIN.value?.trim().toUpperCase() ?? '';
      if (/^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/.test(gstin))
        {
          supplierState = this.states().find(state => {
            const code = String(state.code ?? '').trim();
            const gstCode = code.match(/\b\d{2}$/)?.[0];

            return gstCode === gstin.slice(0, 2);
        })?.stateId;      }
    }
    this.supplyMode.set(supplierState && place ? (supplierState === place ? 'IntraState' : 'InterState') : null);
    for (const item of this.items.controls) {
      const id = item.controls.taxGroupId.value;
      if (!id) continue;
      const rates = this.resolveGroupRates(id);
      if (rates) {
        item.patchValue({
          gstRate: rates.gstRate ?? 0,
          cessRate: rates.cessRate
        }, { emitEvent: false });
      }
    }
  }

  private getSelectedOriginalTransaction(): GSTTransactionResponseDto | undefined {
    const originalId = this.form.controls.originalTransactionId.value;
    return originalId
      ? this.eligibleOriginalTransactions.find(transaction => transaction.gstTransactionId === originalId)
      : undefined;
  }

  private stateFromGstin(gstin?: string | null): number | undefined {
    const normalized = gstin?.trim().toUpperCase() ?? '';
    if (!/^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/.test(normalized)) return undefined;

    return this.states().find(state =>
      String(state.code ?? '').trim().match(/\d{2}$/)?.[0] === normalized.slice(0, 2)
    )?.stateId;
  }

  onTransactionTypeChange(): void {
    const isNote = this.isCreditOrDebitNote;
    const originalControl = this.form.controls.originalTransactionId;
    const reasonControl = this.form.controls.reason;

    if (isNote) {
      originalControl.setValidators([Validators.required, Validators.min(1)]);
      reasonControl.setValidators([Validators.required, Validators.maxLength(500)]);
    } else {
      originalControl.setValidators(Validators.min(1));
      reasonControl.setValidators(Validators.maxLength(500));
    }
    originalControl.updateValueAndValidity({ emitEvent: false });
    reasonControl.updateValueAndValidity({ emitEvent: false });
    originalControl.setValue(null);
    this.refreshMasterSelection();
    this.calculateTotals();
  }

  onOriginalTransactionChange(): void {
    const original = this.getSelectedOriginalTransaction();
    if (!original) {
      this.refreshMasterSelection();
      this.calculateTotals();
      return;
    }

    this.form.patchValue({
      clientId: original.clientId,
      gstRegistrationId: original.gstRegistrationId,
      gstLocationId: original.gstLocationId ?? null,
      partyName: original.partyName,
      partyGSTIN: original.partyGSTIN ?? '',
      partyEmail: original.partyEmail ?? '',
      partyMobile: original.partyMobile ?? '',
      billingAddress: original.billingAddress ?? '',
      shippingAddress: original.shippingAddress ?? '',
      placeOfSupplyStateId: original.placeOfSupplyStateId ?? null,
      supplyType: original.supplyType ?? 'B2B',
      reverseCharge: original.reverseCharge
    }, { emitEvent: false });

    this.items.clear({ emitEvent: false });
    for (const item of original.items.filter(sourceItem => sourceItem.isActive && !sourceItem.isDeleted)) {
      this.items.push(this.createItemForm({
        taxGroupId: item.taxGroupId,
        itemDescription: item.itemDescription,
        hsN_SAC: item.hsN_SAC,
        quantity: item.quantity,
        unit: item.unit,
        rate: item.rate,
        discountAmount: item.discountAmount,
        gstRate: item.gstRate,
        cessRate: item.cessRate
      }), { emitEvent: false });
    }

    this.refreshMasterSelection();
    this.calculateTotals();
  }

  private resolveGroupRates(id: number): { gstRate: number | null; cessRate: number } | null {
    if (!this.availableTaxGroups().some(g => g.taxGroupId === id)) return null;
    const date = this.form.controls.transactionDate.value ?? '';
    const details = (this.groupDetails.get(id) ?? []).filter(d => d.isActive);
    if (!details.length) return null;
    const components = new Map<string, number>();
    for (const detail of details) {
      const rate = this.rates.get(detail.taxRateId);
      if (!rate || !rate.isActive || rate.isDeleted || !this.effective(rate.effectiveFrom, rate.effectiveTo, date)) return null;
      const component = (detail.taxComponent?.trim() || rate.taxComponent).trim().toUpperCase();
      if (!['IGST', 'CGST', 'SGST', 'CESS'].includes(component) || components.has(component)) return null;
      components.set(component, detail.rate);
    }
    const igst = components.get('IGST');
    const cgst = components.get('CGST');
    const sgst = components.get('SGST');
    const cessRate = components.get('CESS') ?? 0;
    if (this.supplyMode() === 'InterState' && igst !== undefined && cgst === undefined && sgst === undefined) {
      return { gstRate: igst, cessRate };
    }
    if (this.supplyMode() === 'IntraState' && igst === undefined && cgst !== undefined && cgst === sgst) {
      return { gstRate: cgst * 2, cessRate };
    }
    return { gstRate: null, cessRate };
  }

  onClientChange(): void {
    this.form.patchValue({ gstRegistrationId: null, gstLocationId: null });
  }

  onRegistrationChange(): void {
    this.form.controls.gstLocationId.setValue(null);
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
            this.form.disable({ emitEvent: false });

            return;
          }

          this.bindTransaction(response.data);
        },

        error: error => {

          this.errorMessage.set(
            error?.error?.message ||
            'Unable to load transaction.'
          );
          this.form.disable({ emitEvent: false });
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
    this.updateNoteValidators();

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

    this.refreshMasterSelection();
    this.calculateTotals();
  }

  private updateNoteValidators(): void {
    const isNote = this.isCreditOrDebitNote;
    const originalControl = this.form.controls.originalTransactionId;
    const reasonControl = this.form.controls.reason;
    originalControl.setValidators(isNote ? [Validators.required, Validators.min(1)] : Validators.min(1));
    reasonControl.setValidators(isNote ? [Validators.required, Validators.maxLength(500)] : Validators.maxLength(500));
    originalControl.updateValueAndValidity({ emitEvent: false });
    reasonControl.updateValueAndValidity({ emitEvent: false });
  }

  // ==========================================
  // SUPPLY MODE - PREVIEW ONLY
  // ==========================================

  changeSupplyMode(value: string): void {

    // Supply mode is derived from master data, not a manual selection.
    void value;
    this.refreshMasterSelection();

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

    if (this.form.disabled) return false;
    if (!this.mastersReady()) {
      this.errorMessage.set(this.masterError() || 'GST master data is not ready.');
      return false;
    }
    this.refreshMasterSelection();
    this.calculateTotals();
    const selection = this.form.getRawValue();
    if (!this.clients().some(c => c.id === selection.clientId) ||
        !this.filteredRegistrations().some(r => r.gstRegistrationId === selection.gstRegistrationId) ||
        (selection.gstLocationId && !this.filteredLocations().some(l => l.gstLocationId === selection.gstLocationId)) ||
        !this.states().some(s => s.stateId === selection.placeOfSupplyStateId)) {
      this.errorMessage.set('Select valid client, registration, location and state records.');
      return false;
    }
    if (status === 'Completed' && (selection.reverseCharge || selection.supplyType === 'Export' || selection.supplyType === 'SEZ')) {
      this.errorMessage.set('This transaction requires special GST validation before completion.');
      return false;
    }
    if (!this.isCreditOrDebitNote) {
      for (const item of this.items.getRawValue()) {
        const rates = item.taxGroupId ? this.resolveGroupRates(item.taxGroupId) : null;
        if (item.taxGroupId && (!rates || rates.gstRate === null)) {
          this.errorMessage.set('Select an effective tax group matching the supply mode.');
          return false;
        }
      }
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
        !value.reason?.trim() ||
        !this.getSelectedOriginalTransaction()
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
