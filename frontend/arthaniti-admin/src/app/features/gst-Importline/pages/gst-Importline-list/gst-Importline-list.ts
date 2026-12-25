
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  GSTImportLine
} from '../../../../core/models/gst-Importline.model';

import {
  GSTImportLineService
} from '../../../../core/services/gst-Importline.service';
import { ChangeDetectorRef } from '@angular/core';import {
  GSTImportLineDialogComponent
} from '../gst-Importline-dialog/gst-Importline-dialog';

@Component({
  selector: 'app-gst-import-line-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GSTImportLineDialogComponent
  ],
  templateUrl: './gst-Importline-list.html',
  styleUrls: ['./gst-Importline-list.css']
})
export class GSTImportLineListComponent implements OnInit {

  gstImportLines: GSTImportLine[] = [];
  filteredLines: GSTImportLine[] = [];

  searchText = '';
  statusFilter = 'All';

  isLoading = false;
  isLoadingLineDetails = false;
  showDialog = false;
  dialogMode: 'add' | 'edit' | 'view' = 'add';

  selectedLine: GSTImportLine | null = null;

  currentPage = 1;
  pageSize = 10;

  constructor(
    private gstImportLineService: GSTImportLineService,
    private cdr: ChangeDetectorRef

  ) {}

  ngOnInit(): void {
    this.loadGSTImportLines();
  }

//   loadGSTImportLines(): void {
//     this.isLoading = true;

//     this.gstImportLineService.getAll().subscribe({
//       next: (response) => {
//         if (response.success && response.data) {
//           this.gstImportLines = response.data;
//           this.applyFilters();
//         } else {
//           this.gstImportLines = [];
//           this.filteredLines = [];
//         }

//         this.isLoading = false;
//       },
//       error: (error) => {
//         console.error('Error loading GST Import Lines:', error);
//         this.isLoading = false;
//         alert('Unable to load GST Import Lines.');
//       }
//     });
//   }
// LOAD GST IMPORT LINES
loadGSTImportLines(): void {
  this.isLoading = true;
  this.cdr.markForCheck();

  this.gstImportLineService.getAll().subscribe({
    next: response => {
      this.gstImportLines = response.data || [];

      // Apply search and status filters
      this.applyFilters();

      this.isLoading = false;
      this.cdr.markForCheck();

      console.log('GST Import Lines Loaded:', this.gstImportLines);
    },

    error: error => {
      console.error('Error loading GST Import Lines:', error);

      this.gstImportLines = [];
      this.filteredLines = [];

      this.isLoading = false;
      this.cdr.markForCheck();

      alert(
        error?.error?.message ||
        'Unable to load GST Import Lines.'
      );
    }
  });
}

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredLines = this.gstImportLines.filter(line => {

      const matchesSearch =
        !search ||
        (line.supplierName || '').toLowerCase().includes(search) ||
        (line.supplierGSTIN || '').toLowerCase().includes(search) ||
        (line.documentNumber || '').toLowerCase().includes(search) ||
        (line.documentType || '').toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'All' ||
        (this.statusFilter === 'Active' && line.isActive) ||
        (this.statusFilter === 'Inactive' && !line.isActive);

      return matchesSearch && matchesStatus;
    });

    this.currentPage = 1;
  }

  get paginatedLines(): GSTImportLine[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredLines.slice(
      start,
      start + this.pageSize
    );
  }

  get totalPages(): number {
    return Math.ceil(this.filteredLines.length / this.pageSize);
  }

  get totalTaxableValue(): number {
    return this.filteredLines.reduce(
      (sum, line) => sum + line.taxableValue, 0
    );
  }

  get totalTaxAmount(): number {
    return this.filteredLines.reduce(
      (sum, line) =>
        sum +
        line.igstAmount +
        line.cgstAmount +
        line.sgstAmount +
        line.cessAmount,
      0
    );
  }

  get activeCount(): number {
    return this.gstImportLines.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.gstImportLines.filter(x => !x.isActive).length;
  }

  openAddDialog(): void {
    this.dialogMode = 'add';
    this.selectedLine = null;
    this.showDialog = true;
  }

  openEditDialog(line: GSTImportLine): void {
    this.loadLineDetails(line, 'edit');
  }

  openViewDialog(line: GSTImportLine): void {
    this.loadLineDetails(line, 'view');
  }

  private loadLineDetails(
    line: GSTImportLine,
    mode: 'edit' | 'view'
  ): void {
    if (this.isLoadingLineDetails) return;

    this.isLoadingLineDetails = true;
    this.cdr.markForCheck();

    this.gstImportLineService.getById(line.gstImportLineId).subscribe({
      next: response => {
        this.isLoadingLineDetails = false;

        if (response.success && response.data) {
          this.dialogMode = mode;
          this.selectedLine = response.data;
          this.showDialog = true;
        } else {
          alert(response.message || 'Unable to load GST Import Line details.');
        }
        this.cdr.markForCheck();
      },
      error: error => {
        this.isLoadingLineDetails = false;
        this.cdr.markForCheck();
        alert(
          error?.error?.message ||
          'Unable to load GST Import Line details.'
        );
      }
    });
  }

  closeDialog(): void {
    this.showDialog = false;
    this.selectedLine = null;
  }

  onSaved(): void {
    this.closeDialog();
    this.loadGSTImportLines();
  }

  deleteLine(line: GSTImportLine): void {
    const confirmed = confirm(
      `Are you sure you want to delete ${line.documentNumber || 'this GST Import Line'}?`
    );

    if (!confirmed) return;

    this.gstImportLineService.delete(line.gstImportLineId).subscribe({
      next: (response) => {
        if (response.success) {
          alert('GST Import Line deleted successfully.');
          this.loadGSTImportLines();
        } else {
          alert(response.message || 'Delete failed.');
        }
      },
      error: (error) => {
        console.error('Delete error:', error);
        alert('Unable to delete GST Import Line.');
      }
    });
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

  trackByLineId(index: number, line: GSTImportLine): number {
    return line.gstImportLineId;
  }
}
