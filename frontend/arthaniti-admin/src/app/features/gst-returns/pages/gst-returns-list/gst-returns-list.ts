
import { CommonModule } from '@angular/common';
import {
  Component,
  OnInit,
  DestroyRef,
  inject,
  signal
} from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { GSTReturnDialogComponent } from '../gst-return-dialog/gst-return-dialog';
import { GSTReturnService } from '../../../../core/services/gst-return.service';
import { GSTReturn } from '../../../../core/models/gst-return.model';
@Component({
  selector: 'app-gst-returns-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GSTReturnDialogComponent
  ],
  templateUrl: './gst-returns-list.html',
  styleUrl: './gst-returns-list.css'
})
export class GSTReturnsListComponent implements OnInit {

  private readonly service = inject(GSTReturnService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  readonly returns = signal<GSTReturn[]>([]);
  readonly loading = signal(false);
  readonly deletingId = signal<number | null>(null);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  searchText = '';
  selectedStatus = 'all';

  currentPage = 1;
  readonly pageSize = 10;

  ngOnInit(): void {
    this.loadReturns();
  }

  // ==========================================
  // LOAD GST RETURNS
  // ==========================================

  loadReturns(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.service.getAll()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: response => {
          const data = response?.data;

          this.returns.set(
            Array.isArray(data)
              ? data.filter(item => item.isActive !== false)
              : []
          );

          this.currentPage = 1;
        },
        error: error => {
          console.error('GST Returns API Error:', error);

          this.errorMessage.set(
            error?.error?.message ||
            error?.message ||
            'Unable to load GST Returns. Please try again.'
          );
        }
      });
  }
    // ==========================================
    // GST RETURN DIALOG
    // ==========================================

    selectedReturnId: number | null = null;

    closeDialog(): void {
    this.selectedReturnId = null;
    }

    onReturnSaved(): void {
    this.selectedReturnId = null;
    this.successMessage.set('GST Return saved successfully.');
    this.loadReturns();
    }
  // ==========================================
  // SEARCH AND FILTER
  // ==========================================

  get filteredReturns(): GSTReturn[] {
    const search = this.searchText.trim().toLowerCase();

    return this.returns().filter(item => {

      const matchesSearch =
        !search ||
        String(item.gstReturnId).includes(search) ||
        String(item.clientId).includes(search) ||
        item.returnType.toLowerCase().includes(search) ||
        item.returnPeriod.toLowerCase().includes(search);

      const matchesStatus =
        this.selectedStatus === 'all' ||
        item.returnStatus.toLowerCase() ===
          this.selectedStatus.toLowerCase();

      return matchesSearch && matchesStatus;
    });
  }
  get draftCount(): number {
    return this.returns().filter(
        r => r.returnStatus.toLowerCase() === 'draft'
    ).length;
    }

    get approvedCount(): number {
    return this.returns().filter(
        r => r.returnStatus.toLowerCase() === 'approved'
    ).length;
    }

    get filedCount(): number {
    return this.returns().filter(
        r => r.returnStatus.toLowerCase() === 'filed'
    ).length;
    }

  get paginatedReturns(): GSTReturn[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredReturns.slice(
      start,
      start + this.pageSize
    );
  }

  get totalPages(): number {
    return Math.max(
      1,
      Math.ceil(this.filteredReturns.length / this.pageSize)
    );
  }

  get startRecord(): number {
    return this.filteredReturns.length === 0
      ? 0
      : (this.currentPage - 1) * this.pageSize + 1;
  }

  get endRecord(): number {
    return Math.min(
      this.currentPage * this.pageSize,
      this.filteredReturns.length
    );
  }

  onSearchChange(): void {
    this.currentPage = 1;
  }

  onStatusChange(): void {
    this.currentPage = 1;
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  // ==========================================
  // NAVIGATION
  // ==========================================

  addReturn(): void {
    this.router.navigate(
      ['/gst-management/gst-returns/add']
    );
  }

  editReturn(item: GSTReturn): void {
    if (item.returnStatus !== 'Draft') {
      this.errorMessage.set(
        'Only Draft GST Returns can be edited.'
      );
      return;
    }

    this.router.navigate(
      ['/gst-management/gst-returns/edit', item.gstReturnId]
    );
  }

  viewReturn(item: GSTReturn): void {
    this.router.navigate(
      ['/gst-management/gst-returns/view', item.gstReturnId]
    );
  }

  // ==========================================
  // DELETE GST RETURN
  // ==========================================

  deleteReturn(item: GSTReturn): void {

    if (item.returnStatus !== 'Draft') {
      this.errorMessage.set(
        'Only Draft GST Returns can be deleted.'
      );
      return;
    }

    const confirmed = confirm(
      `Are you sure you want to delete GST Return #${item.gstReturnId}?`
    );

    if (!confirmed) {
      return;
    }

    this.deletingId.set(item.gstReturnId);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.service.delete(item.gstReturnId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deletingId.set(null))
      )
      .subscribe({
        next: () => {
          this.successMessage.set(
            'GST Return deleted successfully.'
          );

          this.loadReturns();
        },
        error: error => {
          console.error('Delete GST Return Error:', error);

          this.errorMessage.set(
            error?.error?.message ||
            error?.message ||
            'Unable to delete GST Return.'
          );
        }
      });
  }

  // ==========================================
  // STATUS AND FORMATTING
  // ==========================================

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'draft':
        return 'status-draft';

      case 'prepared':
        return 'status-prepared';

      case 'submitted for review':
      case 'submittedforreview':
        return 'status-review';

      case 'approved':
        return 'status-approved';

      case 'filed':
        return 'status-filed';

      case 'rejected':
        return 'status-rejected';

      default:
        return 'status-default';
    }
  }

  formatAmount(value: number | null | undefined): string {
    return Number(value || 0).toLocaleString('en-IN', {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    });
  }

  formatDate(date: string | null): string {
    if (!date) {
      return '-';
    }

    return new Date(date).toLocaleDateString('en-IN');
  }

  trackByReturnId(
    index: number,
    item: GSTReturn
  ): number {
    return item.gstReturnId;
  }
}
