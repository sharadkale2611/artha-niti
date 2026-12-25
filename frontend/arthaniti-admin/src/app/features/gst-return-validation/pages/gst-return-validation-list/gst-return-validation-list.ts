
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';

import { GSTReturnValidationService } from '../../../../core/services/gst-return-validation.service';

import {
  GSTReturnValidationCreateDto,
  GSTReturnValidationResponseDto,
  GSTReturnValidationUpdateDto
} from '../../../../core/models/gst-return-validation.model';

// import { GstReturnValidationDialogComponent } from '../../../gst-return-validation/pages/gst-return-validation-dialog';
import { GstReturnValidationDialogComponent }
  from '../../../gst-return-validation/pages/gst-return-validation-dialog/gst-return-validation-dialog';
@Component({
  selector: 'app-gst-return-validation-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GstReturnValidationDialogComponent
  ],
  templateUrl: './gst-return-validation-list.html',
  styleUrl: './gst-return-validation-list.css'
})
export class GstReturnValidationListComponent implements OnInit {

  private readonly service = inject(GSTReturnValidationService);

  records: GSTReturnValidationResponseDto[] = [];

  searchText = '';
  selectedSeverity = 'All';

  loading = false;
  errorMessage = '';

  dialogVisible = false;
  selectedRecord: GSTReturnValidationResponseDto | null = null;

  ngOnInit(): void {
    this.loadData();
  }

  // GET ALL
  loadData(): void {
    this.loading = true;
    this.errorMessage = '';

    this.service.getAll().subscribe({
      next: (response) => {
        this.records = response ?? [];
        this.loading = false;
      },
      error: (error: HttpErrorResponse | Error) => {
        this.loading = false;
        this.errorMessage = this.getErrorMessage(error);
      }
    });
  }

  // SEARCH AND FILTER
  get filteredRecords(): GSTReturnValidationResponseDto[] {
    const search = this.searchText.toLowerCase().trim();

    return this.records.filter(record => {

      const matchesSearch =
        !search ||
        record.errorCode?.toLowerCase().includes(search) ||
        record.errorMessage?.toLowerCase().includes(search) ||
        record.severity?.toLowerCase().includes(search) ||
        record.sourceReference?.toLowerCase().includes(search) ||
        String(record.gstReturnId).includes(search);

      const matchesSeverity =
        this.selectedSeverity === 'All' ||
        record.severity?.toLowerCase() ===
          this.selectedSeverity.toLowerCase();

      return !!matchesSearch && matchesSeverity && !record.isDeleted;
    });
  }

  // SUMMARY COUNTS
  get totalRecords(): number {
    return this.records.filter(record => !record.isDeleted).length;
  }

  get highCount(): number {
    return this.records.filter(
      record => !record.isDeleted &&
        record.severity?.toLowerCase() === 'high'
    ).length;
  }

  get mediumCount(): number {
    return this.records.filter(
      record => !record.isDeleted &&
        record.severity?.toLowerCase() === 'medium'
    ).length;
  }

  get lowCount(): number {
    return this.records.filter(
      record => !record.isDeleted &&
        record.severity?.toLowerCase() === 'low'
    ).length;
  }

  get criticalCount(): number {
    return this.records.filter(
      record => !record.isDeleted &&
        record.severity?.toLowerCase() === 'critical'
    ).length;
  }

  // OPEN ADD DIALOG
  openAddDialog(): void {
    this.selectedRecord = null;
    this.dialogVisible = true;
  }

  // OPEN EDIT DIALOG
  openEditDialog(record: GSTReturnValidationResponseDto): void {
    this.selectedRecord = record;
    this.dialogVisible = true;
  }

  // CLOSE DIALOG
  closeDialog(): void {
    this.dialogVisible = false;
    this.selectedRecord = null;
  }

  // CREATE / UPDATE
  handleSave(event: {
    id?: number;
    dto: GSTReturnValidationCreateDto | GSTReturnValidationUpdateDto;
  }): void {

    this.loading = true;

    if (event.id) {
      this.service.update(
        event.id,
        event.dto as GSTReturnValidationUpdateDto
      ).subscribe({
        next: () => {
          this.closeDialog();
          this.loadData();
        },
        error: (error: HttpErrorResponse | Error) => {
          this.loading = false;
          this.errorMessage = this.getErrorMessage(error);
        }
      });
    } else {
      this.service.create(
        event.dto as GSTReturnValidationCreateDto
      ).subscribe({
        next: () => {
          this.closeDialog();
          this.loadData();
        },
        error: (error: HttpErrorResponse | Error) => {
          this.loading = false;
          this.errorMessage = this.getErrorMessage(error);
        }
      });
    }
  }

  // DELETE
  deleteRecord(record: GSTReturnValidationResponseDto): void {

    const confirmed = window.confirm(
      `Are you sure you want to delete validation record #${record.gstReturnValidationId}?`
    );

    if (!confirmed) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.service.delete(record.gstReturnValidationId).subscribe({
      next: () => {
        this.loadData();
      },
      error: (error: HttpErrorResponse | Error) => {
        this.loading = false;
        this.errorMessage = this.getErrorMessage(error);
      }
    });
  }

  // SEVERITY CLASS
  getSeverityClass(severity: string): string {
    switch (severity?.toLowerCase()) {
      case 'critical':
        return 'critical';
      case 'high':
        return 'high';
      case 'medium':
        return 'medium';
      case 'low':
        return 'low';
      default:
        return 'default';
    }
  }

  private getErrorMessage(error: HttpErrorResponse | Error): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message ||
        error.error?.title ||
        error.message ||
        'Something went wrong.';
    }

    return error.message || 'Something went wrong.';
  }
}
