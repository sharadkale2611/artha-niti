
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  GSTImportCreateDto,
  GSTImportResponseDto,
  GSTImportUpdateDto
} from '../../../../core/models/gst-import.model';

import { GSTImportService } from '../../../../core/services/gst-import.service';
import { ClientService } from '../../../../core/services/client.service';
import { ClientGSTRegistrationService } from '../../../../core/services/client-gst-registration.service';

import { Client } from '../../../../core/models/client.model';
import { ClientGSTRegistration } from '../../../../core/models/client-gst-registration.model';

@Component({
  selector: 'app-gst-import-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gst-import-list.html',
  styleUrl: './gst-import-list.css'
})
export class GSTImportList implements OnInit {

  private readonly gstImportService = inject(GSTImportService);
  private readonly clientService = inject(ClientService);

  private readonly gstRegistrationService =
    inject(ClientGSTRegistrationService);

  private readonly cdr = inject(ChangeDetectorRef);

  gstImports: GSTImportResponseDto[] = [];
  filteredGSTImports: GSTImportResponseDto[] = [];

  clients: Client[] = [];
  gstRegistrations: ClientGSTRegistration[] = [];

  selectedGSTImport: GSTImportResponseDto | null = null;
  selectedFile: File | null = null;

  showDialog = false;
  showDetailsDialog = false;

  isLoading = false;
  isSaving = false;

  loadingClients = false;
  loadingRegistrations = false;

  clientError = '';
  registrationError = '';

  searchText = '';

  gstImportForm: GSTImportCreateDto = this.getEmptyForm();

  // SUMMARY CARDS

  get totalImports(): number {
    return this.gstImports.length;
  }

  get successfulImports(): number {
    return this.gstImports.filter(item => {
      const status = (item.importStatus || '').toLowerCase();
      return status === 'completed' || status === 'success';
    }).length;
  }

  // get pendingImports(): number {
  //   return this.gstImports.filter(
  //     item => (item.importStatus || '').toLowerCase() === 'pending'
  //   ).length;
  // }

  // get failedImports(): number {
  //   return this.gstImports.filter(
  //     item => (item.importStatus || '').toLowerCase() === 'failed'
  //   ).length;
  // }

  // INITIALIZE

  ngOnInit(): void {
    this.loadGSTImports();
    this.loadClients();
  }

  // EMPTY FORM

  private getEmptyForm(): GSTImportCreateDto {
    return {
      clientId: 0,
      gstRegistrationId: 0,
      importType: '',
      returnPeriod: null,

      fileName: '',
      filePath: null,

      fileHash: null,
      importedBy: null,

      totalRecords: 0,
      successRecords: 0,
      failedRecords: 0,

      importStatus: 'Pending',
      errorMessage: null,
      isActive: true
    };
  }

  // LOAD CLIENT DROPDOWN

  loadClients(): void {

    this.loadingClients = true;
    this.clientError = '';

    this.clientService.getAll().subscribe({

      next: response => {

        this.clients = response?.data || [];

        if (this.clients.length === 0) {
          this.clientError = 'No clients found.';
        }

        this.loadingClients = false;
        this.searchGSTImport();

        this.cdr.detectChanges();
      },

      error: (error: HttpErrorResponse) => {

        console.error('Client loading error:', error);

        this.clientError =
          error.error?.message || 'Unable to load clients.';

        this.loadingClients = false;
        this.cdr.detectChanges();
      }
    });
  }

  // CLIENT CHANGE

  onClientChange(clientId: number): void {

    this.gstImportForm.clientId = Number(clientId) || 0;

    this.gstImportForm.gstRegistrationId = 0;

    this.gstRegistrations = [];
    this.registrationError = '';

    if (!this.gstImportForm.clientId) {
      return;
    }

    this.loadRegistrationsForClient(
      this.gstImportForm.clientId
    );
  }

  // LOAD GST REGISTRATIONS

  loadRegistrationsForClient(
    clientId: number,
    existingRegistrationId?: number
  ): void {

    this.loadingRegistrations = true;
    this.registrationError = '';
    this.gstRegistrations = [];

    this.gstRegistrationService.getByClientId(clientId).subscribe({

      next: response => {

        const registrations: ClientGSTRegistration[] =
          response?.data || [];

        this.gstRegistrations = registrations.filter(item => {

          const activeStatus =
            (item.status || '').toLowerCase();

          return (
            item.isActive === true &&
            item.isDeleted === false &&
            activeStatus === 'active'
          );
        });

        if (existingRegistrationId) {

          const existing = this.gstRegistrations.find(
            item =>
              Number(item.gstRegistrationId) ===
              Number(existingRegistrationId)
          );

          if (existing) {
            this.gstImportForm.gstRegistrationId =
              existing.gstRegistrationId;
          }

        } else {

          const primaryRegistration =
            this.gstRegistrations.find(item => item.isPrimary);

          const selectedRegistration =
            primaryRegistration || this.gstRegistrations[0];

          if (selectedRegistration) {
            this.gstImportForm.gstRegistrationId =
              selectedRegistration.gstRegistrationId;
          }
        }

        if (this.gstRegistrations.length === 0) {
          this.registrationError =
            'No active GST registration found for this client.';
        }

        this.loadingRegistrations = false;
        this.cdr.detectChanges();
      },

      error: (error: HttpErrorResponse) => {

        console.error('GST Registration loading error:', error);

        this.registrationError =
          error.error?.message ||
          'Unable to load GST registrations.';

        this.loadingRegistrations = false;
        this.cdr.detectChanges();
      }
    });
  }

  // CLIENT NAME

  getClientName(clientId: number): string {

    const client = this.clients.find(
      item => Number(item.id) === Number(clientId)
    );

    return client
      ? client.name
      : `Client ID: ${clientId}`;
  }

  // GST REGISTRATION DISPLAY

  getGSTRegistrationName(registrationId: number): string {

    const registration = this.gstRegistrations.find(
      item =>
        Number(item.gstRegistrationId) ===
        Number(registrationId)
    );

    return registration
      ? `${registration.gstin} - ${registration.legalName}`
      : `Registration ID: ${registrationId}`;
  }

  // CALCULATE TOTAL RECORDS

  calculateTotalRecords(): void {

    const success = Math.max(
      0,
      Math.floor(Number(this.gstImportForm.successRecords) || 0)
    );

    const failed = Math.max(
      0,
      Math.floor(Number(this.gstImportForm.failedRecords) || 0)
    );

    this.gstImportForm.successRecords = success;
    this.gstImportForm.failedRecords = failed;

    this.gstImportForm.totalRecords = success + failed;
  }

  // FILE SELECTION

  onFileSelected(event: Event): void {

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedExtensions = [
      'csv',
      'xls',
      'xlsx'
    ];

    const extension = file.name
      .split('.')
      .pop()
      ?.toLowerCase();

    if (!extension || !allowedExtensions.includes(extension)) {

      alert('Only CSV, XLS and XLSX files are allowed.');

      input.value = '';
      return;
    }

    const maxSize = 10 * 1024 * 1024;

    if (file.size > maxSize) {

      alert('File size should not exceed 10 MB.');

      input.value = '';
      return;
    }

    this.selectedFile = file;

    this.gstImportForm.fileName = file.name;
    this.gstImportForm.filePath = file;

    console.log('Selected File:', file);

    this.cdr.detectChanges();
  }

  // FILE SIZE

  get selectedFileSize(): string {

    if (!this.selectedFile) {
      return '';
    }

    const size = this.selectedFile.size;

    if (size < 1024) {
      return `${size} Bytes`;
    }

    if (size < 1024 * 1024) {
      return `${(size / 1024).toFixed(2)} KB`;
    }

    return `${(size / (1024 * 1024)).toFixed(2)} MB`;
  }

  // REMOVE FILE

  removeSelectedFile(): void {

    this.selectedFile = null;

    this.gstImportForm.fileName = '';
    this.gstImportForm.filePath = null;

    const fileInput = document.getElementById(
      'gstFile'
    ) as HTMLInputElement | null;

    if (fileInput) {
      fileInput.value = '';
    }

    this.cdr.detectChanges();
  }

  // LOAD GST IMPORTS

  loadGSTImports(): void {

    this.isLoading = true;

    this.gstImportService.getAll().subscribe({

      next: (response: GSTImportResponseDto[]) => {

        this.gstImports = response || [];

        this.searchGSTImport();

        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (error: HttpErrorResponse) => {

        console.error('GST Import API Error:', error);

        this.gstImports = [];
        this.filteredGSTImports = [];

        this.isLoading = false;
        this.cdr.detectChanges();

        alert(
          error.error?.message ||
          error.message ||
          'Failed to load GST Imports.'
        );
      }
    });
  }

  // SEARCH

  searchGSTImport(): void {

    const search = this.searchText.toLowerCase().trim();

    this.filteredGSTImports = this.gstImports.filter(item => {

      const clientName =
        this.getClientName(item.clientId).toLowerCase();

      return (
        (item.fileName || '').toLowerCase().includes(search) ||
        (item.importType || '').toLowerCase().includes(search) ||
        (item.returnPeriod || '').toLowerCase().includes(search) ||
        (item.importStatus || '').toLowerCase().includes(search) ||
        clientName.includes(search) ||
        String(item.clientId).includes(search)
      );
    });
  }

  // OPEN ADD DIALOG

  openAddDialog(): void {

    this.selectedGSTImport = null;
    this.selectedFile = null;

    this.gstImportForm = this.getEmptyForm();

    this.gstRegistrations = [];

    this.clientError = '';
    this.registrationError = '';

    this.showDetailsDialog = false;
    this.showDialog = true;
  }

  // OPEN EDIT DIALOG

  openEditDialog(item: GSTImportResponseDto): void {

    this.selectedGSTImport = item;
    this.selectedFile = null;

    this.gstImportForm = {
      clientId: item.clientId,
      gstRegistrationId: item.gstRegistrationId,
      importType: item.importType,
      returnPeriod: item.returnPeriod,

      fileName: item.fileName,

      // Existing server path is not a browser File.
      filePath: null,

      fileHash: item.fileHash,
      importedBy: item.importedBy,

      totalRecords: item.totalRecords,
      successRecords: item.successRecords,
      failedRecords: item.failedRecords,

      importStatus: item.importStatus,
      errorMessage: item.errorMessage,
      isActive: item.isActive
    };

    this.calculateTotalRecords();

    this.gstRegistrations = [];
    this.registrationError = '';
    this.clientError = '';

    this.showDetailsDialog = false;
    this.showDialog = true;

    if (item.clientId) {
      this.loadRegistrationsForClient(
        item.clientId,
        item.gstRegistrationId
      );
    }
  }

  // CLOSE DIALOG

  closeDialog(): void {

    if (this.isSaving) {
      return;
    }

    this.showDialog = false;
    this.selectedGSTImport = null;
    this.selectedFile = null;
    this.gstRegistrations = [];

    this.registrationError = '';
  }

  // CREATE GST IMPORT

  createGSTImport(): void {

    if (this.isSaving) {
      return;
    }

    this.calculateTotalRecords();

    if (!this.selectedFile) {
      alert('Please select a GST Import file.');
      return;
    }

    this.gstImportForm.filePath = this.selectedFile;
    this.gstImportForm.fileName = this.selectedFile.name;

    this.isSaving = true;

    this.gstImportService.create(this.gstImportForm).subscribe({

      next: (response: GSTImportResponseDto) => {

        console.log('GST Import Created:', response);

        alert('GST Import created successfully.');

        this.finishSave();
      },

      error: (error: HttpErrorResponse) => {

        console.error('Create GST Import Error:', error);
        console.error('Backend Validation:', error.error);

        alert(
          error.error?.errors?.FilePath?.[0] ||
          error.error?.message ||
          error.error?.title ||
          error.message ||
          'Failed to create GST Import.'
        );

        this.isSaving = false;
        this.cdr.detectChanges();
      }
    });
  }

  // UPDATE GST IMPORT

  updateGSTImport(): void {

    if (!this.selectedGSTImport || this.isSaving) {
      return;
    }

    this.calculateTotalRecords();

    this.isSaving = true;

    const id = this.selectedGSTImport.gstImportId;

    const updateDto: GSTImportUpdateDto = {

      clientId: this.gstImportForm.clientId,
      gstRegistrationId: this.gstImportForm.gstRegistrationId,
      importType: this.gstImportForm.importType,
      returnPeriod: this.gstImportForm.returnPeriod,

      fileName: this.selectedFile?.name ||
        this.gstImportForm.fileName,

      filePath: this.selectedFile,

      fileHash: this.gstImportForm.fileHash,
      importedBy: this.gstImportForm.importedBy,

      totalRecords: this.gstImportForm.totalRecords,
      successRecords: this.gstImportForm.successRecords,
      failedRecords: this.gstImportForm.failedRecords,

      importStatus: this.gstImportForm.importStatus,
      errorMessage: this.gstImportForm.errorMessage,
      isActive: this.gstImportForm.isActive
    };

    this.gstImportService.update(id, updateDto).subscribe({

      next: (response: GSTImportResponseDto) => {

        console.log('GST Import Updated:', response);

        alert('GST Import updated successfully.');

        this.finishSave();
      },

      error: (error: HttpErrorResponse) => {

        console.error('Update GST Import Error:', error);
        console.error('Backend Validation:', error.error);

        alert(
          error.error?.errors?.FilePath?.[0] ||
          error.error?.message ||
          error.error?.title ||
          error.message ||
          'Failed to update GST Import.'
        );

        this.isSaving = false;
        this.cdr.detectChanges();
      }
    });
  }

  // SAVE GST IMPORT

  saveGSTImport(): void {

    this.calculateTotalRecords();

    if (!this.gstImportForm.clientId) {
      alert('Please select Client.');
      return;
    }

    if (!this.gstImportForm.gstRegistrationId) {
      alert('Please select GST Registration.');
      return;
    }

    if (this.loadingRegistrations) {
      alert('Please wait until GST registrations are loaded.');
      return;
    }

    if (!this.selectedGSTImport && !this.selectedFile) {
      alert('Please select GST Import file.');
      return;
    }

    if (this.selectedGSTImport) {
      this.updateGSTImport();
    } else {
      this.createGSTImport();
    }
  }

  // DELETE GST IMPORT

  deleteGSTImport(item: GSTImportResponseDto): void {

    const confirmDelete = confirm(
      `Are you sure you want to delete "${item.fileName}"?`
    );

    if (!confirmDelete) {
      return;
    }

    this.gstImportService.delete(item.gstImportId).subscribe({

      next: () => {

        alert('GST Import deleted successfully.');

        this.loadGSTImports();
      },

      error: (error: HttpErrorResponse) => {

        console.error('Delete GST Import Error:', error);

        alert(
          error.error?.message ||
          error.message ||
          'Failed to delete GST Import.'
        );
      }
    });
  }

  // FINISH SAVE

  private finishSave(): void {

    this.showDialog = false;
    this.isSaving = false;

    this.selectedGSTImport = null;
    this.selectedFile = null;
    this.gstRegistrations = [];

    this.loadGSTImports();
  }

  // VIEW DETAILS

  viewDetails(item: GSTImportResponseDto): void {

    this.selectedGSTImport = item;
    this.showDetailsDialog = true;
  }

  // CLOSE DETAILS

  closeDetailsDialog(): void {

    this.showDetailsDialog = false;
    this.selectedGSTImport = null;
  }
}
