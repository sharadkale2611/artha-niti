
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  GstRegistrationDialogComponent,
  GstRegistrationModel
} from '../client-gst-registration-dialog/client-gst-registration-dialog';

import { ClientGSTRegistrationService } from
  '../../../../core/services/client-gst-registration.service';

import {
  CreateClientGSTRegistration,
  UpdateClientGSTRegistration
} from '../../../../core/models/client-gst-registration.model';

@Component({
  selector: 'app-gst-registration-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GstRegistrationDialogComponent
  ],
  templateUrl: './client-gst-registration-list.html',
  styleUrls: ['./client-gst-registration-list.css']
})
export class GstRegistrationListComponent implements OnInit {

  registrations: GstRegistrationModel[] = [];

  searchText = '';
  stateFilter = '';
  typeFilter = '';
  statusFilter = '';

  pageSize = 10;
  loading = false;

  dialogOpen = false;
  editing = false;
  saving = false;

  errorMessage = '';
  dialogError = '';

  selectedRegistration: GstRegistrationModel | null = null;
  selectedIds = new Set<number>();

  // Three-dot action menu and View Details modal
  openMenuId: number | null = null;
  detailsOpen = false;

  constructor(
    private gstService: ClientGSTRegistrationService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadRegistrations();
  }

  // LOAD GST REGISTRATIONS
  loadRegistrations(): void {
    this.loading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.gstService.getAll().subscribe({
      next: response => {
        this.registrations = response.data || [];

        if (
          this.openMenuId !== null &&
          !this.registrations.some(
            item => item.gstRegistrationId === this.openMenuId
          )
        ) {
          this.openMenuId = null;
        }

        this.loading = false;
        this.cdr.markForCheck();
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ||
          'Unable to load GST registrations.';

        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  // FILTER REGISTRATIONS
  get filteredRegistrations(): GstRegistrationModel[] {
    const term = this.searchText.trim().toLowerCase();

    return this.registrations.filter(item => {
      const state = this.stateLabel(item.stateId);

      const textMatch =
        !term ||
        [
          item.gstin || '',
          item.legalName || '',
          item.tradeName || '',
          state
        ].some(value => value.toLowerCase().includes(term));

      const stateMatch =
        !this.stateFilter || state === this.stateFilter;

      const typeMatch =
        !this.typeFilter ||
        item.registrationType === this.typeFilter;

      const statusMatch =
        !this.statusFilter ||
        item.status === this.statusFilter;

      return textMatch &&
        stateMatch &&
        typeMatch &&
        statusMatch;

    }).slice(0, this.pageSize);
  }

  applyFilters(): void {
    // Filter getter updates automatically.
    this.cdr.markForCheck();
  }

  // AVAILABLE STATES
  get states(): string[] {
    return [
      ...new Set(
        this.registrations.map(item =>
          this.stateLabel(item.stateId)
        )
      )
    ].sort();
  }

  get totalCount(): number {
    return this.registrations.length;
  }

  get stateCount(): number {
    return new Set(
      this.registrations.map(item => item.stateId)
    ).size;
  }

  get activeCount(): number {
    return this.registrations.filter(
      item => item.status?.toLowerCase() === 'active'
    ).length;
  }

  get inactiveCount(): number {
    return this.registrations.length - this.activeCount;
  }

  get primaryCount(): number {
    return this.registrations.filter(
      item => item.isPrimary
    ).length;
  }

  get activePercent(): number {
    return this.registrations.length
      ? Math.round(
          this.activeCount / this.registrations.length * 100
        )
      : 0;
  }

  get allVisibleSelected(): boolean {
    return this.filteredRegistrations.length > 0 &&
      this.filteredRegistrations.every(
        item => this.selectedIds.has(
          item.gstRegistrationId || 0
        )
      );
  }

  // STATE NAME
  stateLabel(stateId: number): string {
    const registration = this.registrations.find(
      item => item.stateId === stateId && !!item.stateName
    );

    return registration?.stateName || `State ID: ${stateId}`;
  }

  // CLEAR FILTERS
  clearFilters(): void {
    this.searchText = '';
    this.stateFilter = '';
    this.typeFilter = '';
    this.statusFilter = '';
    this.cdr.markForCheck();
  }

  // THREE-DOT ACTION MENU
  toggleActionMenu(item: GstRegistrationModel): void {
    const id = item.gstRegistrationId;

    if (id === undefined || id === null) {
      return;
    }

    this.openMenuId = this.openMenuId === id ? null : id;
    this.cdr.markForCheck();
  }

  closeActionMenu(): void {
    this.openMenuId = null;
    this.cdr.markForCheck();
  }

  // VIEW DETAILS
  viewDetails(item: GstRegistrationModel): void {
    this.openMenuId = null;
    this.selectedRegistration = { ...item };
    this.detailsOpen = true;
    this.cdr.markForCheck();
  }

  closeDetails(): void {
    this.detailsOpen = false;
    this.selectedRegistration = null;
    this.cdr.markForCheck();
  }

  // OPEN CREATE DIALOG
  openCreate(): void {
    this.editing = false;
    this.selectedRegistration = null;
    this.dialogError = '';
    this.dialogOpen = true;
    this.cdr.markForCheck();
  }

  // OPEN EDIT DIALOG
  openEdit(item: GstRegistrationModel): void {
    this.openMenuId = null;
    this.editing = true;
    this.selectedRegistration = { ...item };
    this.dialogError = '';
    this.dialogOpen = true;
    this.cdr.markForCheck();
  }

  // CLOSE DIALOG
  closeDialog(): void {
    if (!this.saving) {
      this.dialogOpen = false;
      this.cdr.markForCheck();
    }
  }

  // CREATE OR UPDATE REGISTRATION
  saveRegistration(payload: GstRegistrationModel): void {
    this.saving = true;
    this.dialogError = '';
    this.cdr.markForCheck();

    const requestData: CreateClientGSTRegistration = {
      clientId: payload.clientId,
      gstin: payload.gstin,
      legalName: payload.legalName,
      tradeName: payload.tradeName || '',
      registrationType: payload.registrationType,
      registrationDate: payload.registrationDate || undefined,
      stateId: payload.stateId,
      isComposition: payload.isComposition,
      isReverseChargeApplicable:
        payload.isReverseChargeApplicable,
      filingFrequency: payload.filingFrequency || '',
      isPrimary: payload.isPrimary,
      status: payload.status
    };

    if (this.editing && payload.gstRegistrationId) {
      const updateData: UpdateClientGSTRegistration = {
        ...requestData
      };

      this.gstService.update(
        payload.gstRegistrationId,
        updateData
      ).subscribe({
        next: () => {
          this.saving = false;
          this.dialogOpen = false;
          this.loadRegistrations();
          this.cdr.markForCheck();
        },
        error: err => {
          this.saving = false;
          this.dialogError =
            err?.error?.message ||
            'Unable to update GST registration.';
          this.cdr.markForCheck();
        }
      });

    } else {
      this.gstService.create(requestData).subscribe({
        next: () => {
          this.saving = false;
          this.dialogOpen = false;
          this.loadRegistrations();
          this.cdr.markForCheck();
        },
        error: err => {
          this.saving = false;
          this.dialogError =
            err?.error?.message ||
            'Unable to create GST registration.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  // ACTIVATE / DEACTIVATE REGISTRATION
  toggleStatus(item: GstRegistrationModel): void {
    if (!item.gstRegistrationId) {
      return;
    }

    const newStatus =
      item.status?.toLowerCase() === 'active'
        ? 'Inactive'
        : 'Active';

    const confirmed = confirm(
      `Are you sure you want to ${
        newStatus === 'Active' ? 'activate' : 'deactivate'
      } GST registration ${item.gstin}?`
    );

    if (!confirmed) {
      return;
    }

    const updateData: UpdateClientGSTRegistration = {
      clientId: item.clientId,
      gstin: item.gstin,
      legalName: item.legalName,
      tradeName: item.tradeName || '',
      registrationType: item.registrationType,
      registrationDate: item.registrationDate || undefined,
      stateId: item.stateId,
      isComposition: item.isComposition,
      isReverseChargeApplicable: item.isReverseChargeApplicable,
      filingFrequency: item.filingFrequency || '',
      isPrimary: item.isPrimary,
      status: newStatus
    };

    this.gstService.update(
      item.gstRegistrationId,
      updateData
    ).subscribe({
      next: () => {
        this.loadRegistrations();
        this.cdr.markForCheck();
      },
      error: err => {
        this.errorMessage =
          err?.error?.message ||
          'Unable to update registration status.';
        this.cdr.markForCheck();
      }
    });
  }

  // DELETE REGISTRATION
  deleteRegistration(item: GstRegistrationModel): void {
    if (!item.gstRegistrationId) {
      return;
    }

    const confirmed = confirm(
      `Are you sure you want to delete GST registration ${item.gstin}?`
    );

    if (!confirmed) {
      return;
    }

    this.gstService.delete(
      item.gstRegistrationId
    ).subscribe({
      next: () => {
        this.selectedIds.delete(item.gstRegistrationId!);
        this.openMenuId = null;
        this.loadRegistrations();
        this.cdr.markForCheck();
      },
      error: err => {
        this.errorMessage =
          err?.error?.message ||
          'Unable to delete GST registration.';
        this.cdr.markForCheck();
      }
    });
  }

  // SELECT ONE REGISTRATION
  toggleOne(
    id: number | undefined,
    checked: boolean
  ): void {
    if (id === undefined) {
      return;
    }

    if (checked) {
      this.selectedIds.add(id);
    } else {
      this.selectedIds.delete(id);
    }

    this.cdr.markForCheck();
  }

  // SELECT ALL VISIBLE REGISTRATIONS
  toggleAll(checked: boolean): void {
    this.filteredRegistrations.forEach(item => {
      this.toggleOne(
        item.gstRegistrationId,
        checked
      );
    });

    this.cdr.markForCheck();
  }

  // EXPORT CSV
  exportCsv(): void {
    const rows = this.filteredRegistrations;

    if (!rows.length) {
      return;
    }

    const header = [
      'GSTIN',
      'Legal Name',
      'Trade Name',
      'Registration Type',
      'State',
      'Registration Date',
      'Status'
    ];

    const values = rows.map(item => [
      item.gstin,
      item.legalName,
      item.tradeName || '',
      item.registrationType,
      this.stateLabel(item.stateId),
      item.registrationDate || '',
      item.status
    ]);

    const csv = [header, ...values]
      .map(row =>
        row.map(value =>
          `"${String(value ?? '').replace(/"/g, '""')}"`
        ).join(',')
      )
      .join('\r\n');

    const blob = new Blob(
      [csv],
      { type: 'text/csv;charset=utf-8;' }
    );

    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');

    anchor.href = url;
    anchor.download = 'gst-registrations.csv';
    anchor.click();

    URL.revokeObjectURL(url);
  }
}
