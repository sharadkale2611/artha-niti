import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef
} from '@angular/material/dialog';
import { finalize } from 'rxjs';

import type {
  DocumentFolderCreateDto,
  DocumentFolderResponseDto
} from '../../../../../core/models/document-folder.model';
import { DocumentFolderService } from '../../../../../core/services/document-folder.service';

interface DocumentFoldersDialogData {
  record: DocumentFolderResponseDto | null;
  folders: DocumentFolderResponseDto[];
}

@Component({
  selector: 'app-document-folders-dialog',
  standalone: true,
  imports: [FormsModule, MatDialogModule],
  templateUrl: './document-folders-dialog.html',
  styleUrl: './document-folders-dialog.css'
})
export class DocumentFoldersDialog {
  private readonly service = inject(DocumentFolderService);
  private readonly dialogRef = inject(MatDialogRef<DocumentFoldersDialog>);
  private readonly data = inject<DocumentFoldersDialogData>(MAT_DIALOG_DATA);

  readonly saving = signal(false);
  readonly errorMessage = signal('');
  readonly clientId = signal<number | null>(this.data.record?.clientId ?? null);
  readonly parentId = signal<number | null>(this.data.record?.parentId ?? null);
  readonly name = signal(this.data.record?.name ?? '');
  readonly isSystem = signal(this.data.record?.isSystem ?? false);
  readonly isActive = signal(this.data.record?.isActive ?? true);

  readonly parentFolders = computed(() => {
    const clientId = this.clientId();
    if (clientId === null) return [];
    return this.data.folders.filter(folder =>
      folder.clientId === clientId &&
      folder.documentFolderId !== this.data.record?.documentFolderId &&
      !this.wouldCreateCycle(folder.documentFolderId) &&
      !folder.isDeleted
    );
  });

  readonly nameError = computed(() => {
    const value = this.name().trim();
    if (!value) return 'Folder name is required.';
    if (value.length > 150) return 'Folder name cannot exceed 150 characters.';
    return '';
  });

  readonly clientIdError = computed(() => {
    const value = this.clientId();
    return value === null || !Number.isSafeInteger(value) || value <= 0
      ? 'Enter a valid positive Client ID.'
      : '';
  });

  readonly parentError = computed(() => {
    const parentId = this.parentId();
    if (parentId === null) return '';
    return this.parentFolders().some(folder => folder.documentFolderId === parentId)
      ? ''
      : 'Choose a parent folder for this client, or select Root folder.';
  });

  readonly isValid = computed(() =>
    !this.nameError() && !this.clientIdError() && !this.parentError()
  );

  get isEditing(): boolean {
    return this.data.record !== null;
  }

  get title(): string {
    return this.isEditing ? 'Edit Document Folder' : 'Add Document Folder';
  }

  onClientIdChange(value: string | number | null): void {
    const id = value === null || value === '' ? null : Number(value);
    this.clientId.set(id !== null && Number.isFinite(id) ? id : null);
    if (!this.parentFolders().some(folder => folder.documentFolderId === this.parentId())) {
      this.parentId.set(null);
    }
  }

  save(): void {
    if (!this.isValid() || this.saving()) return;

    const dto: DocumentFolderCreateDto = {
      clientId: this.clientId()!,
      parentId: this.parentId(),
      name: this.name().trim(),
      isSystem: this.isSystem(),
      isActive: this.isActive()
    };

    this.errorMessage.set('');
    this.saving.set(true);
    const request = this.data.record
      ? this.service.update(this.data.record.documentFolderId, dto)
      : this.service.create(dto);

    request.pipe(finalize(() => this.saving.set(false))).subscribe({
      next: () => this.dialogRef.close({
        saved: true,
        created: !this.data.record
      }),
      error: error => this.errorMessage.set(
        this.describeError(error, 'Unable to save document folder.')
      )
    });
  }

  cancel(): void {
    if (!this.saving()) this.dialogRef.close(false);
  }

  private wouldCreateCycle(parentId: number): boolean {
    const editingId = this.data.record?.documentFolderId;
    if (editingId === undefined) return false;

    const visited = new Set<number>();
    let currentId: number | null = parentId;
    while (currentId !== null) {
      if (currentId === editingId || visited.has(currentId)) return true;
      visited.add(currentId);
      currentId = this.data.folders.find(folder =>
        folder.documentFolderId === currentId
      )?.parentId ?? null;
    }
    return false;
  }

  private describeError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const detail = error.error?.message || error.message;
      return `The API returned HTTP ${error.status}${detail ? `: ${detail}` : '.'}`;
    }
    return error instanceof Error ? error.message : fallback;
  }
}