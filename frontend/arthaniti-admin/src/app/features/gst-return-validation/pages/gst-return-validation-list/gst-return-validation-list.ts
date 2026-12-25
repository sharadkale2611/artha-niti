
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { GSTReturnValidationService } from
  '../../../../core/services/gst-return-validation.service';

import { GSTReturnService } from
  '../../../../core/services/gst-return.service';

import { GSTReturnValidationResponseDto } from
  '../../../../core/models/gst-return-validation.model';

import { GSTReturn } from
  '../../../../core/models/gst-return.model';

import { GSTReturnValidationDialogComponent } from
  '../gst-return-validation-dialog/gst-return-validation-dialog';

@Component({
  selector: 'app-gst-return-validation-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GSTReturnValidationDialogComponent
  ],
  templateUrl: './gst-return-validation-list.html',
  styleUrl: './gst-return-validation-list.css'
})
export class GSTReturnValidationListComponent implements OnInit {

  private readonly validationService =
    inject(GSTReturnValidationService);

  private readonly gstReturnService =
    inject(GSTReturnService);

  records: GSTReturnValidationResponseDto[] = [];
  gstReturns: GSTReturn[] = [];

  loading = false;
  errorMessage = '';

  searchText = '';
  selectedSeverity = 'All';

  dialogVisible = false;
  isEditMode = false;

  selectedRecord: GSTReturnValidationResponseDto | null = null;

  ngOnInit(): void {
    this.loadGSTReturns();
    this.loadData();
  }

  // GET ALL GST RETURNS
  loadGSTReturns(): void {

    this.gstReturnService.getAll().subscribe({

      next: (response: any) => {

        let data =
          response?.data ??
          response?.result ??
          response?.items ??
          response?.results ??
          response?.records ??
          response ??
          [];

        if (!Array.isArray(data) && Array.isArray(data?.items)) {
          data = data.items;
        }

        this.gstReturns = Array.isArray(data) ? data : [];

      },

      error: (error) => {
        console.error('GST Returns API Error:', error);
      }

    });

  }

  // GET GST RETURN NAME BY ID
  getGSTReturnName(gstReturnId: number): string {

    const gstReturn = this.gstReturns.find(
      item => Number(item.gstReturnId) === Number(gstReturnId)
    );

    if (!gstReturn) {
      return 'N/A';
    }

    // Update returnName according to your actual GSTReturn model property.
    return (gstReturn as any).returnName ??
      (gstReturn as any).gstReturnName ??
      (gstReturn as any).returnType ??
      `GST Return #${gstReturnId}`;
  }

  // GET ALL VALIDATION RECORDS
  loadData(): void {

    this.loading = true;
    this.errorMessage = '';

    this.validationService.getAll().subscribe({

      next: (response: any) => {

        let data =
          response?.data ??
          response?.result ??
          response?.items ??
          response?.results ??
          response?.records ??
          [];

        if (!Array.isArray(data) && Array.isArray(data?.items)) {
          data = data.items;
        }

        this.records = Array.isArray(data)
          ? data.filter((record: GSTReturnValidationResponseDto) =>
              !record.isDeleted
            )
          : [];

        this.loading = false;

      },

      error: (error) => {

        console.error('GST Return Validation API Error:', error);

        this.errorMessage =
          error?.error?.message ??
          error?.error?.title ??
          'Unable to load GST Return Validation records.';

        this.loading = false;

      }

    });
  }

  // TOTAL RECORDS
  get totalRecords(): number {
    return this.records.length;
  }

  // CRITICAL COUNT
  get criticalCount(): number {
    return this.records.filter(
      record => record.severity?.toLowerCase() === 'critical'
    ).length;
  }

  // HIGH COUNT
  get highCount(): number {
    return this.records.filter(
      record => record.severity?.toLowerCase() === 'high'
    ).length;
  }

  // MEDIUM COUNT
  get mediumCount(): number {
    return this.records.filter(
      record => record.severity?.toLowerCase() === 'medium'
    ).length;
  }

  // LOW COUNT
  get lowCount(): number {
    return this.records.filter(
      record => record.severity?.toLowerCase() === 'low'
    ).length;
  }

  // SEARCH AND FILTER
  get filteredRecords(): GSTReturnValidationResponseDto[] {

    const search = this.searchText.trim().toLowerCase();

    return this.records.filter(record => {

      const gstReturnName =
        this.getGSTReturnName(record.gstReturnId).toLowerCase();

      const matchesSearch =
        !search ||
        String(record.gstReturnValidationId).includes(search) ||
        String(record.gstReturnId).includes(search) ||
        gstReturnName.includes(search) ||
        (record.errorCode ?? '').toLowerCase().includes(search) ||
        (record.errorMessage ?? '').toLowerCase().includes(search) ||
        (record.severity ?? '').toLowerCase().includes(search) ||
        (record.sourceReference ?? '').toLowerCase().includes(search);

      const matchesSeverity =
        this.selectedSeverity === 'All' ||
        record.severity?.toLowerCase() ===
          this.selectedSeverity.toLowerCase();

      return matchesSearch && matchesSeverity;

    });

  }

  // SEVERITY BADGE CLASS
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

  // OPEN ADD DIALOG
  openAddDialog(): void {

    this.isEditMode = false;
    this.selectedRecord = null;
    this.dialogVisible = true;

  }

  // OPEN EDIT DIALOG
  openEditDialog(record: GSTReturnValidationResponseDto): void {

    this.isEditMode = true;
    this.selectedRecord = { ...record };
    this.dialogVisible = true;

  }

  // CLOSE DIALOG
  closeDialog(): void {

    this.dialogVisible = false;
    this.selectedRecord = null;

  }

  // AFTER SUCCESSFUL CREATE / UPDATE
  handleSave(): void {

    this.closeDialog();
    this.loadData();

  }

  // DELETE RECORD
  deleteRecord(record: GSTReturnValidationResponseDto): void {

    const confirmed = confirm(
      `Are you sure you want to delete GST Return Validation #${record.gstReturnValidationId}?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';

    this.validationService.delete(
      record.gstReturnValidationId
    ).subscribe({

      next: () => {
        this.loadData();
      },

      error: (error) => {

        console.error('Delete validation error:', error);

        this.errorMessage =
          error?.error?.message ??
          error?.error?.title ??
          'Failed to delete GST Return Validation.';

      }

    });

  }

}
