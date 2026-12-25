import { CommonModule } from '@angular/common';
import {
  Component,
  DestroyRef,
  EventEmitter,
  Input,
  OnInit,
  Output,
  inject,
  signal
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { finalize } from 'rxjs';
import { GSTReturnCreate,GSTReturnUpdate,GSTReturn } from '../../../../core/models/gst-return.model';
import { GSTReturnService } from '../../../../core/services/gst-return.service';
import { Client } from '../../../../core/models/client.model';
import { ClientGSTRegistration } from '../../../../core/models/client-gst-registration.model';
import { ClientService } from '../../../../core/services/client.service';
import { ClientGSTRegistrationService } from '../../../../core/services/client-gst-registration.service';
import { FinancialYearOption, FinancialYearService } from '../../../../core/services/financial-year.service';

@Component({
  selector: 'app-gst-return-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './gst-return-dialog.html',
  styleUrl: './gst-return-dialog.css'
})
export class GSTReturnDialogComponent implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly service = inject(GSTReturnService);
  private readonly clientService = inject(ClientService);
  private readonly registrationService = inject(ClientGSTRegistrationService);
  private readonly financialYearService = inject(FinancialYearService);
  private readonly destroyRef = inject(DestroyRef);

  
  @Input() returnId: number | null = null;

  @Output() closed = new EventEmitter<void>();

  @Output() saved = new EventEmitter<void>();

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal('');
  readonly clients = signal<Client[]>([]);
  readonly registrations = signal<ClientGSTRegistration[]>([]);
  readonly financialYears = signal<FinancialYearOption[]>([]);
  readonly clientsLoading = signal(false);
  readonly registrationsLoading = signal(false);
  readonly financialYearsLoading = signal(false);
  readonly clientsError = signal('');
  readonly registrationsError = signal('');
  readonly financialYearsError = signal('');
  private registrationRequestId = 0;

  get isEditMode(): boolean {
    return this.returnId !== null && this.returnId > 0;
  }

  readonly form = this.fb.group({
    clientId: [
      null as number | null,
      [Validators.required, Validators.min(1)]
    ],
    gstRegistrationId: [
      null as number | null,
      [Validators.required, Validators.min(1)]
    ],
    financialYearId: [
      null as number | null,
      [Validators.min(1)]
    ],
    returnType: [
      'GSTR-1',
      [Validators.required, Validators.maxLength(20)]
    ],
    returnPeriod: [
      '',
      [Validators.required, Validators.maxLength(20)]
    ],
    dueDate: [
      ''
    ],
    totalInvoices: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    taxableValue: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    igstAmount: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    cgstAmount: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    sgstAmount: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    cessAmount: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    netTaxLiability: [
      0,
      [Validators.required, Validators.min(0)]
    ]
  });

  ngOnInit(): void {
    this.form.controls.igstAmount.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.updateNetTaxLiability());
    this.form.controls.cgstAmount.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.updateNetTaxLiability());
    this.form.controls.sgstAmount.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.updateNetTaxLiability());
    this.form.controls.cessAmount.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.updateNetTaxLiability());

    this.updateNetTaxLiability();

    this.form.controls.clientId.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(clientId => this.onClientChanged(clientId));

    this.loadClients();
    this.loadFinancialYears();

    if (this.isEditMode) {
      this.loadReturn();
    }
  }

  private updateNetTaxLiability(): void {
    const values = this.form.getRawValue();
    const netTaxLiability =
      Number(values.igstAmount || 0) +
      Number(values.cgstAmount || 0) +
      Number(values.sgstAmount || 0) +
      Number(values.cessAmount || 0);

    this.form.controls.netTaxLiability.setValue(
      netTaxLiability,
      { emitEvent: false }
    );
  }

  private loadClients(): void {
    this.clientsLoading.set(true);
    this.clientsError.set('');

    this.clientService.getAll()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.clientsLoading.set(false))
      )
      .subscribe({
        next: response => {
          if (!response?.success) {
            this.clientsError.set(
              response?.message || 'Unable to load clients.'
            );
            return;
          }

          this.clients.set(Array.isArray(response.data) ? response.data : []);
        },
        error: error => {
          console.error('Load GST Return Clients Error:', error);
          this.clientsError.set(
            error?.error?.message ||
            error?.message ||
            'Unable to load clients.'
          );
        }
      });
  }

  private loadFinancialYears(): void {
    this.financialYearsLoading.set(true);
    this.financialYearsError.set('');

    this.financialYearService.getAll()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.financialYearsLoading.set(false))
      )
      .subscribe({
        next: response => {
          if (!response?.success) {
            this.financialYearsError.set(
              response?.message || 'Unable to load financial years.'
            );
            return;
          }

          this.financialYears.set(
            Array.isArray(response.data)
              ? response.data.filter(year => year.isActive && !year.isDeleted)
              : []
          );
        },
        error: error => {
          console.error('Load GST Return Financial Years Error:', error);
          this.financialYearsError.set(
            error?.error?.message ||
            error?.message ||
            'Unable to load financial years.'
          );
        }
      });
  }

  private onClientChanged(clientId: number | null): void {
    this.form.controls.gstRegistrationId.reset(null, { emitEvent: false });
    this.registrations.set([]);
    this.registrationsError.set('');
    this.registrationRequestId++;
    this.registrationsLoading.set(false);

    if (clientId) {
      this.loadRegistrations(clientId);
    }
  }

  private loadRegistrations(clientId: number): void {
    const requestId = ++this.registrationRequestId;
    this.registrationsLoading.set(true);
    this.registrationsError.set('');

    this.registrationService.getByClientId(clientId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          if (requestId === this.registrationRequestId) {
            this.registrationsLoading.set(false);
          }
        })
      )
      .subscribe({
        next: response => {
          if (requestId !== this.registrationRequestId) {
            return;
          }

          if (!response?.success) {
            this.registrationsError.set(
              response?.message || 'Unable to load GST registrations.'
            );
            return;
          }

          this.registrations.set(
            Array.isArray(response.data)
              ? response.data.filter(registration =>
                  registration.isActive && !registration.isDeleted
                )
              : []
          );
        },
        error: error => {
          if (requestId !== this.registrationRequestId) {
            return;
          }

          console.error('Load GST Return Registrations Error:', error);
          this.registrationsError.set(
            error?.error?.message ||
            error?.message ||
            'Unable to load GST registrations.'
          );
        }
      });
  }

  // ==========================================
  // LOAD GST RETURN FOR EDIT
  // ==========================================

  private loadReturn(): void {
    if (!this.returnId) {
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.service.getById(this.returnId)
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: response => {
          if (!response?.success || !response.data) {
            this.errorMessage.set(
              response?.message || 'GST Return details not found.'
            );
            return;
          }

          this.patchForm(response.data);
        },
        error: error => {
          console.error('Load GST Return Error:', error);

          this.errorMessage.set(
            error?.error?.message ||
            error?.message ||
            'Unable to load GST Return details.'
          );
        }
      });
  }

  private patchForm(item: GSTReturn): void {
    this.form.patchValue({
      clientId: item.clientId,
      gstRegistrationId: item.gstRegistrationId,
      financialYearId: item.financialYearId,
      returnType: item.returnType,
      returnPeriod: item.returnPeriod,
      dueDate: item.dueDate
        ? item.dueDate.substring(0, 10)
        : '',
      totalInvoices: item.totalInvoices,
      taxableValue: item.taxableValue,
      igstAmount: item.igstAmount,
      cgstAmount: item.cgstAmount,
      sgstAmount: item.sgstAmount,
      cessAmount: item.cessAmount,
      netTaxLiability: item.netTaxLiability
    }, { emitEvent: false });

    this.updateNetTaxLiability();
    this.loadRegistrations(item.clientId);
  }

  // ==========================================
  // SAVE GST RETURN
  // ==========================================

  save(): void {
    this.errorMessage.set('');
    this.updateNetTaxLiability();

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage.set(
        'Please enter all required fields with valid values.'
      );
      return;
    }

    const value = this.form.getRawValue();

    const payload: GSTReturnCreate = {
      clientId: Number(value.clientId),
      gstRegistrationId: Number(value.gstRegistrationId),
      financialYearId: value.financialYearId
        ? Number(value.financialYearId)
        : null,
      returnType: value.returnType!.trim(),
      returnPeriod: value.returnPeriod!.trim(),
      dueDate: value.dueDate || null,
      totalInvoices: Number(value.totalInvoices),
      taxableValue: Number(value.taxableValue),
      igstAmount: Number(value.igstAmount),
      cgstAmount: Number(value.cgstAmount),
      sgstAmount: Number(value.sgstAmount),
      cessAmount: Number(value.cessAmount),
      netTaxLiability: Number(value.netTaxLiability),
      returnStatus: 'Draft'
    };

    this.saving.set(true);

    if (this.isEditMode && this.returnId) {
      this.updateReturn(this.returnId, payload);
    } else {
      this.createReturn(payload);
    }
  }

  private createReturn(payload: GSTReturnCreate): void {
    this.service.create(payload)
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({
        next: response => {
          if (!response?.success) {
            this.errorMessage.set(
              response?.message || 'Unable to create GST Return.'
            );
            return;
          }

          this.saved.emit();
          this.close();
        },
        error: error => {
          console.error('Create GST Return Error:', error);

          this.errorMessage.set(
            error?.error?.message ||
            error?.message ||
            'Unable to create GST Return.'
          );
        }
      });
  }

  private updateReturn(
    id: number,
    payload: GSTReturnCreate
  ): void {
    const updatePayload: GSTReturnUpdate = payload;

    this.service.update(id, updatePayload)
      .pipe(
        finalize(() => this.saving.set(false))
      )
      .subscribe({
        next: response => {
          if (!response?.success) {
            this.errorMessage.set(
              response?.message || 'Unable to update GST Return.'
            );
            return;
          }

          this.saved.emit();
          this.close();
        },
        error: error => {
          console.error('Update GST Return Error:', error);

          this.errorMessage.set(
            error?.error?.message ||
            error?.message ||
            'Unable to update GST Return.'
          );
        }
      });
  }

  // ==========================================
  // CLOSE DIALOG
  // ==========================================

  close(): void {
    if (this.saving()) {
      return;
    }

    this.closed.emit();
  }

  // ==========================================
  // VALIDATION HELPERS
  // ==========================================

  hasError(controlName: string): boolean {
    const control = this.form.get(controlName);

    return !!control &&
      control.invalid &&
      (control.touched || control.dirty);
  }
}