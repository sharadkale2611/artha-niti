import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs';
import { GSTReviewService } from '../../../../core/services/gst-review.service';
import { GSTReview, GSTReviewRequest } from '../../../../core/models/gst-review.model';
import { GSTReviewDialogComponent } from '../gst-review-dialog/gst-review-dialog';

@Component({
  selector: 'app-gst-review-list',
  standalone: true,
  imports: [CommonModule, FormsModule, GSTReviewDialogComponent],
  templateUrl: './gst-review-list.html',
  styleUrl: './gst-review-list.css'
})
export class GSTReviewListComponent implements OnInit {
  private readonly service = inject(GSTReviewService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  readonly Math = Math;

  reviews: GSTReview[] = [];
  searchText = '';
  decisionFilter = 'All';
  levelFilter = 'All';
  clientFilter = 'All';
  sortField: 'assignedAt' | 'dueDate' | 'clientName' = 'assignedAt';
  sortDirection: 'asc' | 'desc' = 'desc';
  currentPage = 1;
  pageSize = 10;
  loading = false;
  saving = false;
  showDialog = false;
  dialogMode: 'create' | 'edit' = 'create';
  selectedReview: GSTReview | null = null;
  errorMessage = '';
  successMessage = '';
  dialogErrorMessage = '';
  pendingActions = new Set<number>();

  ngOnInit(): void {
    this.loadReviews();
  }

  loadReviews(): void {
    this.loading = true;
    this.errorMessage = '';
    this.service.getAll().pipe(finalize(() => {
      this.loading = false;
      this.cdr.markForCheck();
    })).subscribe({
      next: response => {
        this.reviews = (response.data ?? []).filter(x => !x.isDeleted);
        this.currentPage = Math.min(this.currentPage, this.totalPages);
      },
      error: error => this.errorMessage = error?.error?.message || 'Unable to load GST reviews.'
    });
  }

  get totalReviews(): number { return this.reviews.length; }
  get pendingReviews(): number { return this.reviews.filter(x => x.decision === 'Pending').length; }
  get approvedReviews(): number { return this.reviews.filter(x => x.decision === 'Approved').length; }
  get rejectedReviews(): number { return this.reviews.filter(x => x.decision === 'Rejected').length; }
  get clientOptions(): string[] {
    return [...new Set(this.reviews.map(x => x.clientName).filter((x): x is string => !!x))].sort();
  }

  get filteredReviews(): GSTReview[] {
    const search = this.searchText.trim().toLowerCase();
    let result = this.reviews.filter(x => {
      const matchesSearch = !search || [
        x.clientName, x.gstReturn, x.returnPeriod, x.reviewerName, x.reviewLevel, x.decision
      ].some(value => value?.toLowerCase().includes(search));
      return matchesSearch
        && (this.decisionFilter === 'All' || x.decision === this.decisionFilter)
        && (this.levelFilter === 'All' || x.reviewLevel === this.levelFilter)
        && (this.clientFilter === 'All' || x.clientName === this.clientFilter);
    });
    result = [...result].sort((a, b) => {
      const av = this.sortField === 'clientName' ? (a.clientName ?? '') : (a[this.sortField] ?? '');
      const bv = this.sortField === 'clientName' ? (b.clientName ?? '') : (b[this.sortField] ?? '');
      const result = String(av).localeCompare(String(bv));
      return this.sortDirection === 'asc' ? result : -result;
    });
    return result;
  }

  get paginatedReviews(): GSTReview[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.filteredReviews.slice(start, start + this.pageSize);
  }

  get totalPages(): number { return Math.max(1, Math.ceil(this.filteredReviews.length / this.pageSize)); }

  onFilterChange(): void { this.currentPage = 1; }
  clearFilters(): void {
    this.searchText = ''; this.decisionFilter = 'All'; this.levelFilter = 'All';
    this.clientFilter = 'All'; this.currentPage = 1;
  }
  onPageSizeChange(): void { this.currentPage = 1; }
  previousPage(): void { if (this.currentPage > 1) this.currentPage--; }
  nextPage(): void { if (this.currentPage < this.totalPages) this.currentPage++; }
  toggleSort(field: 'assignedAt' | 'dueDate' | 'clientName'): void {
    if (this.sortField === field) this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    else { this.sortField = field; this.sortDirection = 'asc'; }
  }

  openCreate(): void {
    this.dialogMode = 'create'; this.selectedReview = null;
    this.dialogErrorMessage = ''; this.showDialog = true;
  }

  openEdit(review: GSTReview): void {
    this.dialogMode = 'edit'; this.selectedReview = review;
    this.dialogErrorMessage = ''; this.showDialog = true;
  }

  openDetails(review: GSTReview): void {
    void this.router.navigate([review.gstReviewId], { relativeTo: this.route });
  }

  closeDialog(): void {
    if (!this.saving) { this.showDialog = false; this.selectedReview = null; this.dialogErrorMessage = ''; }
  }

  saveReview(data: GSTReviewRequest): void {
    if (this.saving) return;
    this.saving = true; this.dialogErrorMessage = '';
    const request = this.dialogMode === 'edit' && this.selectedReview
      ? this.service.update(this.selectedReview.gstReviewId, data)
      : this.service.create(data);
    request.pipe(finalize(() => { this.saving = false; this.cdr.markForCheck(); })).subscribe({
      next: () => {
        this.successMessage = this.dialogMode === 'edit' ? 'GST review updated successfully.' : 'GST review created successfully.';
        this.closeDialog(); this.loadReviews();
      },
      error: error => this.dialogErrorMessage = error?.error?.message || 'Unable to save GST review.'
    });
  }

  deleteReview(review: GSTReview): void {
    if (this.pendingActions.has(review.gstReviewId) || !confirm(`Delete the GST review for ${review.clientName ?? 'this client'}?`)) return;
    this.pendingActions.add(review.gstReviewId);
    this.service.delete(review.gstReviewId).pipe(finalize(() => {
      this.pendingActions.delete(review.gstReviewId); this.cdr.markForCheck();
    })).subscribe({
      next: () => { this.successMessage = 'GST review deleted successfully.'; this.loadReviews(); },
      error: error => this.errorMessage = error?.error?.message || 'Unable to delete GST review.'
    });
  }

  trackByReviewId(_index: number, item: GSTReview): number { return item.gstReviewId; }
  decisionClass(decision: string): string {
    return decision === 'Approved' ? 'approved' : decision === 'Rejected' ? 'rejected'
      : decision === 'ChangesRequested' ? 'changes' : 'pending';
  }
}
