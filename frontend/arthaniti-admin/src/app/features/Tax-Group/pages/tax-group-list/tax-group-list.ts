
import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { TaxGroupService } from '../../../../core/services/tax-group.service';
import { TaxGroupResponseDto } from '../../../../core/models/tax-group.model';
import { TaxGroupDialog } from '../tax-group-dialog/tax-group-dialog';
@Component({
  selector: 'app-tax-group-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TaxGroupDialog],
  templateUrl: './tax-group-list.html',
  styleUrl: './tax-group-list.css'
})
export class TaxGroupList implements OnInit {

  private readonly service = inject(TaxGroupService);

  readonly Math = Math;

  // Signals
  readonly groups = signal<TaxGroupResponseDto[]>([]);
  readonly loading = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly notice = signal('');

  readonly search = signal('');
  readonly statusFilter = signal('all');

  readonly dialogOpen = signal(false);
  readonly selectedGroup = signal<TaxGroupResponseDto | null>(null);
  readonly dialogMode = signal<'create' | 'edit' | 'view'>('create');

  // Pagination
  readonly page = signal(1);
  readonly pageSize = signal(10);

  // Summary Cards
  readonly totalGroups = computed(() => this.groups().length);

  readonly activeGroups = computed(() =>
    this.groups().filter(item => item.isActive).length
  );

  readonly inactiveGroups = computed(() =>
    this.groups().filter(item => !item.isActive).length
  );

  readonly effectiveGroups = computed(() => {
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    return this.groups().filter(item => {
      if (!item.isActive) return false;

      const from = item.effectiveFrom
        ? new Date(item.effectiveFrom)
        : null;

      const to = item.effectiveTo
        ? new Date(item.effectiveTo)
        : null;

      if (from) from.setHours(0, 0, 0, 0);
      if (to) to.setHours(0, 0, 0, 0);

      return (!from || from <= today) &&
             (!to || to >= today);
    }).length;
  });

  // Search and Status Filter
  readonly filteredGroups = computed(() => {
    const query = this.search().trim().toLowerCase();
    const statusFilter = this.statusFilter();

    return this.groups().filter(item => {

      const matchesSearch = !query ||
        `${item.groupName} ${item.description ?? ''}`
          .toLowerCase()
          .includes(query);

      const matchesStatus = statusFilter === 'all' ||
        (statusFilter === 'active' && item.isActive) ||
        (statusFilter === 'inactive' && !item.isActive);

      return matchesSearch && matchesStatus;
    });
  });

  // Pagination
  readonly totalPages = computed(() =>
    Math.max(1, Math.ceil(
      this.filteredGroups().length / this.pageSize()
    ))
  );

  readonly pagedGroups = computed(() => {
    const currentPage = Math.min(this.page(), this.totalPages());
    const startIndex = (currentPage - 1) * this.pageSize();

    return this.filteredGroups().slice(
      startIndex,
      startIndex + this.pageSize()
    );
  });

  ngOnInit(): void {
    this.load();
  }

  // GET ALL TAX GROUPS
  load(): void {
    this.loading.set(true);
    this.error.set('');

    this.service.getAll()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: result => {
          this.groups.set(
            result.filter(item => !item.isDeleted)
          );

          if (this.page() > this.totalPages()) {
            this.page.set(this.totalPages());
          }
        },
        error: error => {
          this.error.set(
            error.error?.message ||
            error.message ||
            'Unable to load tax groups.'
          );
        }
      });
  }

  // OPEN CREATE DIALOG
  openCreate(): void {
    this.selectedGroup.set(null);
    this.dialogMode.set('create');
    this.dialogOpen.set(true);
  }

  // OPEN EDIT DIALOG
  openEdit(item: TaxGroupResponseDto): void {
    this.selectedGroup.set(item);
    this.dialogMode.set('edit');
    this.dialogOpen.set(true);
  }

  // OPEN VIEW DETAILS
  openView(item: TaxGroupResponseDto): void {
    this.selectedGroup.set(item);
    this.dialogMode.set('view');
    this.dialogOpen.set(true);
  }

  // CLOSE DIALOG
  closeDialog(): void {
    this.dialogOpen.set(false);
    this.selectedGroup.set(null);
    this.dialogMode.set('create');
  }

  // AFTER CREATE / UPDATE
  onSaved(): void {
    const editing = this.dialogMode() === 'edit';

    this.closeDialog();

    this.notice.set(
      editing
        ? 'Tax group updated successfully.'
        : 'Tax group created successfully.'
    );

    this.load();
  }

  // SOFT DELETE
  deleteGroup(item: TaxGroupResponseDto): void {

    if (this.deleting()) return;

    if (!window.confirm(
      `Are you sure you want to delete "${item.groupName}"?`
    )) {
      return;
    }

    this.deleting.set(true);
    this.error.set('');
    this.notice.set('');

    this.service.delete(item.taxGroupId)
      .pipe(finalize(() => this.deleting.set(false)))
      .subscribe({
        next: deleted => {

          if (!deleted) {
            this.error.set('Unable to delete tax group.');
            return;
          }

          this.notice.set(
            'Tax group deleted successfully.'
          );

          this.load();
        },
        error: error => {
          this.error.set(
            error.error?.message ||
            error.message ||
            'Unable to delete tax group.'
          );
        }
      });
  }

  // CLEAR FILTERS
  clearFilters(): void {
    this.search.set('');
    this.statusFilter.set('all');
    this.page.set(1);
  }

  // PREVIOUS PAGE
  previousPage(): void {
    if (this.page() > 1) {
      this.page.update(value => value - 1);
    }
  }

  // NEXT PAGE
  nextPage(): void {
    if (this.page() < this.totalPages()) {
      this.page.update(value => value + 1);
    }
  }

  // CHANGE PAGE SIZE
  changePageSize(value: number | string): void {
    this.pageSize.set(Number(value));
    this.page.set(1);
  }

  // EXPORT CSV
  exportGroups(): void {
    const data = this.filteredGroups();

    if (!data.length) {
      this.error.set('No tax groups available to export.');
      return;
    }

    const headers = [
      'Tax Group ID',
      'Group Name',
      'Description',
      'Effective From',
      'Effective To',
      'Status'
    ];

    const rows = data.map(item => [
      item.taxGroupId,
      item.groupName,
      item.description ?? '',
      item.effectiveFrom ?? '',
      item.effectiveTo ?? '',
      item.isActive ? 'Active' : 'Inactive'
    ]);

    const csv = [
      headers,
      ...rows
    ].map(row =>
      row.map(value =>
        `"${String(value).replace(/"/g, '""')}"`
      ).join(',')
    ).join('\n');

    const blob = new Blob(
      ['\uFEFF' + csv],
      { type: 'text/csv;charset=utf-8;' }
    );

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');

    link.href = url;
    link.download = 'TaxGroups.csv';
    link.click();

    URL.revokeObjectURL(url);
  }
}
