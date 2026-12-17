import {
  Component,
  OnInit,
  DestroyRef,
  inject,
  signal,
  computed
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, forkJoin, Subscription } from 'rxjs';

import {
  DocumentChecklistItemService
} from '../../../../../core/services/document-checklist-item.service';

import {
  DocumentChecklistService
} from '../../../../../core/services/document-checklist.service';

import {
  DocumentService
} from '../../../../../core/services/document.service';

import type {
  DocumentChecklistItemResponseDto
} from '../../../../../core/models/document-checklist-item.model';

import type {
  DocumentChecklistResponseDto
} from '../../../../../core/models/document-checklist.model';

import type {
  DocumentResponseDto
} from '../../../../../core/models/document.model';

import {
  DocumentChecklistItemsDialog
} from '../document-checklist-items-dialog/document-checklist-items-dialog';

@Component({
  selector: 'app-document-checklist-items-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DocumentChecklistItemsDialog
  ],
  templateUrl: './document-checklist-items-list.html',
  styleUrls: ['./document-checklist-items-list.css']
})
export class DocumentChecklistItemsList implements OnInit {

  private readonly service =
    inject(DocumentChecklistItemService);

  private readonly checklistService =
    inject(DocumentChecklistService);

  private readonly documentService =
    inject(DocumentService);

  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  private loadSubscription?: Subscription;

  readonly checklistId = signal(0);

  readonly checklistFilter = signal(0);

  readonly checklists =
    signal<DocumentChecklistResponseDto[]>([]);

  readonly checklist = computed(() =>
    this.checklists().find(
      x => x.documentChecklistId === this.checklistId()
    ) ?? null
  );

  readonly items =
    signal<DocumentChecklistItemResponseDto[]>([]);

  readonly documents =
    signal<DocumentResponseDto[]>([]);

  readonly loading = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly notice = signal('');

  readonly search = signal('');
  readonly statusFilter = signal('all');

  readonly dialogOpen = signal(false);

  readonly selectedItem =
    signal<DocumentChecklistItemResponseDto | null>(null);

  readonly canCreate = computed(() => {

    const id = this.checklistId() || this.checklistFilter();

    return this.checklists().some(x =>
      x.isActive &&
      (id === 0 || x.documentChecklistId === id)
    );

  });

  readonly scopedItems = computed(() => {

    const id = this.checklistId() || this.checklistFilter();

    return this.items().filter(
      x => id === 0 || x.checklistId === id
    );

  });

  readonly totalItems = computed(
    () => this.scopedItems().length
  );

  readonly receivedItems = computed(
    () => this.scopedItems().filter(x => x.isReceived).length
  );

  readonly pendingItems = computed(
    () => this.scopedItems().filter(x => !x.isReceived).length
  );

  readonly completionPercentage = computed(() => {

    const total = this.totalItems();

    return total === 0
      ? 0
      : Math.round(this.receivedItems() / total * 100);

  });

  readonly filteredItems = computed(() => {

    const search = this.search().trim().toLowerCase();
    const status = this.statusFilter();

    return this.scopedItems().filter(item => {

      const matchesSearch =
        !search ||
        item.title.toLowerCase().includes(search) ||
        this.getChecklistName(item.checklistId)
          .toLowerCase().includes(search) ||
        this.getDocumentName(item.documentId)
          .toLowerCase().includes(search);

      const matchesStatus =
        status === 'all' ||
        (status === 'received' && item.isReceived) ||
        (status === 'pending' && !item.isReceived);

      return matchesSearch && matchesStatus;

    });

  });

  ngOnInit(): void {

    this.route.paramMap
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(params => {

        this.loadSubscription?.unsubscribe();

        const rawId = params.get('checklistId');
        const id = rawId === null ? 0 : Number(rawId);

        this.closeDialog();

        this.items.set([]);
        this.checklists.set([]);
        this.documents.set([]);

        this.error.set('');
        this.notice.set('');

        if (
          rawId !== null &&
          (!Number.isSafeInteger(id) || id <= 0)
        ) {

          this.checklistId.set(0);
          this.checklistFilter.set(0);
          this.error.set('Invalid checklist ID.');

          return;
        }

        this.checklistId.set(id);
        this.checklistFilter.set(id);

        this.loadData();

      });
  }

  loadData(): void {

    this.loadSubscription?.unsubscribe();

    const id = this.checklistId();

    this.loading.set(true);
    this.error.set('');

    this.loadSubscription = forkJoin({

      checklists: this.checklistService.getAll(),

      items: id > 0
        ? this.service.getByChecklist(id)
        : this.service.getAll(),

      documents: this.documentService.getAll()

    })
    .pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading.set(false))
    )
    .subscribe({

      next: response => {

        const checklists = response.checklists.filter(
          x => !x.isDeleted
        );

        this.checklists.set(checklists);

        if (
          id > 0 &&
          !checklists.some(x => x.documentChecklistId === id)
        ) {

          this.items.set([]);
          this.documents.set([]);

          this.error.set('Checklist not found.');

          return;
        }

        this.items.set(
          response.items.filter(x =>
            !x.isDeleted &&
            (id === 0 || x.checklistId === id)
          )
        );

        this.documents.set(
          response.documents.filter(x => !x.isDeleted)
        );

      },

      error: err => {

        this.error.set(
          err.error?.message ||
          err.message ||
          'Unable to load checklist items.'
        );

      }

    });
  }

  getChecklistName(checklistId: number): string {

    return this.checklists().find(
      x => x.documentChecklistId === checklistId
    )?.name ?? `Checklist #${checklistId}`;

  }

  getDocumentName(documentId: number | null): string {

    if (documentId === null) return 'Not Linked';

    return this.documents().find(
      x => x.documentId === documentId
    )?.fileName ?? `Document #${documentId}`;

  }

  openCreate(): void {

    if (!this.canCreate() || this.loading()) return;

    this.selectedItem.set(null);
    this.dialogOpen.set(true);

  }

  openEdit(item: DocumentChecklistItemResponseDto): void {

    this.selectedItem.set(item);
    this.dialogOpen.set(true);

  }

  closeDialog(): void {

    this.dialogOpen.set(false);
    this.selectedItem.set(null);

  }

  onSaved(): void {

    const editing = this.selectedItem() !== null;

    this.closeDialog();

    this.notice.set(
      editing
        ? 'Checklist item updated successfully.'
        : 'Checklist item created successfully.'
    );

    this.loadData();

  }

  deleteItem(item: DocumentChecklistItemResponseDto): void {

    if (this.deleting()) return;

    const confirmed = window.confirm(
      `Delete checklist item "${item.title}"?`
    );

    if (!confirmed) return;

    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');

    this.service.delete(item.documentChecklistItemId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: deleted => {

          if (!deleted) {

            this.error.set('Unable to delete checklist item.');

            return;
          }

          this.notice.set(
            'Checklist item deleted successfully.'
          );

          this.loadData();

        },

        error: err => {

          this.error.set(
            err.error?.message ||
            err.message ||
            'Unable to delete checklist item.'
          );

        }

      });
  }

  goBack(): void {

    void this.router.navigate([
      '/document-management/document-checklists'
    ]);

  }
}