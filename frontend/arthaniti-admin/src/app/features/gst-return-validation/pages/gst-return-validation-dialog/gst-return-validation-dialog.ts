
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges
} from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  GSTReturnValidationCreateDto,
  GSTReturnValidationResponseDto,
  GSTReturnValidationUpdateDto
} from '../../../../core/models/gst-return-validation.model';

@Component({
  selector: 'app-gst-return-validation-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './gst-return-validation-dialog.component.html',
  styleUrl: './gst-return-validation-dialog.component.css'
})
export class GstReturnValidationDialogComponent implements OnChanges {

  @Input() visible = false;
  @Input() record: GSTReturnValidationResponseDto | null = null;

  @Output() close = new EventEmitter<void>();

  @Output() save = new EventEmitter<{
    id?: number;
    dto: GSTReturnValidationCreateDto | GSTReturnValidationUpdateDto;
  }>();

  private readonly fb = new FormBuilder();

  submitted = false;

  form = this.fb.group({
    gstReturnId: [1, [Validators.required, Validators.min(1)]],
    errorCode: [''],
    errorMessage: ['', [Validators.required, Validators.maxLength(1000)]],
    severity: ['Medium', Validators.required],
    sourceReference: [''],
    isResolved: [false],
    isActive: [true]
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['visible'] || changes['record']) {
      if (this.visible) {
        this.loadForm();
      }
    }
  }

  get isEditMode(): boolean {
    return !!this.record;
  }

  loadForm(): void {
    this.submitted = false;

    if (this.record) {
      this.form.patchValue({
        gstReturnId: this.record.gstReturnId,
        errorCode: this.record.errorCode ?? '',
        errorMessage: this.record.errorMessage,
        severity: this.record.severity,
        sourceReference: this.record.sourceReference ?? '',
        isResolved: this.record.isResolved,
        isActive: this.record.isActive
      });
    } else {
      this.form.reset({
        gstReturnId: 1,
        errorCode: '',
        errorMessage: '',
        severity: 'Medium',
        sourceReference: '',
        isResolved: false,
        isActive: true
      });
    }
  }

  onSubmit(): void {
    this.submitted = true;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    const dto: GSTReturnValidationCreateDto = {
      gstReturnId: Number(value.gstReturnId),
      errorCode: value.errorCode?.trim() || null,
      errorMessage: value.errorMessage!.trim(),
      severity: value.severity!,
      sourceReference: value.sourceReference?.trim() || null,
      isResolved: !!value.isResolved,
      resolvedBy: null,
      resolvedAt: null,
      isActive: !!value.isActive
    };

    this.save.emit({
      id: this.record?.gstReturnValidationId,
      dto
    });
  }

  closeDialog(): void {
    this.close.emit();
  }
}
