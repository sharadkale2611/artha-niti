import { CommonModule } from '@angular/common';
import { Component, DestroyRef, EventEmitter, Input, OnInit, Output, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import { DocumentChecklistService } from '../../../../../core/services/document-checklist.service';
import { DocumentRequestService } from '../../../../../core/services/document-request.service';
import type { DocumentChecklistResponseDto } from '../../../../../core/models/document-checklist.model';
import type {
  DocumentRequestCreateDto,
  DocumentRequestResponseDto,
  DocumentRequestUpdateDto
} from '../../../../../core/models/document-request.model';

@Component({
  selector: 'app-document-requests-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './document-requests-dialog.html',
  styleUrl: './document-requests-dialog.css'
})
export class DocumentRequestsDialog implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(DocumentRequestService);
  private readonly checklistService = inject(DocumentChecklistService);
  private readonly destroyRef = inject(DestroyRef);

  @Input() request: DocumentRequestResponseDto | null = null;
  @Input() checklists: DocumentChecklistResponseDto[] = [];
  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  readonly saving = signal(false);
  readonly loadingChecklists = signal(false);
  readonly error = signal('');

  readonly form = this.fb.group({
    clientId: this.fb.control<number | null>(null, Validators.min(1)),
    checklistId: this.fb.control<number | null>(null, [Validators.required, Validators.min(1)]),
    requestedOn: this.fb.nonNullable.control(this.today(), Validators.required),
    status: this.fb.nonNullable.control(1, [Validators.required, Validators.min(1), Validators.max(3)]),
    reminderCount: this.fb.nonNullable.control(0, [Validators.required, Validators.min(0)]),
    isActive: this.fb.nonNullable.control(true)
  });

  get isEdit(): boolean { return this.request !== null; }

  get availableChecklists(): DocumentChecklistResponseDto[] {
    return this.checklists.filter(item =>
      !item.isDeleted &&
      (item.isActive || item.documentChecklistId === this.request?.checklistId)
    );
  }

  ngOnInit(): void {
    if (this.checklists.length === 0) this.loadChecklists();
    if (!this.request) return;
    this.form.patchValue({
      clientId: this.request.clientId,
      checklistId: this.request.checklistId,
      requestedOn: this.request.requestedOn.substring(0, 10),
      status: this.request.status,
      reminderCount: this.request.reminderCount,
      isActive: this.request.isActive
    });
  }

  loadChecklists(): void {
    this.loadingChecklists.set(true);
    this.checklistService.getAll()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loadingChecklists.set(false))
      )
      .subscribe({
        next: rows => this.checklists = rows.filter(item => !item.isDeleted),
        error: error => this.error.set(
          error.error?.message || error.message || 'Unable to load checklists.'
        )
      });
  }

  save(): void {
    if (this.saving()) return;
    this.error.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.error.set('Enter valid document request details.');
      return;
    }
    const value = this.form.getRawValue();
    const checklist = this.availableChecklists.find(
      item => item.documentChecklistId === value.checklistId
    );
    if (!checklist || value.checklistId === null) {
      this.error.set('Select an active checklist.');
      return;
    }
    if (
      value.clientId !== null &&
      (!Number.isSafeInteger(value.clientId) || value.clientId <= 0)
    ) {
      this.error.set('Client ID must be a positive whole number.');
      return;
    }
    if (!Number.isSafeInteger(value.reminderCount) || value.reminderCount < 0) {
      this.error.set('Reminder count must be a non-negative whole number.');
      return;
    }
    if (value.clientId !== null) {
      this.error.set(
        'Client assignment is not available yet. Clear Client ID until client integration is available.'
      );
      return;
    }

    const dto: DocumentRequestCreateDto = {
      clientId: value.clientId,
      checklistId: value.checklistId,
      requestedOn: value.requestedOn,
      status: value.status,
      reminderCount: value.reminderCount,
      isActive: value.isActive
    };
    const request$ = this.request
      ? this.service.update(
          this.request.documentRequestId,
          dto satisfies DocumentRequestUpdateDto
        )
      : this.service.create(dto);
    this.saving.set(true);
    request$.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => this.saved.emit(),
      error: error => this.error.set(
        error.error?.message || error.message || 'Unable to save document request.'
      )
    });
  }

  close(): void {
    if (!this.saving()) this.closed.emit();
  }

  private today(): string {
    const date = new Date();
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }
}
