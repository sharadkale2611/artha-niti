import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';

import { DocumentChecklistService } from '../../../../../core/services/document-checklist.service';

import type {
  DocumentChecklistResponseDto
} from '../../../../../core/models/document-checklist.model';

import {
  DocumentChecklistsDialog
} from '../document-checklists-dialog/document-checklists-dialog';

@Component({
  selector: 'app-document-checklists-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DocumentChecklistsDialog
  ],
  templateUrl: './document-checklists-list.html',
  styleUrls: ['./document-checklists-list.css']
})
export class DocumentChecklistsList implements OnInit {

  private readonly service = inject(DocumentChecklistService);
  private readonly router = inject(Router);

  readonly checklists = signal<DocumentChecklistResponseDto[]>([]);

  readonly loading = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly notice = signal('');

  readonly search = signal('');
  readonly statusFilter = signal('all');

  readonly dialogOpen = signal(false);

  readonly selectedChecklist =
    signal<DocumentChecklistResponseDto | null>(null);

  readonly totalChecklists = computed(
    () => this.checklists().length
  );

  readonly activeChecklists = computed(
    () => this.checklists().filter(x => x.isActive).length
  );

  readonly inactiveChecklists = computed(
    () => this.checklists().filter(x => !x.isActive).length
  );

  readonly filteredChecklists = computed(() => {

    const search = this.search().trim().toLowerCase();
    const status = this.statusFilter();

    return this.checklists().filter(item => {

      const matchesSearch =
        !search ||
        item.name.toLowerCase().includes(search) ||
        String(item.clientId ?? '').includes(search) ||
        String(item.serviceId ?? '').includes(search);

      const matchesStatus =
        status === 'all' ||
        (status === 'active' && item.isActive) ||
        (status === 'inactive' && !item.isActive);

      return matchesSearch && matchesStatus;
    });
  });

  ngOnInit(): void {
    this.loadChecklists();
  }

  loadChecklists(): void {

    this.loading.set(true);
    this.error.set('');

    this.service.getAll()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: response => {

          this.checklists.set(
            response.filter(x => !x.isDeleted)
          );

        },

        error: err => {

          this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to load document checklists.'
          );

        }

      });
  }

  openCreate(): void {

    this.selectedChecklist.set(null);
    this.dialogOpen.set(true);

  }

  openEdit(item: DocumentChecklistResponseDto): void {

    this.selectedChecklist.set(item);
    this.dialogOpen.set(true);

  }

  closeDialog(): void {

    this.dialogOpen.set(false);
    this.selectedChecklist.set(null);

  }

  onSaved(): void {

    const editing = this.selectedChecklist() !== null;

    this.closeDialog();

    this.notice.set(
      editing
        ? 'Checklist updated successfully.'
        : 'Checklist created successfully.'
    );

    this.loadChecklists();
  }

  openChecklistItems(
    item: DocumentChecklistResponseDto
  ): void {

    void this.router.navigate([
      '/document-management/document-checklist-items',
      item.documentChecklistId
    ]);

  }

  deleteChecklist(
    item: DocumentChecklistResponseDto
  ): void {

    if (this.deleting()) return;

    const confirmed = window.confirm(
      `Delete checklist "${item.name}"?`
    );

    if (!confirmed) return;

    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');

    this.service.delete(item.documentChecklistId)
      .pipe(
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: deleted => {

          if (!deleted) {
            this.error.set('Unable to delete checklist.');
            return;
          }

          this.notice.set(
            'Checklist deleted successfully.'
          );

          this.loadChecklists();

        },

        error: err => {

          this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to delete checklist.'
          );

        }

      });
  }
}