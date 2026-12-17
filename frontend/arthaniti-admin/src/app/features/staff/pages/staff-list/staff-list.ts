import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize, TimeoutError, timeout } from 'rxjs';

import { StaffService } from '../../../../core/services/staff.service';
import { StaffCreateDto, StaffResponseDto, StaffUpdateDto } from '../../../../core/models/staff.model';
import { StaffDialogComponent, StaffDialogMode, StaffSaveData } from '../staff-dialog/staff-dialog';

@Component({
  selector: 'app-staff-list',
  standalone: true,
  imports: [CommonModule, FormsModule, StaffDialogComponent],
  templateUrl: './staff-list.html',
  styleUrl: './staff-list.css'
})
export class StaffListComponent implements OnInit {
  private readonly staffService = inject(StaffService);
  private readonly cdr = inject(ChangeDetectorRef);

  staff: StaffResponseDto[] = [];
  searchText = '';
  currentPage = 1;
  pageSize = 10;
  loading = false;
  saving = false;
  errorMessage = '';
  successMessage = '';
  dialogErrorMessage = '';
  showDialog = false;
  dialogMode: StaffDialogMode = 'create';
  selectedStaff: StaffResponseDto | null = null;
  pendingActions = new Set<number>();

  ngOnInit(): void { this.loadStaff(); }

  loadStaff(): void {
    this.loading = true;
    this.errorMessage = '';
    this.staffService.getAll().pipe(timeout({ first: 15000 }), finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({
      next: data => { this.staff = Array.isArray(data) ? data : []; this.currentPage = Math.min(this.currentPage, this.totalPages); },
      error: error => { this.errorMessage = this.describeError(error, 'Unable to load staff.'); }
    });
  }

  get filteredStaff(): StaffResponseDto[] {
    const search = this.searchText.trim().toLowerCase();
    if (!search) return this.staff;
    return this.staff.filter(item => [item.employeeCode, item.firstName, item.lastName, item.email, item.mobile].some(value => value?.toLowerCase().includes(search)));
  }

  get paginatedStaff(): StaffResponseDto[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.filteredStaff.slice(start, start + this.pageSize);
  }

  get totalPages(): number { return Math.max(1, Math.ceil(this.filteredStaff.length / this.pageSize)); }

  get nextEmployeeCode(): string {
    const nextNumber = this.staff
      .map(item => /^EMP-(\d+)$/i.exec(item.employeeCode)?.[1])
      .map(value => value ? Number(value) : 0)
      .reduce((max, value) => Math.max(max, value), 0) + 1;

    return `EMP-${String(nextNumber).padStart(4, '0')}`;
  }

  onSearchChange(): void { this.currentPage = 1; }
  onPageSizeChange(): void { this.currentPage = 1; }
  previousPage(): void { if (this.currentPage > 1) this.currentPage--; }
  nextPage(): void { if (this.currentPage < this.totalPages) this.currentPage++; }

  openCreateDialog(): void { this.dialogMode = 'create'; this.selectedStaff = null; this.dialogErrorMessage = ''; this.showDialog = true; }

  openStaffDialog(item: StaffResponseDto, mode: 'edit' | 'view'): void {
    this.dialogMode = mode;
    this.dialogErrorMessage = '';
    this.staffService.getById(item.staffId).pipe(timeout({ first: 15000 })).subscribe({
      next: data => { this.selectedStaff = data; this.showDialog = true; },
      error: error => { this.errorMessage = this.describeError(error, 'Unable to load staff details.'); }
    });
  }

  closeDialog(): void { if (!this.saving) { this.showDialog = false; this.selectedStaff = null; this.dialogErrorMessage = ''; } }

  saveStaff(data: StaffSaveData): void {
    if (this.saving) return;
    this.saving = true;
    this.dialogErrorMessage = '';
    const request = this.dialogMode === 'edit' && this.selectedStaff
      ? this.staffService.update(this.selectedStaff.staffId, data as StaffUpdateDto)
      : this.staffService.create(data as StaffCreateDto);
    request.pipe(finalize(() => { this.saving = false; this.cdr.markForCheck(); })).subscribe({
      next: () => {
        // Allow closeDialog() to close the dialog before finalize() resets the saving state.
        this.saving = false;
        this.closeDialog();
        this.loadStaff();
        this.successMessage = this.dialogMode === 'edit' ? 'Staff updated successfully.' : 'Staff created successfully.';
      },
      error: error => { this.dialogErrorMessage = this.describeError(error, 'Unable to save staff.'); }
    });
  }

  deleteStaff(item: StaffResponseDto): void {
    if (this.pendingActions.has(item.staffId) || !confirm(`Delete ${this.staffName(item)}? This will remove the staff member from the list.`)) return;
    this.pendingActions.add(item.staffId);
    this.staffService.delete(item.staffId).pipe(finalize(() => { this.pendingActions.delete(item.staffId); this.cdr.markForCheck(); })).subscribe({
      next: () => { this.successMessage = 'Staff deleted successfully.'; this.loadStaff(); },
      error: error => { this.errorMessage = this.describeError(error, 'Unable to delete staff.'); }
    });
  }

  staffName(item: StaffResponseDto): string { return `${item.firstName} ${item.lastName}`.trim(); }
  trackByStaffId(_index: number, item: StaffResponseDto): number { return item.staffId; }

  private describeError(error: unknown, fallback: string): string {
    if (error instanceof TimeoutError) return 'The API did not respond within 15 seconds. Check that the backend is running.';
    if (error instanceof HttpErrorResponse) {
      if (error.status === 0) return 'Could not connect to the API. Check the backend, HTTPS certificate and CORS configuration.';
      const detail = error.error?.message || error.message;
      return `The API returned HTTP ${error.status}${detail ? `: ${detail}` : '.'}`;
    }
    return fallback;
  }
}
