import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin, finalize } from 'rxjs';

import { DocumentMovementService } from '../../../../../core/services/document-movement.service';
import { DocumentService } from '../../../../../core/services/document.service';
import type { DocumentMovementResponseDto } from '../../../../../core/models/document-movement.model';
import type { DocumentResponseDto } from '../../../../../core/models/document.model';
import { DocumentMovementsDialog } from '../document-movements-dialog/document-movements-dialog';

@Component({
  selector: 'app-document-movements-list',
  standalone: true,
  imports: [CommonModule, FormsModule, DocumentMovementsDialog],
  templateUrl: './document-movements-list.html',
  styleUrl: './document-movements-list.css'
})
export class DocumentMovementsList implements OnInit {
  private readonly service = inject(DocumentMovementService);
  private readonly documentService = inject(DocumentService);

  readonly movements = signal<DocumentMovementResponseDto[]>([]);
  readonly documents = signal<DocumentResponseDto[]>([]);
  readonly loading = signal(false);
  readonly deleting = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  readonly search = signal('');
  readonly directionFilter = signal('all');
  readonly modeFilter = signal('all');
  readonly dialogOpen = signal(false);
  readonly selectedMovement = signal<DocumentMovementResponseDto | null>(null);

  readonly totalMovements = computed(() => this.movements().length);
  readonly inwardMovements = computed(() => this.movements().filter(item => item.direction === 1).length);
  readonly outwardMovements = computed(() => this.movements().filter(item => item.direction === 2).length);
  readonly modes = computed(() => [...new Set([
    'Hand',
    'Courier',
    'Email',
    ...this.movements().map(item => item.mode).filter(Boolean)
  ])].sort());

  readonly filteredMovements = computed(() => {
    const query = this.search().trim().toLowerCase();
    const direction = this.directionFilter();
    const mode = this.modeFilter();
    return this.movements().filter(item => {
      const documentName = this.documentName(item.documentId);
      const directionName = this.directionName(item.direction);
      const matchesSearch = !query ||
        `${documentName} ${directionName} ${item.partyName} ${item.movementDate} ${item.mode} ${item.remarks ?? ''}`
          .toLowerCase().includes(query);
      return matchesSearch &&
        (direction === 'all' || item.direction === Number(direction)) &&
        (mode === 'all' || item.mode === mode);
    });
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    forkJoin({
      movements: this.service.getAll(),
      documents: this.documentService.getAll()
    }).pipe(finalize(() => this.loading.set(false))).subscribe({
      next: result => {
        this.movements.set(result.movements.filter(item => !item.isDeleted));
        this.documents.set(result.documents.filter(item => !item.isDeleted));
      },
      error: error => this.error.set(
        error.error?.message || error.message || 'Unable to load document movements.'
      )
    });
  }

  documentName(documentId: number | null): string {
    if (documentId === null) return 'Unlinked legacy record';
    return this.documents().find(item => item.documentId === documentId)?.fileName
      ?? `Document #${documentId}`;
  }

  directionName(direction: number): string {
    if (direction === 1) return 'Inward';
    if (direction === 2) return 'Outward';
    return 'Unknown';
  }

  openCreate(): void {
    this.selectedMovement.set(null);
    this.dialogOpen.set(true);
  }

  openEdit(item: DocumentMovementResponseDto): void {
    this.selectedMovement.set(item);
    this.dialogOpen.set(true);
  }

  closeDialog(): void {
    this.dialogOpen.set(false);
    this.selectedMovement.set(null);
  }

  onSaved(): void {
    const editing = this.selectedMovement() !== null;
    this.closeDialog();
    this.notice.set(editing ? 'Document movement updated.' : 'Document movement created.');
    this.load();
  }

  deleteMovement(item: DocumentMovementResponseDto): void {
    if (this.deleting() || !window.confirm('Delete this document movement?')) return;
    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');
    this.service.delete(item.documentMovementId)
      .pipe(finalize(() => this.deleting.set(false)))
      .subscribe({
        next: deleted => {
          if (!deleted) {
            this.error.set('Unable to delete document movement.');
            return;
          }
          this.notice.set('Document movement deleted.');
          this.load();
        },
        error: error => this.error.set(
          error.error?.message || error.message || 'Unable to delete document movement.'
        )
      });
  }
}
