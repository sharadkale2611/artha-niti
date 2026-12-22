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

@Component({
  selector: 'app-gst-import-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gst-import-list.html',
  styleUrl: './gst-import-list.css'
})
export class GSTImportList implements OnInit {

  private readonly gstImportService = inject(GSTImportService);
  private readonly cdr = inject(ChangeDetectorRef);

  gstImports: GSTImportResponseDto[] = [];
  filteredGSTImports: GSTImportResponseDto[] = [];

  selectedGSTImport: GSTImportResponseDto | null = null;
  selectedFile: File | null = null;

  showDialog = false;
  showDetailsDialog = false;

  isLoading = false;
  isSaving = false;

  searchText = '';

  gstImportForm: GSTImportCreateDto = this.getEmptyForm();

  // SUMMARY COUNTS
  get totalImports(): number {
    return this.gstImports.length;
  }

  get successfulImports(): number {
    return this.gstImports.filter(item => {
      const status = (item.importStatus || '').toLowerCase();
      return status === 'completed' || status === 'success';
    }).length;
  }

  get pendingImports(): number {
    return this.gstImports.filter(
      item => (item.importStatus || '').toLowerCase() === 'pending'
    ).length;
  }

  get failedImports(): number {
    return this.gstImports.filter(
      item => (item.importStatus || '').toLowerCase() === 'failed'
    ).length;
  }

  ngOnInit(): void {
    this.loadGSTImports();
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

  // AUTOMATIC TOTAL RECORDS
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

  // SELECT FILE
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedExtensions = ['.json', '.xls', '.xlsx'];
    const fileName = file.name.toLowerCase();

    const isValid = allowedExtensions.some(extension =>
      fileName.endsWith(extension)
    );

    if (!isValid) {
      alert('Only JSON, XLS and XLSX files are allowed.');
      input.value = '';
      return;
    }

    const maxSize = 15 * 1024 * 1024;

    if (file.size > maxSize) {
      alert('File size should not exceed 15 MB.');
      input.value = '';
      return;
    }

    this.selectedFile = file;
    this.gstImportForm.fileName = file.name;

    // This stores the file name, not the computer's local file path.
    this.gstImportForm.filePath = file.name;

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

  // REMOVE SELECTED FILE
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
  }

  // GET ALL GST IMPORTS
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

    this.filteredGSTImports = this.gstImports.filter(item =>
      (item.fileName || '').toLowerCase().includes(search) ||
      (item.importType || '').toLowerCase().includes(search) ||
      (item.returnPeriod || '').toLowerCase().includes(search) ||
      (item.importStatus || '').toLowerCase().includes(search) ||
      String(item.clientId).includes(search)
    );
  }

  // OPEN ADD DIALOG
  openAddDialog(): void {
    this.selectedGSTImport = null;
    this.selectedFile = null;
    this.gstImportForm = this.getEmptyForm();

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
      filePath: item.filePath,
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

    this.showDetailsDialog = false;
    this.showDialog = true;
  }

  // CLOSE DIALOG
  closeDialog(): void {
    if (this.isSaving) {
      return;
    }

    this.showDialog = false;
    this.selectedGSTImport = null;
    this.selectedFile = null;
  }

  // CREATE
  createGSTImport(): void {
    if (this.isSaving) {
      return;
    }

    this.calculateTotalRecords();
    this.isSaving = true;

    this.gstImportService.create(this.gstImportForm).subscribe({
      next: (response: GSTImportResponseDto) => {
        console.log('GST Import Created:', response);
        alert('GST Import created successfully.');
        this.finishSave();
      },

      error: (error: HttpErrorResponse) => {
        console.error('Create GST Import Error:', error);

        alert(
          error.error?.message ||
          error.message ||
          'Failed to create GST Import.'
        );

        this.isSaving = false;
        this.cdr.detectChanges();
      }
    });
  }

  // UPDATE
  updateGSTImport(): void {
    if (!this.selectedGSTImport || this.isSaving) {
      return;
    }

    this.calculateTotalRecords();
    this.isSaving = true;

    const id = this.selectedGSTImport.gstImportId;

    const updateDto: GSTImportUpdateDto = {
      ...this.gstImportForm
    };

    this.gstImportService.update(id, updateDto).subscribe({
      next: (response: GSTImportResponseDto) => {
        console.log('GST Import Updated:', response);
        alert('GST Import updated successfully.');
        this.finishSave();
      },

      error: (error: HttpErrorResponse) => {
        console.error('Update GST Import Error:', error);

        alert(
          error.error?.message ||
          error.message ||
          'Failed to update GST Import.'
        );

        this.isSaving = false;
        this.cdr.detectChanges();
      }
    });
  }

  // SAVE
  saveGSTImport(): void {
    this.calculateTotalRecords();

    if (this.selectedGSTImport) {
      this.updateGSTImport();
    } else {
      this.createGSTImport();
    }
  }

  // DELETE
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