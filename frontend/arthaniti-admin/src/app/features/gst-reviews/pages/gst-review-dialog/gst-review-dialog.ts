import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, OnInit, Output, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ClientService } from '../../../../core/services/client.service';
import { StaffService } from '../../../../core/services/staff.service';
import { GSTTransactionService } from '../../../../core/services/gst-transaction.service';
import { GSTReview, GSTReviewRequest } from '../../../../core/models/gst-review.model';

@Component({
  selector: 'app-gst-review-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './gst-review-dialog.html',
  styleUrl: './gst-review-dialog.css'
})
export class GSTReviewDialogComponent implements OnChanges, OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly clientService = inject(ClientService);
  private readonly staffService = inject(StaffService);
  private readonly gstTransactionService = inject(GSTTransactionService);

  @Input() mode: 'create' | 'edit' = 'create';
  @Input() review: GSTReview | null = null;
  @Input() isSaving = false;
  @Input() saveErrorMessage = '';
  @Output() save = new EventEmitter<GSTReviewRequest>();
  @Output() close = new EventEmitter<void>();

  clients: Array<{ id: number; name: string }> = [];
  gstReturns: Array<{ gstTransactionId: number; transactionNumber: string; transactionDate: string }> = [];
  staff: Array<{ staffId: number; firstName: string; lastName: string }> = [];

  readonly form = this.fb.group({
    clientId: [null as number | null, [Validators.required]],
    gstReturnId: [null as number | null, [Validators.required]],
    reviewLevel: ['Self', [Validators.required]],
    reviewerId: [null as number | null],
    decision: ['Pending', [Validators.required]],
    comments: ['', [Validators.maxLength(1000)]],
    assignedAt: [this.dateTimeInput(new Date()), [Validators.required]],
    dueDate: [''],
    reviewedAt: [''],
    isActive: [true]
  });

  ngOnInit(): void {
    this.loadOptions();
  }

  ngOnChanges(): void {
    this.loadForm();
  }

  private loadOptions(): void {
    this.clientService.getAll().subscribe(response => {
      this.clients = (response.data ?? []).map(x => ({ id: Number(x.id), name: x.name }));
    });
    this.staffService.getAll().subscribe(data => {
      this.staff = data.filter(x => x.isActive).map(x => ({
        staffId: x.staffId, firstName: x.firstName, lastName: x.lastName
      }));
    });
    this.gstTransactionService.getAll().subscribe(response => {
      this.gstReturns = (response.data ?? []).map(x => ({
        gstTransactionId: x.gstTransactionId,
        transactionNumber: x.transactionNumber,
        transactionDate: x.transactionDate
      }));
    });
  }

  private loadForm(): void {
    if (this.mode === 'edit' && this.review) {
      this.form.reset({
        clientId: this.review.clientId,
        gstReturnId: this.review.gstReturnId,
        reviewLevel: this.review.reviewLevel,
        reviewerId: this.review.reviewerId ?? null,
        decision: this.review.decision,
        comments: this.review.comments ?? '',
        assignedAt: this.dateTimeInput(this.review.assignedAt),
        dueDate: this.dateInput(this.review.dueDate),
        reviewedAt: this.dateTimeInput(this.review.reviewedAt),
        isActive: this.review.isActive
      });
    } else if (this.mode === 'create') {
      this.form.reset({
        clientId: null, gstReturnId: null, reviewLevel: 'Self', reviewerId: null,
        decision: 'Pending', comments: '', assignedAt: this.dateTimeInput(new Date()),
        dueDate: '', reviewedAt: '', isActive: true
      });
    }
  }

  submit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    this.save.emit({
      clientId: Number(value.clientId),
      gstReturnId: Number(value.gstReturnId),
      reviewLevel: value.reviewLevel as GSTReviewRequest['reviewLevel'],
      reviewerId: value.reviewerId ?? null,
      decision: value.decision as GSTReviewRequest['decision'],
      comments: value.comments?.trim() || null,
      assignedAt: value.assignedAt ? new Date(value.assignedAt).toISOString() : null,
      dueDate: value.dueDate ? new Date(`${value.dueDate}T00:00:00`).toISOString() : null,
      reviewedAt: value.reviewedAt ? new Date(value.reviewedAt).toISOString() : null,
      isActive: value.isActive ?? true
    });
  }

  closeDialog(): void {
    if (!this.isSaving) this.close.emit();
  }

  private dateInput(value?: string | null): string {
    return value ? value.substring(0, 10) : '';
  }

  private dateTimeInput(value?: string | Date | null): string {
    if (!value) return '';
    const date = value instanceof Date ? value : new Date(value);
    if (Number.isNaN(date.getTime())) return '';
    const offset = date.getTimezoneOffset();
    return new Date(date.getTime() - offset * 60000).toISOString().substring(0, 16);
  }
}
