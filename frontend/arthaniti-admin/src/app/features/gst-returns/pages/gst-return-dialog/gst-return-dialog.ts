import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output,
  inject,
  signal
} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { finalize } from 'rxjs';
import { GSTReturnCreate,GSTReturnUpdate,GSTReturn } from '../../../../core/models/gst-return.model';
import { GSTReturnService } from '../../../../core/services/gst-return.service';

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

  
  @Input() returnId: number | null = null;

  @Output() closed = new EventEmitter<void>();

  @Output() saved = new EventEmitter<void>();

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal('');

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
    if (this.isEditMode) {
      this.loadReturn();
    }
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
    });
  }

  // ==========================================
  // SAVE GST RETURN
  // ==========================================

  save(): void {
    this.errorMessage.set('');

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