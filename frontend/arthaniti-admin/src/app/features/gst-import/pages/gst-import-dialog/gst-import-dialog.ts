import { CommonModule } from '@angular/common';

import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnChanges,
  SimpleChanges
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  GSTImportResponseDto,
  GSTImportUpdateDto
} from '../../../../core/models/gst-import.model';

@Component({
  selector: 'app-gst-import-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gst-import-dialog.html',
  styleUrl: './gst-import-dialog.css'
})
export class GSTImportDialog implements OnChanges {

  @Input()
  gstImport: GSTImportResponseDto | null = null;

  @Input()
  saving = false;

  @Output()
  closed = new EventEmitter<void>();

  @Output()
  saved = new EventEmitter<{
    data: GSTImportUpdateDto;
    file: File | null;
  }>();

  formData!: GSTImportUpdateDto;

  selectedFile: File | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['gstImport']) {
      this.initializeForm();
    }
  }

  // INITIALIZE FORM
  initializeForm(): void {

    const item = this.gstImport;

    this.formData = {
      clientId: item?.clientId ?? 0,

      gstRegistrationId:
        item?.gstRegistrationId ?? 0,

      importType:
        item?.importType ?? '',

      returnPeriod:
        item?.returnPeriod ?? null,

      fileName:
        item?.fileName ?? '',

      // FilePath must be a File object, not server path string.
      filePath: null,

      fileHash:
        item?.fileHash ?? null,

      importedBy:
        item?.importedBy ?? null,

      totalRecords:
        item?.totalRecords ?? 0,

      successRecords:
        item?.successRecords ?? 0,

      failedRecords:
        item?.failedRecords ?? 0,

      importStatus:
        item?.importStatus ?? 'Pending',

      errorMessage:
        item?.errorMessage ?? null,

      isActive:
        item?.isActive ?? true
    };

    this.selectedFile = null;
  }

  // FILE CHANGE
  onFileChange(event: Event): void {

    const input = event.target as HTMLInputElement;

    const file = input.files?.[0];

    if (!file) {
      return;
    }

    // Allowed extensions
    const allowedExtensions = [
      'csv',
      'xlsx',
      'xls'
    ];

    const extension = file.name
      .split('.')
      .pop()
      ?.toLowerCase();

    if (
      !extension ||
      !allowedExtensions.includes(extension)
    ) {
      alert('Only CSV, XLSX and XLS files are allowed.');

      input.value = '';

      return;
    }

    // Maximum 10 MB
    const maxSize = 10 * 1024 * 1024;

    if (file.size > maxSize) {

      alert('File size cannot exceed 10 MB.');

      input.value = '';

      return;
    }

    this.selectedFile = file;

    this.formData.fileName = file.name;

    this.formData.filePath = file;
  }

  // REMOVE FILE
  removeFile(): void {

    this.selectedFile = null;

    this.formData.fileName = '';

    this.formData.filePath = null;

    const fileInput = document.getElementById(
      'gstFile'
    ) as HTMLInputElement | null;

    if (fileInput) {
      fileInput.value = '';
    }
  }

  // CLOSE DIALOG
  closeDialog(): void {

    if (this.saving) {
      return;
    }

    this.closed.emit();
  }

  // SAVE CHANGES
  saveChanges(): void {

    if (this.saving) {
      return;
    }

    // Client validation
    if (
      !this.formData.clientId ||
      this.formData.clientId <= 0
    ) {
      alert('Client ID is required.');
      return;
    }

    // GST Registration validation
    if (
      !this.formData.gstRegistrationId ||
      this.formData.gstRegistrationId <= 0
    ) {
      alert('GST Registration ID is required.');
      return;
    }

    // Import Type validation
    if (!this.formData.importType?.trim()) {
      alert('Import type is required.');
      return;
    }

    // File validation only for new imports
    if (!this.gstImport && !this.selectedFile) {
      alert('Please select a GST file.');
      return;
    }

    // File name validation
    if (!this.formData.fileName?.trim()) {
      alert('File name is required.');
      return;
    }

    // Update selected file path
    this.formData.filePath = this.selectedFile;

    this.saved.emit({
      data: { ...this.formData },
      file: this.selectedFile
    });
  }
}
