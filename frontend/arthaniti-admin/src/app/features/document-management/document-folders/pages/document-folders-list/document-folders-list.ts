import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { finalize } from 'rxjs';

import { DocumentFolderService } from '../../../../../core/services/document-folder.service';
import type { DocumentFolderResponseDto } from '../../../../../core/models/document-folder.model';
import { DocumentFoldersDialog } from '../document-folders-dialog/document-folders-dialog';

@Component({
  selector: 'app-document-folders-list',
  standalone: true,
  imports: [FormsModule, MatDialogModule],
  templateUrl: './document-folders-list.html',
  styleUrl: './document-folders-list.css'
})
export class DocumentFoldersList implements OnInit {
  private readonly service = inject(DocumentFolderService);
  private readonly dialog = inject(MatDialog);

  readonly folders = signal<DocumentFolderResponseDto[]>([]);
  readonly loading = signal(false);
  readonly openingId = signal<number | null>(null);
  readonly pendingDeletes = signal(new Set<number>());
  readonly search = signal('');
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  readonly filteredFolders = computed(() => {
    const query = this.search().trim().toLowerCase();
    return this.folders().filter(folder => {
      const parent = this.parentName(folder);
      return `${folder.name} ${folder.clientId} ${parent} ${this.folderType(folder)} ${folder.isActive ? 'active' : 'inactive'}`
        .toLowerCase()
        .includes(query);
    });
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.errorMessage.set('');
    this.service.getAll()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: folders => this.folders.set(folders),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load document folders.')
        )
      });
  }

  openCreate(): void {
    this.openDialog(null);
  }

  openEdit(folder: DocumentFolderResponseDto): void {
    if (this.openingId() !== null) return;
    this.openingId.set(folder.documentFolderId);
    this.errorMessage.set('');
    this.service.getById(folder.documentFolderId)
      .pipe(finalize(() => this.openingId.set(null)))
      .subscribe({
        next: record => this.openDialog(record),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load folder details.')
        )
      });
  }

  remove(folder: DocumentFolderResponseDto): void {
    if (
      this.pendingDeletes().has(folder.documentFolderId) ||
      !window.confirm(`Delete "${folder.name}"? This will remove it from the folder list.`)
    ) {
      return;
    }

    const pending = new Set(this.pendingDeletes());
    pending.add(folder.documentFolderId);
    this.pendingDeletes.set(pending);
    this.errorMessage.set('');

    this.service.delete(folder.documentFolderId)
      .pipe(finalize(() => {
        const remaining = new Set(this.pendingDeletes());
        remaining.delete(folder.documentFolderId);
        this.pendingDeletes.set(remaining);
      }))
      .subscribe({
        next: deleted => {
          if (!deleted) {
            this.errorMessage.set('Unable to delete folder.');
            return;
          }
          this.successMessage.set('Document folder deleted successfully.');
          this.load();
        },
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to delete document folder.')
        )
      });
  }

  parentName(folder: DocumentFolderResponseDto): string {
    if (folder.parentId === null) return 'Root folder';
    const parent = this.folders().find(item => item.documentFolderId === folder.parentId);
    return parent ? parent.name : `Folder #${folder.parentId}`;
  }

  folderType(folder: DocumentFolderResponseDto): string {
    return folder.isSystem ? 'System' : 'Custom';
  }

  private openDialog(record: DocumentFolderResponseDto | null): void {
    this.dialog.open(DocumentFoldersDialog, {
      width: '650px',
      maxWidth: '95vw',
      maxHeight: '90vh',
      disableClose: true,
      data: { record, folders: this.folders() }
    }).afterClosed().subscribe(result => {
      if (!result?.saved) return;
      this.successMessage.set(
        result.created
          ? 'Document folder created successfully.'
          : 'Document folder updated successfully.'
      );
      this.load();
    });
  }

  private describeError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const detail = error.error?.message || error.message;
      return `The API returned HTTP ${error.status}${detail ? `: ${detail}` : '.'}`;
    }
    return error instanceof Error ? error.message : fallback;
  }
}