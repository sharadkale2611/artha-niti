import {
  Component,
  OnInit,
  Input,
  Output,
  EventEmitter,
  DestroyRef,
  inject,
  signal
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';

import {
  DocumentChecklistItemService
} from '../../../../../core/services/document-checklist-item.service';

import type {
  DocumentChecklistItemCreateDto,
  DocumentChecklistItemUpdateDto,
  DocumentChecklistItemResponseDto
} from '../../../../../core/models/document-checklist-item.model';

import type {
  DocumentChecklistResponseDto
} from '../../../../../core/models/document-checklist.model';

import type {
  DocumentResponseDto
} from '../../../../../core/models/document.model';

@Component({
  selector: 'app-document-checklist-items-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './document-checklist-items-dialog.html',
  styleUrls: ['./document-checklist-items-dialog.css']
})
export class DocumentChecklistItemsDialog implements OnInit {

  private readonly fb = inject(FormBuilder);

  private readonly service =
    inject(DocumentChecklistItemService);

  private readonly destroyRef = inject(DestroyRef);

  @Input() checklistId = 0;

  @Input() lockChecklist = false;

  @Input() checklists: DocumentChecklistResponseDto[] = [];

  @Input() item: DocumentChecklistItemResponseDto | null = null;

  @Input() documents: DocumentResponseDto[] = [];

  @Output() closed = new EventEmitter<void>();

  @Output() saved = new EventEmitter<void>();

  readonly saving = signal(false);

  readonly error = signal('');

  readonly form = this.fb.group({

    checklistId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    title: this.fb.nonNullable.control(
      '',
      Validators.required
    ),

    isReceived: this.fb.nonNullable.control(false),

    documentId: this.fb.control<number | null>(
      null,
      Validators.min(1)
    ),

    receivedOn: this.fb.control<string | null>(null),

    isActive: this.fb.nonNullable.control(true)

  });

  get isEdit(): boolean {

    return this.item !== null;

  }

  get availableChecklists(): DocumentChecklistResponseDto[] {

    return this.checklists.filter(x =>
      !x.isDeleted &&
      (
        x.isActive ||
        x.documentChecklistId === this.item?.checklistId
      )
    );

  }

  get filteredDocuments(): DocumentResponseDto[] {

    const checklistId =
      this.form.controls.checklistId.value;

    const checklist = this.checklists.find(
      x => x.documentChecklistId === checklistId
    );

    if (!checklist) return [];

    return this.documents.filter(x =>
      !x.isDeleted &&
      (
        x.isActive ||
        x.documentId === this.item?.documentId
      ) &&
      (
        checklist.clientId === null ||
        x.clientId === checklist.clientId
      )
    );

  }

  ngOnInit(): void {

    this.form.patchValue({

      checklistId:
        this.item?.checklistId ??
        (this.checklistId > 0 ? this.checklistId : null),

      title: this.item?.title ?? '',

      isReceived: this.item?.isReceived ?? false,

      documentId: this.item?.documentId ?? null,

      receivedOn: this.item?.receivedOn
        ? this.item.receivedOn.substring(0, 10)
        : null,

      isActive: this.item?.isActive ?? true

    });

    // Preserve the original checklist while editing.
    // Lock the checklist when opened from a specific checklist.

    if (this.lockChecklist || this.isEdit) {

      this.form.controls.checklistId.disable({
        emitEvent: false
      });

    }

    this.updateReceivedDateValidation();

    this.form.controls.checklistId.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {

        this.form.controls.documentId.setValue(null);

      });

    this.form.controls.isReceived.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {

        this.updateReceivedDateValidation();

      });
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

  private updateReceivedDateValidation(): void {

    const received = this.form.controls.isReceived.value;

    const receivedOn = this.form.controls.receivedOn;

    if (received) {

      receivedOn.setValidators(Validators.required);

      if (!receivedOn.value) {

        receivedOn.setValue(this.getToday());

      }

    } else {

      receivedOn.clearValidators();

      receivedOn.setValue(null);

      this.form.controls.documentId.setValue(null);

    }

    receivedOn.updateValueAndValidity({
      emitEvent: false
    });

  }

  save(): void {

    if (this.saving()) return;

    this.error.set('');

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      this.error.set(
        'Please enter valid checklist item details.'
      );

      return;
    }

    const value = this.form.getRawValue();

    const checklistId = value.checklistId;

    if (
      checklistId === null ||
      !Number.isSafeInteger(checklistId) ||
      checklistId <= 0 ||
      !this.availableChecklists.some(
        x => x.documentChecklistId === checklistId
      )
    ) {

      this.error.set('Please select a valid checklist.');

      return;
    }

    if (!value.title.trim()) {

      this.error.set('Document title is required.');

      return;
    }

    if (
      value.documentId !== null &&
      !this.filteredDocuments.some(
        x => x.documentId === value.documentId
      )
    ) {

      this.error.set('Please select a valid document.');

      return;
    }

    const dto: DocumentChecklistItemCreateDto = {

      checklistId: checklistId,

      title: value.title.trim(),

      isReceived: value.isReceived,

      documentId: value.isReceived
        ? value.documentId
        : null,

      receivedOn: value.isReceived
        ? value.receivedOn || null
        : null,

      isActive: value.isActive

    };

    this.saving.set(true);

    const request$ = this.item
      ? this.service.update(
          this.item.documentChecklistItemId,
          dto satisfies DocumentChecklistItemUpdateDto
        )
      : this.service.create(dto);

    request$
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: () => {

          this.saved.emit();

        },

        error: err => {

          this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to save checklist item.'
          );

        }

      });
  }

  close(): void {

    if (!this.saving()) {

      this.closed.emit();

    }
  }
}