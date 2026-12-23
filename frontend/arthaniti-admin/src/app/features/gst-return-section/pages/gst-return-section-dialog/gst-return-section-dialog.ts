
import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnChanges,
  SimpleChanges
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  GSTReturnSectionCreateDto,
  GSTReturnSectionResponseDto
} from '../../../../core/models/gst-return-section.model';

import {
  GSTReturnSectionService
} from '../../../../core/services/gst-return-section.service';

type DialogMode = 'add' | 'edit' | 'view';

@Component({
  selector: 'app-gst-return-section-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gst-return-section-dialog.html',
  styleUrls: ['./gst-return-section-dialog.css']
})
export class GSTReturnSectionDialogComponent implements OnChanges {

  @Input() mode: DialogMode = 'add';

  @Input() section: GSTReturnSectionResponseDto | null = null;

  @Output() closed = new EventEmitter<void>();

  @Output() saved = new EventEmitter<void>();

  isSubmitting = false;
  errorMessage = '';

  formData: GSTReturnSectionCreateDto = this.emptyForm();

  constructor(
    private sectionService: GSTReturnSectionService
  ) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['section'] || changes['mode']) {
      if (this.section && this.mode !== 'add') {
        this.formData = {
          gstReturnId: this.section.gstReturnId,
          sectionCode: this.section.sectionCode,
          sectionName: this.section.sectionName,
          supplyType: this.section.supplyType,
          totalRecords: this.section.totalRecords,
          taxableValue: this.section.taxableValue,
          igstAmount: this.section.igstAmount,
          cgstAmount: this.section.cgstAmount,
          sgstAmount: this.section.sgstAmount,
          cessAmount: this.section.cessAmount,
          otherDetails: this.section.otherDetails,
          isActive: this.section.isActive
        };
      } else {
        this.formData = this.emptyForm();
      }

      this.errorMessage = '';
    }
  }

  private emptyForm(): GSTReturnSectionCreateDto {
    return {
      gstReturnId: 0,
      sectionCode: '',
      sectionName: '',
      supplyType: '',
      totalRecords: 0,
      taxableValue: 0,
      igstAmount: 0,
      cgstAmount: 0,
      sgstAmount: 0,
      cessAmount: 0,
      otherDetails: '',
      isActive: true
    };
  }

  get totalTaxAmount(): number {
    return (
      Number(this.formData.igstAmount || 0) +
      Number(this.formData.cgstAmount || 0) +
      Number(this.formData.sgstAmount || 0) +
      Number(this.formData.cessAmount || 0)
    );
  }

  get isViewMode(): boolean {
    return this.mode === 'view';
  }

  get dialogTitle(): string {
    if (this.mode === 'edit') return 'Edit GST Return Section';
    if (this.mode === 'view') return 'GST Return Section Details';
    return 'Add GST Return Section';
  }

  close(): void {
    this.closed.emit();
  }

  save(): void {
    if (this.isViewMode || this.isSubmitting) {
      return;
    }

    this.errorMessage = '';

    if (!this.formData.gstReturnId || this.formData.gstReturnId <= 0) {
      this.errorMessage = 'Please enter a valid GST Return ID.';
      return;
    }

    if (!this.formData.sectionCode.trim()) {
      this.errorMessage = 'Section Code is required.';
      return;
    }

    if (this.formData.sectionCode.trim().length > 30) {
      this.errorMessage = 'Section Code cannot exceed 30 characters.';
      return;
    }

    if ((this.formData.sectionName || '').length > 150) {
      this.errorMessage = 'Section Name cannot exceed 150 characters.';
      return;
    }

    if (this.formData.totalRecords < 0) {
      this.errorMessage = 'Total Records cannot be negative.';
      return;
    }

    const amounts = [
      this.formData.taxableValue,
      this.formData.igstAmount,
      this.formData.cgstAmount,
      this.formData.sgstAmount,
      this.formData.cessAmount
    ];

    if (amounts.some(value => !Number.isFinite(Number(value)) || Number(value) < 0)) {
      this.errorMessage = 'Tax values must be valid non-negative numbers.';
      return;
    }

    const payload: GSTReturnSectionCreateDto = {
      ...this.formData,
      sectionCode: this.formData.sectionCode.trim(),
      sectionName: this.formData.sectionName?.trim() || null,
      supplyType: this.formData.supplyType?.trim() || null,
      otherDetails: this.formData.otherDetails?.trim() || null
    };

    this.isSubmitting = true;

    const request = this.mode === 'edit' && this.section
      ? this.sectionService.update(
          this.section.gstReturnSectionId,
          payload
        )
      : this.sectionService.create(payload);

    request.subscribe({
      next: (response) => {
        this.isSubmitting = false;

        if (response?.success && response.data) {
          this.saved.emit();
        } else {
          this.errorMessage = response?.message ||
            'Unable to save GST Return Section.';
        }
      },
      error: (error) => {
        this.isSubmitting = false;
        this.errorMessage =
          error?.error?.message ||
          error?.error?.errors ||
          'An error occurred while saving GST Return Section.';

        console.error('GST Return Section save error:', error);
      }
    });
  }

  preventClose(event: MouseEvent): void {
    event.stopPropagation();
  }
}
