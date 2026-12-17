import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';

import { DocumentService } from '../../../../../core/services/document.service';
import { DocumentResponseDto } from '../../../../../core/models/document.model';
import { DocumentsDialog } from '../documents-dialog/documents-dialog';

@Component({
  selector: 'app-documents-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DocumentsDialog
  ],
  templateUrl: './documents-list.html',
  styleUrls: ['./documents-list.css']
})
export class DocumentsList implements OnInit {

  private readonly service = inject(DocumentService);

  readonly documents = signal<DocumentResponseDto[]>([]);
  readonly loading = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly notice = signal('');

  readonly search = signal('');
  readonly statusFilter = signal(0);

  readonly dialogOpen = signal(false);
  readonly selectedDocument =
    signal<DocumentResponseDto | null>(null);

  readonly totalDocuments = computed(
    () => this.documents().length
  );

  readonly activeDocuments = computed(
    () => this.documents().filter(x => x.isActive).length
  );

  readonly storedDocuments = computed(
    () => this.documents().filter(x => x.status === 2).length
  );

  readonly filteredDocuments = computed(() => {

    const search = this.search().trim().toLowerCase();
    const status = this.statusFilter();

    return this.documents().filter(item => {

      const matchesSearch =
        !search ||
        item.fileName.toLowerCase().includes(search) ||
        item.mimeType.toLowerCase().includes(search) ||
        String(item.clientId ?? '').includes(search);

      const matchesStatus =
        status === 0 || item.status === status;

      return matchesSearch && matchesStatus;
    });
  });

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.loading.set(true);
    this.error.set('');

    this.service.getAll()
        .pipe(
        finalize(() => this.loading.set(false))
        )
        .subscribe({
        next: (response) => {
            console.log('Documents API Response:', response);

            this.documents.set(response);

            console.log('Documents Signal:', this.documents());
        },
        error: (err) => {
            console.error('Documents API Error:', err);

            this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to load documents.'
            );
        }
        });
    }
  openCreate(): void {
    this.selectedDocument.set(null);
    this.dialogOpen.set(true);
  }

  openEdit(document: DocumentResponseDto): void {
    this.selectedDocument.set(document);
    this.dialogOpen.set(true);
  }

  closeDialog(): void {
    this.dialogOpen.set(false);
    this.selectedDocument.set(null);
  }

  onSaved(): void {

    const editing = this.selectedDocument() !== null;

    this.closeDialog();

    this.notice.set(
      editing
        ? 'Document updated successfully.'
        : 'Document uploaded successfully.'
    );

    this.loadDocuments();
  }

  deleteDocument(document: DocumentResponseDto): void {

    if (this.deleting()) return;

    const confirmed = window.confirm(
      `Delete "${document.fileName}"?`
    );

    if (!confirmed) return;

    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');

    this.service.delete(document.documentId)
      .pipe(finalize(() => this.deleting.set(false)))
      .subscribe({
        next: () => {
          this.notice.set('Document deleted successfully.');
          this.loadDocuments();
        },
        error: err => {
          this.error.set(
            err.error?.message || 'Unable to delete document.'
          );
        }
      });
  }

  getStatusName(status: number): string {

    switch (status) {
      case 1: return 'Pending';
      case 2: return 'Stored';
      case 3: return 'Shared';
      case 4: return 'Deleted';
      default: return 'Unknown';
    }
  }
}