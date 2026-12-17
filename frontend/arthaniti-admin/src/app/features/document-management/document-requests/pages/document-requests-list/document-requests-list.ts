import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin, finalize } from 'rxjs';

import { DocumentChecklistService } from '../../../../../core/services/document-checklist.service';
import { DocumentRequestService } from '../../../../../core/services/document-request.service';
import type { DocumentChecklistResponseDto } from '../../../../../core/models/document-checklist.model';
import type { DocumentRequestResponseDto } from '../../../../../core/models/document-request.model';
import { DocumentRequestsDialog } from '../document-requests-dialog/document-requests-dialog';

@Component({
  selector: 'app-document-requests-list',
  standalone: true,
  imports: [CommonModule, FormsModule, DocumentRequestsDialog],
  templateUrl: './document-requests-list.html',
  styleUrl: './document-requests-list.css'
})
export class DocumentRequestsList implements OnInit {
  private readonly service = inject(DocumentRequestService);
  private readonly checklistService = inject(DocumentChecklistService);

  readonly requests = signal<DocumentRequestResponseDto[]>([]);
  readonly checklists = signal<DocumentChecklistResponseDto[]>([]);
  readonly loading = signal(false);
  readonly deleting = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  readonly search = signal('');
  readonly checklistFilter = signal('all');
  readonly statusFilter = signal('all');
  readonly dialogOpen = signal(false);
  readonly selectedRequest = signal<DocumentRequestResponseDto | null>(null);

  readonly totalRequests = computed(() => this.requests().length);
  readonly sentRequests = computed(() => this.requests().filter(item => item.status === 1).length);
  readonly partialRequests = computed(() => this.requests().filter(item => item.status === 2).length);
  readonly receivedRequests = computed(() => this.requests().filter(item => item.status === 3).length);

  readonly filteredRequests = computed(() => {
    const query = this.search().trim().toLowerCase();
    const checklistFilter = this.checklistFilter();
    const statusFilter = this.statusFilter();
    return this.requests().filter(item => {
      const checklistName = this.checklistName(item.checklistId);
      const status = this.statusName(item.status);
      const matchesSearch = !query ||
        `${item.clientId ?? ''} ${checklistName} ${item.requestedOn} ${status} ${item.reminderCount}`
          .toLowerCase().includes(query);
      const matchesChecklist = checklistFilter === 'all' ||
        item.checklistId === Number(checklistFilter);
      const matchesStatus = statusFilter === 'all' ||
        item.status === Number(statusFilter);
      return matchesSearch && matchesChecklist && matchesStatus;
    });
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    forkJoin({
      requests: this.service.getAll(),
      checklists: this.checklistService.getAll()
    }).pipe(finalize(() => this.loading.set(false))).subscribe({
      next: result => {
        this.requests.set(result.requests.filter(item => !item.isDeleted));
        this.checklists.set(result.checklists.filter(item => !item.isDeleted));
      },
      error: error => this.error.set(
        error.error?.message || error.message || 'Unable to load document requests.'
      )
    });
  }

  checklistName(checklistId: number): string {
    return this.checklists().find(item => item.documentChecklistId === checklistId)?.name
      ?? `Checklist #${checklistId}`;
  }

  statusName(status: number): string {
    if (status === 1) return 'Sent';
    if (status === 2) return 'Partial';
    if (status === 3) return 'Received';
    return 'Unknown';
  }

  openCreate(): void {
    this.selectedRequest.set(null);
    this.dialogOpen.set(true);
  }

  openEdit(item: DocumentRequestResponseDto): void {
    this.selectedRequest.set(item);
    this.dialogOpen.set(true);
  }

  closeDialog(): void {
    this.dialogOpen.set(false);
    this.selectedRequest.set(null);
  }

  onSaved(): void {
    const editing = this.selectedRequest() !== null;
    this.closeDialog();
    this.notice.set(editing ? 'Document request updated.' : 'Document request created.');
    this.load();
  }

  deleteRequest(item: DocumentRequestResponseDto): void {
    if (this.deleting() || !window.confirm('Delete this document request?')) return;
    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');
    this.service.delete(item.documentRequestId)
      .pipe(finalize(() => this.deleting.set(false)))
      .subscribe({
        next: deleted => {
          if (!deleted) {
            this.error.set('Unable to delete document request.');
            return;
          }
          this.notice.set('Document request deleted.');
          this.load();
        },
        error: error => this.error.set(
          error.error?.message || error.message || 'Unable to delete document request.'
        )
      });
  }
}
