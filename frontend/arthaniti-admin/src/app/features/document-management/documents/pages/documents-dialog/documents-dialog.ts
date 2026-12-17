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

import { DocumentService } from '../../../../../core/services/document.service';
import { DocumentFolderService } from '../../../../../core/services/document-folder.service';

import {
  DocumentCreateDto,
  DocumentUpdateDto,
  DocumentResponseDto
} from '../../../../../core/models/document.model';

import {
  DocumentFolderResponseDto
} from '../../../../../core/models/document-folder.model';

@Component({
  selector: 'app-documents-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './documents-dialog.html',
  styleUrls: ['./documents-dialog.css']
})
export class DocumentsDialog implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly service = inject(DocumentService);
  private readonly folderService = inject(DocumentFolderService);

  @Input() document: DocumentResponseDto | null = null;

  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  readonly saving = signal(false);
  readonly loadingFolders = signal(false);
  readonly error = signal('');

  readonly folders = signal<DocumentFolderResponseDto[]>([]);
  readonly selectedFile = signal<File | null>(null);

  readonly form = this.fb.group({

    documentFolderId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    clientId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    documentTypeId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    fileName: this.fb.nonNullable.control(
      '',
      [Validators.required, Validators.maxLength(255)]
    ),

    mimeType: this.fb.nonNullable.control(
      '',
      [Validators.required, Validators.maxLength(80)]
    ),

    sizeKb: this.fb.nonNullable.control(
      0,
      Validators.min(0)
    ),

    financialYearId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    status: this.fb.nonNullable.control(
      2,
      Validators.required
    ),

    isActive: this.fb.nonNullable.control(true)

  });

  get isEdit(): boolean {
    return this.document !== null;
  }

  ngOnInit(): void {

    if (this.document) {

      this.form.patchValue({

        documentFolderId: this.document.documentFolderId,
        clientId: this.document.clientId,
        documentTypeId: this.document.documentTypeId,
        fileName: this.document.fileName,
        mimeType: this.document.mimeType,
        sizeKb: this.document.sizeKb,
        financialYearId: this.document.financialYearId,
        status: this.document.status,
        isActive: this.document.isActive

      });
    }

    this.loadFolders();
  }

  loadFolders(): void {

    this.loadingFolders.set(true);

    this.folderService.getAll()
      .pipe(
        finalize(() => this.loadingFolders.set(false))
      )
      .subscribe({

        next: response => {

          this.folders.set(
            response.filter(
              x => x.isActive && !x.isDeleted
            )
          );

        },

        error: err => {

          this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to load folders.'
          );

        }

      });
  }

  onFolderChange(): void {

    const folderId =
      this.form.controls.documentFolderId.value;

    const folder = this.folders().find(
      x => x.documentFolderId === folderId
    );

    this.form.controls.clientId.setValue(
      folder?.clientId ?? null
    );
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

      this.form.patchValue({
        fileName: this.document?.fileName ?? '',
        mimeType: this.document?.mimeType ?? '',
        sizeKb: this.document?.sizeKb ?? 0
      });

      return;
    }

    this.selectedFile.set(file);

    this.form.patchValue({

      fileName: file.name,

      mimeType:
        file.type || 'application/octet-stream',

      sizeKb: Math.ceil(file.size / 1024)

    });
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

      this.error.set('Please select a document.');

      return;
    }

    if (
      value.documentFolderId === null ||
      value.clientId === null ||
      value.documentTypeId === null ||
      value.financialYearId === null
    ) {

      this.error.set(
        'Folder, client, document type and financial year are required.'
      );

      return;
    }

    const commonDto = {

      documentFolderId: value.documentFolderId,

      clientId: value.clientId,

      documentTypeId: value.documentTypeId,

      fileName: value.fileName.trim(),

      mimeType: value.mimeType,

      sizeKb: value.sizeKb,

      financialYearId: value.financialYearId,

      status: value.status,

      isActive: value.isActive

    };

    if (!commonDto.fileName) {

      this.error.set('File name is required.');

      return;
    }

    this.saving.set(true);

    if (this.document) {

      // UPDATE DOCUMENT

      const dto: DocumentUpdateDto = {

        ...commonDto,

        filePath: file

      };

      this.service.update(
        this.document.documentId,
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
            'Unable to update document.'
          );

        }

      });

    } else {

      // CREATE DOCUMENT

      if (!file) {

        this.saving.set(false);
        this.error.set('Please select a document.');

        return;
      }

      const dto: DocumentCreateDto = {

        ...commonDto,

        filePath: file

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
              'Unable to upload document.'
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