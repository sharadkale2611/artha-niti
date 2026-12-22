import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges
} from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';


import{TaxRateCreateDto, TaxRateResponseDto, TaxRateUpdateDto} from '../../../../core/models/tax-rate.model';

export type TaxRateDialogMode = 'create' | 'edit' | 'view';

export type TaxRateSaveData =
  TaxRateCreateDto | TaxRateUpdateDto;

@Component({
  selector: 'app-tax-rate-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tax-rate-dialog.html',
  styleUrl: './tax-rate-dialog.css'
})
export class TaxRateDialogComponent implements OnChanges {

  @Input() mode: TaxRateDialogMode = 'create';

  @Input() taxRate: TaxRateResponseDto | null = null;

  @Input() isSaving = false;

  @Input() saveErrorMessage = '';

  @Output() save = new EventEmitter<TaxRateSaveData>();

  @Output() close = new EventEmitter<void>();

  formData: TaxRateUpdateDto = this.emptyForm();

  readonly taxComponents = [
    'CGST',
    'SGST',
    'IGST',
    'UTGST',
    'CESS'
  ];

  readonly taxTypes = [
    'Intra-State',
    'Inter-State',
    'Central',
    'State',
    'Other'
  ];

  get isReadOnly(): boolean {
    return this.mode === 'view';
  }

  get dialogTitle(): string {
    if (this.mode === 'edit') {
      return 'Edit Tax Rate';
    }

    if (this.mode === 'view') {
      return 'Tax Rate Details';
    }

    return 'Add New Tax Rate';
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['mode'] || changes['taxRate']) {
      this.loadForm();
    }
  }

  private emptyForm(): TaxRateUpdateDto {
    return {
      taxName: '',
      taxComponent: 'CGST',
      taxType: 'Intra-State',
      rate: 0,
      effectiveFrom: new Date().toISOString().substring(0, 10),
      effectiveTo: null,
      description: null,
      isSystemDefault: false,
      isActive: true
    };
  }

  private loadForm(): void {

    this.formData = this.emptyForm();

    if (!this.taxRate) {
      return;
    }

    this.formData = {
      taxName: this.taxRate.taxName ?? '',
      taxComponent: this.taxRate.taxComponent ?? 'CGST',
      taxType: this.taxRate.taxType ?? null,
      rate: this.taxRate.rate ?? 0,
      effectiveFrom: this.toDateInput(
        this.taxRate.effectiveFrom
      ),
      effectiveTo: this.toDateInput(
        this.taxRate.effectiveTo
      ),
      description: this.taxRate.description ?? null,
      isSystemDefault: this.taxRate.isSystemDefault,
      isActive: this.taxRate.isActive
    };
  }

  saveTaxRate(form: NgForm): void {

    if (this.isSaving || this.isReadOnly) {
      return;
    }

    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    if (this.formData.rate < 0) {
      return;
    }

    if (
      this.formData.effectiveTo &&
      this.formData.effectiveTo < this.formData.effectiveFrom
    ) {
      return;
    }

    const data: TaxRateUpdateDto = {
      ...this.formData,
      taxName: this.formData.taxName.trim(),
      taxComponent: this.formData.taxComponent,
      taxType: this.formData.taxType?.trim() || null,
      description: this.formData.description?.trim() || null,
      effectiveTo: this.formData.effectiveTo || null,
      rate: Number(this.formData.rate)
    };

    this.save.emit(data);
  }

  closeDialog(): void {
    if (!this.isSaving) {
      this.close.emit();
    }
  }

  onOverlayClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closeDialog();
    }
  }

  private toDateInput(
    value: string | null | undefined
  ): string {
    return value ? value.substring(0, 10) : '';
  }
}