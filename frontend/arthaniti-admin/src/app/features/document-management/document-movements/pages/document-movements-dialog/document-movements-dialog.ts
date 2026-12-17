import { CommonModule } from '@angular/common';
import { Component, DestroyRef, EventEmitter, Input, OnInit, Output, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import { DocumentMovementService } from '../../../../../core/services/document-movement.service';
import type {
  DocumentMovementCreateDto,
  DocumentMovementResponseDto,
  DocumentMovementUpdateDto
} from '../../../../../core/models/document-movement.model';
import type { DocumentResponseDto } from '../../../../../core/models/document.model';

@Component({
  selector: 'app-document-movements-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './document-movements-dialog.html',
  styleUrl: './document-movements-dialog.css'
})
export class DocumentMovementsDialog implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(DocumentMovementService);
  private readonly destroyRef = inject(DestroyRef);

  @Input() movement: DocumentMovementResponseDto | null = null;
  @Input() documents: DocumentResponseDto[] = [];
  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  readonly saving = signal(false);
  readonly error = signal('');

  readonly form = this.fb.group({
    documentId: this.fb.control<number | null>(null, [Validators.required, Validators.min(1)]),
    direction: this.fb.nonNullable.control(1, [Validators.required, Validators.min(1), Validators.max(2)]),
    partyName: this.fb.nonNullable.control('', [Validators.required, Validators.maxLength(150)]),
    movementDate: this.fb.nonNullable.control(this.today(), Validators.required),
    mode: this.fb.nonNullable.control('Hand', Validators.required),
    remarks: this.fb.control<string | null>(null, Validators.maxLength(255)),
    isActive: this.fb.nonNullable.control(true)
  });

  get isEdit(): boolean { return this.movement !== null; }

  get availableDocuments(): DocumentResponseDto[] {
    return this.documents.filter(document =>
      !document.isDeleted &&
      (
        document.isActive ||
        document.documentId === this.movement?.documentId
      )
    );
  }

  ngOnInit(): void {
    if (!this.movement) return;
    this.form.patchValue({
      documentId: this.movement.documentId,
      direction: this.movement.direction,
      partyName: this.movement.partyName,
      movementDate: this.movement.movementDate.substring(0, 10),
      mode: this.movement.mode,
      remarks: this.movement.remarks,
      isActive: this.movement.isActive
    });
  }

  documentLabel(document: DocumentResponseDto): string {
    return `${document.fileName} (#${document.documentId})`;
  }

  save(): void {
    if (this.saving()) return;
    this.error.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.error.set('Enter valid document movement details.');
      return;
    }
    const value = this.form.getRawValue();
    if (
      value.documentId === null ||
      !Number.isSafeInteger(value.documentId) ||
      !this.availableDocuments.some(document => document.documentId === value.documentId)
    ) {
      this.error.set('Select an active, valid document.');
      return;
    }
    if (!value.partyName.trim()) {
      this.error.set('Party name is required.');
      return;
    }
    if (value.direction !== 1 && value.direction !== 2) {
      this.error.set('Select Inward or Outward direction.');
      return;
    }
    if (!['Hand', 'Courier', 'Email'].includes(value.mode)) {
      this.error.set('Select Hand, Courier, or Email mode.');
      return;
    }

    const dto: DocumentMovementCreateDto = {
      documentId: value.documentId,
      direction: value.direction,
      partyName: value.partyName.trim(),
      movementDate: value.movementDate,
      mode: value.mode,
      remarks: value.remarks?.trim() || null,
      isActive: value.isActive
    };
    const request$ = this.movement
      ? this.service.update(
          this.movement.documentMovementId,
          dto satisfies DocumentMovementUpdateDto
        )
      : this.service.create(dto);
    this.saving.set(true);
    request$.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => this.saved.emit(),
      error: error => this.error.set(
        error.error?.message || error.message || 'Unable to save document movement.'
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
