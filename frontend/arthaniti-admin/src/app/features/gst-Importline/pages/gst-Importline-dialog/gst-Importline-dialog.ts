
import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnChanges,
  OnInit
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  GSTImportLine,
  GSTImportLineCreate
} from '../../../../core/models/gst-Importline.model';

import {
  GSTImportLineService
} from '../../../../core/services/gst-Importline.service';

import {
  GSTImportResponseDto
} from '../../../../core/models/gst-import.model';

import {
  GSTImportService
} from '../../../../core/services/gst-import.service';

@Component({
  selector: 'app-gst-import-line-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './gst-Importline-dialog.html',
  styleUrls: ['./gst-Importline-dialog.css']
})
export class GSTImportLineDialogComponent implements OnChanges, OnInit {

  @Input() mode: 'add' | 'edit' | 'view' = 'add';
  @Input() line: GSTImportLine | null = null;

  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  // GST Imports dropdown
  gstImports: GSTImportResponseDto[] = [];

  isLoadingImports = false;
  isLoadingFileData = false;
  isSaving = false;
  errorMessage = '';
  private fileDataRequestId = 0;

  formData: GSTImportLineCreate = this.getEmptyForm();

  constructor(
    private gstImportLineService: GSTImportLineService,
    private gstImportService: GSTImportService
  ) {}

  ngOnInit(): void {
    this.loadGSTImports();
  }

  // LOAD GST IMPORTS
  loadGSTImports(): void {

    this.isLoadingImports = true;

    this.gstImportService.getAll().subscribe({

      next: response => {

        this.gstImports = response || [];

        console.log('GST Imports Loaded:', this.gstImports);

        // Ensure currently selected ID is available in edit/view
        if (
          this.formData.gstImportId > 0 &&
          !this.gstImports.some(
            item => item.gstImportId === this.formData.gstImportId
          )
        ) {
          console.warn(
            'Selected GST Import ID is not present in the dropdown:',
            this.formData.gstImportId
          );
        }

        this.isLoadingImports = false;
      },

      error: error => {

        console.error('Error loading GST Imports:', error);

        this.gstImports = [];
        this.isLoadingImports = false;

        this.errorMessage =
          error?.error?.message ||
          error?.message ||
          'Unable to load GST Imports.';
      }

    });
  }

  onGSTImportSelected(gstImportId: number): void {
    const requestId = ++this.fileDataRequestId;
    this.formData.rawData = '';

    if (!gstImportId) {
      this.isLoadingFileData = false;
      return;
    }

    this.isLoadingFileData = true;
    this.errorMessage = '';

    this.gstImportService.getData(gstImportId).subscribe({
      next: data => {
        if (requestId !== this.fileDataRequestId) return;
        this.formData.rawData = data;
        this.isLoadingFileData = false;
      },
      error: error => {
        if (requestId !== this.fileDataRequestId) return;
        this.isLoadingFileData = false;
        const errorBody = error?.error;

        if (typeof errorBody === 'string') {
          try {
            this.errorMessage =
              (JSON.parse(errorBody) as { message?: string }).message ||
              errorBody;
          } catch {
            this.errorMessage = errorBody;
          }
        } else {
          this.errorMessage =
            errorBody?.message ||
            error?.message ||
            'Unable to read data from the selected GST Import file.';
        }
      }
    });
  }

  ngOnChanges(): void {

    if (this.line && (this.mode === 'edit' || this.mode === 'view')) {

      this.formData = {
        gstImportId: this.line.gstImportId,
        supplierGSTIN: this.line.supplierGSTIN || '',
        supplierName: this.line.supplierName || '',
        documentNumber: this.line.documentNumber || '',

        documentDate: this.line.documentDate
          ? this.line.documentDate.substring(0, 10)
          : '',

        documentType: this.line.documentType || 'Invoice',

        taxableValue: this.line.taxableValue || 0,
        igstAmount: this.line.igstAmount || 0,
        cgstAmount: this.line.cgstAmount || 0,
        sgstAmount: this.line.sgstAmount || 0,
        cessAmount: this.line.cessAmount || 0,
        totalAmount: this.line.totalAmount || 0,

        rawData: this.line.rawData || '',
        validationStatus: this.line.validationStatus || 'Pending',
        errorMessage: this.line.errorMessage || '',
        isActive: this.line.isActive
      };

    } else {

      this.formData = this.getEmptyForm();

    }

    this.calculateTotal();
    this.errorMessage = '';
    this.fileDataRequestId++;
    this.isLoadingFileData = false;
    this.isSaving = false;
  }

  // EMPTY FORM
  getEmptyForm(): GSTImportLineCreate {

    return {
      gstImportId: 0,
      supplierGSTIN: '',
      supplierName: '',
      documentNumber: '',
      documentDate: '',
      documentType: 'Invoice',

      taxableValue: 0,
      igstAmount: 0,
      cgstAmount: 0,
      sgstAmount: 0,
      cessAmount: 0,
      totalAmount: 0,

      rawData: '',
      validationStatus: 'Pending',
      errorMessage: '',
      isActive: true
    };
  }

  // CALCULATE TOTAL
  calculateTotal(): void {

    const taxable = Number(this.formData.taxableValue || 0);
    const igst = Number(this.formData.igstAmount || 0);
    const cgst = Number(this.formData.cgstAmount || 0);
    const sgst = Number(this.formData.sgstAmount || 0);
    const cess = Number(this.formData.cessAmount || 0);

    this.formData.totalAmount = Number(
      (taxable + igst + cgst + sgst + cess).toFixed(2)
    );
  }

  // CLOSE DIALOG
  closeDialog(): void {

    if (!this.isSaving) {
      this.closed.emit();
    }

  }

  // SAVE GST IMPORT LINE
  save(): void {

    if (this.mode === 'view' || this.isSaving || this.isLoadingFileData) {
      return;
    }

    this.errorMessage = '';

    if (this.formData.gstImportId <= 0) {
      this.errorMessage = 'Please select a GST Import ID.';
      return;
    }

    const amounts = [
      this.formData.taxableValue,
      this.formData.igstAmount,
      this.formData.cgstAmount,
      this.formData.sgstAmount,
      this.formData.cessAmount
    ];

    if (
      amounts.some(
        amount =>
          !Number.isFinite(Number(amount)) ||
          Number(amount) < 0
      )
    ) {
      this.errorMessage = 'Please enter valid non-negative amounts.';
      return;
    }

    this.calculateTotal();

    const payload: GSTImportLineCreate = {
      ...this.formData,

      supplierGSTIN: this.formData.supplierGSTIN?.trim() || null,
      supplierName: this.formData.supplierName?.trim() || null,
      documentNumber: this.formData.documentNumber?.trim() || null,

      documentDate: this.formData.documentDate || null,
      rawData: this.formData.rawData || null,
      errorMessage: this.formData.errorMessage || null
    };

    this.isSaving = true;

    const request = this.mode === 'edit' && this.line
      ? this.gstImportLineService.update(
          this.line.gstImportLineId,
          payload
        )
      : this.gstImportLineService.create(payload);

    request.subscribe({

      next: response => {

        this.isSaving = false;

        if (response.success) {
          this.saved.emit();
        } else {
          this.errorMessage =
            response.message || 'Unable to save GST Import Line.';
        }

      },

      error: error => {

        this.isSaving = false;

        console.error('Save GST Import Line error:', error);

        this.errorMessage =
          error?.error?.message ||
          error?.error?.title ||
          'Something went wrong while saving GST Import Line.';

      }

    });

  }
}
