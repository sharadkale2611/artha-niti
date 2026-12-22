import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  finalize,
  TimeoutError,
  timeout
} from 'rxjs';

//import { TaxRateService } from '../../services/tax-rate.service';
import { TaxRateService } from '../../../../core/services/tax-rate.service';

import { TaxRateResponseDto } from '../../../../core/models/tax-rate.model';

import {
  TaxRateDialogComponent,
  TaxRateDialogMode,
  TaxRateSaveData
} from '../tax-rate-dialog/tax-rate-dialog';

@Component({
  selector: 'app-tax-rate-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    TaxRateDialogComponent
  ],
  templateUrl: './tax-rate-list.html',
  styleUrl: './tax-rate-list.css'
})
export class TaxRateListComponent implements OnInit {

  private readonly taxRateService = inject(TaxRateService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  readonly Math = Math;

  taxRates: TaxRateResponseDto[] = [];

  searchText = '';
  selectedComponent = 'All';
  selectedStatus = 'Active';
  selectedRateRange = 'All';

  currentPage = 1;
  pageSize = 10;

  loading = false;
  saving = false;

  errorMessage = '';
  successMessage = '';
  dialogErrorMessage = '';

  showDialog = false;

  dialogMode: TaxRateDialogMode = 'create';

  selectedTaxRate: TaxRateResponseDto | null = null;

  pendingActions = new Set<number>();

  readonly components = [
    'All',
    'CGST',
    'SGST',
    'IGST',
    'UTGST',
    'CESS'
  ];

  ngOnInit(): void {
    this.loadTaxRates();

    const editParam = this.route.snapshot.queryParamMap.get('edit');
    if (editParam === null) return;

    const editId = Number(editParam);
    void this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { edit: null },
      queryParamsHandling: 'merge',
      replaceUrl: true
    });

    if (!Number.isSafeInteger(editId) || editId <= 0) {
      this.errorMessage = 'Invalid tax rate ID.';
      return;
    }

    this.openTaxRateDialogById(editId, 'edit');
  }

  loadTaxRates(): void {

    this.loading = true;
    this.errorMessage = '';

    this.taxRateService.getAll()
      .pipe(
        timeout({ first: 15000 }),
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({

        next: data => {
          this.taxRates = Array.isArray(data) ? data : [];
          this.currentPage = Math.min(
            this.currentPage,
            this.totalPages
          );
        },

        error: error => {
          this.errorMessage = this.describeError(
            error,
            'Unable to load tax rates.'
          );
        }

      });
  }

  get activeRates(): TaxRateResponseDto[] {
    return this.taxRates.filter(
      item => item.isActive && !item.isDeleted
    );
  }

  get inactiveRates(): TaxRateResponseDto[] {
    return this.taxRates.filter(
      item => !item.isActive && !item.isDeleted
    );
  }

  get standardRates(): string {
    const rates = [
      ...new Set(
        this.activeRates.map(item => Number(item.rate))
      )
    ].sort((a, b) => a - b);

    return rates.map(rate => `${rate}%`).join(', ') || '—';
  }

  get componentSummary(): string {
    const components = [
      ...new Set(
        this.activeRates.map(item => item.taxComponent)
      )
    ];

    return components.join(', ') || '—';
  }

  get filteredTaxRates(): TaxRateResponseDto[] {

    let result = this.taxRates.filter(
      item => !item.isDeleted
    );

    const search = this.searchText.trim().toLowerCase();

    if (search) {
      result = result.filter(item =>
        [
          item.taxName,
          item.taxComponent,
          item.taxType,
          item.description
        ].some(value =>
          value?.toLowerCase().includes(search)
        )
      );
    }

    if (this.selectedComponent !== 'All') {
      result = result.filter(
        item => item.taxComponent === this.selectedComponent
      );
    }

    if (this.selectedStatus === 'Active') {
      result = result.filter(item => item.isActive);
    } else if (this.selectedStatus === 'Inactive') {
      result = result.filter(item => !item.isActive);
    } else {
      result = result.filter(item => !item.isDeleted);
    }

    if (this.selectedRateRange === '0-5') {
      result = result.filter(
        item => item.rate <= 5
      );
    } else if (this.selectedRateRange === '5-12') {
      result = result.filter(
        item => item.rate > 5 && item.rate <= 12
      );
    } else if (this.selectedRateRange === '12-18') {
      result = result.filter(
        item => item.rate > 12 && item.rate <= 18
      );
    } else if (this.selectedRateRange === '18+') {
      result = result.filter(
        item => item.rate > 18
      );
    }

    return result;
  }

  get paginatedTaxRates(): TaxRateResponseDto[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredTaxRates.slice(
      start,
      start + this.pageSize
    );
  }

  get totalPages(): number {
    return Math.max(
      1,
      Math.ceil(this.filteredTaxRates.length / this.pageSize)
    );
  }

  onFilterChange(): void {
    this.currentPage = 1;
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedComponent = 'All';
    this.selectedStatus = 'Active';
    this.selectedRateRange = 'All';
    this.currentPage = 1;
  }

  onPageSizeChange(): void {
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

  openCreateDialog(): void {

    this.dialogMode = 'create';
    this.selectedTaxRate = null;
    this.dialogErrorMessage = '';
    this.showDialog = true;
  }

  openTaxRateDialog(
    item: TaxRateResponseDto,
    mode: 'edit' | 'view'
  ): void {
    this.openTaxRateDialogById(item.taxRateId, mode);
  }

  private openTaxRateDialogById(
    id: number,
    mode: 'edit' | 'view'
  ): void {
    this.dialogMode = mode;
    this.dialogErrorMessage = '';

    this.taxRateService.getById(id)
      .pipe(timeout({ first: 15000 }))
      .subscribe({

        next: data => {
          this.selectedTaxRate = data;
          this.showDialog = true;
          this.cdr.markForCheck();
        },

        error: error => {
          this.errorMessage = this.describeError(
            error,
            'Unable to load tax rate details.'
          );
        }

      });
  }

  openDetails(item: TaxRateResponseDto): void {
    this.router.navigate(
      [item.taxRateId],
      { relativeTo: this.route }
    );
  }

  closeDialog(): void {

    if (this.saving) {
      return;
    }

    this.showDialog = false;
    this.selectedTaxRate = null;
    this.dialogErrorMessage = '';
  }

  saveTaxRate(data: TaxRateSaveData): void {

    if (this.saving) {
      return;
    }

    this.saving = true;
    this.dialogErrorMessage = '';

    const isEdit =
      this.dialogMode === 'edit' &&
      this.selectedTaxRate !== null;

    const request = isEdit
      ? this.taxRateService.update(
          this.selectedTaxRate!.taxRateId,
          data
        )
      : this.taxRateService.create(
          data
        );

    request
      .pipe(
        finalize(() => {
          this.saving = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({

        next: () => {

          this.saving = false;

          this.closeDialog();

          this.successMessage = isEdit
            ? 'Tax rate updated successfully.'
            : 'Tax rate created successfully.';

          this.loadTaxRates();
        },

        error: error => {
          this.dialogErrorMessage = this.describeError(
            error,
            'Unable to save tax rate.'
          );
        }

      });
  }

  deleteTaxRate(item: TaxRateResponseDto): void {

    if (
      this.pendingActions.has(item.taxRateId) ||
      !confirm(`Delete ${item.taxName}?`)
    ) {
      return;
    }

    this.pendingActions.add(item.taxRateId);

    this.taxRateService.delete(item.taxRateId)
      .pipe(
        finalize(() => {
          this.pendingActions.delete(item.taxRateId);
          this.cdr.markForCheck();
        })
      )
      .subscribe({

        next: () => {
          this.successMessage = 'Tax rate deleted successfully.';
          this.loadTaxRates();
        },

        error: error => {
          this.errorMessage = this.describeError(
            error,
            'Unable to delete tax rate.'
          );
        }

      });
  }

  getStatus(item: TaxRateResponseDto): string {
    return item.isActive ? 'Active' : 'Inactive';
  }

  trackByTaxRateId(
    _index: number,
    item: TaxRateResponseDto
  ): number {
    return item.taxRateId;
  }

  private describeError(
    error: unknown,
    fallback: string
  ): string {

    if (error instanceof TimeoutError) {
      return 'The API did not respond within 15 seconds.';
    }

    if (error instanceof HttpErrorResponse) {

      if (error.status === 0) {
        return 'Could not connect to the API. Check backend and CORS configuration.';
      }

      const detail =
        error.error?.message || error.message;

      return `HTTP ${error.status}: ${detail}`;
    }

    return fallback;
  }
}