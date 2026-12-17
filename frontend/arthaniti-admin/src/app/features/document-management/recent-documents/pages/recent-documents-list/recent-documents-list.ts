import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import {
  Component,
  DestroyRef,
  OnDestroy,
  OnInit,
  computed,
  inject,
  signal
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { finalize } from 'rxjs';

import type { DocumentFolderResponseDto } from '../../../../../core/models/document-folder.model';
import type { DocumentResponseDto } from '../../../../../core/models/document.model';
import { DocumentFolderService } from '../../../../../core/services/document-folder.service';
import { DocumentService } from '../../../../../core/services/document.service';
import { DocumentsDialog } from '../../../documents/pages/documents-dialog/documents-dialog';

@Component({
  selector: 'app-recent-documents-list',
  standalone: true,
  imports: [CommonModule, FormsModule, DocumentsDialog],
  templateUrl: './recent-documents-list.html',
  styleUrl: './recent-documents-list.css'
})
export class RecentDocumentsList implements OnInit, OnDestroy {
  private readonly service = inject(DocumentService);
  private readonly folderService = inject(DocumentFolderService);
  private readonly sanitizer = inject(DomSanitizer);
  private readonly destroyRef = inject(DestroyRef);
  private readonly objectUrls = new Set<string>();

  readonly documents = signal<DocumentResponseDto[]>([]);
  readonly folders = signal<DocumentFolderResponseDto[]>([]);
  readonly loading = signal(false);
  readonly previewingId = signal<number | null>(null);
  readonly downloadingId = signal<number | null>(null);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly search = signal('');
  readonly dateFilter = signal('');
  readonly uploadDialogOpen = signal(false);
  readonly previewUrl = signal<SafeResourceUrl | null>(null);

  readonly totalDocuments = computed(() => this.documents().length);
  readonly uploadedToday = computed(() => {
    const today = this.toLocalDateKey(new Date());
    return this.documents().filter(item =>
      this.toLocalDateKey(new Date(item.createdAt)) === today
    ).length;
  });
  readonly uploadedThisWeek = computed(() => {
    const now = new Date();
    const startOfWeek = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    const daysSinceMonday = (startOfWeek.getDay() + 6) % 7;
    startOfWeek.setDate(startOfWeek.getDate() - daysSinceMonday);
    return this.documents().filter(item => {
      const createdAt = new Date(item.createdAt);
      return !Number.isNaN(createdAt.getTime()) &&
        createdAt >= startOfWeek &&
        createdAt <= now;
    }).length;
  });
  readonly totalStorageKb = computed(() =>
    this.documents().reduce((total, item) => total + Math.max(0, item.sizeKb), 0)
  );
  readonly filteredDocuments = computed(() => {
    const query = this.search().trim().toLowerCase();
    const date = this.dateFilter();
    return this.documents().filter(item => {
      const folder = this.folderName(item.documentFolderId);
      const searchable = `${item.fileName} ${item.clientId} ${folder} ${item.status}`
        .toLowerCase();
      const matchesDate = !date ||
        this.toLocalDateKey(new Date(item.createdAt)) === date;
      return (!query || searchable.includes(query)) && matchesDate;
    });
  });

  ngOnInit(): void {
    this.load();
  }

  ngOnDestroy(): void {
    this.revokeAllObjectUrls();
  }

  load(): void {
    if (this.loading()) return;
    this.loading.set(true);
    this.errorMessage.set('');
    this.service.getAll()
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: documents => this.documents.set(
          documents
            .filter(item => !item.isDeleted)
            .sort((a, b) => this.dateValue(b.createdAt) - this.dateValue(a.createdAt))
        ),
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to load recent documents.')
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

  folderName(folderId: number): string {
    return this.folders().find(folder =>
      folder.documentFolderId === folderId
    )?.name ?? `Folder #${folderId}`;
  }

  clientLabel(clientId: number): string {
    return `Client #${clientId}`;
  }

  formatSize(sizeKb: number): string {
    if (sizeKb >= 1024) return `${(sizeKb / 1024).toFixed(2)} MB`;
    return `${sizeKb} KB`;
  }

  formatStorage(sizeKb: number): string {
    if (sizeKb >= 1024 * 1024) return `${(sizeKb / (1024 * 1024)).toFixed(2)} GB`;
    return `${(sizeKb / 1024).toFixed(2)} MB`;
  }

  statusName(status: number): string {
    switch (status) {
      case 1: return 'Pending';
      case 2: return 'Stored';
      case 3: return 'Shared';
      default: return 'Unknown';
    }
  }

  openUpload(): void {
    this.errorMessage.set('');
    this.uploadDialogOpen.set(true);
  }

  closeUpload(): void {
    this.uploadDialogOpen.set(false);
  }

  onUploaded(): void {
    this.uploadDialogOpen.set(false);
    this.successMessage.set('Document uploaded successfully.');
    this.load();
  }

  preview(document: DocumentResponseDto): void {
    if (this.previewingId() !== null) return;
    this.previewingId.set(document.documentId);
    this.errorMessage.set('');
    this.service.preview(document.documentId)
      .pipe(
        finalize(() => this.previewingId.set(null)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: blob => {
          this.closePreview();
          const url = URL.createObjectURL(blob);
          this.objectUrls.add(url);
          this.previewUrl.set(this.sanitizer.bypassSecurityTrustResourceUrl(url));
        },
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to preview this PDF.')
        )
      });
  }

  closePreview(): void {
    this.previewUrl.set(null);
    for (const url of this.objectUrls) {
      this.revokeObjectUrl(url);
    }
  }

  download(document: DocumentResponseDto): void {
    if (this.downloadingId() !== null) return;
    this.downloadingId.set(document.documentId);
    this.errorMessage.set('');
    this.successMessage.set('');
    this.service.download(document.documentId)
      .pipe(
        finalize(() => this.downloadingId.set(null)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: blob => {
          const url = URL.createObjectURL(blob);
          this.objectUrls.add(url);
          const link = window.document.createElement('a');
          link.href = url;
          link.download = this.safeDownloadName(document.fileName);
          link.click();
          window.setTimeout(() => this.revokeObjectUrl(url), 1000);
          this.successMessage.set('PDF download started.');
        },
        error: error => this.errorMessage.set(
          this.describeError(error, 'Unable to download this PDF.')
        )
      });
  }

  private safeDownloadName(fileName: string): string {
    const cleaned = fileName
      .replace(/[\\/:*?"<>|\u0000-\u001f]/g, '_')
      .trim();
    return cleaned.toLowerCase().endsWith('.pdf') ? cleaned : 'document.pdf';
  }

  private dateValue(value: string): number {
    const timestamp = new Date(value).getTime();
    return Number.isNaN(timestamp) ? 0 : timestamp;
  }

  private toLocalDateKey(date: Date): string {
    if (Number.isNaN(date.getTime())) return '';
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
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

  private revokeObjectUrl(url: string): void {
    if (!this.objectUrls.delete(url)) return;
    URL.revokeObjectURL(url);
  }

  private revokeAllObjectUrls(): void {
    for (const url of this.objectUrls) {
      URL.revokeObjectURL(url);
    }
    this.objectUrls.clear();
  }
}
