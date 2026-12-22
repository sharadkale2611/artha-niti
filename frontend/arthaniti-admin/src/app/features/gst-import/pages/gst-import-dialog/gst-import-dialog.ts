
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

  initializeForm(): void {
    const item = this.gstImport;

    this.formData = {
      clientId: item?.clientId ?? 0,
      gstRegistrationId: item?.gstRegistrationId ?? 0,
      importType: item?.importType ?? '',
      returnPeriod: item?.returnPeriod ?? '',
      fileName: item?.fileName ?? '',
      filePath: item?.filePath ?? null,
      fileHash: item?.fileHash ?? null,
      totalRecords: item?.totalRecords ?? 0,
      successRecords: item?.successRecords ?? 0,
      failedRecords: item?.failedRecords ?? 0,
      importStatus: item?.importStatus ?? 'Pending',
      errorMessage: item?.errorMessage ?? null,
      isActive: item?.isActive ?? true
    };

    this.selectedFile = null;
  }

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedExtensions = ['csv', 'xlsx', 'xls'];

    const extension = file.name.split('.').pop()?.toLowerCase();

    if (!extension || !allowedExtensions.includes(extension)) {
      alert('Only CSV, XLSX and XLS files are allowed.');
      input.value = '';
      return;
    }

    if (file.size > 10 * 1024 * 1024) {
      alert('File size cannot exceed 10 MB.');
      input.value = '';
      return;
    }

    this.selectedFile = file;
    this.formData.fileName = file.name;
  }

  removeFile(): void {
    this.selectedFile = null;
    this.formData.fileName = '';
    this.formData.filePath = null;
  }

  closeDialog(): void {
    if (this.saving) {
      return;
    }

    this.closed.emit();
  }

  saveChanges(): void {
    if (this.saving) {
      return;
    }

    if (!this.formData.clientId || this.formData.clientId <= 0) {
      alert('Client ID is required.');
      return;
    }

    if (!this.formData.gstRegistrationId || this.formData.gstRegistrationId <= 0) {
      alert('GST Registration ID is required.');
      return;
    }

    if (!this.formData.importType.trim()) {
      alert('Import type is required.');
      return;
    }

    if (!this.formData.fileName.trim()) {
      alert('File name is required.');
      return;
    }

    this.saved.emit({
      data: { ...this.formData },
      file: this.selectedFile
    });
  }
}
