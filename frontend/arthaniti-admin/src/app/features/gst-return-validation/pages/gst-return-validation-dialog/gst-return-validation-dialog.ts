
import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnInit,
  OnChanges,
  SimpleChanges,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

import { GSTReturnValidationService } from
  '../../../../core/services/gst-return-validation.service';

import { GSTReturnService } from
  '../../../../core/services/gst-return.service';

import { StaffService } from
  '../../../../core/services/staff.service';

import {
  GSTReturnValidationCreateDto,
  GSTReturnValidationUpdateDto,
  GSTReturnValidationResponseDto
} from '../../../../core/models/gst-return-validation.model';

import { GSTReturn } from
  '../../../../core/models/gst-return.model';

@Component({
  selector: 'app-gst-return-validation-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './gst-return-validation-dialog.html',
  styleUrl: './gst-return-validation-dialog.css'
})
export class GSTReturnValidationDialogComponent implements OnInit, OnChanges {

  private readonly fb = inject(FormBuilder);

  private readonly validationService = inject(GSTReturnValidationService);
  private readonly gstReturnService = inject(GSTReturnService);
  private readonly staffService = inject(StaffService);

  @Input() visible = false;
  @Input() isEditMode = false;

  @Input() validationData: GSTReturnValidationResponseDto | null = null;

  @Output() close = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  gstReturns: GSTReturn[] = [];
  staffList: any[] = [];

  submitted = false;
  loading = false;
  apiError = '';

  form: FormGroup = this.fb.group({
    gstReturnId: ['', Validators.required],

    errorCode: [null],

    errorMessage: [
      '',
      [
        Validators.required,
        Validators.maxLength(1000)
      ]
    ],

    severity: ['', Validators.required],

    sourceReference: [null],

    isResolved: [false],

    resolvedBy: [''],

    resolvedAt: [null],

    isActive: [true]
  });

  ngOnInit(): void {
    this.loadGSTReturns();
    this.loadStaff();
  }

  ngOnChanges(changes: SimpleChanges): void {

    if (changes['validationData'] || changes['isEditMode']) {

      if (this.isEditMode && this.validationData) {
        this.patchFormData();
      } else if (!this.isEditMode) {
        this.resetForm();
      }
    }
  }

  // Load GST Return Dropdown
  loadGSTReturns(): void {

    this.gstReturnService.getAll().subscribe({

      next: (response: any) => {

        this.gstReturns = this.extractArray<GSTReturn>(response);

      },

      error: (error) => {
        console.error('GST Return loading error:', error);
        this.apiError = 'Unable to load GST Returns.';
      }

    });
  }

  // Load Staff Dropdown
 loadStaff(): void {
  this.staffService.getAll().subscribe({
    next: (response) => {
      console.log('STAFF API RESPONSE:', response);

      this.staffList = (response ?? [])
        .filter(staff => staff.isActive && !staff.isDeleted)
        .map(staff => ({
          staffId: String(staff.staffId),
          staffName: `${staff.firstName} ${staff.lastName}`.trim()
        }));

      console.log('FINAL STAFF LIST:', this.staffList);
    },
    error: (error) => {
      console.error('STAFF API ERROR:', error);
      this.apiError = 'Unable to load staff list.';
    }
  });
}

  // Extract array from API response
  private extractArray<T>(response: any): T[] {

    if (Array.isArray(response)) {
      return response;
    }

    const data =
      response?.data ??
      response?.result ??
      response?.items ??
      response?.results ??
      response?.records;

    if (Array.isArray(data)) {
      return data;
    }

    if (Array.isArray(data?.items)) {
      return data.items;
    }

    return [];
  }

  // Patch data for Edit
  patchFormData(): void {

    if (!this.validationData) {
      return;
    }

    this.form.patchValue({

      gstReturnId: this.validationData.gstReturnId,

      errorCode: this.validationData.errorCode,

      errorMessage: this.validationData.errorMessage,

      severity: this.validationData.severity,

      sourceReference: this.validationData.sourceReference,

      isResolved: this.validationData.isResolved,

      resolvedBy: this.validationData.resolvedBy ?? '',

      resolvedAt: this.validationData.resolvedAt,

      isActive: this.validationData.isActive

    });
  }

  // Submit Form
  onSubmit(): void {

    this.submitted = true;
    this.apiError = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.loading) {
      return;
    }

    this.loading = true;

    const formValue = this.form.getRawValue();

    const isResolved = formValue.isResolved;

    const resolvedBy = isResolved
      ? (formValue.resolvedBy || null)
      : null;

    const resolvedAt = isResolved
      ? (formValue.resolvedAt || new Date().toISOString())
      : null;

    const payload = {

      gstReturnId: Number(formValue.gstReturnId),

      errorCode: formValue.errorCode || null,

      errorMessage: formValue.errorMessage.trim(),

      severity: formValue.severity,

      sourceReference: formValue.sourceReference || null,

      isResolved,

      resolvedBy,

      resolvedAt,

      isActive: formValue.isActive

    };

    if (this.isEditMode && this.validationData) {

      this.updateValidation(
        this.validationData.gstReturnValidationId,
        payload
      );

    } else {

      this.createValidation(payload);

    }
  }

  // Create Validation
  private createValidation(
    payload: GSTReturnValidationCreateDto
  ): void {

    this.validationService.create(payload).subscribe({

      next: () => {

        this.loading = false;

        this.saved.emit();

        this.resetForm();

      },

      error: (error) => {

        this.loading = false;

        console.error('Create validation error:', error);

        this.apiError =
          error?.error?.message ??
          error?.error?.title ??
          'Failed to create GST Return Validation.';

      }

    });
  }

  // Update Validation
  private updateValidation(
    id: number,
    payload: GSTReturnValidationUpdateDto
  ): void {

    this.validationService.update(id, payload).subscribe({

      next: () => {

        this.loading = false;

        this.saved.emit();

      },

      error: (error) => {

        this.loading = false;

        console.error('Update validation error:', error);

        this.apiError =
          error?.error?.message ??
          error?.error?.title ??
          'Failed to update GST Return Validation.';

      }

    });
  }

  // Reset Form
  resetForm(): void {

    this.submitted = false;
    this.apiError = '';

    this.form.reset({

      gstReturnId: '',

      errorCode: null,

      errorMessage: '',

      severity: '',

      sourceReference: null,

      isResolved: false,

      resolvedBy: '',

      resolvedAt: null,

      isActive: true

    });

  }

  // Close Dialog
  closeDialog(): void {

    this.resetForm();

    this.close.emit();

  }

}
