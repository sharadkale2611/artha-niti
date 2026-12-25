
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

import { GSTAttachmentService } from '../../../core/services/gst-attachment.service';
import { ClientService } from '../../../core/services/client.service';
import {
  GSTAttachmentCreateDto,
  GSTAttachmentUpdateDto,
  GSTAttachmentResponseDto
} from '../../../core/models/gst-attachment.model';
import { Client } from '../../../core/models/client.model';

@Component({
  selector: 'app-gst-attachments-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './gst-attachment-dialog.html',
  styleUrls: ['./gst-attachment-dialog.css']
})
export class GSTAttachmentsDialog implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly service = inject(GSTAttachmentService);
  private readonly clientService = inject(ClientService);

  @Input() attachment: GSTAttachmentResponseDto | null = null;

  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  readonly saving = signal(false);
  readonly error = signal('');

  readonly selectedFile = signal<File | null>(null);
  readonly clients = signal<Client[]>([]);
  readonly loadingClients = signal(false);
  readonly clientError = signal('');

  readonly referenceTypes = [
    'GSTRegistration',
    'GSTReturn',
    'GSTImport',
    'GSTPayment'
  ];

  readonly form = this.fb.group({

    clientId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    referenceType: this.fb.nonNullable.control(
      'GSTRegistration',
      [Validators.required, Validators.maxLength(50)]
    ),

    referenceId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    documentType: this.fb.nonNullable.control(
      '',
      [Validators.required, Validators.maxLength(100)]
    ),

    isActive: this.fb.nonNullable.control(true)

  });

  get isEdit(): boolean {
    return this.attachment !== null;
  }

  ngOnInit(): void {

    if (this.attachment) {

      this.form.patchValue({

        clientId: this.attachment.clientId,
        referenceType: this.attachment.referenceType,
        referenceId: this.attachment.referenceId,
        documentType: this.attachment.documentType ?? '',
        isActive: this.attachment.isActive

      });

    }

    this.loadClients();
  }

  loadClients(): void {

    this.loadingClients.set(true);
    this.clientError.set('');

    this.clientService.getAll().subscribe({

      next: response => {

        this.clients.set(response?.data ?? []);

        if (this.clients().length === 0) {
          this.clientError.set('No clients found.');
        }

        this.loadingClients.set(false);
      },

      error: err => {

        this.clientError.set(
          err.error?.message ||
          err.message ||
          'Unable to load clients.'
        );

        this.loadingClients.set(false);
      }
    });
  }

  onFileSelected(event: Event): void {

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    this.selectedFile.set(null);
    this.error.set('');

    if (!file || file.size === 0) {

      if (file) {
        this.error.set('Selected file is empty.');
      }

      input.value = '';
      return;
    }

    this.selectedFile.set(file);
  }

  save(): void {

    if (this.saving()) return;

    this.error.set('');

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      this.error.set(
        'Please complete all required fields.'
      );

      return;
    }

    const value = this.form.getRawValue();
    const file = this.selectedFile();

    if (!this.isEdit && !file) {

      this.error.set('Please select an attachment.');

      return;
    }

    if (
      value.clientId === null ||
      value.referenceId === null
    ) {

      this.error.set(
        'Client and Reference ID are required.'
      );

      return;
    }

    const commonDto = {

      clientId: value.clientId,

      referenceType: value.referenceType.trim(),

      referenceId: value.referenceId,

      documentType: value.documentType.trim(),

      isActive: value.isActive

    };

    if (!commonDto.referenceType || !commonDto.documentType) {

      this.error.set(
        'Reference Type and Document Type are required.'
      );

      return;
    }

    this.saving.set(true);

    if (this.attachment) {

      // UPDATE GST ATTACHMENT

      const dto: GSTAttachmentUpdateDto = {

        ...commonDto,

        attachment: file

      };

      this.service.update(
        this.attachment.gstAttachmentId,
        dto
      )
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
            'Unable to update GST attachment.'
          );

        }

      });

    } else {

      // CREATE GST ATTACHMENT

      if (!file) {

        this.saving.set(false);
        this.error.set('Please select an attachment.');

        return;
      }

      const dto: GSTAttachmentCreateDto = {

        ...commonDto,

        attachment: file

      };

      this.service.create(dto)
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
              'Unable to upload GST attachment.'
            );

          }

        });
    }
  }

  close(): void {

    if (!this.saving()) {
      this.closed.emit();
    }
  }
}
