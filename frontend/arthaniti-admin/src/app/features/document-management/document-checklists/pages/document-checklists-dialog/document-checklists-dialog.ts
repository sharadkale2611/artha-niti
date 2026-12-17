import {
  Component,
  OnInit,
  Input,
  Output,
  EventEmitter,
  inject,
  signal
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { finalize } from 'rxjs';

import {
  DocumentChecklistService
} from '../../../../../core/services/document-checklist.service';

import type {
  DocumentChecklistCreateDto,
  DocumentChecklistUpdateDto,
  DocumentChecklistResponseDto
} from '../../../../../core/models/document-checklist.model';

@Component({
  selector: 'app-document-checklists-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './document-checklists-dialog.html',
  styleUrls: ['./document-checklists-dialog.css']
})
export class DocumentChecklistsDialog implements OnInit {

  private readonly fb = inject(FormBuilder);

  private readonly service =
    inject(DocumentChecklistService);

  @Input() checklist: DocumentChecklistResponseDto | null = null;

  @Output() closed = new EventEmitter<void>();

  @Output() saved = new EventEmitter<void>();

  readonly saving = signal(false);
  readonly error = signal('');

  readonly form = this.fb.group({

    name: this.fb.nonNullable.control(
      '',
      [Validators.required]
    ),

    clientId: this.fb.control<number | null>(
      null,
      Validators.min(1)
    ),

    serviceId: this.fb.control<number | null>(
      null,
      Validators.min(1)
    ),

    dueDate: this.fb.control<string | null>(null),

    isActive: this.fb.nonNullable.control(true)

  });

  get isEdit(): boolean {
    return this.checklist !== null;
  }

  ngOnInit(): void {

    if (this.checklist) {

      this.form.patchValue({

        name: this.checklist.name,

        clientId: this.checklist.clientId,

        serviceId: this.checklist.serviceId,

        dueDate: this.checklist.dueDate
          ? this.checklist.dueDate.substring(0, 10)
          : null,

        isActive: this.checklist.isActive

      });
    }
  }

  save(): void {

    if (this.saving()) return;

    this.error.set('');

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      this.error.set(
        'Please enter valid checklist details.'
      );

      return;
    }

    const value = this.form.getRawValue();

    if (!value.name.trim()) {

      this.error.set('Checklist name is required.');

      return;
    }

    const dto: DocumentChecklistCreateDto = {

      name: value.name.trim(),

      clientId: value.clientId ?? null,

      serviceId: value.serviceId ?? null,

      dueDate: value.dueDate || null,

      isActive: value.isActive

    };

    this.saving.set(true);

    const request$ = this.checklist
      ? this.service.update(
          this.checklist.documentChecklistId,
          dto satisfies DocumentChecklistUpdateDto
        )
      : this.service.create(dto);

    request$
      .pipe(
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
            'Unable to save document checklist.'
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