import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

import type { DocumentFolderResponseDto } from '../../../../../core/models/document-folder.model';
import type { DocumentResponseDto } from '../../../../../core/models/document.model';
import { DocumentFolderService } from '../../../../../core/services/document-folder.service';
import { DocumentService } from '../../../../../core/services/document.service';

@Component({
  selector: 'app-document-trash-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './trash-list.html',
  styleUrl: './trash-list.css'
})
export class TrashList implements OnInit {
  private readonly service = inject(DocumentService);
  private readonly folderService = inject(DocumentFolderService);
  private readonly destroyRef = inject(DestroyRef);

  readonly documents = signal<DocumentResponseDto[]>([]);
  readonly folders = signal<DocumentFolderResponseDto[]>([]);
  readonly loading = signal(false);
  readonly restoringIds = signal(new Set<number>());
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly search = signal('');

  readonly deletedDocuments = computed(() => this.documents().length);
  readonly totalStorageKb = computed(() =>
    this.documents().reduce((total, item) => total + Math.max(0, item.sizeKb), 0)
  );
  readonly filteredDocuments = computed(() => {
    const query = this.search().trim().toLowerCase();
    return this.documents().filter(item => {
      const searchable = `${item.fileName} ${item.clientId} ${this.folderName(item.documentFolderId)}`
        .toLowerCase();
      return !query || searchable.includes(query);
    });
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    if (this.loading()) return;
    this.loading.set(true);
    this.errorMessage.set('');
    this.service.getTrash()
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: documents => this.documents.set(
          documents
            .filter(item => item.isDeleted)
            .sort((a, b) => this.dateValue(b.deletedAt) - this.dateValue(a.deletedAt))
        ),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load the document trash.')
        )
      });

    this.folderService.getAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: folders => this.folders.set(folders.filter(folder => !folder.isDeleted)),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load folder names.')
        )
      });
  }

  restore(document: DocumentResponseDto): void {
    if (
      this.restoringIds().has(document.documentId) ||
      !window.confirm(`Restore "${document.fileName}"?`)
    ) {
      return;
    }

    const pending = new Set(this.restoringIds());
    pending.add(document.documentId);
    this.restoringIds.set(pending);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.service.restore(document.documentId)
      .pipe(
        finalize(() => {
          const remaining = new Set(this.restoringIds());
          remaining.delete(document.documentId);
          this.restoringIds.set(remaining);
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: () => {
          this.successMessage.set('Document restored successfully.');
          this.load();
        },
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to restore this document.')
        )
      });
  }

  folderName(folderId: number): string {
    return this.folders().find(folder =>
      folder.documentFolderId === folderId
    )?.name ?? `Folder #${folderId}`;
  }

  clientLabel(clientId: number): string {
    return `Client #${clientId}`;
  }

  formatSize(sizeKb: number): string {
    return sizeKb >= 1024
      ? `${(sizeKb / 1024).toFixed(2)} MB`
      : `${sizeKb} KB`;
  }

  formatStorage(sizeKb: number): string {
    if (sizeKb >= 1024 * 1024) return `${(sizeKb / (1024 * 1024)).toFixed(2)} GB`;
    return `${(sizeKb / 1024).toFixed(2)} MB`;
  }

  private dateValue(value: string | null): number {
    if (!value) return 0;
    const timestamp = new Date(value).getTime();
    return Number.isNaN(timestamp) ? 0 : timestamp;
  }

  private describeError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const detail = error.error instanceof Blob
        ? ''
        : error.error?.message;
      return detail || (error.status
        ? `The API returned HTTP ${error.status}.`
        : error.message || fallback);
    }
    return error instanceof Error ? error.message : fallback;
  }
}
